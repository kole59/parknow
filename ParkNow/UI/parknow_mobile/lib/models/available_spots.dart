import 'package:json_annotation/json_annotation.dart';
import 'parking_spot.dart';

part 'available_spots.g.dart';

@JsonSerializable()
class AvailableSpots {
  final int parkingId;
  final DateTime from;
  final DateTime to;
  final int totalSpots;
  final List<ParkingSpot> spots;

  const AvailableSpots({
    required this.parkingId,
    required this.from,
    required this.to,
    required this.totalSpots,
    this.spots = const [],
  });

  factory AvailableSpots.fromJson(Map<String, dynamic> json) => _$AvailableSpotsFromJson(json);

  Map<String, dynamic> toJson() => _$AvailableSpotsToJson(this);
}
