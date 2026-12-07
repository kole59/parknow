import 'package:json_annotation/json_annotation.dart';
import 'role.dart';

part 'user.g.dart';

@JsonSerializable()
class User {
  final int id;
  final String firstName;
  final String lastName;
  final String email;
  final String username;
  final String? phoneNumber;
  final int? cityId;
  final String? cityName;
  final bool hasProfileImage;
  final bool isActive;
  final bool isBlocked;
  final DateTime createdAt;
  final DateTime? lastLoginAt;
  final List<Role> roles;
  final bool canDelete;
  final String? deleteBlockedReason;

  const User({
    required this.id,
    required this.firstName,
    required this.lastName,
    required this.email,
    required this.username,
    this.phoneNumber,
    this.cityId,
    this.cityName,
    required this.hasProfileImage,
    required this.isActive,
    required this.isBlocked,
    required this.createdAt,
    this.lastLoginAt,
    this.roles = const [],
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory User.fromJson(Map<String, dynamic> json) => _$UserFromJson(json);

  Map<String, dynamic> toJson() => _$UserToJson(this);
}
