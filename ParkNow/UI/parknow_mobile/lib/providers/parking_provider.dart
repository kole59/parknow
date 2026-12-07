import '../models/available_spots.dart';
import '../models/parking.dart';
import '../models/parking_image.dart';
import '../models/recommendation.dart';
import 'base_provider.dart';

class ParkingProvider extends BaseProvider<Parking> {
  ParkingProvider() : super('Parkings');

  @override
  Parking fromJson(Map<String, dynamic> json) => Parking.fromJson(json);

  Future<List<ParkingImage>> getImages(int parkingId) async {
    final data = await BaseProvider.getJson('Parkings/$parkingId/Images') as List<dynamic>;
    return data.map((e) => ParkingImage.fromJson(e as Map<String, dynamic>)).toList();
  }

  /// Free spots of the parking in the period (the API works in UTC).
  Future<AvailableSpots> availableSpots(int parkingId, DateTime from, DateTime to, {int? vehicleTypeId}) async =>
      AvailableSpots.fromJson(await BaseProvider.getJson('Parkings/$parkingId/AvailableSpots',
          query: {'from': from, 'to': to, 'vehicleTypeId': vehicleTypeId}) as Map<String, dynamic>);

  /// Recommended parkings with reasons ("Preporučeno za vas" and the "no free spots" sheet).
  Future<List<ParkingRecommendation>> recommendations({double? latitude, double? longitude, DateTime? from, DateTime? to, int? excludeParkingId, int? vehicleTypeId, int take = 5}) async {
    final data = await BaseProvider.getJson('ParkingRecommendation', query: {
      'latitude': latitude,
      'longitude': longitude,
      'from': from,
      'to': to,
      'excludeParkingId': excludeParkingId,
      'vehicleTypeId': vehicleTypeId,
      'take': take,
    }) as List<dynamic>;
    return data.map((e) => ParkingRecommendation.fromJson(e as Map<String, dynamic>)).toList();
  }
}
