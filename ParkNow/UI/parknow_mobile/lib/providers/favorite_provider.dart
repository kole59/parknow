import '../models/favorite.dart';
import 'base_provider.dart';

class FavoriteProvider extends BaseProvider<Favorite> {
  FavoriteProvider() : super('Favorites');

  @override
  Favorite fromJson(Map<String, dynamic> json) => Favorite.fromJson(json);

  Future<void> add(int parkingId) => BaseProvider.sendJson('POST', 'Favorites', {'parkingId': parkingId});

  Future<void> removeByParking(int parkingId) => BaseProvider.sendJson('DELETE', 'Favorites/Parking/$parkingId');
}
