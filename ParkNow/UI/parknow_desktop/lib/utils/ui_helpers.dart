import 'package:material_ui/material_ui.dart';

import 'api_client_exception.dart';

/// Messages, confirmations and error handling shared by all screens.
class Ui {
  static void showError(BuildContext context, Object error) {
    final message = error is ApiClientException ? error.message : 'Došlo je do greške. Pokušajte ponovo.';
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(SnackBar(content: Text(message), backgroundColor: Theme.of(context).colorScheme.error));
  }

  static void showSuccess(BuildContext context, String message) {
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(SnackBar(content: Text(message), backgroundColor: Colors.green.shade700));
  }

  static Future<bool> confirm(BuildContext context, String title, String message, {String confirmText = 'Obriši', bool danger = true}) async {
    final result = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: Text(title),
        content: Text(message),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Odustani')),
          FilledButton(
            style: danger ? FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error) : null,
            onPressed: () => Navigator.pop(context, true),
            child: Text(confirmText),
          ),
        ],
      ),
    );
    return result ?? false;
  }

  /// Runs an API call, shows the error if it fails and returns null in that case.
  static Future<T?> guard<T>(BuildContext context, Future<T> Function() action, {String? success}) async {
    try {
      final result = await action();
      if (success != null && context.mounted) {
        showSuccess(context, success);
      }
      return result;
    } catch (e) {
      if (context.mounted) {
        showError(context, e);
      }
      return null;
    }
  }
}

/// Form field validators with Bosnian messages.
class Validators {
  static String? required(String? value, [String label = 'Polje']) =>
      value == null || value.trim().isEmpty ? '$label je obavezno.' : null;

  static String? Function(String?) requiredMax(String label, int max) => (value) {
        if (value == null || value.trim().isEmpty) {
          return '$label je obavezno.';
        }
        return value.trim().length > max ? '$label može imati najviše $max znakova.' : null;
      };

  static String? Function(String?) number(String label, {bool required = true, double? min, double? max}) => (value) {
        if (value == null || value.trim().isEmpty) {
          return required ? '$label je obavezno.' : null;
        }
        final parsed = double.tryParse(value.trim().replaceAll(',', '.'));
        if (parsed == null) {
          return '$label mora biti broj.';
        }
        if (min != null && parsed < min) {
          return '$label mora biti najmanje ${_n(min)}.';
        }
        if (max != null && parsed > max) {
          return '$label može biti najviše ${_n(max)}.';
        }
        return null;
      };

  static String? Function(String?) integer(String label, {bool required = true, int? min, int? max}) => (value) {
        if (value == null || value.trim().isEmpty) {
          return required ? '$label je obavezno.' : null;
        }
        final parsed = int.tryParse(value.trim());
        if (parsed == null) {
          return '$label mora biti cijeli broj.';
        }
        if (min != null && parsed < min) {
          return '$label mora biti najmanje $min.';
        }
        if (max != null && parsed > max) {
          return '$label može biti najviše $max.';
        }
        return null;
      };

  static String? email(String? value) {
    if (value == null || value.trim().isEmpty) {
      return 'E-mail je obavezan.';
    }
    return RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$').hasMatch(value.trim()) ? null : 'E-mail nije ispravan.';
  }

  static String? hexColor(String? value) =>
      value != null && RegExp(r'^#[0-9A-Fa-f]{6}$').hasMatch(value.trim()) ? null : 'Boja mora biti u formatu #RRGGBB.';

  static String? Function(String?) personName(String label) => requiredMax(label, 50);

  static String? phone(String? value) =>
      value == null || value.trim().isEmpty || RegExp(r'^\+?[0-9 /-]{6,20}$').hasMatch(value.trim()) ? null : 'Broj telefona nije ispravan (npr. +387 61 123 456).';

  static String? username(String? value) =>
      value != null && RegExp(r'^[a-zA-Z0-9._-]{3,50}$').hasMatch(value.trim()) ? null : 'Korisničko ime ima 3 do 50 znakova: slova, brojevi, tačka, crtica ili donja crta.';

  static String? password(String? value) {
    if (value == null || value.length < 8) {
      return 'Lozinka mora imati najmanje 8 znakova.';
    }
    if (value.length > 100) {
      return 'Lozinka može imati najviše 100 znakova.';
    }
    return RegExp(r'[A-Za-zČĆŽŠĐčćžšđ]').hasMatch(value) && RegExp(r'\d').hasMatch(value) ? null : 'Lozinka mora sadržavati barem jedno slovo i jedan broj.';
  }

  static double? parseDouble(String text) => double.tryParse(text.trim().replaceAll(',', '.'));

  static String _n(double v) => v == v.roundToDouble() ? v.toInt().toString() : v.toString().replaceAll('.', ',');
}
