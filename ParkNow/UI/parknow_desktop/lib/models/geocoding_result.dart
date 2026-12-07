import 'package:json_annotation/json_annotation.dart';

part 'geocoding_result.g.dart';

@JsonSerializable()
class GeocodingResult {
  final String displayName;
  final double latitude;
  final double longitude;

  const GeocodingResult({
    required this.displayName,
    required this.latitude,
    required this.longitude,
  });

  factory GeocodingResult.fromJson(Map<String, dynamic> json) => _$GeocodingResultFromJson(json);

  Map<String, dynamic> toJson() => _$GeocodingResultToJson(this);
}
