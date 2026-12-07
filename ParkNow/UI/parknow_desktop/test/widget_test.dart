import 'package:flutter_test/flutter_test.dart';

import 'package:parknow_desktop/main.dart';

void main() {
  testWidgets('Start screen shows the application name', (tester) async {
    await tester.pumpWidget(const ParkNowApp());

    expect(find.text('PARKNOW BIH - Administracija'), findsOneWidget);
  });
}
