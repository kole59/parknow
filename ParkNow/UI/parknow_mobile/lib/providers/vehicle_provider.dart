import '../models/vehicle.dart';
import 'base_provider.dart';

class VehicleProvider extends BaseProvider<Vehicle> {
  VehicleProvider() : super('Vehicles');

  @override
  Vehicle fromJson(Map<String, dynamic> json) => Vehicle.fromJson(json);
}
