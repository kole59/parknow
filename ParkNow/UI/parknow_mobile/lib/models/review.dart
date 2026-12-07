import 'package:json_annotation/json_annotation.dart';

part 'review.g.dart';

@JsonSerializable()
class Review {
  final int id;
  final int userId;
  final String userDisplayName;
  final int parkingId;
  final String parkingName;
  final int reservationId;
  final int rating;
  final String? comment;
  final DateTime createdAt;
  final DateTime? updatedAt;
  final bool canEdit;
  final bool canDelete;

  const Review({
    required this.id,
    required this.userId,
    required this.userDisplayName,
    required this.parkingId,
    required this.parkingName,
    required this.reservationId,
    required this.rating,
    this.comment,
    required this.createdAt,
    this.updatedAt,
    required this.canEdit,
    required this.canDelete,
  });

  factory Review.fromJson(Map<String, dynamic> json) => _$ReviewFromJson(json);

  Map<String, dynamic> toJson() => _$ReviewToJson(this);
}
