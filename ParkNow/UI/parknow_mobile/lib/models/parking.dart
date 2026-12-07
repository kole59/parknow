import 'package:json_annotation/json_annotation.dart';

part 'parking.g.dart';

@JsonSerializable()
class Parking {
  final int id;
  final String name;
  final String address;
  final String? description;
  final double latitude;
  final double longitude;
  final int cityId;
  final String cityName;
  final int zoneId;
  final String zoneName;
  final String zoneColorHex;
  final double baseHourlyRate;
  final double? dailyMaxPrice;
  final String? openFrom;
  final String? openTo;
  final bool isActive;
  final DateTime createdAt;
  final DateTime? updatedAt;
  final int totalSpots;
  final int? availableSpots;
  final double? averageRating;
  final int reviewCount;
  final int? coverImageId;
  final List<int> imageIds;
  final bool isFavorite;
  final bool canDelete;
  final String? deleteBlockedReason;

  const Parking({
    required this.id,
    required this.name,
    required this.address,
    this.description,
    required this.latitude,
    required this.longitude,
    required this.cityId,
    required this.cityName,
    required this.zoneId,
    required this.zoneName,
    required this.zoneColorHex,
    required this.baseHourlyRate,
    this.dailyMaxPrice,
    this.openFrom,
    this.openTo,
    required this.isActive,
    required this.createdAt,
    this.updatedAt,
    required this.totalSpots,
    this.availableSpots,
    this.averageRating,
    required this.reviewCount,
    this.coverImageId,
    this.imageIds = const [],
    required this.isFavorite,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory Parking.fromJson(Map<String, dynamic> json) => _$ParkingFromJson(json);

  Map<String, dynamic> toJson() => _$ParkingToJson(this);
}
