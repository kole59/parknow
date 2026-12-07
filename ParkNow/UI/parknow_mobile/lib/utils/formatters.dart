import 'package:intl/intl.dart';
import 'package:material_ui/material_ui.dart';

/// Bosnian formatting of dates, money and colors used across screens.
class Fmt {
  static final _date = DateFormat('dd.MM.yyyy.');
  static final _dateTime = DateFormat('dd.MM.yyyy. HH:mm');
  static final _number = NumberFormat('#,##0.00', 'en_US');

  static String date(DateTime? value) => value == null ? '-' : _date.format(value.toLocal());

  static String dateTime(DateTime? value) => value == null ? '-' : _dateTime.format(value.toLocal());

  /// 1234.5 -> "1.234,50 KM"
  static String money(num? value) {
    if (value == null) {
      return '-';
    }
    final text = _number.format(value).replaceAll(',', ' ').replaceAll('.', ',').replaceAll(' ', '.');
    return '$text KM';
  }

  static String decimal(num? value, [int digits = 1]) =>
      value == null ? '-' : value.toStringAsFixed(digits).replaceAll('.', ',');

  /// "08:00:00" -> "08:00"
  static String time(String? value) => value == null || value.length < 5 ? '-' : value.substring(0, 5);

  static Color color(String? hex, [Color fallback = Colors.grey]) {
    if (hex == null || !RegExp(r'^#[0-9A-Fa-f]{6}$').hasMatch(hex)) {
      return fallback;
    }
    return Color(int.parse('FF${hex.substring(1)}', radix: 16));
  }

  /// Local date -> "yyyy-MM-dd" for report filters (DateOnly on the API).
  static String apiDate(DateTime value) => DateFormat('yyyy-MM-dd').format(value);
}

/// Labels of API enums (sent as numbers).
class Labels {
  static const dayTypes = {1: 'Radni dan', 2: 'Vikend', 3: 'Praznik'};
  static const discountTypes = {1: 'Procenat', 2: 'Fiksni iznos'};
  static const subscriptionStatuses = {1: 'Čeka plaćanje', 2: 'Aktivna', 3: 'Istekla'};
  static const reservationStatuses = {1: 'Na čekanju', 2: 'Potvrđeno', 3: 'Završeno', 4: 'Otkazano'};
}
