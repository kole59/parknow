import 'package:json_annotation/json_annotation.dart';

part 'recommendation.g.dart';

@JsonSerializable()
class RecommendationReason {
  final String signal;
  final double contribution;
  final String text;

  const RecommendationReason({
    required this.signal,
    required this.contribution,
    required this.text,
  });

  factory RecommendationReason.fromJson(Map<String, dynamic> json) => _$RecommendationReasonFromJson(json);

  Map<String, dynamic> toJson() => _$RecommendationReasonToJson(this);
}

@JsonSerializable()
class ParkingRecommendation {
  final int parkingId;
  final String name;
  final String address;
  final String cityName;
  final String zoneName;
  final int? coverImageId;
  final double latitude;
  final double longitude;
  final double distanceKm;
  final int freeSpots;
  final int totalSpots;
  final double? averageRating;
  final int reviewCount;
  final double estimatedPrice;
  final double score;
  final List<RecommendationReason> reasons;

  const ParkingRecommendation({
    required this.parkingId,
    required this.name,
    required this.address,
    required this.cityName,
    required this.zoneName,
    this.coverImageId,
    required this.latitude,
    required this.longitude,
    required this.distanceKm,
    required this.freeSpots,
    required this.totalSpots,
    this.averageRating,
    required this.reviewCount,
    required this.estimatedPrice,
    required this.score,
    this.reasons = const [],
  });

  factory ParkingRecommendation.fromJson(Map<String, dynamic> json) => _$ParkingRecommendationFromJson(json);

  Map<String, dynamic> toJson() => _$ParkingRecommendationToJson(this);
}
