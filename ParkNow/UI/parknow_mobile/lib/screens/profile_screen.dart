import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/city.dart';
import '../models/user.dart';
import '../models/user_stats.dart';
import '../providers/auth_provider.dart';
import '../providers/city_provider.dart';
import '../providers/user_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/inputs.dart';
import 'announcements_screen.dart';
import 'events_screen.dart';
import 'login_screen.dart';
import 'my_reviews_screen.dart';
import 'subscriptions_screen.dart';
import 'vehicles_screen.dart';

/// Profile: photo, contact data, city and statistics (reservations, money spent, favorite parking),
/// links to vehicles, subscriptions, events, announcements and reviews, password change,
/// account deactivation and logout.
class ProfileScreen extends StatefulWidget {
  const ProfileScreen({super.key});

  @override
  State<ProfileScreen> createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  User? _user = AuthProvider.currentUser;
  UserStats? _stats;
  int _imageVersion = 0;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final results = await Ui.guard(context, () => Future.wait([UserProvider().getMe(), UserProvider().getStats()]));
    if (mounted && results != null) {
      final user = results[0] as User;
      context.read<AuthProvider>().setCurrentUser(user);
      setState(() {
        _user = user;
        _stats = results[1] as UserStats;
      });
    }
  }

  String get _imagePath => 'Users/${_user!.id}/ProfileImage';

  Future<void> _changeImage() async {
    final file = await pickImage(context, maxMb: 2);
    if (file == null || !mounted) {
      return;
    }
    final user = await Ui.guard(context, () => UserProvider().setProfileImage(file.bytes, file.name), success: 'Slika profila je promijenjena.');
    if (user != null && mounted) {
      AuthImage.evict(_imagePath);
      setState(() {
        _user = user;
        _imageVersion++;
      });
    }
  }

  Future<void> _removeImage() async {
    final user = await Ui.guard(context, () => UserProvider().removeProfileImage(), success: 'Slika profila je uklonjena.');
    if (user != null && mounted) {
      AuthImage.evict(_imagePath);
      setState(() => _user = user);
    }
  }

  Future<void> _open(Widget screen) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => screen));
    if (mounted) {
      _load();
    }
  }

  Future<void> _logout() async {
    if (!await Ui.confirm(context, 'Odjava', 'Želite li se odjaviti?', confirmText: 'Odjavi se', danger: false) || !mounted) {
      return;
    }
    await _signOut();
  }

  Future<void> _signOut() async {
    final realtime = context.read<RealtimeService>();
    final auth = context.read<AuthProvider>();
    await realtime.disconnect();
    await auth.logout();
    if (mounted) {
      Navigator.of(context).pushAndRemoveUntil(MaterialPageRoute(builder: (_) => const LoginScreen()), (_) => false);
    }
  }

  Future<void> _deactivate() async {
    final password = TextEditingController();
    final ok = await showDialog<bool>(
      context: context,
      builder: (dialog) => AlertDialog(
        title: const Text('Deaktivacija naloga'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Text('Nalog će biti zatvoren i nećete se moći prijaviti. Aktivne rezervacije morate prvo otkazati. Potvrdite lozinkom.'),
            const SizedBox(height: 12),
            TextField(controller: password, obscureText: true, decoration: const InputDecoration(labelText: 'Lozinka')),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(dialog, false), child: const Text('Odustani')),
          FilledButton(
            style: FilledButton.styleFrom(backgroundColor: Theme.of(dialog).colorScheme.error),
            onPressed: () => Navigator.pop(dialog, true),
            child: const Text('Deaktiviraj'),
          ),
        ],
      ),
    );
    final text = password.text;
    password.dispose();
    if (ok != true || !mounted) {
      return;
    }
    final done = await Ui.guard(context, () => UserProvider().deactivate(text).then((_) => true), success: 'Nalog je deaktiviran.');
    if (done == true && mounted) {
      await _signOut();
    }
  }

  @override
  Widget build(BuildContext context) {
    final user = _user;
    final theme = Theme.of(context);
    if (user == null) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }
    return Scaffold(
      appBar: AppBar(title: const Text('Profil')),
      body: RefreshIndicator(
        onRefresh: _load,
        child: ListView(
          padding: const EdgeInsets.only(bottom: 24),
          children: [
            const SizedBox(height: 16),
            Center(
              child: Stack(
                children: [
                  ClipOval(
                    child: user.hasProfileImage
                        ? AuthImage(_imagePath, key: ValueKey(_imageVersion), width: 104, height: 104, placeholder: Icons.person)
                        : Container(
                            width: 104,
                            height: 104,
                            color: theme.colorScheme.primaryContainer,
                            alignment: Alignment.center,
                            child: Text('${user.firstName.characters.first}${user.lastName.characters.first}', style: theme.textTheme.headlineMedium),
                          ),
                  ),
                  Positioned(
                    right: 0,
                    bottom: 0,
                    child: PopupMenuButton<String>(
                      tooltip: 'Slika profila',
                      icon: CircleAvatar(radius: 16, backgroundColor: theme.colorScheme.primary, child: const Icon(Icons.camera_alt, size: 16, color: Colors.white)),
                      onSelected: (v) => v == 'change' ? _changeImage() : _removeImage(),
                      itemBuilder: (_) => [
                        const PopupMenuItem(value: 'change', child: Text('Promijeni sliku')),
                        if (user.hasProfileImage) const PopupMenuItem(value: 'remove', child: Text('Ukloni sliku')),
                      ],
                    ),
                  ),
                ],
              ),
            ),
            const SizedBox(height: 8),
            Text('${user.firstName} ${user.lastName}', textAlign: TextAlign.center, style: theme.textTheme.titleLarge),
            Text(user.email, textAlign: TextAlign.center),
            Text([?user.phoneNumber, ?user.cityName].join(' · '), textAlign: TextAlign.center, style: theme.textTheme.bodySmall),
            const SizedBox(height: 12),
            if (_stats != null)
              Padding(
                padding: const EdgeInsets.symmetric(horizontal: 12),
                child: Row(
                  children: [
                    _stat('Rezervacije', '${_stats!.reservationCount}'),
                    _stat('Potrošeno', Fmt.money(_stats!.totalSpent)),
                    _stat('Omiljeni parking', _stats!.favoriteParkingName ?? '-'),
                  ],
                ),
              ),
            const SizedBox(height: 8),
            _tile(Icons.edit_outlined, 'Uredi podatke', () => _open(ProfileEditScreen(user: user))),
            _tile(Icons.lock_outline, 'Promijeni lozinku', () => _open(const ChangePasswordScreen())),
            const Divider(),
            _tile(Icons.directions_car_outlined, 'Moja vozila', () => _open(const VehiclesScreen())),
            _tile(Icons.card_membership_outlined, 'Pretplate', () => _open(const SubscriptionsScreen())),
            _tile(Icons.celebration_outlined, 'Eventi', () => _open(const EventsScreen())),
            _tile(Icons.campaign_outlined, 'Obavijesti', () => _open(const AnnouncementsScreen())),
            _tile(Icons.rate_review_outlined, 'Moje recenzije', () => _open(const MyReviewsScreen())),
            const Divider(),
            _tile(Icons.logout, 'Odjava', _logout),
            ListTile(
              leading: Icon(Icons.person_off_outlined, color: theme.colorScheme.error),
              title: Text('Deaktiviraj nalog', style: TextStyle(color: theme.colorScheme.error)),
              onTap: _deactivate,
            ),
          ],
        ),
      ),
    );
  }

  Widget _stat(String label, String value) => Expanded(
        child: Card(
          child: Padding(
            padding: const EdgeInsets.symmetric(vertical: 12, horizontal: 6),
            child: Column(
              children: [
                Text(value, textAlign: TextAlign.center, maxLines: 2, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.bold)),
                const SizedBox(height: 2),
                Text(label, textAlign: TextAlign.center, style: Theme.of(context).textTheme.bodySmall),
              ],
            ),
          ),
        ),
      );

  Widget _tile(IconData icon, String title, VoidCallback onTap) =>
      ListTile(leading: Icon(icon), title: Text(title), trailing: const Icon(Icons.chevron_right), onTap: onTap);
}

