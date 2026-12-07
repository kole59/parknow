import '../models/vehicle_type.dart';
import 'base_provider.dart';

class VehicleTypeProvider extends BaseProvider<VehicleType> {
  VehicleTypeProvider() : super('VehicleTypes');

  @override
  VehicleType fromJson(Map<String, dynamic> json) => VehicleType.fromJson(json);
}
