import 'package:json_annotation/json_annotation.dart';

part 'user_stats.g.dart';

@JsonSerializable()
class UserStats {
  final int reservationCount;
  final int completedCount;
  final double totalSpent;
  final int? favoriteParkingId;
  final String? favoriteParkingName;

  const UserStats({
    required this.reservationCount,
    required this.completedCount,
    required this.totalSpent,
    this.favoriteParkingId,
    this.favoriteParkingName,
  });

  factory UserStats.fromJson(Map<String, dynamic> json) => _$UserStatsFromJson(json);

  Map<String, dynamic> toJson() => _$UserStatsToJson(this);
}
