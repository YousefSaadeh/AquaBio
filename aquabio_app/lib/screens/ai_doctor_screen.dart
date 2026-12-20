import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'dart:convert';
import 'dart:io' show Platform;
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:image_picker/image_picker.dart';

class AiDoctorScreen extends StatefulWidget {
  const AiDoctorScreen({super.key});

  @override
  State<AiDoctorScreen> createState() => _AiDoctorScreenState();
}

class _AiDoctorScreenState extends State<AiDoctorScreen> {
  final TextEditingController _messageController = TextEditingController();
  
  List _chatHistory = []; 
  
  bool _isLoading = false;
  final storage = const FlutterSecureStorage();
  
  String? _base64Image;
  final ImagePicker _picker = ImagePicker();

  String get baseUrl {
    if (kIsWeb) return 'http://localhost:5172/api';
    if (Platform.isAndroid) return 'http://10.0.2.2:5172/api';
    return 'https://localhost:7216/api';
  }

  Future<void> _pickImage() async {
    final XFile? image = await _picker.pickImage(source: ImageSource.gallery, imageQuality: 60);
    if (image != null) {
      final bytes = await image.readAsBytes();
      if (!mounted) return;
      setState(() {
        _base64Image = base64Encode(bytes);
      });
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('تم إرفاق الصورة بنجاح 📸')));
    }
  }

  Future<void> _sendMessage() async {
    final text = _messageController.text.trim();
    if (text.isEmpty && _base64Image == null) return;

    setState(() {
      _chatHistory.add({'sender': 'user', 'message': text, 'hasImage': _base64Image != null});
      _isLoading = true;
    });

    _messageController.clear();
    final imageToSend = _base64Image;
    setState(() => _base64Image = null);

    try {
      final token = await storage.read(key: 'jwt_token');
      final response = await http.post(
        Uri.parse('$baseUrl/AiDoctor/ask'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'message': text.isEmpty ? "قم بتحليل هذه الصورة" : text,
          'base64Image': imageToSend
        }),
      );

      if (!mounted) return;

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _chatHistory.add({'sender': 'ai', 'message': data['answer']});
        });
      } else {
        final errorData = jsonDecode(response.body);
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('خطأ سيرفر: ${errorData['message']}')));
        setState(() {
          _chatHistory.add({'sender': 'ai', 'message': 'عذراً، حدث خطأ في النظام.'});
        });
      }
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _chatHistory.add({'sender': 'ai', 'message': 'عذراً، لا يوجد اتصال بالإنترنت.'});
      });
    } finally {
      if (mounted) {
        setState(() {
          _isLoading = false;
        });
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Column(
        children: [
          Expanded(
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: _chatHistory.length,
              itemBuilder: (context, index) {
                final chat = _chatHistory[index];
                final isUser = chat['sender'] == 'user';
                return Align(
                  alignment: isUser ? Alignment.centerRight : Alignment.centerLeft,
                  child: Container(
                    margin: const EdgeInsets.only(bottom: 12),
                    padding: const EdgeInsets.all(12),
                    decoration: BoxDecoration(
                      color: isUser ? Colors.blue.shade100 : Colors.grey.shade200,
                      borderRadius: BorderRadius.circular(15),
                    ),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        if (chat['hasImage'] == true) 
                          const Padding(
                            padding: EdgeInsets.only(bottom: 8.0),
                            child: Row(mainAxisSize: MainAxisSize.min, children: [Icon(Icons.image, size: 16), SizedBox(width: 4), Text('صورة مرفقة', style: TextStyle(fontSize: 12, color: Colors.blue))]),
                          ),
                        Text(chat['message'] ?? '', style: const TextStyle(fontSize: 15)),
                      ],
                    ),
                  ),
                );
              },
            ),
          ),
          if (_isLoading) const Padding(padding: EdgeInsets.all(8.0), child: CircularProgressIndicator()),
          if (_base64Image != null)
            Container(
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
              color: Colors.blue.shade50,
              child: Row(
                children: [
                  const Icon(Icons.image, color: Colors.blue),
                  const SizedBox(width: 10),
                  const Expanded(child: Text('صورة جاهزة للإرسال', style: TextStyle(color: Colors.blue))),
                  IconButton(icon: const Icon(Icons.close, color: Colors.red), onPressed: () => setState(() => _base64Image = null)),
                ],
              ),
            ),
          Padding(
            padding: const EdgeInsets.all(12.0),
            child: Row(
              children: [
                IconButton(
                  icon: const Icon(Icons.add_a_photo, color: Colors.blue),
                  onPressed: _pickImage,
                ),
                Expanded(
                  child: TextField(
                    controller: _messageController,
                    decoration: InputDecoration(
                      hintText: 'اسأل عن التوافق أو أرسل صورة...',
                      border: OutlineInputBorder(borderRadius: BorderRadius.circular(20)),
                      contentPadding: const EdgeInsets.symmetric(horizontal: 16),
                    ),
                  ),
                ),
                const SizedBox(width: 8),
                CircleAvatar(
                  backgroundColor: Colors.blue,
                  child: IconButton(
                    icon: const Icon(Icons.send, color: Colors.white),
                    onPressed: _sendMessage,
                  ),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}