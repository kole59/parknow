import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/city.dart';
import '../providers/auth_provider.dart';
import '../providers/city_provider.dart';
import '../utils/ui_helpers.dart';
import '../widgets/inputs.dart';

/// New account. The role is not sent: the server always assigns User.
/// On success the screen returns the username so the login form is filled in.
class RegisterScreen extends StatefulWidget {
  const RegisterScreen({super.key});

  @override
  State<RegisterScreen> createState() => _RegisterScreenState();
}

class _RegisterScreenState extends State<RegisterScreen> {
  final _formKey = GlobalKey<FormState>();
  final _firstName = TextEditingController();
  final _lastName = TextEditingController();
  final _email = TextEditingController();
  final _phone = TextEditingController();
  final _username = TextEditingController();
  final _password = TextEditingController();
  final _confirmation = TextEditingController();
  List<City> _cities = [];
  int? _cityId;
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    _loadCities();
  }

  Future<void> _loadCities() async {
    final result = await Ui.guard(context, () => CityProvider().get(filter: {'isActive': true, 'pageSize': 100}));
    if (result != null && mounted) {
      setState(() => _cities = result.items);
    }
  }

  @override
  void dispose() {
    for (final c in [_firstName, _lastName, _email, _phone, _username, _password, _confirmation]) {
      c.dispose();
    }
    super.dispose();
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) {
      return;
    }
    setState(() => _saving = true);
    final auth = context.read<AuthProvider>();
    final ok = await Ui.guard(
      context,
      () => auth.register({
        'firstName': _firstName.text.trim(),
        'lastName': _lastName.text.trim(),
        'email': _email.text.trim(),
        'phoneNumber': _phone.text.trim().isEmpty ? null : _phone.text.trim(),
        'cityId': _cityId,
        'username': _username.text.trim(),
        'password': _password.text,
        'passwordConfirmation': _confirmation.text,
      }).then((_) => true),
      success: 'Nalog je kreiran. Prijavite se.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (ok == true) {
      Navigator.of(context).pop(_username.text.trim());
    }
  }

  @override
  Widget build(BuildContext context) {
    const gap = SizedBox(height: 14);
    return Scaffold(
      appBar: AppBar(title: const Text('Registracija')),
      body: SafeArea(
        child: Form(
          key: _formKey,
          child: ListView(
            padding: const EdgeInsets.all(20),
            children: [
              TextFormField(controller: _firstName, textCapitalization: TextCapitalization.words, decoration: const InputDecoration(labelText: 'Ime'), validator: Validators.personName('Ime')),
              gap,
              TextFormField(controller: _lastName, textCapitalization: TextCapitalization.words, decoration: const InputDecoration(labelText: 'Prezime'), validator: Validators.personName('Prezime')),
              gap,
              TextFormField(controller: _email, keyboardType: TextInputType.emailAddress, decoration: const InputDecoration(labelText: 'E-mail', hintText: 'ime@primjer.ba'), validator: Validators.email),
              gap,
              TextFormField(controller: _phone, keyboardType: TextInputType.phone, decoration: const InputDecoration(labelText: 'Telefon (nije obavezno)', hintText: '+387 61 123 456'), validator: Validators.phone),
              gap,
              SelectField<int?>(
                label: 'Grad',
                value: _cityId,
                items: {for (final c in _cities) c.id: c.name},
                onChanged: (v) => setState(() => _cityId = v),
              ),
              gap,
              TextFormField(controller: _username, decoration: const InputDecoration(labelText: 'Korisničko ime'), validator: Validators.username),
              gap,
              TextFormField(
                controller: _password,
                obscureText: true,
                decoration: const InputDecoration(labelText: 'Lozinka', helperText: 'Najmanje 8 znakova, barem jedno slovo i jedan broj.'),
                validator: Validators.password,
              ),
              gap,
              TextFormField(
                controller: _confirmation,
                obscureText: true,
                decoration: const InputDecoration(labelText: 'Potvrda lozinke'),
                validator: (v) => v != _password.text ? 'Lozinke se ne podudaraju.' : null,
              ),
              const SizedBox(height: 24),
              FilledButton(
                onPressed: _saving ? null : _save,
                style: FilledButton.styleFrom(padding: const EdgeInsets.symmetric(vertical: 16)),
                child: _saving ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2)) : const Text('Kreiraj nalog'),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
