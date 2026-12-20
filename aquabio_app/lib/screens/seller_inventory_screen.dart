import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../api_config.dart';

class SellerInventoryScreen extends StatefulWidget {
  const SellerInventoryScreen({super.key});

  @override
  State<SellerInventoryScreen> createState() => _SellerInventoryScreenState();
}

class _SellerInventoryScreenState extends State<SellerInventoryScreen> {
  final FlutterSecureStorage _storage = const FlutterSecureStorage();
  List<dynamic> _items = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _fetchInventory();
  }

  Future<void> _fetchInventory() async {
    setState(() => _isLoading = true);
    try {
      final token = await _storage.read(key: 'jwt_token');
      final res = await http.get(
        Uri.parse('${ApiConfig.baseUrl}/Inventory'),
        headers: {'Authorization': 'Bearer $token'},
      );
      if (res.statusCode == 200 && mounted) {
        setState(() => _items = jsonDecode(res.body));
      }
    } catch (_) {}
    if (mounted) setState(() => _isLoading = false);
  }

  Future<void> _showEditDialog(Map<String, dynamic> item) async {
    final qtyCtrl = TextEditingController(text: '${item['stockQuantity']}');
    final priceCtrl = TextEditingController(text: '${item['unitPrice']}');

    final saved = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: Text('تحديث: ${item['itemName']}'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(
              controller: qtyCtrl,
              keyboardType: TextInputType.number,
              decoration: const InputDecoration(labelText: 'الكمية المتوفرة', border: OutlineInputBorder()),
            ),
            const SizedBox(height: 12),
            TextField(
              controller: priceCtrl,
              keyboardType: const TextInputType.numberWithOptions(decimal: true),
              decoration: const InputDecoration(labelText: 'السعر الفردي (د.أ)', border: OutlineInputBorder()),
            ),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('إلغاء')),
          ElevatedButton(
            onPressed: () async {
              final token = await _storage.read(key: 'jwt_token');
              final res = await http.put(
                Uri.parse('${ApiConfig.baseUrl}/Inventory/${item['itemId']}'),
                headers: {
                  'Content-Type': 'application/json',
                  'Authorization': 'Bearer $token',
                },
                body: jsonEncode({
                  'stockQuantity': int.tryParse(qtyCtrl.text) ?? 0,
                  'unitPrice': double.tryParse(priceCtrl.text) ?? 0.0,
                }),
              );
              if (ctx.mounted) Navigator.pop(ctx, res.statusCode == 200);
            },
            child: const Text('حفظ'),
          ),
        ],
      ),
    );

    if (saved == true) {
      await _fetchInventory();
    }
  }

  Future<void> _showAddItemDialog() async {
    final nameCtrl = TextEditingController();
    final qtyCtrl = TextEditingController(text: '10');
    final priceCtrl = TextEditingController(text: '2.50');
    String selectedCategory = 'MEDICINE';

    final categories = {
      'MEDICINE': 'أدوية وعلاجات',
      'FOOD': 'أعلاف وأغذية',
      'EQUIPMENT': 'معدات وسخانات وفلاتر',
      'PLANTS': 'نباتات مائية',
      'FISH': 'أسماك زينة',
    };

    final added = await showDialog<bool>(
      context: context,
      builder: (ctx) => StatefulBuilder(
        builder: (context, setModalState) => AlertDialog(
          title: const Text('إضافة صنف جديد للمخزون'),
          content: SingleChildScrollView(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                TextField(
                  controller: nameCtrl,
                  decoration: const InputDecoration(labelText: 'اسم الصنف', border: OutlineInputBorder()),
                ),
                const SizedBox(height: 12),
                DropdownButtonFormField<String>(
                  initialValue: selectedCategory,
                  decoration: const InputDecoration(labelText: 'الفئة', border: OutlineInputBorder()),
                  items: categories.entries
                      .map((e) => DropdownMenuItem(value: e.key, child: Text(e.value)))
                      .toList(),
                  onChanged: (val) => setModalState(() => selectedCategory = val!),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: qtyCtrl,
                  keyboardType: TextInputType.number,
                  decoration: const InputDecoration(labelText: 'الكمية الابتدائية', border: OutlineInputBorder()),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: priceCtrl,
                  keyboardType: const TextInputType.numberWithOptions(decimal: true),
                  decoration: const InputDecoration(labelText: 'سعر البيع (د.أ)', border: OutlineInputBorder()),
                ),
              ],
            ),
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('إلغاء')),
            ElevatedButton(
              onPressed: () async {
                if (nameCtrl.text.trim().isEmpty) return;
                final token = await _storage.read(key: 'jwt_token');
                final res = await http.post(
                  Uri.parse('${ApiConfig.baseUrl}/Inventory'),
                  headers: {
                    'Content-Type': 'application/json',
                    'Authorization': 'Bearer $token',
                  },
                  body: jsonEncode({
                    'itemName': nameCtrl.text.trim(),
                    'category': selectedCategory,
                    'stockQuantity': int.tryParse(qtyCtrl.text) ?? 0,
                    'unitPrice': double.tryParse(priceCtrl.text) ?? 0.0,
                  }),
                );
                if (ctx.mounted) Navigator.pop(ctx, res.statusCode == 200);
              },
              child: const Text('إضافة'),
            ),
          ],
        ),
      ),
    );

    if (added == true) {
      await _fetchInventory();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('إدارة مخزون متجر رشدي'),
        centerTitle: true,
      ),
      body: _isLoading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _fetchInventory,
              child: ListView.builder(
                padding: const EdgeInsets.all(12),
                itemCount: _items.length,
                itemBuilder: (context, index) {
                  final item = _items[index];
                  final int qty = item['stockQuantity'] ?? 0;
                  return Card(
                    child: ListTile(
                      leading: CircleAvatar(
                        backgroundColor: qty > 0 ? Colors.teal.shade50 : Colors.red.shade50,
                        child: Text(
                          '$qty',
                          style: TextStyle(
                            color: qty > 0 ? Colors.teal.shade800 : Colors.red,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                      ),
                      title: Text(item['itemName'], style: const TextStyle(fontWeight: FontWeight.bold)),
                      subtitle: Text('الفئة: ${item['category']} | السعر: ${item['unitPrice']} د.أ'),
                      trailing: IconButton(
                        icon: const Icon(Icons.edit, color: Colors.blue),
                        onPressed: () => _showEditDialog(item),
                      ),
                    ),
                  );
                },
              ),
            ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: _showAddItemDialog,
        icon: const Icon(Icons.add),
        label: const Text('صنف جديد'),
      ),
    );
  }
}