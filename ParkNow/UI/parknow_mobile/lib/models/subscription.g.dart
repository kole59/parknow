// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'subscription.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Subscription _$SubscriptionFromJson(Map<String, dynamic> json) => Subscription(
  id: (json['id'] as num).toInt(),
  userId: (json['userId'] as num).toInt(),
  userFullName: json['userFullName'] as String,
  subscriptionPlanId: (json['subscriptionPlanId'] as num).toInt(),
  planName: json['planName'] as String,
  durationDays: (json['durationDays'] as num).toInt(),
  parkingId: (json['parkingId'] as num?)?.toInt(),
  parkingName: json['parkingName'] as String?,
  zoneId: (json['zoneId'] as num?)?.toInt(),
  zoneName: json['zoneName'] as String?,
  cityName: json['cityName'] as String,
  startDate: json['startDate'] == null
      ? null
      : DateTime.parse(json['startDate'] as String),
  endDate: json['endDate'] == null
      ? null
      : DateTime.parse(json['endDate'] as String),
  status: (json['status'] as num).toInt(),
  pricePaid: (json['pricePaid'] as num).toDouble(),
  discountPercent: (json['discountPercent'] as num).toInt(),
  createdAt: DateTime.parse(json['createdAt'] as String),
  canPay: json['canPay'] as bool,
  canRenew: json['canRenew'] as bool,
);

Map<String, dynamic> _$SubscriptionToJson(Subscription instance) =>
    <String, dynamic>{
      'id': instance.id,
      'userId': instance.userId,
      'userFullName': instance.userFullName,
      'subscriptionPlanId': instance.subscriptionPlanId,
      'planName': instance.planName,
      'durationDays': instance.durationDays,
      'parkingId': instance.parkingId,
      'parkingName': instance.parkingName,
      'zoneId': instance.zoneId,
      'zoneName': instance.zoneName,
      'cityName': instance.cityName,
      'startDate': instance.startDate?.toIso8601String(),
      'endDate': instance.endDate?.toIso8601String(),
      'status': instance.status,
      'pricePaid': instance.pricePaid,
      'discountPercent': instance.discountPercent,
      'createdAt': instance.createdAt.toIso8601String(),
      'canPay': instance.canPay,
      'canRenew': instance.canRenew,
    };
