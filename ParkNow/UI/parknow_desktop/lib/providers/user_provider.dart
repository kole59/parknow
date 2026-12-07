import '../models/user.dart';
import 'base_provider.dart';

class UserProvider extends BaseProvider<User> {
  UserProvider() : super('Users');

  @override
  User fromJson(Map<String, dynamic> json) => User.fromJson(json);

  Future<User> getMe() async => User.fromJson(await BaseProvider.getJson('Users/Me') as Map<String, dynamic>);

  Future<User> updateMe(Map<String, dynamic> request) async =>
      User.fromJson(await BaseProvider.sendJson('PUT', 'Users/Me', request) as Map<String, dynamic>);

  Future<void> changeMyPassword(Map<String, dynamic> request) => BaseProvider.sendJson('PUT', 'Users/Me/Password', request);
}
