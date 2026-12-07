import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/subscription.dart';
import '../providers/subscription_plan_provider.dart';
import '../providers/subscription_provider.dart';
import '../utils/formatters.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';

/// Overview of users' subscriptions. Admins do not create paid subscriptions; users buy them in the app.
class SubscriptionListScreen extends StatefulWidget {
  const SubscriptionListScreen({super.key});

  @override
  State<SubscriptionListScreen> createState() => _SubscriptionListScreenState();
}

class _SubscriptionListScreenState extends State<SubscriptionListScreen> {
  final _table = GlobalKey<PagedTableState<Subscription>>();
  final _text = TextEditingController();
  int? _planId;
  int? _status;
  Map<int, String> _plans = {};

  @override
  void initState() {
    super.initState();
    SubscriptionPlanProvider().get(filter: {'pageSize': 100}).then((r) {
      if (mounted) {
        setState(() => _plans = {for (final p in r.items) p.id: p.name});
      }
    }).catchError((_) {});
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  void _details(Subscription s) {
    showDialog<void>(
      context: context,
      builder: (context) => AlertDialog(
        title: Row(children: [Expanded(child: Text('Pretplata: ${s.planName}')), IconButton(onPressed: () => Navigator.pop(context), icon: const Icon(Icons.close))]),
        content: SizedBox(
          width: 420,
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              for (final (label, value) in [
                ('Korisnik', s.userFullName),
                ('Plan', '${s.planName} (${s.durationDays} dana)'),
                ('Vrijedi za', s.parkingName ?? (s.zoneName != null ? 'Zona ${s.zoneName}' : 'Sve parkinge')),
                ('Grad', s.cityName),
                ('Period', s.startDate == null ? 'Još nije aktivna' : '${Fmt.date(s.startDate)} - ${Fmt.date(s.endDate)}'),
                ('Status', Labels.subscriptionStatuses[s.status] ?? '-'),
                ('Plaćeno', Fmt.money(s.pricePaid)),
                ('Popust na rezervacije', '${s.discountPercent} %'),
                ('Kreirana', Fmt.dateTime(s.createdAt)),
              ])
                ListTile(dense: true, title: Text(label), trailing: Text(value)),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    const colors = {1: Colors.orange, 2: Colors.green, 3: Colors.grey};
    return MasterScreen(
      title: 'Pretplate',
      selected: MenuEntry.subscriptions,
      child: ListPage(
        filters: [
          FilterField(controller: _text, label: 'Korisnik', onSubmitted: _search),
          FilterDropdown<int>(label: 'Plan', value: _planId, items: _plans, onChanged: (v) => setState(() => _planId = v)),
          FilterDropdown<int>(label: 'Status', value: _status, items: Labels.subscriptionStatuses, onChanged: (v) => setState(() => _status = v)),
        ],
        onSearch: _search,
        table: PagedTable<Subscription>(
          key: _table,
          fetch: (page, size) => SubscriptionProvider().get(filter: {'fts': _text.text, 'subscriptionPlanId': _planId, 'status': _status, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Korisnik'), TableCol('Plan'), TableCol('Vrijedi za'), TableCol('Period'), TableCol('Plaćeno', numeric: true), TableCol('Status')],
          onTap: _details,
          cells: (s) => [
            Text(s.userFullName),
            Text(s.planName),
            Text(s.parkingName ?? s.zoneName ?? 'Svi parkinzi'),
            Text(s.startDate == null ? '-' : '${Fmt.date(s.startDate)} - ${Fmt.date(s.endDate)}'),
            Text(Fmt.money(s.pricePaid)),
            StatusChip(Labels.subscriptionStatuses[s.status] ?? '-', colors[s.status] ?? Colors.grey),
          ],
        ),
      ),
    );
  }
}
