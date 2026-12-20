import 'dart:async';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'package:qr_flutter/qr_flutter.dart';
import '../providers/loyalty_provider.dart';

class CustomerQrScreen extends StatefulWidget {
  const CustomerQrScreen({super.key});

  @override
  State<CustomerQrScreen> createState() => _CustomerQrScreenState();
}

class _CustomerQrScreenState extends State<CustomerQrScreen> {
  Timer? _countdownTimer;
  int _remainingSeconds = 0;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      _generateNewQr();
    });
  }

  Future<void> _generateNewQr() async {
    _countdownTimer?.cancel();
    final provider = Provider.of<LoyaltyProvider>(context, listen: false);
    bool success = await provider.fetchCustomerQrToken();
    if (success && mounted) {
      setState(() => _remainingSeconds = provider.expiresInSeconds);
      _startTimer();
    }
  }

  void _startTimer() {
    _countdownTimer = Timer.periodic(const Duration(seconds: 1), (timer) {
      if (_remainingSeconds > 0) {
        setState(() => _remainingSeconds--);
      } else {
        timer.cancel();
      }
    });
  }

  @override
  void dispose() {
    _countdownTimer?.cancel();
    super.dispose();
  }

  String _formatTime(int seconds) {
    final mins = (seconds ~/ 60).toString().padLeft(2, '0');
    final secs = (seconds % 60).toString().padLeft(2, '0');
    return '$mins:$secs';
  }

  @override
  Widget build(BuildContext context) {
    final loyaltyProvider = Provider.of<LoyaltyProvider>(context);
    final bool isExpired = _remainingSeconds <= 0 && !loyaltyProvider.isLoading;

    return Scaffold(
      appBar: AppBar(
        title: const Text('بطاقة الولاء الرقمية - متجر رشدي'),
        centerTitle: true,
      ),
      body: Center(
        child: Padding(
          padding: const EdgeInsets.all(24.0),
          child: Card(
            elevation: 4,
            shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
            child: Padding(
              padding: const EdgeInsets.all(24.0),
              child: Column(
                mainAxisSize: MainAxisSize.min,
                children: [
                  const Text(
                    'أبرز هذا الرمز للكاشير لكسب النقاط',
                    style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 20),
                  if (loyaltyProvider.isLoading)
                    const SizedBox(
                      height: 220,
                      width: 220,
                      child: Center(child: CircularProgressIndicator()),
                    )
                  else if (loyaltyProvider.errorMessage != null)
                    Column(
                      children: [
                        const Icon(Icons.error_outline, color: Colors.red, size: 60),
                        const SizedBox(height: 10),
                        Text(
                          loyaltyProvider.errorMessage!,
                          textAlign: TextAlign.center,
                          style: const TextStyle(color: Colors.red),
                        ),
                      ],
                    )
                  else if (loyaltyProvider.qrToken != null)
                    Stack(
                      alignment: Alignment.center,
                      children: [
                        Opacity(
                          opacity: isExpired ? 0.15 : 1.0,
                          child: QrImageView(
                            data: loyaltyProvider.qrToken!,
                            version: QrVersions.auto,
                            size: 220.0,
                          ),
                        ),
                        if (isExpired)
                          const Column(
                            children: [
                              Icon(Icons.lock_clock, color: Colors.red, size: 48),
                              SizedBox(height: 8),
                              Text(
                                'انتهت صلاحية الرمز',
                                style: TextStyle(fontWeight: FontWeight.bold, color: Colors.red, fontSize: 16),
                              ),
                            ],
                          ),
                      ],
                    ),
                  const SizedBox(height: 20),
                  if (!loyaltyProvider.isLoading && loyaltyProvider.qrToken != null)
                    Text(
                      isExpired ? 'يرجى تحديث الرمز' : 'صالح لمدة: ${_formatTime(_remainingSeconds)}',
                      style: TextStyle(
                        fontSize: 16,
                        fontWeight: FontWeight.bold,
                        color: _remainingSeconds <= 20 ? Colors.red : Colors.blue.shade800,
                      ),
                    ),
                  const SizedBox(height: 20),
                  SizedBox(
                    width: double.infinity,
                    height: 48,
                    child: ElevatedButton.icon(
                      onPressed: loyaltyProvider.isLoading ? null : _generateNewQr,
                      icon: const Icon(Icons.refresh),
                      label: const Text('توليد رمز جديد'),
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}