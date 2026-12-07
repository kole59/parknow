// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'zone.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Zone _$ZoneFromJson(Map<String, dynamic> json) => Zone(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  description: json['description'] as String?,
  cityId: (json['cityId'] as num).toInt(),
  cityName: json['cityName'] as String,
  colorHex: json['colorHex'] as String,
  parkingCount: (json['parkingCount'] as num).toInt(),
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$ZoneToJson(Zone instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'description': instance.description,
  'cityId': instance.cityId,
  'cityName': instance.cityName,
  'colorHex': instance.colorHex,
  'parkingCount': instance.parkingCount,
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
