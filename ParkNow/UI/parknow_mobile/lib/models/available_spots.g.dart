// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'available_spots.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

AvailableSpots _$AvailableSpotsFromJson(Map<String, dynamic> json) =>
    AvailableSpots(
      parkingId: (json['parkingId'] as num).toInt(),
      from: DateTime.parse(json['from'] as String),
      to: DateTime.parse(json['to'] as String),
      totalSpots: (json['totalSpots'] as num).toInt(),
      spots:
          (json['spots'] as List<dynamic>?)
              ?.map((e) => ParkingSpot.fromJson(e as Map<String, dynamic>))
              .toList() ??
          const [],
    );

Map<String, dynamic> _$AvailableSpotsToJson(AvailableSpots instance) =>
    <String, dynamic>{
      'parkingId': instance.parkingId,
      'from': instance.from.toIso8601String(),
      'to': instance.to.toIso8601String(),
      'totalSpots': instance.totalSpots,
      'spots': instance.spots,
    };
