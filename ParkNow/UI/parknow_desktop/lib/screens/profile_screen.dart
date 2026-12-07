import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/user.dart';
import '../providers/auth_provider.dart';
import '../providers/user_provider.dart';
import '../utils/ui_helpers.dart';
import '../widgets/inputs.dart';
import 'reference_screens.dart';

/// The signed-in admin's own data and password change (the old password is required).
class ProfileScreen extends StatefulWidget {
  const ProfileScreen({super.key});

  @override
  State<ProfileScreen> createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  final _profileForm = GlobalKey<FormState>();
  final _passwordForm = GlobalKey<FormState>();
  final _first = TextEditingController();
  final _last = TextEditingController();
  final _email = TextEditingController();
  final _phone = TextEditingController();
  final _old = TextEditingController();
  final _new = TextEditingController();
  final _confirm = TextEditingController();
  int? _cityId;
  Map<int, String> _cities = {};
  User? _user;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final user = await Ui.guard(context, () => UserProvider().getMe());
    if (!mounted) {
      return;
    }
    final cities = await Ui.guard(context, () => loadCityOptions());
    if (user == null || !mounted) {
      return;
    }
    setState(() {
      _user = user;
      _cities = cities ?? {};
      _first.text = user.firstName;
      _last.text = user.lastName;
      _email.text = user.email;
      _phone.text = user.phoneNumber ?? '';
      _cityId = user.cityId;
    });
  }

  Future<void> _save() async {
    if (!_profileForm.currentState!.validate()) {
      return;
    }
    final user = await Ui.guard(
      context,
      () => UserProvider().updateMe({
        'firstName': _first.text.trim(),
        'lastName': _last.text.trim(),
        'email': _email.text.trim(),
        'phoneNumber': _phone.text.trim().isEmpty ? null : _phone.text.trim(),
        'cityId': _cityId,
      }),
      success: 'Podaci su sačuvani.',
    );
    if (user != null && mounted) {
      context.read<AuthProvider>().setCurrentUser(user);
      setState(() => _user = user);
    }
  }

  Future<void> _changePassword() async {
    if (!_passwordForm.currentState!.validate()) {
      return;
    }
    final ok = await Ui.guard(context, () async {
      await UserProvider().changeMyPassword({'oldPassword': _old.text, 'newPassword': _new.text, 'passwordConfirmation': _confirm.text});
      return true;
    }, success: 'Lozinka je promijenjena.');
    if (ok == true) {
      _old.clear();
      _new.clear();
      _confirm.clear();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Moj profil',
      selected: MenuEntry.profile,
      child: _user == null
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Wrap(
                  spacing: 16,
                  runSpacing: 16,
                  children: [
                    SizedBox(
                      width: 480,
                      child: Card(
                        child: Padding(
                          padding: const EdgeInsets.all(20),
                          child: Form(
                            key: _profileForm,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.stretch,
                              children: [
                                Text('Lični podaci', style: Theme.of(context).textTheme.titleMedium),
                                Text('Korisničko ime: ${_user!.username}', style: Theme.of(context).textTheme.bodySmall),
                                const SizedBox(height: 16),
                                TextInput(controller: _first, label: 'Ime', validator: Validators.personName('Ime')),
                                const SizedBox(height: 14),
                                TextInput(controller: _last, label: 'Prezime', validator: Validators.personName('Prezime')),
                                const SizedBox(height: 14),
                                TextInput(controller: _email, label: 'E-mail', validator: Validators.email),
                                const SizedBox(height: 14),
                                TextInput(controller: _phone, label: 'Telefon', validator: Validators.phone),
                                const SizedBox(height: 14),
                                SelectField<int>(label: 'Grad', value: _cityId, items: _cities, required: false, noneText: 'Bez grada', onChanged: (v) => setState(() => _cityId = v)),
                                const SizedBox(height: 20),
                                Align(alignment: Alignment.centerRight, child: FilledButton.icon(onPressed: _save, icon: const Icon(Icons.save), label: const Text('Sačuvaj'))),
                              ],
                            ),
                          ),
                        ),
                      ),
                    ),
                    SizedBox(
                      width: 420,
                      child: Card(
                        child: Padding(
                          padding: const EdgeInsets.all(20),
                          child: Form(
                            key: _passwordForm,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.stretch,
                              children: [
                                Text('Promjena lozinke', style: Theme.of(context).textTheme.titleMedium),
                                const SizedBox(height: 16),
                                TextInput(controller: _old, label: 'Trenutna lozinka', obscure: true, validator: (v) => v == null || v.isEmpty ? 'Unesite trenutnu lozinku.' : null),
                                const SizedBox(height: 14),
                                TextInput(controller: _new, label: 'Nova lozinka', obscure: true, validator: Validators.password, helper: 'Najmanje 8 znakova, slovo i broj.'),
                                const SizedBox(height: 14),
                                TextInput(controller: _confirm, label: 'Potvrda nove lozinke', obscure: true, validator: (v) => v == _new.text ? null : 'Lozinke se ne podudaraju.'),
                                const SizedBox(height: 20),
                                Align(alignment: Alignment.centerRight, child: FilledButton.icon(onPressed: _changePassword, icon: const Icon(Icons.lock_reset), label: const Text('Promijeni lozinku'))),
                              ],
                            ),
                          ),
                        ),
                      ),
                    ),
                  ],
                ),
              ],
            ),
    );
  }
}
