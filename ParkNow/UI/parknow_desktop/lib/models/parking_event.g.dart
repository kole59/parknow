// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'parking_event.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ParkingEvent _$ParkingEventFromJson(Map<String, dynamic> json) => ParkingEvent(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  description: json['description'] as String?,
  hasImage: json['hasImage'] as bool,
  startTime: DateTime.parse(json['startTime'] as String),
  endTime: DateTime.parse(json['endTime'] as String),
  parkingId: (json['parkingId'] as num).toInt(),
  parkingName: json['parkingName'] as String,
  cityName: json['cityName'] as String,
  reservedSpotsCount: (json['reservedSpotsCount'] as num).toInt(),
  specialHourlyRate: (json['specialHourlyRate'] as num?)?.toDouble(),
  isClosed: json['isClosed'] as bool,
  createdAt: DateTime.parse(json['createdAt'] as String),
  reservationsCount: (json['reservationsCount'] as num).toInt(),
  freeSpots: (json['freeSpots'] as num).toInt(),
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$ParkingEventToJson(ParkingEvent instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'description': instance.description,
      'hasImage': instance.hasImage,
      'startTime': instance.startTime.toIso8601String(),
      'endTime': instance.endTime.toIso8601String(),
      'parkingId': instance.parkingId,
      'parkingName': instance.parkingName,
      'cityName': instance.cityName,
      'reservedSpotsCount': instance.reservedSpotsCount,
      'specialHourlyRate': instance.specialHourlyRate,
      'isClosed': instance.isClosed,
      'createdAt': instance.createdAt.toIso8601String(),
      'reservationsCount': instance.reservationsCount,
      'freeSpots': instance.freeSpots,
      'canDelete': instance.canDelete,
      'deleteBlockedReason': instance.deleteBlockedReason,
    };
