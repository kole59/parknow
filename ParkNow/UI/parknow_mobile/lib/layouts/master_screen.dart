import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../providers/notification_provider.dart';
import '../screens/favorites_screen.dart';
import '../screens/map_screen.dart';
import '../screens/notification_list_screen.dart';
import '../screens/profile_screen.dart';
import '../screens/reservation_list_screen.dart';
import '../services/realtime_service.dart';

/// Shell of the signed-in app (MasterScreen from the reference, with bottom navigation on mobile):
/// Mapa, Rezervacije, Favoriti, Notifikacije (badge) and Profil. Tabs keep their state.
class MasterScreen extends StatefulWidget {
  final int initialTab;

  const MasterScreen({super.key, this.initialTab = 0});

  /// Switches tab from any screen inside the shell, e.g. to Rezervacije after a payment.
  static void selectTab(BuildContext context, int index) => context.findAncestorStateOfType<_MasterScreenState>()?.select(index);

  static const int mapTab = 0;
  static const int reservationsTab = 1;

  @override
  State<MasterScreen> createState() => _MasterScreenState();
}

class _MasterScreenState extends State<MasterScreen> {
  late int _index = widget.initialTab;
  int _seenNotificationVersion = 0;
  RealtimeService? _realtime;

  final _tabs = const [MapScreen(), ReservationListScreen(), FavoritesScreen(), NotificationListScreen(), ProfileScreen()];

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenNotificationVersion = _realtime!.notificationVersion;
  }

  @override
  void dispose() {
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void select(int index) => setState(() => _index = index);

  /// A new notification: refresh the badge and show a short banner with its title.
  void _onRealtime() {
    final realtime = _realtime!;
    if (realtime.notificationVersion == _seenNotificationVersion || !mounted) {
      return;
    }
    _seenNotificationVersion = realtime.notificationVersion;
    context.read<NotificationProvider>().refreshUnread();
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(SnackBar(
        content: Text(realtime.lastNotificationTitle ?? 'Nova notifikacija'),
        behavior: SnackBarBehavior.floating,
        action: SnackBarAction(label: 'Prikaži', onPressed: () => select(3)),
      ));
  }

  @override
  Widget build(BuildContext context) {
    final unread = context.watch<NotificationProvider>().unread;
    return Scaffold(
      body: IndexedStack(index: _index, children: _tabs),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _index,
        onDestinationSelected: select,
        destinations: [
          const NavigationDestination(icon: Icon(Icons.map_outlined), selectedIcon: Icon(Icons.map), label: 'Mapa'),
          const NavigationDestination(icon: Icon(Icons.event_note_outlined), selectedIcon: Icon(Icons.event_note), label: 'Rezervacije'),
          const NavigationDestination(icon: Icon(Icons.favorite_outline), selectedIcon: Icon(Icons.favorite), label: 'Favoriti'),
          NavigationDestination(
            icon: Badge(isLabelVisible: unread > 0, label: Text('$unread'), child: const Icon(Icons.notifications_outlined)),
            selectedIcon: Badge(isLabelVisible: unread > 0, label: Text('$unread'), child: const Icon(Icons.notifications)),
            label: 'Notifikacije',
          ),
          const NavigationDestination(icon: Icon(Icons.person_outline), selectedIcon: Icon(Icons.person), label: 'Profil'),
        ],
      ),
    );
  }
}
