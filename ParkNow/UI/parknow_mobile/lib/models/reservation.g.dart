// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'reservation.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

CancelRefundPreview _$CancelRefundPreviewFromJson(Map<String, dynamic> json) =>
    CancelRefundPreview(
      percent: (json['percent'] as num).toInt(),
      amount: (json['amount'] as num).toDouble(),
      message: json['message'] as String,
    );

Map<String, dynamic> _$CancelRefundPreviewToJson(
  CancelRefundPreview instance,
) => <String, dynamic>{
  'percent': instance.percent,
  'amount': instance.amount,
  'message': instance.message,
};

ReservationAuditLog _$ReservationAuditLogFromJson(Map<String, dynamic> json) =>
    ReservationAuditLog(
      fromStatusName: json['fromStatusName'] as String?,
      toStatusName: json['toStatusName'] as String,
      toStatusColorHex: json['toStatusColorHex'] as String,
      changedBy: json['changedBy'] as String,
      changedAt: DateTime.parse(json['changedAt'] as String),
      reason: json['reason'] as String?,
    );

Map<String, dynamic> _$ReservationAuditLogToJson(
  ReservationAuditLog instance,
) => <String, dynamic>{
  'fromStatusName': instance.fromStatusName,
  'toStatusName': instance.toStatusName,
  'toStatusColorHex': instance.toStatusColorHex,
  'changedBy': instance.changedBy,
  'changedAt': instance.changedAt.toIso8601String(),
  'reason': instance.reason,
};

Reservation _$ReservationFromJson(Map<String, dynamic> json) => Reservation(
  id: (json['id'] as num).toInt(),
  code: json['code'] as String,
  userId: (json['userId'] as num).toInt(),
  userFullName: json['userFullName'] as String,
  parkingId: (json['parkingId'] as num).toInt(),
  parkingName: json['parkingName'] as String,
  parkingAddress: json['parkingAddress'] as String,
  cityName: json['cityName'] as String,
  zoneName: json['zoneName'] as String,
  parkingSpotId: (json['parkingSpotId'] as num).toInt(),
  spotLabel: json['spotLabel'] as String,
  vehicleId: (json['vehicleId'] as num).toInt(),
  licensePlate: json['licensePlate'] as String,
  vehicleTypeName: json['vehicleTypeName'] as String,
  statusId: (json['statusId'] as num).toInt(),
  statusCode: (json['statusCode'] as num).toInt(),
  statusName: json['statusName'] as String,
  statusColorHex: json['statusColorHex'] as String,
  eventId: (json['eventId'] as num?)?.toInt(),
  eventName: json['eventName'] as String?,
  promoCode: json['promoCode'] as String?,
  startTime: DateTime.parse(json['startTime'] as String),
  endTime: DateTime.parse(json['endTime'] as String),
  paymentDeadline: json['paymentDeadline'] == null
      ? null
      : DateTime.parse(json['paymentDeadline'] as String),
  basePrice: (json['basePrice'] as num).toDouble(),
  subscriptionDiscount: (json['subscriptionDiscount'] as num).toDouble(),
  promoDiscount: (json['promoDiscount'] as num).toDouble(),
  totalPrice: (json['totalPrice'] as num).toDouble(),
  appliedTariffSummary: json['appliedTariffSummary'] as String?,
  createdAt: DateTime.parse(json['createdAt'] as String),
  updatedAt: json['updatedAt'] == null
      ? null
      : DateTime.parse(json['updatedAt'] as String),
  allowedActions:
      (json['allowedActions'] as List<dynamic>?)
          ?.map((e) => e as String)
          .toList() ??
      const [],
  isPaid: json['isPaid'] as bool,
  amountPaid: (json['amountPaid'] as num?)?.toDouble(),
  amountRefunded: (json['amountRefunded'] as num?)?.toDouble(),
  canReview: json['canReview'] as bool,
  cancelRefundPreview: json['cancelRefundPreview'] == null
      ? null
      : CancelRefundPreview.fromJson(
          json['cancelRefundPreview'] as Map<String, dynamic>,
        ),
  auditLog: (json['auditLog'] as List<dynamic>?)
      ?.map((e) => ReservationAuditLog.fromJson(e as Map<String, dynamic>))
      .toList(),
);

Map<String, dynamic> _$ReservationToJson(Reservation instance) =>
    <String, dynamic>{
      'id': instance.id,
      'code': instance.code,
      'userId': instance.userId,
      'userFullName': instance.userFullName,
      'parkingId': instance.parkingId,
      'parkingName': instance.parkingName,
      'parkingAddress': instance.parkingAddress,
      'cityName': instance.cityName,
      'zoneName': instance.zoneName,
      'parkingSpotId': instance.parkingSpotId,
      'spotLabel': instance.spotLabel,
      'vehicleId': instance.vehicleId,
      'licensePlate': instance.licensePlate,
      'vehicleTypeName': instance.vehicleTypeName,
      'statusId': instance.statusId,
      'statusCode': instance.statusCode,
      'statusName': instance.statusName,
      'statusColorHex': instance.statusColorHex,
      'eventId': instance.eventId,
      'eventName': instance.eventName,
      'promoCode': instance.promoCode,
      'startTime': instance.startTime.toIso8601String(),
      'endTime': instance.endTime.toIso8601String(),
      'paymentDeadline': instance.paymentDeadline?.toIso8601String(),
      'basePrice': instance.basePrice,
      'subscriptionDiscount': instance.subscriptionDiscount,
      'promoDiscount': instance.promoDiscount,
      'totalPrice': instance.totalPrice,
      'appliedTariffSummary': instance.appliedTariffSummary,
      'createdAt': instance.createdAt.toIso8601String(),
      'updatedAt': instance.updatedAt?.toIso8601String(),
      'allowedActions': instance.allowedActions,
      'isPaid': instance.isPaid,
      'amountPaid': instance.amountPaid,
      'amountRefunded': instance.amountRefunded,
      'canReview': instance.canReview,
      'cancelRefundPreview': instance.cancelRefundPreview,
      'auditLog': instance.auditLog,
    };
