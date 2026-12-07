/// Single place for client configuration.
/// Override with: flutter run --dart-define=API_BASE_URL=http://10.0.2.2:5121/
class AppConfig {
  static const String apiBaseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://10.0.2.2:5121/',
  );
}
