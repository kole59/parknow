import 'dart:typed_data';

import '../models/user.dart';
import '../models/user_stats.dart';
import 'base_provider.dart';

/// The signed-in user's own profile (Users/Me endpoints).
class UserProvider {
  Future<User> getMe() async => User.fromJson(await BaseProvider.getJson('Users/Me') as Map<String, dynamic>);

  Future<UserStats> getStats() async => UserStats.fromJson(await BaseProvider.getJson('Users/Me/Stats') as Map<String, dynamic>);

  Future<User> updateMe(Map<String, dynamic> request) async =>
      User.fromJson(await BaseProvider.sendJson('PUT', 'Users/Me', request) as Map<String, dynamic>);

  Future<void> changeMyPassword(Map<String, dynamic> request) => BaseProvider.sendJson('PUT', 'Users/Me/Password', request);

  Future<User> setProfileImage(Uint8List bytes, String fileName) async =>
      User.fromJson(await BaseProvider.upload('PUT', 'Users/Me/ProfileImage', bytes, fileName) as Map<String, dynamic>);

  Future<User> removeProfileImage() async => User.fromJson(await BaseProvider.sendJson('DELETE', 'Users/Me/ProfileImage') as Map<String, dynamic>);

  Future<void> deactivate(String password) => BaseProvider.sendJson('POST', 'Users/Me/Deactivate', {'password': password});
}
