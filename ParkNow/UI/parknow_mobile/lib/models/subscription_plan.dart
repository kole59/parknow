import 'package:json_annotation/json_annotation.dart';

part 'subscription_plan.g.dart';

@JsonSerializable()
class SubscriptionPlan {
  final int id;
  final String name;
  final int durationDays;
  final double price;
  final int discountPercent;
  final bool isActive;
  final int activeSubscriptionCount;
  final bool canDelete;
  final String? deleteBlockedReason;

  const SubscriptionPlan({
    required this.id,
    required this.name,
    required this.durationDays,
    required this.price,
    required this.discountPercent,
    required this.isActive,
    required this.activeSubscriptionCount,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory SubscriptionPlan.fromJson(Map<String, dynamic> json) => _$SubscriptionPlanFromJson(json);

  Map<String, dynamic> toJson() => _$SubscriptionPlanToJson(this);
}
