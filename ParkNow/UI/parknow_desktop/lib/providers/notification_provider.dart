import '../models/notification_item.dart';
import 'base_provider.dart';

class NotificationProvider extends BaseProvider<NotificationItem> {
  NotificationProvider() : super('Notifications');

  @override
  NotificationItem fromJson(Map<String, dynamic> json) => NotificationItem.fromJson(json);

  int _unread = 0;

  /// Unread count shown on the bell in the side menu.
  int get unread => _unread;

  Future<void> refreshUnread() async {
    try {
      _unread = (await BaseProvider.getJson('Notifications/UnreadCount') as num).toInt();
      notifyListeners();
    } catch (_) {
      // The badge simply keeps the old number.
    }
  }

  Future<void> markAsRead(int id) async {
    await BaseProvider.sendJson('PUT', 'Notifications/$id/MarkAsRead');
    await refreshUnread();
  }

  Future<void> markAllAsRead() async {
    await BaseProvider.sendJson('PUT', 'Notifications/MarkAllAsRead');
    await refreshUnread();
  }
}
