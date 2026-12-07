import 'dart:typed_data';

import '../models/dashboard.dart';
import 'base_provider.dart';

/// PDF reports and dashboard numbers (admin only).
class ReportProvider {
  static const reservationsByParking = 'ReservationsByParking';
  static const revenue = 'Revenue';
  static const occupancy = 'Occupancy';
  static const refunds = 'Refunds';

  Future<Uint8List> download(String report, Map<String, dynamic> filter) =>
      BaseProvider.getBytes('Reports/$report', query: filter);

  Future<Dashboard> dashboard() async => Dashboard.fromJson(await BaseProvider.getJson('Dashboard') as Map<String, dynamic>);
}
