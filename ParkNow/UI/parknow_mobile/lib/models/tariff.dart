import 'package:json_annotation/json_annotation.dart';

part 'tariff.g.dart';

@JsonSerializable()
class Tariff {
  final int id;
  final String name;
  final int? zoneId;
  final String? zoneName;
  final int? parkingId;
  final String? parkingName;
  final int cityId;
  final String cityName;
  final int dayType;
  final String timeFrom;
  final String timeTo;
  final double hourlyRate;
  final DateTime validFrom;
  final DateTime? validTo;
  final bool isActive;

  const Tariff({
    required this.id,
    required this.name,
    this.zoneId,
    this.zoneName,
    this.parkingId,
    this.parkingName,
    required this.cityId,
    required this.cityName,
    required this.dayType,
    required this.timeFrom,
    required this.timeTo,
    required this.hourlyRate,
    required this.validFrom,
    this.validTo,
    required this.isActive,
  });

  factory Tariff.fromJson(Map<String, dynamic> json) => _$TariffFromJson(json);

  Map<String, dynamic> toJson() => _$TariffToJson(this);
}
