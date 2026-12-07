// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'recommendation.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

RecommendationReason _$RecommendationReasonFromJson(
  Map<String, dynamic> json,
) => RecommendationReason(
  signal: json['signal'] as String,
  contribution: (json['contribution'] as num).toDouble(),
  text: json['text'] as String,
);

Map<String, dynamic> _$RecommendationReasonToJson(
  RecommendationReason instance,
) => <String, dynamic>{
  'signal': instance.signal,
  'contribution': instance.contribution,
  'text': instance.text,
};

ParkingRecommendation _$ParkingRecommendationFromJson(
  Map<String, dynamic> json,
) => ParkingRecommendation(
  parkingId: (json['parkingId'] as num).toInt(),
  name: json['name'] as String,
  address: json['address'] as String,
  cityName: json['cityName'] as String,
  zoneName: json['zoneName'] as String,
  coverImageId: (json['coverImageId'] as num?)?.toInt(),
  latitude: (json['latitude'] as num).toDouble(),
  longitude: (json['longitude'] as num).toDouble(),
  distanceKm: (json['distanceKm'] as num).toDouble(),
  freeSpots: (json['freeSpots'] as num).toInt(),
  totalSpots: (json['totalSpots'] as num).toInt(),
  averageRating: (json['averageRating'] as num?)?.toDouble(),
  reviewCount: (json['reviewCount'] as num).toInt(),
  estimatedPrice: (json['estimatedPrice'] as num).toDouble(),
  score: (json['score'] as num).toDouble(),
  reasons:
      (json['reasons'] as List<dynamic>?)
          ?.map((e) => RecommendationReason.fromJson(e as Map<String, dynamic>))
          .toList() ??
      const [],
);

Map<String, dynamic> _$ParkingRecommendationToJson(
  ParkingRecommendation instance,
) => <String, dynamic>{
  'parkingId': instance.parkingId,
  'name': instance.name,
  'address': instance.address,
  'cityName': instance.cityName,
  'zoneName': instance.zoneName,
  'coverImageId': instance.coverImageId,
  'latitude': instance.latitude,
  'longitude': instance.longitude,
  'distanceKm': instance.distanceKm,
  'freeSpots': instance.freeSpots,
  'totalSpots': instance.totalSpots,
  'averageRating': instance.averageRating,
  'reviewCount': instance.reviewCount,
  'estimatedPrice': instance.estimatedPrice,
  'score': instance.score,
  'reasons': instance.reasons,
};
