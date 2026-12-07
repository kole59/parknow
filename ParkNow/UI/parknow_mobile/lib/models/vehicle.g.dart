// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Vehicle _$VehicleFromJson(Map<String, dynamic> json) => Vehicle(
  id: (json['id'] as num).toInt(),
  userId: (json['userId'] as num).toInt(),
  vehicleTypeId: (json['vehicleTypeId'] as num).toInt(),
  vehicleTypeName: json['vehicleTypeName'] as String,
  licensePlate: json['licensePlate'] as String,
  color: json['color'] as String,
  nickname: json['nickname'] as String?,
  isDefault: json['isDefault'] as bool,
  isActive: json['isActive'] as bool,
  createdAt: DateTime.parse(json['createdAt'] as String),
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$VehicleToJson(Vehicle instance) => <String, dynamic>{
  'id': instance.id,
  'userId': instance.userId,
  'vehicleTypeId': instance.vehicleTypeId,
  'vehicleTypeName': instance.vehicleTypeName,
  'licensePlate': instance.licensePlate,
  'color': instance.color,
  'nickname': instance.nickname,
  'isDefault': instance.isDefault,
  'isActive': instance.isActive,
  'createdAt': instance.createdAt.toIso8601String(),
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
