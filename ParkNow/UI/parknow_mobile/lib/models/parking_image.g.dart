// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'parking_image.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ParkingImage _$ParkingImageFromJson(Map<String, dynamic> json) => ParkingImage(
  id: (json['id'] as num).toInt(),
  parkingId: (json['parkingId'] as num).toInt(),
  mimeType: json['mimeType'] as String,
  isCover: json['isCover'] as bool,
  sizeBytes: (json['sizeBytes'] as num).toInt(),
  createdAt: DateTime.parse(json['createdAt'] as String),
);

Map<String, dynamic> _$ParkingImageToJson(ParkingImage instance) =>
    <String, dynamic>{
      'id': instance.id,
      'parkingId': instance.parkingId,
      'mimeType': instance.mimeType,
      'isCover': instance.isCover,
      'sizeBytes': instance.sizeBytes,
      'createdAt': instance.createdAt.toIso8601String(),
    };
