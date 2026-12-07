import 'package:json_annotation/json_annotation.dart';

part 'vehicle.g.dart';

@JsonSerializable()
class Vehicle {
  final int id;
  final int userId;
  final int vehicleTypeId;
  final String vehicleTypeName;
  final String licensePlate;
  final String color;
  final String? nickname;
  final bool isDefault;
  final bool isActive;
  final DateTime createdAt;
  final bool canDelete;
  final String? deleteBlockedReason;

  const Vehicle({
    required this.id,
    required this.userId,
    required this.vehicleTypeId,
    required this.vehicleTypeName,
    required this.licensePlate,
    required this.color,
    this.nickname,
    required this.isDefault,
    required this.isActive,
    required this.createdAt,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory Vehicle.fromJson(Map<String, dynamic> json) => _$VehicleFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleToJson(this);
}
