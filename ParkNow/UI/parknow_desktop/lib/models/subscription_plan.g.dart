// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'subscription_plan.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

SubscriptionPlan _$SubscriptionPlanFromJson(Map<String, dynamic> json) =>
    SubscriptionPlan(
      id: (json['id'] as num).toInt(),
      name: json['name'] as String,
      durationDays: (json['durationDays'] as num).toInt(),
      price: (json['price'] as num).toDouble(),
      discountPercent: (json['discountPercent'] as num).toInt(),
      isActive: json['isActive'] as bool,
      activeSubscriptionCount: (json['activeSubscriptionCount'] as num).toInt(),
      canDelete: json['canDelete'] as bool,
      deleteBlockedReason: json['deleteBlockedReason'] as String?,
    );

Map<String, dynamic> _$SubscriptionPlanToJson(SubscriptionPlan instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'durationDays': instance.durationDays,
      'price': instance.price,
      'discountPercent': instance.discountPercent,
      'isActive': instance.isActive,
      'activeSubscriptionCount': instance.activeSubscriptionCount,
      'canDelete': instance.canDelete,
      'deleteBlockedReason': instance.deleteBlockedReason,
    };
