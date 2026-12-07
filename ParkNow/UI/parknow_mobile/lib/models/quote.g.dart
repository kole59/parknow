// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'quote.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

PriceSegment _$PriceSegmentFromJson(Map<String, dynamic> json) => PriceSegment(
  tariffName: json['tariffName'] as String,
  from: DateTime.parse(json['from'] as String),
  to: DateTime.parse(json['to'] as String),
  minutes: (json['minutes'] as num).toInt(),
  hourlyRate: (json['hourlyRate'] as num).toDouble(),
  amount: (json['amount'] as num).toDouble(),
);

Map<String, dynamic> _$PriceSegmentToJson(PriceSegment instance) =>
    <String, dynamic>{
      'tariffName': instance.tariffName,
      'from': instance.from.toIso8601String(),
      'to': instance.to.toIso8601String(),
      'minutes': instance.minutes,
      'hourlyRate': instance.hourlyRate,
      'amount': instance.amount,
    };

ReservationQuote _$ReservationQuoteFromJson(Map<String, dynamic> json) =>
    ReservationQuote(
      parkingId: (json['parkingId'] as num).toInt(),
      startTime: DateTime.parse(json['startTime'] as String),
      endTime: DateTime.parse(json['endTime'] as String),
      totalMinutes: (json['totalMinutes'] as num).toInt(),
      basePrice: (json['basePrice'] as num).toDouble(),
      dailyCapsApplied: (json['dailyCapsApplied'] as num).toInt(),
      summary: json['summary'] as String,
      segments:
          (json['segments'] as List<dynamic>?)
              ?.map((e) => PriceSegment.fromJson(e as Map<String, dynamic>))
              .toList() ??
          const [],
      subscriptionDiscount: (json['subscriptionDiscount'] as num).toDouble(),
      subscriptionName: json['subscriptionName'] as String?,
      promoDiscount: (json['promoDiscount'] as num).toDouble(),
      promoCode: json['promoCode'] as String?,
      totalPrice: (json['totalPrice'] as num).toDouble(),
      eventId: (json['eventId'] as num?)?.toInt(),
      eventName: json['eventName'] as String?,
    );

Map<String, dynamic> _$ReservationQuoteToJson(ReservationQuote instance) =>
    <String, dynamic>{
      'parkingId': instance.parkingId,
      'startTime': instance.startTime.toIso8601String(),
      'endTime': instance.endTime.toIso8601String(),
      'totalMinutes': instance.totalMinutes,
      'basePrice': instance.basePrice,
      'dailyCapsApplied': instance.dailyCapsApplied,
      'summary': instance.summary,
      'segments': instance.segments,
      'subscriptionDiscount': instance.subscriptionDiscount,
      'subscriptionName': instance.subscriptionName,
      'promoDiscount': instance.promoDiscount,
      'promoCode': instance.promoCode,
      'totalPrice': instance.totalPrice,
      'eventId': instance.eventId,
      'eventName': instance.eventName,
    };
