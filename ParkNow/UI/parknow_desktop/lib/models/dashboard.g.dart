// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'dashboard.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

DashboardTopParking _$DashboardTopParkingFromJson(Map<String, dynamic> json) =>
    DashboardTopParking(
      parkingId: (json['parkingId'] as num).toInt(),
      name: json['name'] as String,
      cityName: json['cityName'] as String,
      reservations: (json['reservations'] as num).toInt(),
      averageRating: (json['averageRating'] as num?)?.toDouble(),
    );

Map<String, dynamic> _$DashboardTopParkingToJson(
  DashboardTopParking instance,
) => <String, dynamic>{
  'parkingId': instance.parkingId,
  'name': instance.name,
  'cityName': instance.cityName,
  'reservations': instance.reservations,
  'averageRating': instance.averageRating,
};

DashboardReservation _$DashboardReservationFromJson(
  Map<String, dynamic> json,
) => DashboardReservation(
  id: (json['id'] as num).toInt(),
  code: json['code'] as String,
  userFullName: json['userFullName'] as String,
  parkingName: json['parkingName'] as String,
  startTime: DateTime.parse(json['startTime'] as String),
  endTime: DateTime.parse(json['endTime'] as String),
  statusCode: (json['statusCode'] as num).toInt(),
  statusName: json['statusName'] as String,
  statusColorHex: json['statusColorHex'] as String,
  totalPrice: (json['totalPrice'] as num).toDouble(),
  createdAt: DateTime.parse(json['createdAt'] as String),
);

Map<String, dynamic> _$DashboardReservationToJson(
  DashboardReservation instance,
) => <String, dynamic>{
  'id': instance.id,
  'code': instance.code,
  'userFullName': instance.userFullName,
  'parkingName': instance.parkingName,
  'startTime': instance.startTime.toIso8601String(),
  'endTime': instance.endTime.toIso8601String(),
  'statusCode': instance.statusCode,
  'statusName': instance.statusName,
  'statusColorHex': instance.statusColorHex,
  'totalPrice': instance.totalPrice,
  'createdAt': instance.createdAt.toIso8601String(),
};

DashboardDayCount _$DashboardDayCountFromJson(Map<String, dynamic> json) =>
    DashboardDayCount(
      date: DateTime.parse(json['date'] as String),
      count: (json['count'] as num).toInt(),
    );

Map<String, dynamic> _$DashboardDayCountToJson(DashboardDayCount instance) =>
    <String, dynamic>{
      'date': instance.date.toIso8601String(),
      'count': instance.count,
    };

Dashboard _$DashboardFromJson(Map<String, dynamic> json) => Dashboard(
  reservationsToday: (json['reservationsToday'] as num).toInt(),
  activeNow: (json['activeNow'] as num).toInt(),
  pendingPayment: (json['pendingPayment'] as num).toInt(),
  revenueThisMonth: (json['revenueThisMonth'] as num).toDouble(),
  occupancyNowPercent: (json['occupancyNowPercent'] as num).toDouble(),
  activeSpots: (json['activeSpots'] as num).toInt(),
  topParkings:
      (json['topParkings'] as List<dynamic>?)
          ?.map((e) => DashboardTopParking.fromJson(e as Map<String, dynamic>))
          .toList() ??
      const [],
  latestReservations:
      (json['latestReservations'] as List<dynamic>?)
          ?.map((e) => DashboardReservation.fromJson(e as Map<String, dynamic>))
          .toList() ??
      const [],
  reservationsByDay:
      (json['reservationsByDay'] as List<dynamic>?)
          ?.map((e) => DashboardDayCount.fromJson(e as Map<String, dynamic>))
          .toList() ??
      const [],
);

Map<String, dynamic> _$DashboardToJson(Dashboard instance) => <String, dynamic>{
  'reservationsToday': instance.reservationsToday,
  'activeNow': instance.activeNow,
  'pendingPayment': instance.pendingPayment,
  'revenueThisMonth': instance.revenueThisMonth,
  'occupancyNowPercent': instance.occupancyNowPercent,
  'activeSpots': instance.activeSpots,
  'topParkings': instance.topParkings,
  'latestReservations': instance.latestReservations,
  'reservationsByDay': instance.reservationsByDay,
};
