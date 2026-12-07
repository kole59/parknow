import '../models/payment_intent.dart';
import 'base_provider.dart';

/// Stripe payments. The amount always comes from the server; the app only shows the Payment Sheet.
class PaymentProvider {
  Future<PaymentIntent> createIntent({int? reservationId, int? subscriptionId}) async =>
      PaymentIntent.fromJson(await BaseProvider.sendJson('POST', 'Payments/CreateIntent', {
        'reservationId': reservationId,
        'subscriptionId': subscriptionId,
      }) as Map<String, dynamic>);

  /// Asks the server to check the payment with Stripe. Returns true when it succeeded.
  Future<bool> verify(int paymentId) async {
    final data = await BaseProvider.sendJson('POST', 'Payments/$paymentId/Verify') as Map<String, dynamic>;
    return (data['status'] as num?)?.toInt() == 2;
  }
}
