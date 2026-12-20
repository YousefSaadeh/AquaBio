import 'package:flutter/material.dart';
import 'package:mobile_scanner/mobile_scanner.dart';
import 'package:provider/provider.dart';
import '../providers/loyalty_provider.dart';

class SellerScannerScreen extends StatefulWidget {
  const SellerScannerScreen({super.key});

  @override
  State<SellerScannerScreen> createState() => _SellerScannerScreenState();
}

class _SellerScannerScreenState extends State<SellerScannerScreen> {
  final MobileScannerController _scannerController = MobileScannerController(
    detectionSpeed: DetectionSpeed.noDuplicates,
  );
  final TextEditingController _amountController = TextEditingController();
  final GlobalKey<FormState> _formKey = GlobalKey<FormState>();

  String? _scannedToken;

  @override
  void dispose() {
    _scannerController.dispose();
    _amountController.dispose();
    super.dispose();
  }

  void _onDetect(BarcodeCapture capture) {
    if (_scannedToken != null) return;
    final List<Barcode> barcodes = capture.barcodes;
    if (barcodes.isNotEmpty && barcodes.first.rawValue != null) {
      setState(() {
        _scannedToken = barcodes.first.rawValue;
      });
      _scannerController.stop();
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('تم التقاط رمز الزبون بنجاح ✅'), backgroundColor: Colors.green),
      );
    }
  }

  void _resetScanner() {
    Provider.of<LoyaltyProvider>(context, listen: false).clearMessages();
    setState(() {
      _scannedToken = null;
    });
    _scannerController.start();
  }

  Future<void> _submitPoints() async {
    if (!_formKey.currentState!.validate()) return;
    if (_scannedToken == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('يرجى مسح رمز الـ QR الخاص بالزبون أولاً'), backgroundColor: Colors.orange),
      );
      return;
    }

    final amount = double.parse(_amountController.text.trim());
    final provider = Provider.of<LoyaltyProvider>(context, listen: false);

    bool success = await provider.submitScannedQr(
      scannedToken: _scannedToken!,
      amount: amount,
    );

    if (!mounted) return;

    if (success) {
      _amountController.clear();
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('تمت إضافة النقاط بنجاح!'), backgroundColor: Colors.green),
      );
    } else if (provider.errorMessage != null) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(provider.errorMessage!), backgroundColor: Colors.red),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final loyaltyProvider = Provider.of<LoyaltyProvider>(context);

    return Scaffold(
      appBar: AppBar(
        title: const Text('نقطة بيع الكاشير - إضافة النقاط'),
        centerTitle: true,
        actions: [
          IconButton(
            icon: const Icon(Icons.qr_code_scanner),
            tooltip: 'إعادة فتح الكاميرا',
            onPressed: _resetScanner,
          ),
        ],
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16.0),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              // 1. نافذة الكاميرا ومسح الـ QR
              Container(
                height: 260,
                clipBehavior: Clip.antiAlias,
                decoration: BoxDecoration(
                  borderRadius: BorderRadius.circular(16),
                  border: Border.all(
                    color: _scannedToken != null ? Colors.green : Colors.blue,
                    width: 3,
                  ),
                ),
                child: _scannedToken == null
                    ? MobileScanner(
                        controller: _scannerController,
                        onDetect: _onDetect,
                      )
                    : Container(
                        color: Colors.green.shade50,
                        child: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            const Icon(Icons.check_circle, color: Colors.green, size: 64),
                            const SizedBox(height: 12),
                            const Text(
                              'تم قراءة رمز الزبون بنجاح',
                              style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold, color: Colors.green),
                            ),
                            const SizedBox(height: 12),
                            OutlinedButton.icon(
                              onPressed: _resetScanner,
                              icon: const Icon(Icons.refresh),
                              label: const Text('مسح رمز زبون آخر'),
                            ),
                          ],
                        ),
                      ),
              ),
              const SizedBox(height: 20),

              // 2. حقل إدخال قيمة الفاتورة
              TextFormField(
                controller: _amountController,
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                decoration: const InputDecoration(
                  labelText: 'قيمة الفاتورة (د.أ)',
                  hintText: 'مثال: 15.50',
                  prefixIcon: Icon(Icons.receipt_long),
                  suffixText: 'دينار',
                  border: OutlineInputBorder(),
                ),
                validator: (value) {
                  if (value == null || value.trim().isEmpty) {
                    return 'يرجى إدخال قيمة الفاتورة';
                  }
                  final parsed = double.tryParse(value.trim());
                  if (parsed == null || parsed < 1.0) {
                    return 'يرجى إدخال قيمة صحيحة (1 دينار فأكثر)';
                  }
                  return null;
                },
              ),
              const SizedBox(height: 20),

              // 3. زر الإرسال
              SizedBox(
                height: 52,
                child: ElevatedButton.icon(
                  style: ElevatedButton.styleFrom(
                    backgroundColor: Colors.blue,
                    foregroundColor: Colors.white,
                  ),
                  onPressed: loyaltyProvider.isLoading ? null : _submitPoints,
                  icon: loyaltyProvider.isLoading
                      ? const SizedBox.shrink()
                      : const Icon(Icons.send),
                  label: loyaltyProvider.isLoading
                      ? const CircularProgressIndicator(color: Colors.white)
                      : const Text('تأكيد الفاتورة وإضافة النقاط', style: TextStyle(fontSize: 17, fontWeight: FontWeight.bold)),
                ),
              ),
              const SizedBox(height: 20),

              // 4. بطاقة النتيجة
              if (loyaltyProvider.successMessage != null)
                Card(
                  color: Colors.green.shade50,
                  child: Padding(
                    padding: const EdgeInsets.all(16.0),
                    child: Text(
                      loyaltyProvider.successMessage!,
                      style: TextStyle(color: Colors.green.shade900, fontWeight: FontWeight.bold, fontSize: 15),
                    ),
                  ),
                ),
              if (loyaltyProvider.errorMessage != null)
                Card(
                  color: Colors.red.shade50,
                  child: Padding(
                    padding: const EdgeInsets.all(16.0),
                    child: Text(
                      loyaltyProvider.errorMessage!,
                      style: TextStyle(color: Colors.red.shade900, fontWeight: FontWeight.bold, fontSize: 15),
                    ),
                  ),
                ),
            ],
          ),
        ),
      ),
    );
  }
}