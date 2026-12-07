import '../models/reservation.dart';
import 'base_provider.dart';

class ReservationProvider extends BaseProvider<Reservation> {
  ReservationProvider() : super('Reservations');

  @override
  Reservation fromJson(Map<String, dynamic> json) => Reservation.fromJson(json);

  Future<Reservation> cancel(int id, String reason) async =>
      Reservation.fromJson(await BaseProvider.sendJson('POST', 'Reservations/$id/Cancel', {'reason': reason}) as Map<String, dynamic>);
}
