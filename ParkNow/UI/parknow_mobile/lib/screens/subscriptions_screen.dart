import 'package:material_ui/material_ui.dart';

import '../models/parking.dart';
import '../models/subscription.dart';
import '../models/subscription_plan.dart';
import '../models/zone.dart';
import '../providers/parking_provider.dart';
import '../providers/subscription_plan_provider.dart';
import '../providers/subscription_provider.dart';
import '../providers/zone_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'payment_screen.dart';

/// My subscriptions with the end date, and the plans to buy. A subscription is for one parking
/// or a whole zone and gives a discount on reservations there. Paid with the Payment Sheet.
class SubscriptionsScreen extends StatefulWidget {
  const SubscriptionsScreen({super.key});

  @override
  State<SubscriptionsScreen> createState() => _SubscriptionsScreenState();
}

class _SubscriptionsScreenState extends State<SubscriptionsScreen> {
  List<Subscription>? _mine;
  List<SubscriptionPlan> _plans = [];

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final results = await Ui.guard(
      context,
      () => Future.wait([
        SubscriptionProvider().get(filter: {'pageSize': 50}),
        SubscriptionPlanProvider().get(filter: {'isActive': true, 'pageSize': 50}),
      ]),
    );
    if (mounted) {
      setState(() {
        if (results != null) {
          _mine = (results[0] as dynamic).items as List<Subscription>;
          _plans = ((results[1] as dynamic).items as List<SubscriptionPlan>).where((p) => p.isActive).toList();
        } else {
          _mine ??= [];
        }
      });
    }
  }

  Future<void> _buy(SubscriptionPlan plan) async {
    final target = await showDialog<({int? parkingId, int? zoneId})>(context: context, builder: (_) => _TargetDialog(plan: plan));
    if (target == null || !mounted) {
      return;
    }
    await buyAndPaySubscription(context, planId: plan.id, parkingId: target.parkingId, zoneId: target.zoneId);
    if (mounted) {
      _load();
    }
  }

  Future<void> _pay(Subscription s) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => PaymentScreen.forSubscription(s)));
    if (mounted) {
      _load();
    }
  }

  Future<void> _renew(Subscription s) async {
    await buyAndPaySubscription(context, planId: s.subscriptionPlanId, parkingId: s.parkingId, zoneId: s.zoneId);
    if (mounted) {
      _load();
    }
  }

  static Color _statusColor(int status) => switch (status) {
        2 => Colors.green.shade700,
        1 => Colors.orange.shade800,
        _ => Colors.grey.shade700,
      };

  @override
  Widget build(BuildContext context) {
    final mine = _mine;
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Pretplate')),
      body: mine == null
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _load,
              child: ListView(
                padding: const EdgeInsets.only(bottom: 24),
                children: [
                  Padding(padding: const EdgeInsets.fromLTRB(16, 16, 16, 4), child: Text('Moje pretplate', style: theme.textTheme.titleMedium)),
                  if (mine.isEmpty)
                    const Padding(padding: EdgeInsets.symmetric(horizontal: 16, vertical: 8), child: Text('Nemate pretplata. Odaberite plan ispod.')),
                  ...mine.map((s) => Card(
                        margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                        child: Padding(
                          padding: const EdgeInsets.all(12),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Row(children: [
                                Expanded(child: Text('${s.planName} · ${s.parkingName ?? s.zoneName ?? '-'}', style: const TextStyle(fontWeight: FontWeight.w600))),
                                StatusBadge(Labels.subscriptionStatuses[s.status] ?? '', _statusColor(s.status)),
                              ]),
                              Text(s.cityName, style: theme.textTheme.bodySmall),
                              const SizedBox(height: 4),
                              Text(s.startDate == null ? 'Počinje nakon plaćanja · ${s.durationDays} dana' : 'Vrijedi ${Fmt.date(s.startDate)} - ${Fmt.date(s.endDate)}'),
                              Text('Popust ${s.discountPercent} % · ${Fmt.money(s.pricePaid)}'),
                              if (s.canPay || s.canRenew)
                                Align(
                                  alignment: Alignment.centerRight,
                                  child: s.canPay
                                      ? FilledButton(onPressed: () => _pay(s), child: const Text('Plati'))
                                      : OutlinedButton(onPressed: () => _renew(s), child: const Text('Obnovi')),
                                ),
                            ],
                          ),
                        ),
                      )),
                  Padding(padding: const EdgeInsets.fromLTRB(16, 20, 16, 4), child: Text('Planovi', style: theme.textTheme.titleMedium)),
                  ..._plans.map((p) => Card(
                        margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                        child: ListTile(
                          leading: const CircleAvatar(child: Icon(Icons.card_membership)),
                          title: Text(p.name),
                          subtitle: Text('${p.durationDays} dana · ${p.discountPercent} % popusta na rezervacije'),
                          trailing: Column(
                            mainAxisAlignment: MainAxisAlignment.center,
                            crossAxisAlignment: CrossAxisAlignment.end,
                            children: [
                              Text(Fmt.money(p.price), style: const TextStyle(fontWeight: FontWeight.bold)),
                              InkWell(onTap: () => _buy(p), child: Text('Kupi', style: TextStyle(color: theme.colorScheme.primary, fontWeight: FontWeight.w600))),
                            ],
                          ),
                          onTap: () => _buy(p),
                        ),
                      )),
                ],
              ),
            ),
    );
  }
}

