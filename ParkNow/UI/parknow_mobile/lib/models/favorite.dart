import 'package:json_annotation/json_annotation.dart';

part 'favorite.g.dart';

@JsonSerializable()
class Favorite {
  final int id;
  final int userId;
  final int parkingId;
  final String parkingName;
  final String parkingAddress;
  final String cityName;
  final DateTime createdAt;

  const Favorite({
    required this.id,
    required this.userId,
    required this.parkingId,
    required this.parkingName,
    required this.parkingAddress,
    required this.cityName,
    required this.createdAt,
  });

  factory Favorite.fromJson(Map<String, dynamic> json) => _$FavoriteFromJson(json);

  Map<String, dynamic> toJson() => _$FavoriteToJson(this);
}
