import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../api_config.dart';

class LoyaltyProvider with ChangeNotifier {
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  bool _isLoading = false;
  bool get isLoading => _isLoading;

  String? _qrToken;
  String? get qrToken => _qrToken;

  int _expiresInSeconds = 0;
  int get expiresInSeconds => _expiresInSeconds;

  String? _errorMessage;
  String? get errorMessage => _errorMessage;

  String? _successMessage;
  String? get successMessage => _successMessage;

  int? _lastUpdatedBalance;
  int? get lastUpdatedBalance => _lastUpdatedBalance;

  Future<bool> fetchCustomerQrToken() async {
    _isLoading = true;
    _errorMessage = null;
    notifyListeners();

    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.get(
        Uri.parse('${ApiConfig.baseUrl}/Voucher/generate-qr'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      final data = jsonDecode(response.body);

      if (response.statusCode == 200) {
        _qrToken = data['qrToken'];
        _expiresInSeconds = data['expiresInSeconds'] ?? 120;
        _isLoading = false;
        notifyListeners();
        return true;
      } else {
        _errorMessage = data['message'] ?? 'تعذر توليد رمز الـ QR.';
      }
    } catch (e) {
      _errorMessage = 'عذراً، لا يوجد اتصال بالسيرفر.';
    }

    _isLoading = false;
    notifyListeners();
    return false;
  }

  Future<bool> submitScannedQr({required String scannedToken, required double amount}) async {
    _isLoading = true;
    _errorMessage = null;
    _successMessage = null;
    notifyListeners();

    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.post(
        Uri.parse('${ApiConfig.baseUrl}/Voucher/scan-qr'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'qrToken': scannedToken,
          'amount': amount,
        }),
      ).timeout(const Duration(seconds: 10));

      final data = jsonDecode(response.body);

      if (response.statusCode == 200) {
        _lastUpdatedBalance = data['newPointsBalance'];
        _successMessage =
            '${data['message']}\nالزبون: ${data['customerName']} (+${data['pointsAdded']} نقطة)\nالرصيد الجديد: $_lastUpdatedBalance نقطة | الأختام: ${data['currentStamps']}/5';
        _isLoading = false;
        notifyListeners();
        return true;
      } else {
        _errorMessage = data['message'] ?? 'فشلت عملية إضافة النقاط.';
      }
    } catch (e) {
      _errorMessage = 'عذراً، حدث خطأ في الاتصال بالشبكة.';
    }

    _isLoading = false;
    notifyListeners();
    return false;
  }

  // استبدال النقاط بسند خصم حسب الشريحة المختارة (1 أو 2 أو 3)
  Future<bool> redeemPoints(int tierId) async {
    _isLoading = true;
    _errorMessage = null;
    _successMessage = null;
    notifyListeners();

    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.post(
        Uri.parse('${ApiConfig.baseUrl}/Voucher/redeem-points'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({'tierId': tierId}),
      ).timeout(const Duration(seconds: 10));

      final data = jsonDecode(response.body);

      if (response.statusCode == 200) {
        _successMessage = data['message'];
        _isLoading = false;
        notifyListeners();
        return true;
      } else {
        _errorMessage = data['message'] ?? 'تعذر استبدال النقاط.';
      }
    } catch (e) {
      _errorMessage = 'عذراً، حدث خطأ في الاتصال بالسيرفر.';
    }

    _isLoading = false;
    notifyListeners();
    return false;
  }

  // إبطال/استخدام السند عند الكاشير
  Future<bool> useVoucher(int voucherId) async {
    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.post(
        Uri.parse('${ApiConfig.baseUrl}/Voucher/use-voucher/$voucherId'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  void clearMessages() {
    _errorMessage = null;
    _successMessage = null;
    notifyListeners();
  }
}