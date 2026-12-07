import '../models/tariff.dart';
import 'base_provider.dart';

class TariffProvider extends BaseProvider<Tariff> {
  TariffProvider() : super('Tariffs');

  @override
  Tariff fromJson(Map<String, dynamic> json) => Tariff.fromJson(json);
}
