import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import 'package:parknow_mobile/models/recommendation.dart';
import 'package:parknow_mobile/providers/auth_provider.dart';
import 'package:parknow_mobile/screens/login_screen.dart';
import 'package:parknow_mobile/utils/formatters.dart';
import 'package:parknow_mobile/utils/ui_helpers.dart';
import 'package:parknow_mobile/widgets/common.dart';

void main() {
  test('money uses decimal comma and KM', () {
    expect(Fmt.money(159.35), '159,35 KM');
  });

  test('password and phone validators', () {
    expect(Validators.password('lozinka123'), isNull);
    expect(Validators.password('lozinka'), isNotNull);
    expect(Validators.phone('+387 61 123 456'), isNull);
    expect(Validators.phone('abc'), isNotNull);
  });

  testWidgets('Login screen validates empty fields', (tester) async {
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

  testWidgets('Recommendation shows the strongest reasons first', (tester) async {
    const item = ParkingRecommendation(
      parkingId: 1,
      name: 'Baščaršija',
      address: 'Obala Kulina bana 20',
      cityName: 'Sarajevo',
      zoneName: 'Zona A',
      latitude: 43.86,
      longitude: 18.43,
      distanceKm: 1.2,
      freeSpots: 10,
      totalSpots: 24,
      reviewCount: 3,
      estimatedPrice: 2,
      score: 0.8,
      reasons: [
        RecommendationReason(signal: 'rating', contribution: 0.1, text: 'Dobra ocjena'),
        RecommendationReason(signal: 'proximity', contribution: 0.3, text: 'Blizu vas'),
        RecommendationReason(signal: 'popularity', contribution: 0.05, text: 'Popularan'),
      ],
    );
    await tester.pumpWidget(const MaterialApp(home: Scaffold(body: RecommendationReasons(item))));

    expect(find.text('Blizu vas'), findsOneWidget);
    expect(find.text('Dobra ocjena'), findsOneWidget);
    expect(find.text('Popularan'), findsNothing);
  });
}
