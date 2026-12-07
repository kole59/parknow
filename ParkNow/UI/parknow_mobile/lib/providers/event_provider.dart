import '../models/parking_event.dart';
import 'base_provider.dart';

class EventProvider extends BaseProvider<ParkingEvent> {
  EventProvider() : super('Events');

  @override
  ParkingEvent fromJson(Map<String, dynamic> json) => ParkingEvent.fromJson(json);
}
