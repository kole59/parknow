import '../models/reservation_status.dart';
import 'base_provider.dart';

class ReservationStatusProvider extends BaseProvider<ReservationStatus> {
  ReservationStatusProvider() : super('ReservationStatuses');

  @override
  ReservationStatus fromJson(Map<String, dynamic> json) => ReservationStatus.fromJson(json);
}
