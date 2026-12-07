import '../models/subscription.dart';
import 'base_provider.dart';

class SubscriptionProvider extends BaseProvider<Subscription> {
  SubscriptionProvider() : super('Subscriptions');

  @override
  Subscription fromJson(Map<String, dynamic> json) => Subscription.fromJson(json);

  /// Creates an unpaid subscription for a parking or a zone; it becomes active after payment.
  Future<Subscription> buy({required int planId, int? parkingId, int? zoneId}) async =>
      Subscription.fromJson(await BaseProvider.sendJson('POST', 'Subscriptions', {
        'subscriptionPlanId': planId,
        'parkingId': parkingId,
        'zoneId': zoneId,
      }) as Map<String, dynamic>);
}
