import 'package:flutter/foundation.dart';
import 'package:signalr_netcore/signalr_client.dart';

import '../config/app_config.dart';
import '../providers/auth_provider.dart';

/// SignalR connection to /hubs/notifications, opened after login and closed on logout.
/// Screens listen to this ChangeNotifier and reload when one of the version counters changes.
class RealtimeService with ChangeNotifier {
  HubConnection? _connection;

  /// Changes when one of the user's reservations changes status (paid, cancelled, completed...).
  int reservationVersion = 0;

  /// Id of the reservation from the last status change, so an open detail screen knows it is affected.
  int? lastReservationId;

  /// Changes when free spots of any parking change; the map reloads its markers.
  int availabilityVersion = 0;

  int notificationVersion = 0;

  /// Title of the last notification, shown in a banner by the shell.
  String? lastNotificationTitle;

  Future<void> connect() async {
    if (_connection != null) {
      return;
    }

    final url = Uri.parse(AppConfig.apiBaseUrl).resolve('hubs/notifications').toString();
    final connection = HubConnectionBuilder()
        .withUrl(url, options: HttpConnectionOptions(accessTokenFactory: () async => AuthProvider.accessToken ?? ''))
        .withAutomaticReconnect()
        .build();

    connection.on('ReservationStatusChanged', (args) {
      lastReservationId = _intField(args, 'reservationId');
      reservationVersion++;
      notifyListeners();
    });
    connection.on('ParkingAvailabilityChanged', (_) {
      availabilityVersion++;
      notifyListeners();
    });
    connection.on('NotificationReceived', (args) {
      final payload = args != null && args.isNotEmpty ? args.first : null;
      lastNotificationTitle = payload is Map ? payload['title']?.toString() : null;
      notificationVersion++;
      notifyListeners();
    });

    _connection = connection;
    try {
      await connection.start();
    } catch (e) {
      // The app still works without live updates; lists can be refreshed by pulling down.
      debugPrint('SignalR connection failed: $e');
    }
  }

  static int? _intField(List<Object?>? args, String name) {
    final payload = args != null && args.isNotEmpty ? args.first : null;
    final value = payload is Map ? payload[name] : null;
    return value is num ? value.toInt() : null;
  }

  Future<void> disconnect() async {
    final connection = _connection;
    _connection = null;
    if (connection != null) {
      try {
        await connection.stop();
      } catch (_) {}
    }
  }
}
