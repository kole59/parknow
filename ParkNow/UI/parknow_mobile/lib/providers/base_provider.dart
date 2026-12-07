import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

import '../config/app_config.dart';
import '../models/search_result.dart';
import '../utils/api_client_exception.dart';
import 'auth_provider.dart';

/// Generic client for one API resource, e.g. `Parkings` -> `{API_BASE_URL}Parkings`.
abstract class BaseProvider<T> with ChangeNotifier {
  final String endpoint;

  BaseProvider(this.endpoint);

  T fromJson(Map<String, dynamic> json);

  Future<SearchResult<T>> get({Map<String, dynamic>? filter}) async {
    final response = await http.get(buildUri(endpoint, filter), headers: createHeaders());
    validateResponse(response);

    final data = jsonDecode(response.body) as Map<String, dynamic>;
    final items = (data['items'] as List<dynamic>)
        .map((e) => fromJson(e as Map<String, dynamic>))
        .toList();

    return SearchResult<T>(items: items, totalCount: data['totalCount'] as int?);
  }

  Future<T> getById(int id) async {
    final response = await http.get(buildUri('$endpoint/$id'), headers: createHeaders());
    validateResponse(response);
    return fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<T> insert(Object request) async {
    final response = await http.post(
      buildUri(endpoint),
      headers: createHeaders(),
      body: jsonEncode(request),
    );
    validateResponse(response);
    return fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<T> update(int id, Object request) async {
    final response = await http.put(
      buildUri('$endpoint/$id'),
      headers: createHeaders(),
      body: jsonEncode(request),
    );
    validateResponse(response);
    return fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<void> remove(int id) async {
    final response = await http.delete(buildUri('$endpoint/$id'), headers: createHeaders());
    validateResponse(response);
  }

  Uri buildUri(String path, [Map<String, dynamic>? query]) {
    final uri = Uri.parse('${AppConfig.apiBaseUrl}$path');
    if (query == null || query.isEmpty) {
      return uri;
    }

    final parameters = <String, String>{};
    query.forEach((key, value) {
      if (value == null) {
        return;
      }
      parameters[key] = value is DateTime ? value.toUtc().toIso8601String() : value.toString();
    });

    return uri.replace(queryParameters: parameters);
  }

  Map<String, String> createHeaders() {
    final token = AuthProvider.accessToken;
    return {
      'Content-Type': 'application/json',
      if (token != null) 'Authorization': 'Bearer $token',
    };
  }

  /// Throws [ApiClientException] with the backend message when the request failed.
  void validateResponse(http.Response response) {
    if (response.statusCode < 300) {
      return;
    }

    if (response.statusCode == 401) {
      throw const ApiClientException('Sesija je istekla. Prijavite se ponovo.');
    }

    final message = ApiErrorParser.messageFromBody(response.body);
    if (response.statusCode >= 500) {
      throw ApiClientException(message ?? 'Greška na serveru. Pokušajte ponovo kasnije.');
    }

    throw ApiClientException(message ?? 'Zahtjev nije uspio. Provjerite unesene podatke.');
  }
}
