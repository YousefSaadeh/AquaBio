import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../api_config.dart';

class TanksScreen extends StatefulWidget {
  final String phoneNumber;
  const TanksScreen({super.key, required this.phoneNumber});

  @override
  State<TanksScreen> createState() => _TanksScreenState();
}

class _TanksScreenState extends State<TanksScreen> {
  List<dynamic> _tanks = [];
  List<dynamic> _fishCatalog = [];
  bool _isLoading = true;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  Future<void> _completeMaintenance(int logId, String alertMessage) async {
    // 1. عرض نافذة تأكيد لمنع الضغط بالخطأ
    final bool? confirm = await showDialog<bool>(
      context: context,
      builder: (BuildContext context) {
        return AlertDialog(
          title: const Text('تأكيد الصيانة'),
          content: Text('هل قمت فعلياً بإنجاز المهمة:\n"$alertMessage"؟\n\nتنبيه: لا يمكن التراجع عن هذا الإجراء وسيتم جدولة الموعد القادم.'),
          actions: <Widget>[
            TextButton(
              onPressed: () => Navigator.of(context).pop(false),
              child: const Text('إلغاء'),
            ),
            ElevatedButton(
              style: ElevatedButton.styleFrom(
                backgroundColor: Colors.blue,
                foregroundColor: Colors.white,
              ),
              onPressed: () => Navigator.of(context).pop(true),
              child: const Text('نعم، أنجزتها'),
            ),
          ],
        );
      },
    );

    // إذا ضغط إلغاء أو أغلق النافذة
    if (confirm != true || !mounted) return;

    // 2. إرسال الطلب للسيرفر
    final token = await _storage.read(key: 'jwt_token');
    final res = await http.post(
      Uri.parse('${ApiConfig.baseUrl}/Maintenance/$logId/complete'),
      headers: {'Authorization': 'Bearer $token'},
    );

    if (mounted) {
      final data = jsonDecode(res.body);
      if (res.statusCode == 200) {
        // نجاح (اللون الأخضر)
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text(data['message'] ?? 'تم توثيق الصيانة بنجاح'),
            backgroundColor: Colors.green,
            duration: const Duration(seconds: 4),
          ),
        );
        await _fetchTanks();
      } else {
        // رفض من السيرفر (بسبب الإنجاز المبكر أو خطأ آخر - اللون البرتقالي)
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text(data['message'] ?? 'تعذر إنجاز الصيانة'),
            backgroundColor: Colors.deepOrange,
            duration: const Duration(seconds: 3),
          ),
        );
      }
    }
  }

  @override
  void initState() {
    super.initState();
    _loadAllData();
  }

  Future<void> _loadAllData() async {
    setState(() => _isLoading = true);
    await Future.wait([_fetchTanks(), _fetchFishCatalog()]);
    if (mounted) setState(() => _isLoading = false);
  }

  Future<void> _fetchTanks() async {
    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.get(
        Uri.parse('${ApiConfig.baseUrl}/Tanks/MyTanks'),
        headers: {'Authorization': 'Bearer $token'},
      );
      if (response.statusCode == 200 && mounted) {
        setState(() => _tanks = jsonDecode(response.body));
      }
    } catch (_) {}
  }

  Future<void> _fetchFishCatalog() async {
    try {
      final token = await _storage.read(key: 'jwt_token');
      final response = await http.get(
        Uri.parse('${ApiConfig.baseUrl}/Fish'),
        headers: {'Authorization': 'Bearer $token'},
      );
      if (response.statusCode == 200 && mounted) {
        setState(() => _fishCatalog = jsonDecode(response.body));
      }
    } catch (_) {}
  }

  Future<void> _deleteTank(int tankId) async {
    final token = await _storage.read(key: 'jwt_token');
    final res = await http.delete(
      Uri.parse('${ApiConfig.baseUrl}/Tanks/$tankId'),
      headers: {'Authorization': 'Bearer $token'},
    );
    if (res.statusCode == 200) {
      await _fetchTanks();
    }
  }

  Future<void> _removeStock(int stockId) async {
    final token = await _storage.read(key: 'jwt_token');
    final res = await http.delete(
      Uri.parse('${ApiConfig.baseUrl}/Stock/$stockId'),
      headers: {'Authorization': 'Bearer $token'},
    );
    if (res.statusCode == 200) {
      await _fetchTanks();
    }
  }

  // نافذة إضافة حوض جديد عبر الأبعاد (تستدعي SP_CREATE_TANK)
  void _showAddTankSheet() {
    final nameController = TextEditingController();
    final lengthController = TextEditingController();
    final widthController = TextEditingController();
    final heightController = TextEditingController();
    String selectedWaterType = 'مياه عذبة';
    bool isSubmitting = false;
    String? errorMsg;

    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (sheetCtx) {
        return StatefulBuilder(
          builder: (context, setModalState) {
            return Padding(
              padding: EdgeInsets.only(
                bottom: MediaQuery.of(context).viewInsets.bottom,
                left: 16,
                right: 16,
                top: 20,
              ),
              child: SingleChildScrollView(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    const Text(
                      'إضافة حوض جديد وجدولة الصيانة',
                      textAlign: TextAlign.center,
                      style: TextStyle(fontSize: 19, fontWeight: FontWeight.bold),
                    ),
                    const SizedBox(height: 16),
                    TextField(
                      controller: nameController,
                      decoration: const InputDecoration(
                        labelText: 'اسم الحوض (مثال: حوض الصالة)',
                        border: OutlineInputBorder(),
                      ),
                    ),
                    const SizedBox(height: 12),
                    DropdownButtonFormField<String>(
                      initialValue: selectedWaterType,
                      decoration: const InputDecoration(labelText: 'نوع المياه', border: OutlineInputBorder()),
                      items: ['مياه عذبة', 'مياه مالحة']
                          .map((type) => DropdownMenuItem(value: type, child: Text(type)))
                          .toList(),
                      onChanged: (val) => selectedWaterType = val!,
                    ),
                    const SizedBox(height: 12),
                    Row(
                      children: [
                        Expanded(
                          child: TextField(
                            controller: lengthController,
                            keyboardType: TextInputType.number,
                            decoration: const InputDecoration(labelText: 'الطول (سم)', border: OutlineInputBorder()),
                          ),
                        ),
                        const SizedBox(width: 8),
                        Expanded(
                          child: TextField(
                            controller: widthController,
                            keyboardType: TextInputType.number,
                            decoration: const InputDecoration(labelText: 'العرض (سم)', border: OutlineInputBorder()),
                          ),
                        ),
                        const SizedBox(width: 8),
                        Expanded(
                          child: TextField(
                            controller: heightController,
                            keyboardType: TextInputType.number,
                            decoration: const InputDecoration(labelText: 'الارتفاع (سم)', border: OutlineInputBorder()),
                          ),
                        ),
                      ],
                    ),
                    if (errorMsg != null) ...[
                      const SizedBox(height: 10),
                      Text(errorMsg!, style: const TextStyle(color: Colors.red, fontWeight: FontWeight.bold)),
                    ],
                    const SizedBox(height: 18),
                    ElevatedButton(
                      style: ElevatedButton.styleFrom(minimumSize: const Size(double.infinity, 48)),
                      onPressed: isSubmitting
                          ? null
                          : () async {
                              final name = nameController.text.trim();
                              final len = double.tryParse(lengthController.text) ?? 0;
                              final wid = double.tryParse(widthController.text) ?? 0;
                              final hei = double.tryParse(heightController.text) ?? 0;

                              if (name.isEmpty) {
                                setModalState(() => errorMsg = 'يرجى إدخال اسم الحوض');
                                return;
                              }
                              if (len < 10 || wid < 10 || hei < 10 || len > 300 || wid > 300 || hei > 300) {
                                setModalState(() => errorMsg = 'يجب أن تكون كل الأبعاد بين 10 سم و 300 سم');
                                return;
                              }

                              setModalState(() {
                                isSubmitting = true;
                                errorMsg = null;
                              });

                              final token = await _storage.read(key: 'jwt_token');
                              final res = await http.post(
                                Uri.parse('${ApiConfig.baseUrl}/Tanks'),
                                headers: {
                                  'Content-Type': 'application/json',
                                  'Authorization': 'Bearer $token',
                                },
                                body: jsonEncode({
                                  'tankName': name,
                                  'lengthCm': len,
                                  'widthCm': wid,
                                  'heightCm': hei,
                                  'waterType': selectedWaterType,
                                }),
                              );

                              if (res.statusCode == 200) {
                                if (sheetCtx.mounted) Navigator.pop(sheetCtx);
                                await _fetchTanks();
                              } else {
                                final data = jsonDecode(res.body);
                                setModalState(() {
                                  isSubmitting = false;
                                  errorMsg = data['error'] ?? 'فشل حفظ الحوض';
                                });
                              }
                            },
                      child: isSubmitting
                          ? const CircularProgressIndicator()
                          : const Text('حساب السعة وحفظ الحوض'),
                    ),
                    const SizedBox(height: 20),
                  ],
                ),
              ),
            );
          },
        );
      },
    );
  }

  // نافذة فحص التوافق الحيوي وإضافة الأسماك للحوض المختار
  void _showEvaluateFishSheet(Map<String, dynamic> tank) {
    if (_fishCatalog.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('كتالوج الأسماك فارغ حالياً في قاعدة البيانات.')),
      );
      return;
    }

    int selectedSpeciesId = _fishCatalog.first['speciesId'];
    final qtyController = TextEditingController(text: '1');
    String? evalMessage;
    bool isCompatible = true;
    bool isProcessing = false;

    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (sheetCtx) {
        return StatefulBuilder(
          builder: (context, setModalState) {
            Future<void> runEvaluation(bool simulateOnly) async {
              setModalState(() {
                isProcessing = true;
                evalMessage = null;
              });

              try {
                final token = await _storage.read(key: 'jwt_token');
                final res = await http.post(
                  Uri.parse('${ApiConfig.baseUrl}/Evaluate'),
                  headers: {
                    'Content-Type': 'application/json',
                    'Authorization': 'Bearer $token',
                  },
                  body: jsonEncode({
                    'tankId': tank['tankId'],
                    'speciesId': selectedSpeciesId,
                    'quantity': int.tryParse(qtyController.text) ?? 1,
                    'simulateOnly': simulateOnly,
                  }),
                );

                final data = jsonDecode(res.body);
                final bool successStatus = res.statusCode == 200 && (data['isCompatible'] == true);

                setModalState(() {
                  isCompatible = successStatus;
                  evalMessage = data['message'] ?? 'حدث خطأ غير متوقع';
                  isProcessing = false;
                });

                if (!simulateOnly && successStatus) {
                  await _fetchTanks();
                  if (sheetCtx.mounted) Navigator.pop(sheetCtx);
                }
              } catch (e) {
                setModalState(() {
                  isCompatible = false;
                  evalMessage = 'تعذر الاتصال بالسيرفر.';
                  isProcessing = false;
                });
              }
            }

            return Padding(
              padding: EdgeInsets.only(
                bottom: MediaQuery.of(context).viewInsets.bottom,
                left: 16,
                right: 16,
                top: 20,
              ),
              child: SingleChildScrollView(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    Text(
                      'فحص توافق وإضافة سمك: ${tank['tankName']}',
                      textAlign: TextAlign.center,
                      style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                    ),
                    const SizedBox(height: 16),
                    DropdownButtonFormField<int>(
                      initialValue: selectedSpeciesId,
                      isExpanded: true,
                      decoration: const InputDecoration(labelText: 'اختر الفصيلة من متجر رشدي', border: OutlineInputBorder()),
                      items: _fishCatalog.map<DropdownMenuItem<int>>((fish) {
                        return DropdownMenuItem<int>(
                          value: fish['speciesId'],
                          child: Text(
                            '${fish['commonName']} (${fish['litersPerFish']} لتر | السعر: ${fish['unitPrice']} د.أ)',
                            overflow: TextOverflow.ellipsis,
                          ),
                        );
                      }).toList(),
                      onChanged: (val) => setModalState(() => selectedSpeciesId = val!),
                    ),
                    const SizedBox(height: 12),
                    TextField(
                      controller: qtyController,
                      keyboardType: TextInputType.number,
                      decoration: const InputDecoration(labelText: 'العدد المطلوب', border: OutlineInputBorder()),
                    ),
                    const SizedBox(height: 16),
                    if (isProcessing)
                      const Center(child: CircularProgressIndicator())
                    else
                      Row(
                        children: [
                          Expanded(
                            child: OutlinedButton.icon(
                              onPressed: () => runEvaluation(true),
                              icon: const Icon(Icons.science),
                              label: const Text('محاكاة التوافق'),
                            ),
                          ),
                          const SizedBox(width: 10),
                          Expanded(
                            child: ElevatedButton.icon(
                              style: ElevatedButton.styleFrom(backgroundColor: Colors.teal, foregroundColor: Colors.white),
                              onPressed: () => runEvaluation(false),
                              icon: const Icon(Icons.add_task),
                              label: const Text('تأكيد وإضافة'),
                            ),
                          ),
                        ],
                      ),
                    if (evalMessage != null) ...[
                      const SizedBox(height: 14),
                      Card(
                        color: isCompatible ? Colors.green.shade50 : Colors.red.shade50,
                        child: Padding(
                          padding: const EdgeInsets.all(12.0),
                          child: Text(
                            evalMessage!,
                            style: TextStyle(
                              color: isCompatible ? Colors.green.shade900 : Colors.red.shade900,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ),
                      ),
                    ],
                    const SizedBox(height: 20),
                  ],
                ),
              ),
            );
          },
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: _isLoading
          ? const Center(child: CircularProgressIndicator())
          : _tanks.isEmpty
              ? const Center(child: Text('لا يوجد أحواض مسجلة. أضف حوضك الأول وابدأ بفحص التوافق الحيوي!'))
              : RefreshIndicator(
                  onRefresh: _loadAllData,
                  child: ListView.builder(
                    padding: const EdgeInsets.all(16),
                    itemCount: _tanks.length,
                    itemBuilder: (context, index) {
                      final tank = _tanks[index];
                      final double volume = (tank['volumeLiters'] as num).toDouble();
                      final double currentLoad = (tank['currentLoadLiters'] as num).toDouble();
                      final double loadRatio = volume > 0 ? (currentLoad / volume).clamp(0.0, 1.0) : 0.0;
                      final List<dynamic> stockedFish = tank['stockedFish'] ?? [];
                      final String? alert = tank['weatherAlert'];

                      return Card(
                        elevation: 3,
                        margin: const EdgeInsets.only(bottom: 14),
                        clipBehavior: Clip.antiAlias,
                        child: Column(
                          children: [
                            if (alert != null && alert.isNotEmpty)
                              Container(
                                width: double.infinity,
                                color: Colors.red.shade100,
                                padding: const EdgeInsets.symmetric(vertical: 8, horizontal: 12),
                                child: Row(
                                  children: [
                                    const Icon(Icons.warning_amber_rounded, color: Colors.red),
                                    const SizedBox(width: 8),
                                    Expanded(
                                      child: Text(
                                        alert,
                                        style: const TextStyle(color: Colors.red, fontWeight: FontWeight.bold, fontSize: 13),
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                            ExpansionTile(
                              initiallyExpanded: index == 0,
                              leading: Icon(
                                tank['waterType'] == 'مياه مالحة' ? Icons.waves : Icons.water_drop,
                                color: Colors.blue,
                                size: 36,
                              ),
                              title: Text(tank['tankName'] ?? '', style: const TextStyle(fontWeight: FontWeight.bold)),
                              subtitle: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  const SizedBox(height: 4),
                                  Text(
                                    'الإشغال البيولوجي: ${currentLoad.toStringAsFixed(1)} / ${volume.toStringAsFixed(1)} لتر',
                                    style: TextStyle(
                                      fontSize: 12,
                                      fontWeight: FontWeight.bold,
                                      color: loadRatio >= 0.85 ? Colors.red : Colors.teal.shade700,
                                    ),
                                  ),
                                  const SizedBox(height: 4),
                                  ClipRRect(
                                    borderRadius: BorderRadius.circular(6),
                                    child: LinearProgressIndicator(
                                      value: loadRatio,
                                      minHeight: 7,
                                      backgroundColor: Colors.grey.shade200,
                                      color: loadRatio >= 0.9
                                          ? Colors.red
                                          : (loadRatio >= 0.75 ? Colors.orange : Colors.green),
                                    ),
                                  ),
                                ],
                              ),
                              children: [
                                Padding(
                                  padding: const EdgeInsets.all(12.0),
                                  child: Column(
                                    crossAxisAlignment: CrossAxisAlignment.start,
                                    children: [
                                      Text(
                                        'الأبعاد: ${tank['lengthCm']}×${tank['widthCm']}×${tank['heightCm']} سم | النوع: ${tank['waterType']}',
                                        style: const TextStyle(color: Colors.grey, fontSize: 12),
                                      ),
                                      const SizedBox(height: 8),
                                      const Text('الأسماك الحالية في الحوض:', style: TextStyle(fontWeight: FontWeight.bold)),
                                      const SizedBox(height: 6),
                                      stockedFish.isEmpty
                                          ? const Text('لا يوجد أسماك مضافة بعد.', style: TextStyle(color: Colors.grey))
                                          : Wrap(
                                              spacing: 6,
                                              runSpacing: 4,
                                              children: stockedFish.map((f) {
                                                return Chip(
                                                  avatar: CircleAvatar(
                                                    child: Text('${f['quantity']}', style: const TextStyle(fontSize: 11)),
                                                  ),
                                                  label: Text('${f['commonName']} (${f['quantity'] * f['litersPerFish']} لتر)'),
                                                  deleteIcon: const Icon(Icons.cancel, size: 18),
                                                  onDeleted: () => _removeStock(f['stockId']),
                                                );
                                              }).toList(),
                                            ),
                                      const SizedBox(height: 12),
                                      const Text('جدول الصيانة الدورية:', style: TextStyle(fontWeight: FontWeight.bold)),
                                      const SizedBox(height: 6),
                                      ...(tank['maintenanceLogs'] as List<dynamic>? ?? []).map((log) {
                                        final bool isOverdue = log['isOverdue'] == true;
                                        return Container(
                                          margin: const EdgeInsets.only(bottom: 6),
                                          decoration: BoxDecoration(
                                            color: isOverdue ? Colors.orange.shade50 : Colors.blue.shade50,
                                            borderRadius: BorderRadius.circular(8),
                                            border: Border.all(
                                              color: isOverdue ? Colors.orange : Colors.blue.shade200,
                                            ),
                                          ),
                                          child: ListTile(
                                            dense: true,
                                            leading: Icon(
                                              Icons.build_circle_outlined,
                                              color: isOverdue ? Colors.deepOrange : Colors.blue,
                                            ),
                                            title: Text(
                                              log['alertMessage'] ?? '',
                                              style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13),
                                            ),
                                            subtitle: Text(
                                              isOverdue
                                                  ? 'مستحقة الآن! (الموعد: ${log['dueDate']})'
                                                  : 'الموعد القادم: ${log['dueDate']}',
                                              style: TextStyle(
                                                color: isOverdue ? Colors.deepOrange : Colors.black54,
                                                fontSize: 12,
                                              ),
                                            ),
                                            trailing: ElevatedButton.icon(
                                              style: ElevatedButton.styleFrom(
                                                backgroundColor: isOverdue ? Colors.deepOrange : Colors.blue,
                                                foregroundColor: Colors.white,
                                                padding: const EdgeInsets.symmetric(horizontal: 10),
                                              ),
                                              onPressed: () => _completeMaintenance(log['logId'], log['alertMessage']),
                                              icon: const Icon(Icons.check, size: 16),
                                              label: const Text('تم', style: TextStyle(fontSize: 12)),
                                            ),
                                          ),
                                        );
                                      }),
                                      const Divider(height: 20),
                                      Row(
                                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                        children: [
                                          ElevatedButton.icon(
                                            style: ElevatedButton.styleFrom(
                                              backgroundColor: Colors.teal,
                                              foregroundColor: Colors.white,
                                            ),
                                            onPressed: () => _showEvaluateFishSheet(tank),
                                            icon: const Icon(Icons.add_circle_outline, size: 18),
                                            label: const Text('فحص توافق وإضافة سمك'),
                                          ),
                                          TextButton.icon(
                                            onPressed: () => _deleteTank(tank['tankId']),
                                            icon: const Icon(Icons.delete_outline, color: Colors.red),
                                            label: const Text('حذف الحوض', style: TextStyle(color: Colors.red)),
                                          ),
                                        ],
                                      ),
                                    ],
                                  ),
                                ),
                              ],
                            ),
                          ],
                        ),
                      );
                    },
                  ),
                ),
      floatingActionButton: FloatingActionButton(
        onPressed: _showAddTankSheet,
        backgroundColor: Colors.blue,
        child: const Icon(Icons.add, color: Colors.white),
      ),
    );
  }
}