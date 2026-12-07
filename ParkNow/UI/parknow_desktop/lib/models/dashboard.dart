import 'package:json_annotation/json_annotation.dart';

part 'dashboard.g.dart';

@JsonSerializable()
class DashboardTopParking {
  final int parkingId;
  final String name;
  final String cityName;
  final int reservations;
  final double? averageRating;

  const DashboardTopParking({
    required this.parkingId,
    required this.name,
    required this.cityName,
    required this.reservations,
    this.averageRating,
  });

  factory DashboardTopParking.fromJson(Map<String, dynamic> json) => _$DashboardTopParkingFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardTopParkingToJson(this);
}

@JsonSerializable()
class DashboardReservation {
  final int id;
  final String code;
  final String userFullName;
  final String parkingName;
  final DateTime startTime;
  final DateTime endTime;
  final int statusCode;
  final String statusName;
  final String statusColorHex;
  final double totalPrice;
  final DateTime createdAt;

  const DashboardReservation({
    required this.id,
    required this.code,
    required this.userFullName,
    required this.parkingName,
    required this.startTime,
    required this.endTime,
    required this.statusCode,
    required this.statusName,
    required this.statusColorHex,
    required this.totalPrice,
    required this.createdAt,
  });

  factory DashboardReservation.fromJson(Map<String, dynamic> json) => _$DashboardReservationFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardReservationToJson(this);
}

@JsonSerializable()
class DashboardDayCount {
  final DateTime date;
  final int count;

  const DashboardDayCount({
    required this.date,
    required this.count,
  });

  factory DashboardDayCount.fromJson(Map<String, dynamic> json) => _$DashboardDayCountFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardDayCountToJson(this);
}

@JsonSerializable()
class Dashboard {
  final int reservationsToday;
  final int activeNow;
  final int pendingPayment;
  final double revenueThisMonth;
  final double occupancyNowPercent;
  final int activeSpots;
  final List<DashboardTopParking> topParkings;
  final List<DashboardReservation> latestReservations;
  final List<DashboardDayCount> reservationsByDay;

  const Dashboard({
    required this.reservationsToday,
    required this.activeNow,
    required this.pendingPayment,
    required this.revenueThisMonth,
    required this.occupancyNowPercent,
    required this.activeSpots,
    this.topParkings = const [],
    this.latestReservations = const [],
    this.reservationsByDay = const [],
  });

  factory Dashboard.fromJson(Map<String, dynamic> json) => _$DashboardFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardToJson(this);
}
