import 'package:json_annotation/json_annotation.dart';

part 'promo_code.g.dart';

@JsonSerializable()
class PromoCode {
  final int id;
  final String code;
  final String? description;
  final int discountType;
  final double discountValue;
  final DateTime validFrom;
  final DateTime validTo;
  final int? maxUses;
  final int usedCount;
  final double? minReservationAmount;
  final bool isActive;
  final bool isValidNow;
  final double totalDiscount;
  final bool canDelete;
  final String? deleteBlockedReason;

  const PromoCode({
    required this.id,
    required this.code,
    this.description,
    required this.discountType,
    required this.discountValue,
    required this.validFrom,
    required this.validTo,
    this.maxUses,
    required this.usedCount,
    this.minReservationAmount,
    required this.isActive,
    required this.isValidNow,
    required this.totalDiscount,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory PromoCode.fromJson(Map<String, dynamic> json) => _$PromoCodeFromJson(json);

  Map<String, dynamic> toJson() => _$PromoCodeToJson(this);
}
