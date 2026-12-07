import 'dart:typed_data';

import '../models/parking_event.dart';
import 'base_provider.dart';

class EventProvider extends BaseProvider<ParkingEvent> {
  EventProvider() : super('Events');

  @override
  ParkingEvent fromJson(Map<String, dynamic> json) => ParkingEvent.fromJson(json);

  Future<ParkingEvent> setImage(int id, Uint8List bytes, String fileName) async =>
      ParkingEvent.fromJson(await BaseProvider.upload('PUT', 'Events/$id/Image', bytes, fileName) as Map<String, dynamic>);

  Future<ParkingEvent> removeImage(int id) async =>
      ParkingEvent.fromJson(await BaseProvider.sendJson('DELETE', 'Events/$id/Image') as Map<String, dynamic>);
}
