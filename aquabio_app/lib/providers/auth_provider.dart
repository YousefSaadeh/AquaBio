import 'package:flutter/material.dart';
import '../services/auth_service.dart';

class AuthProvider with ChangeNotifier {
  final AuthService _authService = AuthService();
  
  bool _isLoading = false;
  bool get isLoading => _isLoading;

  Future<bool> login(String phone, String password) async {
    _isLoading = true;
    notifyListeners(); // إشعار واجهة المستخدم لإظهار مؤشر التحميل

    bool success = await _authService.login(phone, password);

    _isLoading = false;
    notifyListeners(); // إشعار واجهة المستخدم لإخفاء مؤشر التحميل
    
    return success;
  }
}