// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'user.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

User _$UserFromJson(Map<String, dynamic> json) => User(
  id: (json['id'] as num).toInt(),
  firstName: json['firstName'] as String,
  lastName: json['lastName'] as String,
  email: json['email'] as String,
  username: json['username'] as String,
  phoneNumber: json['phoneNumber'] as String?,
  cityId: (json['cityId'] as num?)?.toInt(),
  cityName: json['cityName'] as String?,
  hasProfileImage: json['hasProfileImage'] as bool,
  isActive: json['isActive'] as bool,
  isBlocked: json['isBlocked'] as bool,
  createdAt: DateTime.parse(json['createdAt'] as String),
  lastLoginAt: json['lastLoginAt'] == null
      ? null
      : DateTime.parse(json['lastLoginAt'] as String),
  roles:
      (json['roles'] as List<dynamic>?)
          ?.map((e) => Role.fromJson(e as Map<String, dynamic>))
          .toList() ??
      const [],
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$UserToJson(User instance) => <String, dynamic>{
  'id': instance.id,
  'firstName': instance.firstName,
  'lastName': instance.lastName,
  'email': instance.email,
  'username': instance.username,
  'phoneNumber': instance.phoneNumber,
  'cityId': instance.cityId,
  'cityName': instance.cityName,
  'hasProfileImage': instance.hasProfileImage,
  'isActive': instance.isActive,
  'isBlocked': instance.isBlocked,
  'createdAt': instance.createdAt.toIso8601String(),
  'lastLoginAt': instance.lastLoginAt?.toIso8601String(),
  'roles': instance.roles,
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
