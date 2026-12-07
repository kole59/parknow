import '../models/zone.dart';
import 'base_provider.dart';

class ZoneProvider extends BaseProvider<Zone> {
  ZoneProvider() : super('Zones');

  @override
  Zone fromJson(Map<String, dynamic> json) => Zone.fromJson(json);
}
