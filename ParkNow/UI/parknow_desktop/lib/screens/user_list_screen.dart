import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/role.dart';
import '../models/user.dart';
import '../providers/role_provider.dart';
import '../providers/user_provider.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// Users with name/e-mail search, role, active and blocked filters.
class UserListScreen extends StatefulWidget {
  const UserListScreen({super.key});

  @override
  State<UserListScreen> createState() => _UserListScreenState();
}

class _UserListScreenState extends State<UserListScreen> {
  final _table = GlobalKey<PagedTableState<User>>();
  final _text = TextEditingController();
  int? _roleId;
  bool? _active;
  bool? _blocked;
  List<Role> _roles = [];

  @override
  void initState() {
    super.initState();
    RoleProvider().get(filter: {'pageSize': 100}).then((r) => mounted ? setState(() => _roles = r.items) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([User? user]) async {
    if (await showFormDialog(context, UserFormDialog(user: user, roles: _roles))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Korisnici',
      selected: MenuEntry.users,
      child: ListPage(
        filters: [
          FilterField(controller: _text, label: 'Ime, prezime ili e-mail', onSubmitted: _search, width: 260),
          FilterDropdown<int>(label: 'Uloga', value: _roleId, items: {for (final r in _roles) r.id: r.name}, onChanged: (v) => setState(() => _roleId = v), allText: 'Sve', width: 160),
          FilterDropdown<bool>(label: 'Aktivan', value: _active, items: const {true: 'Aktivni', false: 'Deaktivirani'}, onChanged: (v) => setState(() => _active = v), width: 160),
          FilterDropdown<bool>(label: 'Blokiran', value: _blocked, items: const {true: 'Blokirani', false: 'Nisu blokirani'}, onChanged: (v) => setState(() => _blocked = v), width: 170),
        ],
        onSearch: _search,
        onAdd: _roles.isEmpty ? null : () => _edit(),
        table: PagedTable<User>(
          key: _table,
          fetch: (page, size) => UserProvider().get(filter: {'fts': _text.text, 'roleId': _roleId, 'isActive': _active, 'isBlocked': _blocked, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Slika'), TableCol('Ime i prezime'), TableCol('Korisničko ime'), TableCol('E-mail'), TableCol('Grad'), TableCol('Uloge'), TableCol('Status'), TableCol('')],
          onTap: (u) => _edit(u),
          cells: (u) => [
            u.hasProfileImage ? AuthImage('Users/${u.id}/ProfileImage', width: 36, height: 36, placeholder: Icons.person) : const NoImage(size: 36, icon: Icons.person),
            Text('${u.firstName} ${u.lastName}'),
            Text(u.username),
            Text(u.email),
            Text(u.cityName ?? '-'),
            Text(u.roles.map((r) => r.name).join(', ')),
            u.isBlocked
                ? const StatusChip('Blokiran', Colors.red)
                : StatusChip(u.isActive ? 'Aktivan' : 'Deaktiviran', u.isActive ? Colors.green : Colors.grey),
            RowActions(
              onEdit: () => _edit(u),
              onDelete: () => confirmDelete(context, 'korisnika ${u.firstName} ${u.lastName}', () => UserProvider().remove(u.id), _table),
              canDelete: u.canDelete,
              deleteBlockedReason: u.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

/// Add or edit a user. Roles come from the database; "Izmijeni lozinku" shows the two password fields
/// (the admin never enters the old password).
class UserFormDialog extends StatefulWidget {
  final User? user;
  final List<Role> roles;

  const UserFormDialog({super.key, this.user, required this.roles});

  @override
  State<UserFormDialog> createState() => _UserFormDialogState();
}

class _UserFormDialogState extends State<UserFormDialog> {
  final _form = GlobalKey<FormState>();
  late final User? u = widget.user;
  late final _first = TextEditingController(text: u?.firstName);
  late final _last = TextEditingController(text: u?.lastName);
  late final _email = TextEditingController(text: u?.email);
  late final _username = TextEditingController(text: u?.username);
  late final _phone = TextEditingController(text: u?.phoneNumber);
  final _password = TextEditingController();
  final _confirm = TextEditingController();
  late int? _cityId = u?.cityId;
  late final Set<int> _roleIds = {...?u?.roles.map((r) => r.id)};
  late bool _active = u?.isActive ?? true;
  late bool _blocked = u?.isBlocked ?? false;
  bool _changePassword = false;
  Map<int, String> _cities = {};

  bool get _isNew => u == null;

  @override
  void initState() {
    super.initState();
    if (_isNew) {
      final userRole = widget.roles.where((r) => r.name == 'User');
      _roleIds.addAll(userRole.map((r) => r.id));
    }
    Ui.guard(context, () => loadCityOptions()).then((c) => c != null && mounted ? setState(() => _cities = c) : null);
  }

  @override
  Widget build(BuildContext context) {
    final showPassword = _isNew || _changePassword;
    return FormDialog(
      title: _isNew ? 'Novi korisnik' : 'Uredi korisnika',
      formKey: _form,
      width: 600,
      onSave: () async {
        final common = {
          'firstName': _first.text.trim(),
          'lastName': _last.text.trim(),
          'email': _email.text.trim(),
          'phoneNumber': _phone.text.trim().isEmpty ? null : _phone.text.trim(),
          'cityId': _cityId,
          'roleIds': _roleIds.toList(),
          'isActive': _active,
        };
        final provider = UserProvider();
        final saved = await Ui.guard(
          context,
          () => _isNew
              ? provider.insert({...common, 'username': _username.text.trim(), 'password': _password.text, 'passwordConfirmation': _confirm.text})
              : provider.update(u!.id, {
                  ...common,
                  'isBlocked': _blocked,
                  'changePassword': _changePassword,
                  'password': _changePassword ? _password.text : null,
                  'passwordConfirmation': _changePassword ? _confirm.text : null,
                }),
          success: 'Korisnik je sačuvan.',
        );
        return saved != null;
      },
      children: [
        Row(
          children: [
            Expanded(child: TextInput(controller: _first, label: 'Ime', validator: Validators.personName('Ime'))),
            const SizedBox(width: 12),
            Expanded(child: TextInput(controller: _last, label: 'Prezime', validator: Validators.personName('Prezime'))),
          ],
        ),
        TextInput(controller: _username, label: 'Korisničko ime', enabled: _isNew, validator: _isNew ? Validators.username : null, helper: _isNew ? null : 'Korisničko ime se ne mijenja.'),
        TextInput(controller: _email, label: 'E-mail', validator: Validators.email),
        Row(
          children: [
            Expanded(child: TextInput(controller: _phone, label: 'Telefon', validator: Validators.phone)),
            const SizedBox(width: 12),
            Expanded(child: SelectField<int>(label: 'Grad', value: _cityId, items: _cities, required: false, noneText: 'Bez grada', onChanged: (v) => setState(() => _cityId = v))),
          ],
        ),
        FormField<bool>(
          validator: (_) => _roleIds.isEmpty ? 'Odaberite barem jednu ulogu.' : null,
          builder: (state) => InputDecorator(
            decoration: InputDecoration(labelText: 'Uloge', errorText: state.errorText),
            child: Wrap(
              spacing: 16,
              children: widget.roles
                  .map((r) => Row(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Checkbox(
                            value: _roleIds.contains(r.id),
                            onChanged: (v) => setState(() => v == true ? _roleIds.add(r.id) : _roleIds.remove(r.id)),
                          ),
                          Text(r.name),
                        ],
                      ))
                  .toList(),
            ),
          ),
        ),
        SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivan'), value: _active, onChanged: (v) => setState(() => _active = v)),
        if (!_isNew) ...[
          SwitchListTile(
            contentPadding: EdgeInsets.zero,
            title: const Text('Blokiran'),
            subtitle: const Text('Blokiran korisnik se ne može prijaviti.'),
            value: _blocked,
            onChanged: (v) => setState(() => _blocked = v),
          ),
          CheckboxListTile(
            contentPadding: EdgeInsets.zero,
            controlAffinity: ListTileControlAffinity.leading,
            title: const Text('Izmijeni lozinku'),
            value: _changePassword,
            onChanged: (v) => setState(() => _changePassword = v ?? false),
          ),
        ],
        if (showPassword) ...[
          TextInput(controller: _password, label: _isNew ? 'Lozinka' : 'Nova lozinka', obscure: true, validator: Validators.password, helper: 'Najmanje 8 znakova, barem jedno slovo i jedan broj.'),
          TextInput(controller: _confirm, label: 'Potvrda lozinke', obscure: true, validator: (v) => v == _password.text ? null : 'Lozinke se ne podudaraju.'),
        ],
      ],
    );
  }
}
