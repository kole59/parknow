import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

import '../models/login_response.dart';
import '../models/user.dart';
import '../utils/api_client_exception.dart';
import 'base_provider.dart';

/// Signed-in user: tokens, profile, login, registration, password reset, refresh and logout.
/// Tokens live only in memory, so closing the app signs the user out.
class AuthProvider with ChangeNotifier {
  static String? accessToken;
  static String? _refreshToken;
  static User? currentUser;
  static Future<bool>? _refreshing;

  /// Called when the session cannot be renewed; the app returns to the login screen.
  static VoidCallback? onSessionExpired;

  static const String userRole = 'User';

  Future<User> login(String username, String password) async {
    final response = await http.post(
      BaseProvider.buildUri('Access/Login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'username': username.trim(), 'password': password, 'client': 'mobile'}),
    ).timeout(const Duration(seconds: 20), onTimeout: () => throw const ApiClientException('Server ne odgovara.'));

    if (response.statusCode >= 300) {
      throw ApiClientException(ApiErrorParser.messageFromBody(utf8.decode(response.bodyBytes)) ?? 'Prijava nije uspjela.');
    }

    final login = LoginResponse.fromJson(jsonDecode(utf8.decode(response.bodyBytes)) as Map<String, dynamic>);
    if (!login.user.roles.any((r) => r.name == userRole)) {
      throw const ApiClientException('Mobilna aplikacija je namijenjena korisnicima. Administratori koriste desktop aplikaciju.');
    }

    accessToken = login.accessToken;
    _refreshToken = login.refreshToken;
    currentUser = login.user;
    notifyListeners();
    return login.user;
  }

  /// Creates an account; the server assigns the User role. The user then signs in.
  Future<void> register(Map<String, dynamic> request) => _postAnonymous('Access/Register', request);

  /// Sends a reset code to the e-mail (the answer is the same whether the e-mail exists or not).
  Future<void> forgotPassword(String email) => _postAnonymous('Access/ForgotPassword', {'email': email.trim()});

  Future<void> resetPassword(Map<String, dynamic> request) => _postAnonymous('Access/ResetPassword', request);

  static Future<void> _postAnonymous(String path, Map<String, dynamic> body) async {
    final http.Response response;
    try {
      response = await http
          .post(BaseProvider.buildUri(path), headers: {'Content-Type': 'application/json'}, body: jsonEncode(body))
          .timeout(const Duration(seconds: 20));
    } catch (_) {
      throw const ApiClientException('Server nije dostupan. Provjerite internet vezu i adresu API_BASE_URL.');
    }
    if (response.statusCode >= 300) {
      throw ApiClientException(ApiErrorParser.messageFromBody(utf8.decode(response.bodyBytes)) ?? 'Zahtjev nije uspio.');
    }
  }

  /// Gets a new access token with the refresh token. Parallel 401s share one refresh call.
  static Future<bool> tryRefresh() {
    if (_refreshToken == null) {
      return Future.value(false);
    }

    return _refreshing ??= _refresh().whenComplete(() => _refreshing = null);
  }

  static Future<bool> _refresh() async {
    try {
      final response = await http.post(
        BaseProvider.buildUri('Access/Refresh'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'refreshToken': _refreshToken}),
      );
      if (response.statusCode >= 300) {
        return false;
      }

      final login = LoginResponse.fromJson(jsonDecode(utf8.decode(response.bodyBytes)) as Map<String, dynamic>);
      accessToken = login.accessToken;
      _refreshToken = login.refreshToken;
      currentUser = login.user;
      return true;
    } catch (_) {
      return false;
    }
  }

  Future<void> logout() async {
    try {
      if (accessToken != null) {
        await BaseProvider.sendJson('POST', 'Access/Logout', {'refreshToken': _refreshToken});
      }
    } catch (_) {
      // The local session is cleared anyway.
    }

    clear();
    notifyListeners();
  }

  static void clear() {
    accessToken = null;
    _refreshToken = null;
    currentUser = null;
  }

  void setCurrentUser(User user) {
    currentUser = user;
    notifyListeners();
  }
}
