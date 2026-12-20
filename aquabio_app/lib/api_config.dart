import 'dart:io' show Platform;
import 'package:flutter/foundation.dart' show kIsWeb;

class ApiConfig {
  static String get baseUrl {
    if (kIsWeb) return 'http://localhost:5172/api'; 
    if (Platform.isAndroid) return 'http://10.0.2.2:5172/api'; 
    return 'https://localhost:7216/api'; 
  }
}