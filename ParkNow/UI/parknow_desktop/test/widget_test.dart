import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import 'package:parknow_desktop/providers/auth_provider.dart';
import 'package:parknow_desktop/screens/login_screen.dart';
import 'package:parknow_desktop/utils/formatters.dart';
import 'package:parknow_desktop/utils/ui_helpers.dart';

void main() {
  group('Fmt', () {
    test('money uses decimal comma and KM', () {
      expect(Fmt.money(1234.5), '1.234,50 KM');
      expect(Fmt.money(4), '4,00 KM');
      expect(Fmt.money(null), '-');
    });

    test('time drops seconds', () {
      expect(Fmt.time('08:30:00'), '08:30');
    });
  });

  group('Validators', () {
    test('password needs 8 chars, a letter and a digit', () {
      expect(Validators.password('kratka1'), isNotNull);
      expect(Validators.password('samoslova'), isNotNull);
      expect(Validators.password('lozinka123'), isNull);
    });

    test('number accepts decimal comma and checks range', () {
      final v = Validators.number('Satnica', min: 0, max: 100);
      expect(v('2,5'), isNull);
      expect(v('abc'), 'Satnica mora biti broj.');
      expect(v('150'), isNotNull);
    });

    test('email and hex color', () {
      expect(Validators.email('admin@parknow.ba'), isNull);
      expect(Validators.email('admin'), isNotNull);
      expect(Validators.hexColor('#1565C0'), isNull);
      expect(Validators.hexColor('plava'), isNotNull);
    });
  });

  testWidgets('Login screen validates empty fields', (tester) async {
    tester.view.physicalSize = const Size(1280, 800);
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.reset);

    await tester.pumpWidget(ChangeNotifierProvider(
      create: (_) => AuthProvider(),
      child: const MaterialApp(home: LoginScreen()),
    ));

    expect(find.text('PARKNOW BIH'), findsOneWidget);
    await tester.tap(find.text('Prijava'));
    await tester.pump();
    expect(find.text('Unesite korisničko ime.'), findsOneWidget);
    expect(find.text('Unesite lozinku.'), findsOneWidget);
  });
}
