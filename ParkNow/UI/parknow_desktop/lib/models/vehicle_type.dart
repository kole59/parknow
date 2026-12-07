import 'package:json_annotation/json_annotation.dart';

part 'vehicle_type.g.dart';

@JsonSerializable()
class VehicleType {
  final int id;
  final String name;
  final bool canDelete;
  final String? deleteBlockedReason;

  const VehicleType({
    required this.id,
    required this.name,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory VehicleType.fromJson(Map<String, dynamic> json) => _$VehicleTypeFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleTypeToJson(this);
}
