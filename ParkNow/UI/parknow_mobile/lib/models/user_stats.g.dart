// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'user_stats.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

UserStats _$UserStatsFromJson(Map<String, dynamic> json) => UserStats(
  reservationCount: (json['reservationCount'] as num).toInt(),
  completedCount: (json['completedCount'] as num).toInt(),
  totalSpent: (json['totalSpent'] as num).toDouble(),
  favoriteParkingId: (json['favoriteParkingId'] as num?)?.toInt(),
  favoriteParkingName: json['favoriteParkingName'] as String?,
);

Map<String, dynamic> _$UserStatsToJson(UserStats instance) => <String, dynamic>{
  'reservationCount': instance.reservationCount,
  'completedCount': instance.completedCount,
  'totalSpent': instance.totalSpent,
  'favoriteParkingId': instance.favoriteParkingId,
  'favoriteParkingName': instance.favoriteParkingName,
};