/// Chooses what the subscription covers: one parking or one zone.
class _TargetDialog extends StatefulWidget {
  final SubscriptionPlan plan;

  const _TargetDialog({required this.plan});

  @override
  State<_TargetDialog> createState() => _TargetDialogState();
}

class _TargetDialogState extends State<_TargetDialog> {
  final _formKey = GlobalKey<FormState>();
  bool _forZone = false;
  List<Parking> _parkings = [];
  List<Zone> _zones = [];
  int? _parkingId;
  int? _zoneId;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final results = await Ui.guard(
      context,
      () => Future.wait([
        ParkingProvider().get(filter: {'isActive': true, 'pageSize': 100}),
        ZoneProvider().get(filter: {'pageSize': 100}),
      ]),
    );
    if (mounted && results != null) {
      setState(() {
        _parkings = (results[0] as dynamic).items as List<Parking>;
        _zones = (results[1] as dynamic).items as List<Zone>;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text('${widget.plan.name} pretplata'),
      content: Form(
        key: _formKey,
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            SegmentedButton<bool>(
              segments: const [
                ButtonSegment(value: false, label: Text('Parking'), icon: Icon(Icons.local_parking)),
                ButtonSegment(value: true, label: Text('Zona'), icon: Icon(Icons.layers)),
              ],
              selected: {_forZone},
              onSelectionChanged: (v) => setState(() => _forZone = v.first),
            ),
            const SizedBox(height: 16),
            if (_forZone)
              SelectField<int>(label: 'Zona', value: _zoneId, items: {for (final z in _zones) z.id: '${z.cityName} · ${z.name}'}, onChanged: (v) => setState(() => _zoneId = v))
            else
              SelectField<int>(label: 'Parking', value: _parkingId, items: {for (final p in _parkings) p.id: '${p.name} (${p.cityName})'}, onChanged: (v) => setState(() => _parkingId = v)),
            const SizedBox(height: 12),
            Text('Cijena ${Fmt.money(widget.plan.price)}, ${widget.plan.durationDays} dana od plaćanja, ${widget.plan.discountPercent} % popusta.'),
          ],
        ),
      ),
      actions: [
        TextButton(onPressed: () => Navigator.pop(context), child: const Text('Odustani')),
        FilledButton(
          onPressed: () {
            if (_formKey.currentState!.validate()) {
              Navigator.pop(context, (parkingId: _forZone ? null : _parkingId, zoneId: _forZone ? _zoneId : null));
            }
          },
          child: const Text('Nastavi na plaćanje'),
        ),
      ],
    );
  }
}
