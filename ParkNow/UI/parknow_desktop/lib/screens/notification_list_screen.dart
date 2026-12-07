import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/notification_item.dart';
import '../providers/notification_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reservation_details_screen.dart';

/// Admin inbox: refunds and failed payments. New ones arrive over SignalR.
class NotificationListScreen extends StatefulWidget {
  const NotificationListScreen({super.key});

  @override
  State<NotificationListScreen> createState() => _NotificationListScreenState();
}

class _NotificationListScreenState extends State<NotificationListScreen> {
  final _table = GlobalKey<PagedTableState<NotificationItem>>();
  bool? _isRead = false;
  late final RealtimeService _realtime;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_reload);
  }

  @override
  void dispose() {
    _realtime.removeListener(_reload);
    super.dispose();
  }

  void _reload() {
    _table.currentState?.reload();
    context.read<NotificationProvider>().refreshUnread();
  }

  Future<void> _open(NotificationItem n) async {
    final provider = context.read<NotificationProvider>();
    if (!n.isRead) {
      await Ui.guard(context, () => provider.markAsRead(n.id));
    }
    if (!mounted) {
      return;
    }
    if (n.reservationId != null) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ReservationDetailsScreen(reservationId: n.reservationId!)));
    }
    _table.currentState?.reload();
  }

  @override
  Widget build(BuildContext context) {
    final provider = context.read<NotificationProvider>();
    return MasterScreen(
      title: 'Notifikacije',
      selected: MenuEntry.notifications,
      child: ListPage(
        filters: [
          FilterDropdown<bool>(label: 'Prikaži', value: _isRead, items: const {false: 'Nepročitane', true: 'Pročitane'}, onChanged: (v) => setState(() => _isRead = v), allText: 'Sve'),
        ],
        onSearch: () => _table.currentState?.reload(firstPage: true),
        extraActions: [
          OutlinedButton.icon(
            onPressed: () async {
              await Ui.guard(context, () => provider.markAllAsRead(), success: 'Sve notifikacije su označene kao pročitane.');
              _table.currentState?.reload();
            },
            icon: const Icon(Icons.done_all),
            label: const Text('Označi sve kao pročitano'),
          ),
        ],
        table: PagedTable<NotificationItem>(
          key: _table,
          emptyText: 'Nema notifikacija.',
          fetch: (page, size) => provider.get(filter: {'isRead': _isRead, 'page': page, 'pageSize': size}),
          columns: const [TableCol(''), TableCol('Naslov'), TableCol('Poruka'), TableCol('Vrijeme')],
          onTap: _open,
          cells: (n) => [
            Icon(n.isRead ? Icons.mark_email_read_outlined : Icons.mark_email_unread, color: n.isRead ? Colors.grey : Theme.of(context).colorScheme.primary),
            Text(n.title, style: TextStyle(fontWeight: n.isRead ? FontWeight.normal : FontWeight.w600)),
            SizedBox(width: 480, child: Text(n.body, overflow: TextOverflow.ellipsis)),
            Text(Fmt.dateTime(n.createdAt)),
          ],
        ),
      ),
    );
  }
}
