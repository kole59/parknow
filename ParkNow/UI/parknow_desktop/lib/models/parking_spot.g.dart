// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'parking_spot.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ParkingSpot _$ParkingSpotFromJson(Map<String, dynamic> json) => ParkingSpot(
  id: (json['id'] as num).toInt(),
  parkingId: (json['parkingId'] as num).toInt(),
  parkingName: json['parkingName'] as String,
  label: json['label'] as String,
  vehicleTypeId: (json['vehicleTypeId'] as num).toInt(),
  vehicleTypeName: json['vehicleTypeName'] as String,
  isActive: json['isActive'] as bool,
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$ParkingSpotToJson(ParkingSpot instance) =>
    <String, dynamic>{
      'id': instance.id,
      'parkingId': instance.parkingId,
      'parkingName': instance.parkingName,
      'label': instance.label,
      'vehicleTypeId': instance.vehicleTypeId,
      'vehicleTypeName': instance.vehicleTypeName,
      'isActive': instance.isActive,
      'canDelete': instance.canDelete,
      'deleteBlockedReason': instance.deleteBlockedReason,
    };