/// Edit name, e-mail, phone and city. The password is not asked here.
class ProfileEditScreen extends StatefulWidget {
  final User user;

  const ProfileEditScreen({super.key, required this.user});

  @override
  State<ProfileEditScreen> createState() => _ProfileEditScreenState();
}

class _ProfileEditScreenState extends State<ProfileEditScreen> {
  final _formKey = GlobalKey<FormState>();
  late final _firstName = TextEditingController(text: widget.user.firstName);
  late final _lastName = TextEditingController(text: widget.user.lastName);
  late final _email = TextEditingController(text: widget.user.email);
  late final _phone = TextEditingController(text: widget.user.phoneNumber ?? '');
  late int? _cityId = widget.user.cityId;
  List<City> _cities = [];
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
    for (final c in [_firstName, _lastName, _email, _phone]) {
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
    final user = await Ui.guard(
      context,
      () => UserProvider().updateMe({
        'firstName': _firstName.text.trim(),
        'lastName': _lastName.text.trim(),
        'email': _email.text.trim(),
        'phoneNumber': _phone.text.trim().isEmpty ? null : _phone.text.trim(),
        'cityId': _cityId,
      }),
      success: 'Podaci su sačuvani.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (user != null) {
      auth.setCurrentUser(user);
      Navigator.of(context).pop();
    }
  }

