import 'package:json_annotation/json_annotation.dart';

part 'parking_event.g.dart';

@JsonSerializable()
class ParkingEvent {
  final int id;
  final String name;
  final String? description;
  final bool hasImage;
  final DateTime startTime;
  final DateTime endTime;
  final int parkingId;
  final String parkingName;
  final String cityName;
  final int reservedSpotsCount;
  final double? specialHourlyRate;
  final bool isClosed;
  final DateTime createdAt;
  final int reservationsCount;
  final int freeSpots;
  final bool canDelete;
  final String? deleteBlockedReason;

  const ParkingEvent({
    required this.id,
    required this.name,
    this.description,
    required this.hasImage,
    required this.startTime,
    required this.endTime,
    required this.parkingId,
    required this.parkingName,
    required this.cityName,
    required this.reservedSpotsCount,
    this.specialHourlyRate,
    required this.isClosed,
    required this.createdAt,
    required this.reservationsCount,
    required this.freeSpots,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory ParkingEvent.fromJson(Map<String, dynamic> json) => _$ParkingEventFromJson(json);

  Map<String, dynamic> toJson() => _$ParkingEventToJson(this);
}
