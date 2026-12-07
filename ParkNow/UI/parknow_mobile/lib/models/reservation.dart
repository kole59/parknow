import 'package:json_annotation/json_annotation.dart';

part 'reservation.g.dart';

@JsonSerializable()
class CancelRefundPreview {
  final int percent;
  final double amount;
  final String message;

  const CancelRefundPreview({
    required this.percent,
    required this.amount,
    required this.message,
  });

  factory CancelRefundPreview.fromJson(Map<String, dynamic> json) => _$CancelRefundPreviewFromJson(json);

  Map<String, dynamic> toJson() => _$CancelRefundPreviewToJson(this);
}

@JsonSerializable()
class ReservationAuditLog {
  final String? fromStatusName;
  final String toStatusName;
  final String toStatusColorHex;
  final String changedBy;
  final DateTime changedAt;
  final String? reason;

  const ReservationAuditLog({
    this.fromStatusName,
    required this.toStatusName,
    required this.toStatusColorHex,
    required this.changedBy,
    required this.changedAt,
    this.reason,
  });

  factory ReservationAuditLog.fromJson(Map<String, dynamic> json) => _$ReservationAuditLogFromJson(json);

  Map<String, dynamic> toJson() => _$ReservationAuditLogToJson(this);
}

@JsonSerializable()
class Reservation {
  final int id;
  final String code;
  final int userId;
  final String userFullName;
  final int parkingId;
  final String parkingName;
  final String parkingAddress;
  final String cityName;
  final String zoneName;
  final int parkingSpotId;
  final String spotLabel;
  final int vehicleId;
  final String licensePlate;
  final String vehicleTypeName;
  final int statusId;
  final int statusCode;
  final String statusName;
  final String statusColorHex;
  final int? eventId;
  final String? eventName;
  final String? promoCode;
  final DateTime startTime;
  final DateTime endTime;
  final DateTime? paymentDeadline;
  final double basePrice;
  final double subscriptionDiscount;
  final double promoDiscount;
  final double totalPrice;
  final String? appliedTariffSummary;
  final DateTime createdAt;
  final DateTime? updatedAt;
  final List<String> allowedActions;
  final bool isPaid;
  final double? amountPaid;
  final double? amountRefunded;
  final bool canReview;
  final CancelRefundPreview? cancelRefundPreview;
  final List<ReservationAuditLog>? auditLog;

  const Reservation({
    required this.id,
    required this.code,
    required this.userId,
    required this.userFullName,
    required this.parkingId,
    required this.parkingName,
    required this.parkingAddress,
    required this.cityName,
    required this.zoneName,
    required this.parkingSpotId,
    required this.spotLabel,
    required this.vehicleId,
    required this.licensePlate,
    required this.vehicleTypeName,
    required this.statusId,
    required this.statusCode,
    required this.statusName,
    required this.statusColorHex,
    this.eventId,
    this.eventName,
    this.promoCode,
    required this.startTime,
    required this.endTime,
    this.paymentDeadline,
    required this.basePrice,
    required this.subscriptionDiscount,
    required this.promoDiscount,
    required this.totalPrice,
    this.appliedTariffSummary,
    required this.createdAt,
    this.updatedAt,
    this.allowedActions = const [],
    required this.isPaid,
    this.amountPaid,
    this.amountRefunded,
    required this.canReview,
    this.cancelRefundPreview,
    this.auditLog,
  });

  factory Reservation.fromJson(Map<String, dynamic> json) => _$ReservationFromJson(json);

  Map<String, dynamic> toJson() => _$ReservationToJson(this);
}
