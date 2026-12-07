import 'dart:convert';

/// Error with a message that can be shown to the user as is.
class ApiClientException implements Exception {
  final String message;

  const ApiClientException(this.message);

  @override
  String toString() => message;
}

/// Reads the `{ message, errors }` body produced by the API ExceptionFilter.
class ApiErrorParser {
  static String? messageFromBody(String body) {
    if (body.isEmpty) {
      return null;
    }

    try {
      final decoded = jsonDecode(body);
      if (decoded is! Map<String, dynamic>) {
        return null;
      }

      final errors = decoded['errors'];
      if (errors is Map<String, dynamic>) {
        final messages = errors.values
            .whereType<List<dynamic>>()
            .expand((list) => list)
            .whereType<String>()
            .where((m) => m.trim().isNotEmpty)
            .toList();
        if (messages.isNotEmpty) {
          return messages.join('\n');
        }
      }

      final message = decoded['message'];
      return message is String && message.trim().isNotEmpty ? message : null;
    } on FormatException {
      return null;
    }
  }
}
