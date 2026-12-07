// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'city.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

City _$CityFromJson(Map<String, dynamic> json) => City(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  postalCode: json['postalCode'] as String?,
  isActive: json['isActive'] as bool,
  zoneCount: (json['zoneCount'] as num).toInt(),
  parkingCount: (json['parkingCount'] as num).toInt(),
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$CityToJson(City instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'postalCode': instance.postalCode,
  'isActive': instance.isActive,
  'zoneCount': instance.zoneCount,
  'parkingCount': instance.parkingCount,
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
