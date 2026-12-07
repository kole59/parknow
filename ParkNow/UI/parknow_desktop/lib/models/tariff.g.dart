// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'tariff.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Tariff _$TariffFromJson(Map<String, dynamic> json) => Tariff(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  zoneId: (json['zoneId'] as num?)?.toInt(),
  zoneName: json['zoneName'] as String?,
  parkingId: (json['parkingId'] as num?)?.toInt(),
  parkingName: json['parkingName'] as String?,
  cityId: (json['cityId'] as num).toInt(),
  cityName: json['cityName'] as String,
  dayType: (json['dayType'] as num).toInt(),
  timeFrom: json['timeFrom'] as String,
  timeTo: json['timeTo'] as String,
  hourlyRate: (json['hourlyRate'] as num).toDouble(),
  validFrom: DateTime.parse(json['validFrom'] as String),
  validTo: json['validTo'] == null
      ? null
      : DateTime.parse(json['validTo'] as String),
  isActive: json['isActive'] as bool,
);

Map<String, dynamic> _$TariffToJson(Tariff instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'zoneId': instance.zoneId,
  'zoneName': instance.zoneName,
  'parkingId': instance.parkingId,
  'parkingName': instance.parkingName,
  'cityId': instance.cityId,
  'cityName': instance.cityName,
  'dayType': instance.dayType,
  'timeFrom': instance.timeFrom,
  'timeTo': instance.timeTo,
  'hourlyRate': instance.hourlyRate,
  'validFrom': instance.validFrom.toIso8601String(),
  'validTo': instance.validTo?.toIso8601String(),
  'isActive': instance.isActive,
};
