import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../providers/auth_provider.dart';
import '../providers/notification_provider.dart';
import '../screens/login_screen.dart';
import '../services/realtime_service.dart';
import '../utils/ui_helpers.dart';
import 'menu.dart';

/// Shell of every admin screen (MasterScreen from the reference): side menu, title bar with
/// Back when there is something to go back to, and the signed-in admin.
class MasterScreen extends StatefulWidget {
  final String title;
  final Widget child;
  final MenuEntry? selected;
  final List<Widget> actions;

  const MasterScreen({super.key, required this.title, required this.child, this.selected, this.actions = const []});

  @override
  State<MasterScreen> createState() => _MasterScreenState();
}

class _MasterScreenState extends State<MasterScreen> {
  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final canPop = Navigator.of(context).canPop();

    return Scaffold(
      body: Row(
        children: [
          _SideMenu(selected: widget.selected),
          const VerticalDivider(width: 1),
          Expanded(
            child: Scaffold(
              appBar: AppBar(
                automaticallyImplyLeading: false,
                leading: canPop ? IconButton(tooltip: 'Nazad', icon: const Icon(Icons.arrow_back), onPressed: () => Navigator.of(context).pop()) : null,
                title: Text(widget.title),
                actions: [
                  ...widget.actions,
                  Padding(
                    padding: const EdgeInsets.only(right: 16),
                    child: Row(
                      children: [
                        Icon(Icons.admin_panel_settings_outlined, color: theme.colorScheme.primary),
                        const SizedBox(width: 6),
                        Text('${AuthProvider.currentUser?.firstName ?? ''} ${AuthProvider.currentUser?.lastName ?? ''}'),
                      ],
                    ),
                  ),
                ],
              ),
              body: widget.child,
            ),
          ),
        ],
      ),
    );
  }
}

class _SideMenu extends StatelessWidget {
  final MenuEntry? selected;

  const _SideMenu({required this.selected});

  Future<void> _logout(BuildContext context) async {
    if (!await Ui.confirm(context, 'Odjava', 'Želite li se odjaviti?', confirmText: 'Odjavi se', danger: false)) {
      return;
    }
    if (!context.mounted) {
      return;
    }
    await context.read<RealtimeService>().disconnect();
    if (!context.mounted) {
      return;
    }
    await context.read<AuthProvider>().logout();
    if (context.mounted) {
      Navigator.of(context).pushAndRemoveUntil(MaterialPageRoute(builder: (_) => const LoginScreen()), (_) => false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final unread = context.watch<NotificationProvider>().unread;

    return Container(
      width: 240,
      color: theme.colorScheme.surfaceContainerLow,
      child: Column(
        children: [
          Container(
            height: 64,
            alignment: Alignment.centerLeft,
            padding: const EdgeInsets.symmetric(horizontal: 20),
            child: Row(
              children: [
                Icon(Icons.local_parking, color: theme.colorScheme.primary, size: 30),
                const SizedBox(width: 8),
                Text('PARKNOW BIH', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.bold, color: theme.colorScheme.primary)),
              ],
            ),
          ),
          const Divider(height: 1),
          Expanded(
            child: ListView(
              padding: const EdgeInsets.symmetric(vertical: 8),
              children: [
                for (final group in menuGroups) ...[
                  Padding(
                    padding: const EdgeInsets.fromLTRB(20, 12, 20, 4),
                    child: Text(group.title.toUpperCase(), style: theme.textTheme.labelSmall?.copyWith(color: theme.colorScheme.outline, letterSpacing: 1)),
                  ),
                  for (final entry in group.entries)
                    ListTile(
                      dense: true,
                      selected: entry == selected,
                      selectedTileColor: theme.colorScheme.primaryContainer.withValues(alpha: 0.5),
                      leading: entry == MenuEntry.notifications && unread > 0
                          ? Badge(label: Text('$unread'), child: Icon(entry.icon))
                          : Icon(entry.icon),
                      title: Text(entry.title),
                      onTap: entry == selected ? null : () => openMenuEntry(context, entry),
                    ),
                ],
              ],
            ),
          ),
          const Divider(height: 1),
          ListTile(leading: const Icon(Icons.logout), title: const Text('Odjava'), onTap: () => _logout(context)),
        ],
      ),
    );
  }
}
