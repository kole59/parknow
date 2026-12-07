import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

import '../config/app_config.dart';
import '../models/search_result.dart';
import '../utils/api_client_exception.dart';
import 'auth_provider.dart';

/// Generic client for one API resource, e.g. `Parkings` -> `{API_BASE_URL}Parkings`.
/// Every request carries the access token; on 401 the token is refreshed once and the request repeated.
abstract class BaseProvider<T> with ChangeNotifier {
  final String endpoint;

  BaseProvider(this.endpoint);

  T fromJson(Map<String, dynamic> json);

  Future<SearchResult<T>> get({Map<String, dynamic>? filter}) async {
    final data = await getJson(endpoint, query: {'includeTotalCount': true, ...?filter}) as Map<String, dynamic>;
    final items = (data['items'] as List<dynamic>).map((e) => fromJson(e as Map<String, dynamic>)).toList();
    return SearchResult<T>(items: items, totalCount: data['totalCount'] as int?);
  }

  Future<T> getById(int id) async => fromJson(await getJson('$endpoint/$id') as Map<String, dynamic>);

  Future<T> insert(Object request) async => fromJson(await sendJson('POST', endpoint, request) as Map<String, dynamic>);

  Future<T> update(int id, Object request) async => fromJson(await sendJson('PUT', '$endpoint/$id', request) as Map<String, dynamic>);

  Future<void> remove(int id) => sendJson('DELETE', '$endpoint/$id');

  // ---- helpers shared by all providers -------------------------------------------------------

  static Uri buildUri(String path, [Map<String, dynamic>? query]) {
    final uri = Uri.parse('${AppConfig.apiBaseUrl}$path');
    if (query == null || query.isEmpty) {
      return uri;
    }

    final parameters = <String, String>{};
    query.forEach((key, value) {
      if (value == null || (value is String && value.trim().isEmpty)) {
        return;
      }
      parameters[key] = value is DateTime ? value.toUtc().toIso8601String() : value.toString();
    });
    return uri.replace(queryParameters: parameters);
  }

  static Map<String, String> createHeaders({bool json = true}) {
    final token = AuthProvider.accessToken;
    return {
      if (json) 'Content-Type': 'application/json',
      if (token != null) 'Authorization': 'Bearer $token',
    };
  }

  static Future<dynamic> getJson(String path, {Map<String, dynamic>? query}) async {
    final response = await _send(() => http.get(buildUri(path, query), headers: createHeaders()));
    return response.body.isEmpty ? null : jsonDecode(utf8.decode(response.bodyBytes));
  }

  static Future<dynamic> sendJson(String method, String path, [Object? body]) async {
    final response = await _send(() {
      final request = http.Request(method, buildUri(path))..headers.addAll(createHeaders());
      if (body != null) {
        request.body = jsonEncode(body);
      }
      return _client.send(request).then(http.Response.fromStream);
    });
    return response.body.isEmpty ? null : jsonDecode(utf8.decode(response.bodyBytes));
  }

  static Future<Uint8List> getBytes(String path, {Map<String, dynamic>? query}) async {
    final response = await _send(() => http.get(buildUri(path, query), headers: createHeaders(json: false)));
    return response.bodyBytes;
  }

  /// Multipart upload of one file in the `file` field (images).
  static Future<dynamic> upload(String method, String path, Uint8List bytes, String fileName) async {
    final response = await _send(() async {
      final request = http.MultipartRequest(method, buildUri(path))
        ..headers.addAll(createHeaders(json: false))
        ..files.add(http.MultipartFile.fromBytes('file', bytes, filename: fileName));
      return http.Response.fromStream(await request.send());
    });
    return response.body.isEmpty ? null : jsonDecode(utf8.decode(response.bodyBytes));
  }

  static final http.Client _client = http.Client();

  static Future<http.Response> _send(Future<http.Response> Function() send) async {
    http.Response response;
    try {
      response = await send();
      if (response.statusCode == 401 && await AuthProvider.tryRefresh()) {
        response = await send();
      }
    } on ApiClientException {
      rethrow;
    } catch (e) {
      debugPrint('API error: $e');
      throw const ApiClientException('Server nije dostupan. Provjerite da je API pokrenut i adresu API_BASE_URL.');
    }

    validateResponse(response);
    return response;
  }

  /// Throws [ApiClientException] with the backend message when the request failed.
  static void validateResponse(http.Response response) {
    if (response.statusCode < 300) {
      return;
    }

    if (response.statusCode == 401) {
      AuthProvider.onSessionExpired?.call();
      throw const ApiClientException('Sesija je istekla. Prijavite se ponovo.');
    }

    final message = ApiErrorParser.messageFromBody(utf8.decode(response.bodyBytes, allowMalformed: true));
    if (response.statusCode == 403) {
      throw ApiClientException(message ?? 'Nemate pravo na ovu akciju.');
    }

    if (response.statusCode >= 500) {
      throw ApiClientException(message ?? 'Greška na serveru. Pokušajte ponovo kasnije.');
    }

    throw ApiClientException(message ?? 'Zahtjev nije uspio. Provjerite unesene podatke.');
  }
}
