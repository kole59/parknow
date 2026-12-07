import '../models/quote.dart';
import '../models/reservation.dart';
import 'base_provider.dart';

class ReservationProvider extends BaseProvider<Reservation> {
  ReservationProvider() : super('Reservations');

  @override
  Reservation fromJson(Map<String, dynamic> json) => Reservation.fromJson(json);

  /// Price with the breakdown, subscription and promo discount, before the reservation is made.
  Future<ReservationQuote> quote({required int parkingId, required DateTime start, required DateTime end, int? eventId, String? promoCode}) async =>
      ReservationQuote.fromJson(await BaseProvider.sendJson('POST', 'Reservations/Quote', {
        'parkingId': parkingId,
        'startTime': start.toUtc().toIso8601String(),
        'endTime': end.toUtc().toIso8601String(),
        'eventId': eventId,
        'promoCode': promoCode,
      }) as Map<String, dynamic>);

  Future<Reservation> create({required int spotId, required int vehicleId, required DateTime start, required DateTime end, int? eventId, String? promoCode}) async =>
      Reservation.fromJson(await BaseProvider.sendJson('POST', 'Reservations', {
        'parkingSpotId': spotId,
        'vehicleId': vehicleId,
        'startTime': start.toUtc().toIso8601String(),
        'endTime': end.toUtc().toIso8601String(),
        'eventId': eventId,
        'promoCode': promoCode,
      }) as Map<String, dynamic>);

  Future<Reservation> cancel(int id, String reason) async =>
      Reservation.fromJson(await BaseProvider.sendJson('POST', 'Reservations/$id/Cancel', {'reason': reason}) as Map<String, dynamic>);
}
