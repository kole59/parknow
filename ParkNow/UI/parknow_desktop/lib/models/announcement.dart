import 'package:json_annotation/json_annotation.dart';

part 'announcement.g.dart';

@JsonSerializable()
class Announcement {
  final int id;
  final String title;
  final String content;
  final bool hasImage;
  final int? cityId;
  final String? cityName;
  final DateTime publishedAt;
  final String createdByName;

  const Announcement({
    required this.id,
    required this.title,
    required this.content,
    required this.hasImage,
    this.cityId,
    this.cityName,
    required this.publishedAt,
    required this.createdByName,
  });

  factory Announcement.fromJson(Map<String, dynamic> json) => _$AnnouncementFromJson(json);

  Map<String, dynamic> toJson() => _$AnnouncementToJson(this);
}
