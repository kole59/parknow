import 'package:json_annotation/json_annotation.dart';

part 'subscription.g.dart';

@JsonSerializable()
class Subscription {
  final int id;
  final int userId;
  final String userFullName;
  final int subscriptionPlanId;
  final String planName;
  final int durationDays;
  final int? parkingId;
  final String? parkingName;
  final int? zoneId;
  final String? zoneName;
  final String cityName;
  final DateTime? startDate;
  final DateTime? endDate;
  final int status;
  final double pricePaid;
  final int discountPercent;
  final DateTime createdAt;
  final bool canPay;
  final bool canRenew;

  const Subscription({
    required this.id,
    required this.userId,
    required this.userFullName,
    required this.subscriptionPlanId,
    required this.planName,
    required this.durationDays,
    this.parkingId,
    this.parkingName,
    this.zoneId,
    this.zoneName,
    required this.cityName,
    this.startDate,
    this.endDate,
    required this.status,
    required this.pricePaid,
    required this.discountPercent,
    required this.createdAt,
    required this.canPay,
    required this.canRenew,
  });

  factory Subscription.fromJson(Map<String, dynamic> json) => _$SubscriptionFromJson(json);

  Map<String, dynamic> toJson() => _$SubscriptionToJson(this);
}
