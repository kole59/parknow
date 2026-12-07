import 'package:json_annotation/json_annotation.dart';

part 'parking_spot.g.dart';

@JsonSerializable()
class ParkingSpot {
  final int id;
  final int parkingId;
  final String parkingName;
  final String label;
  final int vehicleTypeId;
  final String vehicleTypeName;
  final bool isActive;
  final bool canDelete;
  final String? deleteBlockedReason;

  const ParkingSpot({
    required this.id,
    required this.parkingId,
    required this.parkingName,
    required this.label,
    required this.vehicleTypeId,
    required this.vehicleTypeName,
    required this.isActive,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory ParkingSpot.fromJson(Map<String, dynamic> json) => _$ParkingSpotFromJson(json);

  Map<String, dynamic> toJson() => _$ParkingSpotToJson(this);
}
