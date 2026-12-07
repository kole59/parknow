// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'favorite.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Favorite _$FavoriteFromJson(Map<String, dynamic> json) => Favorite(
  id: (json['id'] as num).toInt(),
  userId: (json['userId'] as num).toInt(),
  parkingId: (json['parkingId'] as num).toInt(),
  parkingName: json['parkingName'] as String,
  parkingAddress: json['parkingAddress'] as String,
  cityName: json['cityName'] as String,
  createdAt: DateTime.parse(json['createdAt'] as String),
);

Map<String, dynamic> _$FavoriteToJson(Favorite instance) => <String, dynamic>{
  'id': instance.id,
  'userId': instance.userId,
  'parkingId': instance.parkingId,
  'parkingName': instance.parkingName,
  'parkingAddress': instance.parkingAddress,
  'cityName': instance.cityName,
  'createdAt': instance.createdAt.toIso8601String(),
};
