// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'announcement.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Announcement _$AnnouncementFromJson(Map<String, dynamic> json) => Announcement(
  id: (json['id'] as num).toInt(),
  title: json['title'] as String,
  content: json['content'] as String,
  hasImage: json['hasImage'] as bool,
  cityId: (json['cityId'] as num?)?.toInt(),
  cityName: json['cityName'] as String?,
  publishedAt: DateTime.parse(json['publishedAt'] as String),
  createdByName: json['createdByName'] as String,
);

Map<String, dynamic> _$AnnouncementToJson(Announcement instance) =>
    <String, dynamic>{
      'id': instance.id,
      'title': instance.title,
      'content': instance.content,
      'hasImage': instance.hasImage,
      'cityId': instance.cityId,
      'cityName': instance.cityName,
      'publishedAt': instance.publishedAt.toIso8601String(),
      'createdByName': instance.createdByName,
    };
