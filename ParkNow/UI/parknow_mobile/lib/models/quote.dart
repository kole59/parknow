import 'package:json_annotation/json_annotation.dart';

part 'quote.g.dart';

@JsonSerializable()
class PriceSegment {
  final String tariffName;
  final DateTime from;
  final DateTime to;
  final int minutes;
  final double hourlyRate;
  final double amount;

  const PriceSegment({
    required this.tariffName,
    required this.from,
    required this.to,
    required this.minutes,
    required this.hourlyRate,
    required this.amount,
  });

  factory PriceSegment.fromJson(Map<String, dynamic> json) => _$PriceSegmentFromJson(json);

  Map<String, dynamic> toJson() => _$PriceSegmentToJson(this);
}

@JsonSerializable()
class ReservationQuote {
  final int parkingId;
  final DateTime startTime;
  final DateTime endTime;
  final int totalMinutes;
  final double basePrice;
  final int dailyCapsApplied;
  final String summary;
  final List<PriceSegment> segments;
  final double subscriptionDiscount;
  final String? subscriptionName;
  final double promoDiscount;
  final String? promoCode;
  final double totalPrice;
  final int? eventId;
  final String? eventName;

  const ReservationQuote({
    required this.parkingId,
    required this.startTime,
    required this.endTime,
    required this.totalMinutes,
    required this.basePrice,
    required this.dailyCapsApplied,
    required this.summary,
    this.segments = const [],
    required this.subscriptionDiscount,
    this.subscriptionName,
    required this.promoDiscount,
    this.promoCode,
    required this.totalPrice,
    this.eventId,
    this.eventName,
  });

  factory ReservationQuote.fromJson(Map<String, dynamic> json) => _$ReservationQuoteFromJson(json);

  Map<String, dynamic> toJson() => _$ReservationQuoteToJson(this);
}
