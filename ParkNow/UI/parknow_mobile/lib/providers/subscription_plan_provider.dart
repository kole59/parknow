import '../models/subscription_plan.dart';
import 'base_provider.dart';

class SubscriptionPlanProvider extends BaseProvider<SubscriptionPlan> {
  SubscriptionPlanProvider() : super('SubscriptionPlans');

  @override
  SubscriptionPlan fromJson(Map<String, dynamic> json) => SubscriptionPlan.fromJson(json);
}