  @override
  Widget build(BuildContext context) {
    const gap = SizedBox(height: 14);
    return Scaffold(
      appBar: AppBar(title: const Text('Uredi podatke')),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(20),
          children: [
            TextFormField(controller: _firstName, decoration: const InputDecoration(labelText: 'Ime'), validator: Validators.personName('Ime')),
            gap,
            TextFormField(controller: _lastName, decoration: const InputDecoration(labelText: 'Prezime'), validator: Validators.personName('Prezime')),
            gap,
            TextFormField(controller: _email, keyboardType: TextInputType.emailAddress, decoration: const InputDecoration(labelText: 'E-mail'), validator: Validators.email),
            gap,
            TextFormField(controller: _phone, keyboardType: TextInputType.phone, decoration: const InputDecoration(labelText: 'Telefon', hintText: '+387 61 123 456'), validator: Validators.phone),
            gap,
            SelectField<int>(label: 'Grad', value: _cityId, items: {for (final c in _cities) c.id: c.name}, onChanged: (v) => setState(() => _cityId = v)),
            const SizedBox(height: 24),
            FilledButton(onPressed: _saving ? null : _save, child: const Text('Sačuvaj')),
          ],
        ),
      ),
    );
  }
}

/// Password change: the old password is confirmed, the new one follows the same rules as at registration.
class ChangePasswordScreen extends StatefulWidget {
  const ChangePasswordScreen({super.key});

  @override
  State<ChangePasswordScreen> createState() => _ChangePasswordScreenState();
}

class _ChangePasswordScreenState extends State<ChangePasswordScreen> {
  final _formKey = GlobalKey<FormState>();
  final _old = TextEditingController();
  final _new = TextEditingController();
  final _confirmation = TextEditingController();
  bool _saving = false;

  @override
  void dispose() {
    _old.dispose();
    _new.dispose();
    _confirmation.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) {
      return;
    }
    setState(() => _saving = true);
    final ok = await Ui.guard(
      context,
      () => UserProvider().changeMyPassword({'oldPassword': _old.text, 'newPassword': _new.text, 'passwordConfirmation': _confirmation.text}).then((_) => true),
      success: 'Lozinka je promijenjena.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (ok == true) {
      Navigator.of(context).pop();
    }
  }

  @override
  Widget build(BuildContext context) {
    const gap = SizedBox(height: 14);
    return Scaffold(
      appBar: AppBar(title: const Text('Promjena lozinke')),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(20),
          children: [
            TextFormField(controller: _old, obscureText: true, decoration: const InputDecoration(labelText: 'Trenutna lozinka'), validator: (v) => (v ?? '').isEmpty ? 'Unesite trenutnu lozinku.' : null),
            gap,
            TextFormField(
              controller: _new,
              obscureText: true,
              decoration: const InputDecoration(labelText: 'Nova lozinka', helperText: 'Najmanje 8 znakova, barem jedno slovo i jedan broj.'),
              validator: Validators.password,
            ),
            gap,
            TextFormField(
              controller: _confirmation,
              obscureText: true,
              decoration: const InputDecoration(labelText: 'Potvrda nove lozinke'),
              validator: (v) => v != _new.text ? 'Lozinke se ne podudaraju.' : null,
            ),
            const SizedBox(height: 24),
            FilledButton(onPressed: _saving ? null : _save, child: const Text('Promijeni lozinku')),
          ],
        ),
      ),
    );
  }
}
