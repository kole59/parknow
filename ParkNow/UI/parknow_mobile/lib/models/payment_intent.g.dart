// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'payment_intent.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

PaymentIntent _$PaymentIntentFromJson(Map<String, dynamic> json) =>
    PaymentIntent(
      paymentId: (json['paymentId'] as num).toInt(),
      clientSecret: json['clientSecret'] as String,
      publishableKey: json['publishableKey'] as String,
      amount: (json['amount'] as num).toDouble(),
      currency: json['currency'] as String,
      paymentDeadline: json['paymentDeadline'] == null
          ? null
          : DateTime.parse(json['paymentDeadline'] as String),
    );

Map<String, dynamic> _$PaymentIntentToJson(PaymentIntent instance) =>
    <String, dynamic>{
      'paymentId': instance.paymentId,
      'clientSecret': instance.clientSecret,
      'publishableKey': instance.publishableKey,
      'amount': instance.amount,
      'currency': instance.currency,
      'paymentDeadline': instance.paymentDeadline?.toIso8601String(),
    };
