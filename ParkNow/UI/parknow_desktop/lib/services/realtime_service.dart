import 'package:flutter/foundation.dart';
import 'package:signalr_netcore/signalr_client.dart';

import '../config/app_config.dart';
import '../providers/auth_provider.dart';

/// SignalR connection to /hubs/notifications, opened after login and closed on logout.
/// Screens listen to this ChangeNotifier and reload when [dashboardVersion] or [notificationVersion] changes.
class RealtimeService with ChangeNotifier {
  HubConnection? _connection;
  int dashboardVersion = 0;
  int notificationVersion = 0;
  int reservationVersion = 0;

  bool get isConnected => _connection?.state == HubConnectionState.Connected;

  Future<void> connect() async {
    if (_connection != null) {
      return;
    }

    final url = Uri.parse(AppConfig.apiBaseUrl).resolve('hubs/notifications').toString();
    final connection = HubConnectionBuilder()
        .withUrl(url, options: HttpConnectionOptions(accessTokenFactory: () async => AuthProvider.accessToken ?? ''))
        .withAutomaticReconnect()
        .build();

    connection.on('AdminDashboardChanged', (_) {
      dashboardVersion++;
      notifyListeners();
    });
    connection.on('ReservationStatusChanged', (_) {
      reservationVersion++;
      notifyListeners();
    });
    connection.on('NotificationReceived', (_) {
      notificationVersion++;
      notifyListeners();
    });

    _connection = connection;
    try {
      await connection.start();
    } catch (e) {
      // The app still works without live updates; screens can be refreshed by hand.
      debugPrint('SignalR connection failed: $e');
    }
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
