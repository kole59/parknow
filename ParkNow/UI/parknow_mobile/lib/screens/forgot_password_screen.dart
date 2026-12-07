import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../providers/auth_provider.dart';
import '../utils/ui_helpers.dart';

/// Two steps: the e-mail gets a 6-digit code (valid 15 minutes), then the code and the new password.
class ForgotPasswordScreen extends StatefulWidget {
  const ForgotPasswordScreen({super.key});

  @override
  State<ForgotPasswordScreen> createState() => _ForgotPasswordScreenState();
}

class _ForgotPasswordScreenState extends State<ForgotPasswordScreen> {
  final _emailForm = GlobalKey<FormState>();
  final _resetForm = GlobalKey<FormState>();
  final _email = TextEditingController();
  final _code = TextEditingController();
  final _password = TextEditingController();
  final _confirmation = TextEditingController();
  bool _codeSent = false;
  bool _busy = false;

  @override
  void dispose() {
    for (final c in [_email, _code, _password, _confirmation]) {
      c.dispose();
    }
    super.dispose();
  }

  Future<void> _sendCode() async {
    if (!_emailForm.currentState!.validate()) {
      return;
    }
    setState(() => _busy = true);
    final ok = await Ui.guard(context, () => context.read<AuthProvider>().forgotPassword(_email.text).then((_) => true));
    if (mounted) {
      setState(() {
        _busy = false;
        _codeSent = ok == true;
      });
    }
  }

  Future<void> _reset() async {
    if (!_resetForm.currentState!.validate()) {
      return;
    }
    setState(() => _busy = true);
    final ok = await Ui.guard(
      context,
      () => context.read<AuthProvider>().resetPassword({
        'email': _email.text.trim(),
        'code': _code.text.trim(),
        'newPassword': _password.text,
        'passwordConfirmation': _confirmation.text,
      }).then((_) => true),
      success: 'Lozinka je promijenjena. Prijavite se novom lozinkom.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _busy = false);
    if (ok == true) {
      Navigator.of(context).pop();
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Zaboravljena lozinka')),
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.all(20),
          children: [
            Form(
              key: _emailForm,
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Text('Unesite e-mail adresu naloga. Poslat ćemo vam kod za promjenu lozinke.', style: theme.textTheme.bodyLarge),
                  const SizedBox(height: 16),
                  TextFormField(
                    controller: _email,
                    enabled: !_codeSent,
                    keyboardType: TextInputType.emailAddress,
                    decoration: const InputDecoration(labelText: 'E-mail', hintText: 'ime@primjer.ba'),
                    validator: Validators.email,
                  ),
                  const SizedBox(height: 16),
                  if (!_codeSent)
                    FilledButton(onPressed: _busy ? null : _sendCode, child: const Text('Pošalji kod'))
                  else
                    TextButton(onPressed: _busy ? null : () => setState(() => _codeSent = false), child: const Text('Promijeni e-mail ili pošalji novi kod')),
                ],
              ),
            ),
            if (_codeSent)
              Form(
                key: _resetForm,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    const SizedBox(height: 8),
                    Card(
                      child: Padding(
                        padding: const EdgeInsets.all(12),
                        child: Text('Ako nalog s ovom adresom postoji, kod je poslan. Kod vrijedi 15 minuta.', style: theme.textTheme.bodyMedium),
                      ),
                    ),
                    const SizedBox(height: 16),
                    TextFormField(
                      controller: _code,
                      keyboardType: TextInputType.number,
                      maxLength: 6,
                      decoration: const InputDecoration(labelText: 'Kod iz e-maila', hintText: '6 cifara'),
                      validator: (v) => v != null && RegExp(r'^\d{6}$').hasMatch(v.trim()) ? null : 'Kod ima tačno 6 cifara.',
                    ),
                    const SizedBox(height: 8),
                    TextFormField(
                      controller: _password,
                      obscureText: true,
                      decoration: const InputDecoration(labelText: 'Nova lozinka', helperText: 'Najmanje 8 znakova, barem jedno slovo i jedan broj.'),
                      validator: Validators.password,
                    ),
                    const SizedBox(height: 14),
                    TextFormField(
                      controller: _confirmation,
                      obscureText: true,
                      decoration: const InputDecoration(labelText: 'Potvrda nove lozinke'),
                      validator: (v) => v != _password.text ? 'Lozinke se ne podudaraju.' : null,
                    ),
                    const SizedBox(height: 20),
                    FilledButton(onPressed: _busy ? null : _reset, child: const Text('Promijeni lozinku')),
                  ],
                ),
              ),
          ],
        ),
      ),
    );
  }
}
