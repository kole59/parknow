import 'package:json_annotation/json_annotation.dart';

part 'parking_image.g.dart';

@JsonSerializable()
class ParkingImage {
  final int id;
  final int parkingId;
  final String mimeType;
  final bool isCover;
  final int sizeBytes;
  final DateTime createdAt;

  const ParkingImage({
    required this.id,
    required this.parkingId,
    required this.mimeType,
    required this.isCover,
    required this.sizeBytes,
    required this.createdAt,
  });

  factory ParkingImage.fromJson(Map<String, dynamic> json) => _$ParkingImageFromJson(json);

  Map<String, dynamic> toJson() => _$ParkingImageToJson(this);
}
