// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'parking.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Parking _$ParkingFromJson(Map<String, dynamic> json) => Parking(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  address: json['address'] as String,
  description: json['description'] as String?,
  latitude: (json['latitude'] as num).toDouble(),
  longitude: (json['longitude'] as num).toDouble(),
  cityId: (json['cityId'] as num).toInt(),
  cityName: json['cityName'] as String,
  zoneId: (json['zoneId'] as num).toInt(),
  zoneName: json['zoneName'] as String,
  zoneColorHex: json['zoneColorHex'] as String,
  baseHourlyRate: (json['baseHourlyRate'] as num).toDouble(),
  dailyMaxPrice: (json['dailyMaxPrice'] as num?)?.toDouble(),
  openFrom: json['openFrom'] as String?,
  openTo: json['openTo'] as String?,
  isActive: json['isActive'] as bool,
  createdAt: DateTime.parse(json['createdAt'] as String),
  updatedAt: json['updatedAt'] == null
      ? null
      : DateTime.parse(json['updatedAt'] as String),
  totalSpots: (json['totalSpots'] as num).toInt(),
  availableSpots: (json['availableSpots'] as num?)?.toInt(),
  averageRating: (json['averageRating'] as num?)?.toDouble(),
  reviewCount: (json['reviewCount'] as num).toInt(),
  coverImageId: (json['coverImageId'] as num?)?.toInt(),
  imageIds:
      (json['imageIds'] as List<dynamic>?)
          ?.map((e) => (e as num).toInt())
          .toList() ??
      const [],
  isFavorite: json['isFavorite'] as bool,
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$ParkingToJson(Parking instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'address': instance.address,
  'description': instance.description,
  'latitude': instance.latitude,
  'longitude': instance.longitude,
  'cityId': instance.cityId,
  'cityName': instance.cityName,
  'zoneId': instance.zoneId,
  'zoneName': instance.zoneName,
  'zoneColorHex': instance.zoneColorHex,
  'baseHourlyRate': instance.baseHourlyRate,
  'dailyMaxPrice': instance.dailyMaxPrice,
  'openFrom': instance.openFrom,
  'openTo': instance.openTo,
  'isActive': instance.isActive,
  'createdAt': instance.createdAt.toIso8601String(),
  'updatedAt': instance.updatedAt?.toIso8601String(),
  'totalSpots': instance.totalSpots,
  'availableSpots': instance.availableSpots,
  'averageRating': instance.averageRating,
  'reviewCount': instance.reviewCount,
  'coverImageId': instance.coverImageId,
  'imageIds': instance.imageIds,
  'isFavorite': instance.isFavorite,
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
