import 'package:json_annotation/json_annotation.dart';

part 'payment_intent.g.dart';

@JsonSerializable()
class PaymentIntent {
  final int paymentId;
  final String clientSecret;
  final String publishableKey;
  final double amount;
  final String currency;
  final DateTime? paymentDeadline;

  const PaymentIntent({
    required this.paymentId,
    required this.clientSecret,
    required this.publishableKey,
    required this.amount,
    required this.currency,
    this.paymentDeadline,
  });

  factory PaymentIntent.fromJson(Map<String, dynamic> json) => _$PaymentIntentFromJson(json);

  Map<String, dynamic> toJson() => _$PaymentIntentToJson(this);
}
