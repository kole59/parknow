import '../models/parking_spot.dart';
import 'base_provider.dart';

class ParkingSpotProvider extends BaseProvider<ParkingSpot> {
  ParkingSpotProvider() : super('ParkingSpots');

  @override
  ParkingSpot fromJson(Map<String, dynamic> json) => ParkingSpot.fromJson(json);

  Future<List<ParkingSpot>> generate(Map<String, dynamic> request) async {
    final data = await BaseProvider.sendJson('POST', 'ParkingSpots/Generate', request) as List<dynamic>;
    return data.map((e) => ParkingSpot.fromJson(e as Map<String, dynamic>)).toList();
  }
}
