import 'dart:typed_data';

import '../models/geocoding_result.dart';
import '../models/parking_image.dart';
import '../models/parking.dart';
import 'base_provider.dart';

class ParkingProvider extends BaseProvider<Parking> {
  ParkingProvider() : super('Parkings');

  @override
  Parking fromJson(Map<String, dynamic> json) => Parking.fromJson(json);

  Future<List<ParkingImage>> getImages(int parkingId) async {
    final data = await BaseProvider.getJson('Parkings/$parkingId/Images') as List<dynamic>;
    return data.map((e) => ParkingImage.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<ParkingImage> uploadImage(int parkingId, Uint8List bytes, String fileName) async =>
      ParkingImage.fromJson(await BaseProvider.upload('POST', 'Parkings/$parkingId/Images', bytes, fileName) as Map<String, dynamic>);

  Future<void> setCover(int imageId) => BaseProvider.sendJson('PUT', 'ParkingImages/$imageId/Cover');

  Future<void> deleteImage(int imageId) => BaseProvider.sendJson('DELETE', 'ParkingImages/$imageId');

  Future<List<GeocodingResult>> geocode(String query) async {
    final data = await BaseProvider.getJson('Geocoding/Search', query: {'query': query}) as List<dynamic>;
    return data.map((e) => GeocodingResult.fromJson(e as Map<String, dynamic>)).toList();
  }
}
