import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/reservation.dart';
import '../providers/reservation_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/list_page.dart';

/// Reservation details: user, parking, vehicle, price breakdown, payment and refund,
/// the audit timeline and admin cancellation with a reason.
class ReservationDetailsScreen extends StatefulWidget {
  final int reservationId;

  const ReservationDetailsScreen({super.key, required this.reservationId});

  @override
  State<ReservationDetailsScreen> createState() => _ReservationDetailsScreenState();
}

class _ReservationDetailsScreenState extends State<ReservationDetailsScreen> {
  Reservation? _r;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final r = await Ui.guard(context, () => ReservationProvider().getById(widget.reservationId));
    if (r != null && mounted) {
      setState(() => _r = r);
    }
  }

  Future<void> _cancel() async {
    final r = _r!;
    final form = GlobalKey<FormState>();
    final reason = TextEditingController();
    final preview = r.cancelRefundPreview;
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: Text('Otkaži rezervaciju ${r.code}'),
        content: SizedBox(
          width: 460,
          child: Form(
            key: form,
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(preview == null
                    ? 'Rezervacija nije plaćena, pa nema povrata novca.'
                    : 'Povrat: ${Fmt.money(preview.amount)} (${preview.percent} %). ${preview.message}'),
                const SizedBox(height: 16),
                TextFormField(
                  controller: reason,
                  maxLines: 3,
                  decoration: const InputDecoration(labelText: 'Razlog otkazivanja', helperText: 'Razlog vidi korisnik u notifikaciji i e-mailu.'),
                  validator: (v) {
                    if (v == null || v.trim().isEmpty) {
                      return 'Unesite razlog otkazivanja.';
                    }
                    return v.trim().length > 500 ? 'Razlog može imati najviše 500 znakova.' : null;
                  },
                ),
              ],
            ),
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Odustani')),
          FilledButton(
            style: FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error),
            onPressed: () {
              if (form.currentState!.validate()) {
                Navigator.pop(context, true);
              }
            },
            child: const Text('Otkaži rezervaciju'),
          ),
        ],
      ),
    );
    if (confirmed != true || !mounted) {
      return;
    }
    final updated = await Ui.guard(context, () => ReservationProvider().cancel(r.id, reason.text.trim()), success: 'Rezervacija je otkazana.');
    if (updated != null && mounted) {
      _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final r = _r;
    return MasterScreen(
      title: r == null ? 'Rezervacija' : 'Rezervacija ${r.code}',
      selected: MenuEntry.reservations,
      child: r == null
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Row(
                  children: [
                    StatusChip(r.statusName, Fmt.color(r.statusColorHex)),
                    const SizedBox(width: 12),
                    Text('Kreirana ${Fmt.dateTime(r.createdAt)}'),
                    const Spacer(),
                    if (r.allowedActions.contains('Cancel'))
                      FilledButton.icon(
                        style: FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error),
                        onPressed: _cancel,
                        icon: const Icon(Icons.cancel_outlined),
                        label: const Text('Otkaži'),
                      )
                    else
                      const Tooltip(message: 'Otkazati se mogu samo rezervacije na čekanju ili potvrđene koje još nisu počele.', child: Text('Otkazivanje nije moguće')),
                  ],
                ),
                const SizedBox(height: 16),
                Wrap(
                  spacing: 16,
                  runSpacing: 16,
                  children: [
                    _Box('Korisnik i vozilo', [('Korisnik', r.userFullName), ('Vozilo', '${r.licensePlate} (${r.vehicleTypeName})')]),
                    _Box('Parking', [('Parking', r.parkingName), ('Adresa', r.parkingAddress), ('Grad i zona', '${r.cityName}, ${r.zoneName}'), ('Mjesto', r.spotLabel)]),
                    _Box('Termin', [
                      ('Početak', Fmt.dateTime(r.startTime)),
                      ('Kraj', Fmt.dateTime(r.endTime)),
                      if (r.paymentDeadline != null && r.statusCode == 1) ('Rok za plaćanje', Fmt.dateTime(r.paymentDeadline)),
                      if (r.eventName != null) ('Event', r.eventName!),
                    ]),
                    _Box('Cijena', [
                      ('Osnovna cijena', Fmt.money(r.basePrice)),
                      ('Popust pretplate', Fmt.money(r.subscriptionDiscount)),
                      ('Promo popust', r.promoCode == null ? '-' : '${Fmt.money(r.promoDiscount)} (${r.promoCode})'),
                      ('Ukupno', Fmt.money(r.totalPrice)),
                      if (r.appliedTariffSummary != null) ('Tarife', r.appliedTariffSummary!),
                    ]),
                    _Box('Plaćanje i povrat', [
                      ('Plaćeno', r.isPaid ? Fmt.money(r.amountPaid) : 'Nije plaćeno'),
                      ('Vraćeno', r.amountRefunded == null ? '-' : Fmt.money(r.amountRefunded)),
                    ]),
                  ],
                ),
                const SizedBox(height: 16),
                Card(
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('Historija statusa', style: Theme.of(context).textTheme.titleMedium),
                        const SizedBox(height: 8),
                        for (final log in r.auditLog ?? const <ReservationAuditLog>[])
                          ListTile(
                            leading: CircleAvatar(radius: 8, backgroundColor: Fmt.color(log.toStatusColorHex)),
                            title: Text('${log.fromStatusName ?? 'Nova'} → ${log.toStatusName}'),
                            subtitle: Text('${Fmt.dateTime(log.changedAt)} · ${log.changedBy}${log.reason == null ? '' : ' · ${log.reason}'}'),
                          ),
                      ],
                    ),
                  ),
                ),
              ],
            ),
    );
  }
}

class _Box extends StatelessWidget {
  final String title;
  final List<(String, String)> rows;

  const _Box(this.title, this.rows);

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 380,
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(title, style: Theme.of(context).textTheme.titleMedium),
              const SizedBox(height: 8),
              for (final (label, value) in rows)
                Padding(
                  padding: const EdgeInsets.symmetric(vertical: 3),
                  child: Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [SizedBox(width: 140, child: Text(label, style: Theme.of(context).textTheme.bodySmall)), Expanded(child: Text(value))],
                  ),
                ),
            ],
          ),
        ),
      ),
    );
  }
}
