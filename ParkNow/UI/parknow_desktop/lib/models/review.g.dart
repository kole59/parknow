// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'review.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Review _$ReviewFromJson(Map<String, dynamic> json) => Review(
  id: (json['id'] as num).toInt(),
  userId: (json['userId'] as num).toInt(),
  userDisplayName: json['userDisplayName'] as String,
  parkingId: (json['parkingId'] as num).toInt(),
  parkingName: json['parkingName'] as String,
  reservationId: (json['reservationId'] as num).toInt(),
  rating: (json['rating'] as num).toInt(),
  comment: json['comment'] as String?,
  createdAt: DateTime.parse(json['createdAt'] as String),
  updatedAt: json['updatedAt'] == null
      ? null
      : DateTime.parse(json['updatedAt'] as String),
  canEdit: json['canEdit'] as bool,
  canDelete: json['canDelete'] as bool,
);

Map<String, dynamic> _$ReviewToJson(Review instance) => <String, dynamic>{
  'id': instance.id,
  'userId': instance.userId,
  'userDisplayName': instance.userDisplayName,
  'parkingId': instance.parkingId,
  'parkingName': instance.parkingName,
  'reservationId': instance.reservationId,
  'rating': instance.rating,
  'comment': instance.comment,
  'createdAt': instance.createdAt.toIso8601String(),
  'updatedAt': instance.updatedAt?.toIso8601String(),
  'canEdit': instance.canEdit,
  'canDelete': instance.canDelete,
};
