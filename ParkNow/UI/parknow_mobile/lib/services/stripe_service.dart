import 'package:flutter/foundation.dart';
import 'package:flutter_stripe/flutter_stripe.dart' as stripe;

import '../models/payment_intent.dart';
import '../utils/api_client_exception.dart';

/// Shows the Stripe Payment Sheet inside the app (no external browser). Card data never reaches our API:
/// the app only gets the client secret, and the server confirms the payment via webhook or /Verify.
class StripeService {
  /// The Payment Sheet exists only in the Android and iOS SDKs.
  static bool get isSupported => !kIsWeb && (defaultTargetPlatform == TargetPlatform.android || defaultTargetPlatform == TargetPlatform.iOS);

  /// Returns true when the user completed the sheet, false when they closed it.
  static Future<bool> presentPaymentSheet(PaymentIntent intent) async {
    if (!isSupported) {
      throw const ApiClientException('Plaćanje karticom radi u Android aplikaciji.');
    }

    try {
      stripe.Stripe.publishableKey = intent.publishableKey;
      await stripe.Stripe.instance.applySettings();
      await stripe.Stripe.instance.initPaymentSheet(
        paymentSheetParameters: stripe.SetupPaymentSheetParameters(
          paymentIntentClientSecret: intent.clientSecret,
          merchantDisplayName: 'PARKNOW BIH',
        ),
      );
      await stripe.Stripe.instance.presentPaymentSheet();
      return true;
    } on stripe.StripeException catch (e) {
      if (e.error.code == stripe.FailureCode.Canceled) {
        return false;
      }
      throw ApiClientException(e.error.localizedMessage ?? 'Plaćanje nije uspjelo.');
    }
  }
}
