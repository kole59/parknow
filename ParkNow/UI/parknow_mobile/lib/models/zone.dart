import 'package:json_annotation/json_annotation.dart';

part 'zone.g.dart';

@JsonSerializable()
class Zone {
  final int id;
  final String name;
  final String? description;
  final int cityId;
  final String cityName;
  final String colorHex;
  final int parkingCount;
  final bool canDelete;
  final String? deleteBlockedReason;

  const Zone({
    required this.id,
    required this.name,
    this.description,
    required this.cityId,
    required this.cityName,
    required this.colorHex,
    required this.parkingCount,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory Zone.fromJson(Map<String, dynamic> json) => _$ZoneFromJson(json);

  Map<String, dynamic> toJson() => _$ZoneToJson(this);
}
