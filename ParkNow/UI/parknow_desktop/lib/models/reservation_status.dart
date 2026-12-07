import 'package:json_annotation/json_annotation.dart';

part 'reservation_status.g.dart';

@JsonSerializable()
class ReservationStatus {
  final int id;
  final int code;
  final String name;
  final String colorHex;
  final bool canDelete;
  final String? deleteBlockedReason;

  const ReservationStatus({
    required this.id,
    required this.code,
    required this.name,
    required this.colorHex,
    required this.canDelete,
    this.deleteBlockedReason,
  });

  factory ReservationStatus.fromJson(Map<String, dynamic> json) => _$ReservationStatusFromJson(json);

  Map<String, dynamic> toJson() => _$ReservationStatusToJson(this);
}
