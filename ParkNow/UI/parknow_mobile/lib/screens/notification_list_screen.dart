import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/notification_item.dart';
import '../providers/notification_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import 'announcements_screen.dart';
import 'reservation_details_screen.dart';

/// My notifications, newest first. Tap marks one as read and opens the reservation or announcements.
/// The list reloads when a new notification arrives over SignalR.
class NotificationListScreen extends StatefulWidget {
  const NotificationListScreen({super.key});

  @override
  State<NotificationListScreen> createState() => _NotificationListScreenState();
}

class _NotificationListScreenState extends State<NotificationListScreen> {
  List<NotificationItem>? _items;
  bool _onlyUnread = false;
  int _seenVersion = 0;
  RealtimeService? _realtime;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenVersion = _realtime!.notificationVersion;
    _load();
  }

  @override
  void dispose() {
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void _onRealtime() {
    if (_realtime!.notificationVersion != _seenVersion && mounted) {
      _seenVersion = _realtime!.notificationVersion;
      _load();
    }
  }

  Future<void> _load() async {
    final provider = context.read<NotificationProvider>();
    final result = await Ui.guard(context, () => provider.get(filter: {'isRead': _onlyUnread ? false : null, 'pageSize': 50}));
    provider.refreshUnread();
    if (mounted) {
      setState(() => _items = result?.items ?? _items ?? []);
    }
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
    } else if (n.type == 10) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const AnnouncementsScreen()));
    }
    if (mounted) {
      _load();
    }
  }

  Future<void> _markAll() async {
    final provider = context.read<NotificationProvider>();
    final ok = await Ui.guard(context, () => provider.markAllAsRead().then((_) => true), success: 'Sve notifikacije su označene kao pročitane.');
    if (ok == true) {
      _load();
    }
  }

  static IconData _icon(int type) => switch (type) {
        1 => Icons.event_note,
        2 => Icons.check_circle_outline,
        3 || 4 => Icons.cancel_outlined,
        5 => Icons.flag_outlined,
        6 => Icons.timer_outlined,
        7 => Icons.error_outline,
        8 => Icons.currency_exchange,
        9 => Icons.card_membership,
        _ => Icons.campaign_outlined,
      };

  @override
  Widget build(BuildContext context) {
    final items = _items;
    final unread = context.watch<NotificationProvider>().unread;
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Notifikacije'),
        actions: [
          IconButton(tooltip: 'Obavijesti', onPressed: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const AnnouncementsScreen())), icon: const Icon(Icons.campaign_outlined)),
          IconButton(tooltip: 'Označi sve kao pročitano', onPressed: unread > 0 ? _markAll : null, icon: const Icon(Icons.done_all)),
        ],
      ),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(12, 8, 12, 4),
            child: Row(
              children: [
                ChoiceChip(label: const Text('Sve'), selected: !_onlyUnread, onSelected: (_) => setState(() {
                  _onlyUnread = false;
                  _load();
                })),
                const SizedBox(width: 8),
                ChoiceChip(label: Text('Nepročitane ($unread)'), selected: _onlyUnread, onSelected: (_) => setState(() {
                  _onlyUnread = true;
                  _load();
                })),
              ],
            ),
          ),
          Expanded(
            child: items == null
                ? const Center(child: CircularProgressIndicator())
                : RefreshIndicator(
                    onRefresh: _load,
                    child: items.isEmpty
                        ? ListView(children: const [SizedBox(height: 80), EmptyState(icon: Icons.notifications_none, text: 'Nema notifikacija.')])
                        : ListView.separated(
                            itemCount: items.length,
                            separatorBuilder: (_, _) => const Divider(height: 1),
                            itemBuilder: (_, i) {
                              final n = items[i];
                              return ListTile(
                                onTap: () => _open(n),
                                tileColor: n.isRead ? null : theme.colorScheme.primaryContainer.withValues(alpha: 0.35),
                                leading: Icon(_icon(n.type), color: n.isRead ? theme.colorScheme.outline : theme.colorScheme.primary),
                                title: Text(n.title, style: TextStyle(fontWeight: n.isRead ? FontWeight.normal : FontWeight.bold)),
                                subtitle: Text('${n.body}\n${Fmt.dateTime(n.createdAt)}'),
                                isThreeLine: true,
                              );
                            },
                          ),
                  ),
          ),
        ],
      ),
    );
  }
}
