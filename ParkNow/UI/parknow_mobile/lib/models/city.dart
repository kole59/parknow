import 'package:json_annotation/json_annotation.dart';

part 'city.g.dart';

@JsonSerializable()
class City {
  final int id;
  final String name;
  final String? postalCode;
  final bool isActive;
  final int zoneCount;
  final int parkingCount;
  final bool canDelete;
  final String? deleteBlockedReason;

  const City({
    required this.id,
    required this.name,
    this.postalCode,
    required this.isActive,
    required this.zoneCount,
    required this.parkingCount,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory City.fromJson(Map<String, dynamic> json) => _$CityFromJson(json);

  Map<String, dynamic> toJson() => _$CityToJson(this);
}
