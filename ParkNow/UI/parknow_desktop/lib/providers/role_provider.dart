import '../models/role.dart';
import 'base_provider.dart';

class RoleProvider extends BaseProvider<Role> {
  RoleProvider() : super('Roles');

  @override
  Role fromJson(Map<String, dynamic> json) => Role.fromJson(json);
}
