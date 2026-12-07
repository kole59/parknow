import '../models/promo_code.dart';
import 'base_provider.dart';

class PromoCodeProvider extends BaseProvider<PromoCode> {
  PromoCodeProvider() : super('PromoCodes');

  @override
  PromoCode fromJson(Map<String, dynamic> json) => PromoCode.fromJson(json);
}
