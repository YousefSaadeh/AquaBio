import 'dart:convert';
import 'dart:io' show Platform;
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:firebase_messaging/firebase_messaging.dart';
import 'package:flutter/foundation.dart';

class AuthService {
  String get baseUrl {
    if (kIsWeb) return 'http://localhost:5172/api'; 
    if (Platform.isAndroid) return 'http://10.0.2.2:5172/api'; 
    return 'https://localhost:7216/api'; 
  }

  final _storage = const FlutterSecureStorage();

  Future<bool> login(String phoneNumber, String password) async {
    try {
      // 1. استخراج الـ FCM Token الخاص بهذا الجهاز
      String? fcmToken;
      try {
        // طلب الصلاحية من الزبون أولاً (إجباري في Android 13+ و Web و iOS)
        NotificationSettings settings = await FirebaseMessaging.instance.requestPermission(
          alert: true,
          badge: true,
          sound: true,
        );

        if (settings.authorizationStatus == AuthorizationStatus.authorized) {
          // جلب التوكن فقط إذا وافق الزبون
          fcmToken = await FirebaseMessaging.instance.getToken();
          debugPrint('FCM Token: $fcmToken'); 
        } else {
          debugPrint('الزبون رفض صلاحية الإشعارات.');
        }
      } catch (e) {
        debugPrint('فشل في جلب FCM Token: $e');
      }

      // 2. إرسال التوكن مع رقم الهاتف وكلمة المرور للـ API
      final response = await http.post(
        Uri.parse('$baseUrl/Auth/login'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'phoneNumber': phoneNumber,
          'password': password,
          'fcmToken': fcmToken, // الحقل الجديد الذي برمجناه في الباك إند
        }),
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        await _storage.write(key: 'jwt_token', value: data['token']);
        return true;
      }
      return false;
    } catch (e) {
      debugPrint('Network Exception: $e');
      return false;
    }
  }

  Future<String?> getToken() async {
    return await _storage.read(key: 'jwt_token');
  }

  Future<void> logout() async {
    await _storage.delete(key: 'jwt_token');
  }
}