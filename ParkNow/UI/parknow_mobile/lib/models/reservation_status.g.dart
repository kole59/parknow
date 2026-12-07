// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'reservation_status.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ReservationStatus _$ReservationStatusFromJson(Map<String, dynamic> json) =>
    ReservationStatus(
      id: (json['id'] as num).toInt(),
      code: (json['code'] as num).toInt(),
      name: json['name'] as String,
      colorHex: json['colorHex'] as String,
      canDelete: json['canDelete'] as bool,
      deleteBlockedReason: json['deleteBlockedReason'] as String?,
    );

Map<String, dynamic> _$ReservationStatusToJson(ReservationStatus instance) =>
    <String, dynamic>{
      'id': instance.id,
      'code': instance.code,
      'name': instance.name,
      'colorHex': instance.colorHex,
      'canDelete': instance.canDelete,
      'deleteBlockedReason': instance.deleteBlockedReason,
    };
