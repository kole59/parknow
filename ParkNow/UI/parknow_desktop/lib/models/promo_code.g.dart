// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'promo_code.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

PromoCode _$PromoCodeFromJson(Map<String, dynamic> json) => PromoCode(
  id: (json['id'] as num).toInt(),
  code: json['code'] as String,
  description: json['description'] as String?,
  discountType: (json['discountType'] as num).toInt(),
  discountValue: (json['discountValue'] as num).toDouble(),
  validFrom: DateTime.parse(json['validFrom'] as String),
  validTo: DateTime.parse(json['validTo'] as String),
  maxUses: (json['maxUses'] as num?)?.toInt(),
  usedCount: (json['usedCount'] as num).toInt(),
  minReservationAmount: (json['minReservationAmount'] as num?)?.toDouble(),
  isActive: json['isActive'] as bool,
  isValidNow: json['isValidNow'] as bool,
  totalDiscount: (json['totalDiscount'] as num).toDouble(),
  canDelete: json['canDelete'] as bool,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$PromoCodeToJson(PromoCode instance) => <String, dynamic>{
  'id': instance.id,
  'code': instance.code,
  'description': instance.description,
  'discountType': instance.discountType,
  'discountValue': instance.discountValue,
  'validFrom': instance.validFrom.toIso8601String(),
  'validTo': instance.validTo.toIso8601String(),
  'maxUses': instance.maxUses,
  'usedCount': instance.usedCount,
  'minReservationAmount': instance.minReservationAmount,
  'isActive': instance.isActive,
  'isValidNow': instance.isValidNow,
  'totalDiscount': instance.totalDiscount,
  'canDelete': instance.canDelete,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
