import 'package:material_ui/material_ui.dart';

void main() {
  runApp(const ParkNowApp());
}

class ParkNowApp extends StatelessWidget {
  const ParkNowApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'PARKNOW BIH - Administracija',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF1565C0)),
        useMaterial3: true,
      ),
      home: const StartScreen(),
    );
  }
}

/// Temporary start screen; replaced by the login screen when authentication is added.
class StartScreen extends StatelessWidget {
  const StartScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;
    return Scaffold(
      body: Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.local_parking, size: 72, color: Theme.of(context).colorScheme.primary),
            const SizedBox(height: 16),
            Text('PARKNOW BIH - Administracija', style: textTheme.headlineMedium),
            const SizedBox(height: 8),
            Text('Desktop aplikacija za administratore', style: textTheme.bodyLarge),
          ],
        ),
      ),
    );
  }
}
