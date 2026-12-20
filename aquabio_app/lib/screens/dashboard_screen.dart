import 'package:flutter/material.dart';
import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:provider/provider.dart';
import '../api_config.dart';
import '../providers/loyalty_provider.dart';
import 'ai_doctor_screen.dart';
import 'tanks_screen.dart';
import 'customer_qr_screen.dart';
import 'seller_scanner_screen.dart';

class DashboardScreen extends StatefulWidget {
  final String phoneNumber;

  const DashboardScreen({super.key, required this.phoneNumber});

  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  int _currentIndex = 0;
  int stampsCount = 0;
  int loyaltyPoints = 0;
  List<dynamic> vouchers = [];
  bool isLoading = true;
  String vipTier = 'برونزي 🥉';
  int pointsPerJod = 10;

  @override
  void initState() {
    super.initState();
    _fetchLoyaltyData();
  }

  Future<void> _fetchLoyaltyData() async {
    try {
      String cleanPhone = widget.phoneNumber.replaceAll(' ', '').trim();
      if (!cleanPhone.startsWith('07')) {
        cleanPhone = '07$cleanPhone';
      }

      const storage = FlutterSecureStorage();
      final token = await storage.read(key: 'jwt_token');

      final response = await http.get(
        Uri.parse('${ApiConfig.baseUrl}/Voucher/$cleanPhone'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      );

      if (!mounted) return;

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          vipTier = data['vipTier'] ?? 'برونزي 🥉';
          pointsPerJod = data['pointsPerJod'] ?? 10;
          stampsCount = data['stampsCount'] ?? 0;
          loyaltyPoints = data['loyaltyPoints'] ?? 0;
          vouchers = data['vouchers'] ?? [];
          isLoading = false;
        });
      } else {
        setState(() => isLoading = false);
      }
    } catch (e) {
      if (mounted) setState(() => isLoading = false);
    }
  }

  Future<void> _handleRedeemTier(int tierId, int requiredPoints, String title) async {
    final confirm = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('تأكيد استبدال النقاط'),
        content: Text('هل ترغب باستبدال $requiredPoints نقطة مقابل الحصول على:\n"$title"؟\n(صالح لمدة 14 يوماً)'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('إلغاء')),
          ElevatedButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('تأكيد الاستبدال')),
        ],
      ),
    );

    if (confirm != true || !mounted) return;

    final provider = Provider.of<LoyaltyProvider>(context, listen: false);
    bool success = await provider.redeemPoints(tierId);

    if (!mounted) return;

    if (success) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(provider.successMessage ?? 'تم إصدار السند بنجاح!'), backgroundColor: Colors.green),
      );
      await _fetchLoyaltyData();
    } else {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(provider.errorMessage ?? 'فشلت العملية'), backgroundColor: Colors.red),
      );
    }
  }

  Future<void> _handleUseVoucher(int voucherId, String title) async {
    final confirm = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('تفعيل السند عند الكاشير'),
        content: Text('تنبيه: لا تضغط تأكيد إلا أمام الكاشير في متجر رشدي.\nهل تريد تفعيل واستهلاك السند:\n"$title"؟'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('إلغاء')),
          ElevatedButton(
            style: ElevatedButton.styleFrom(backgroundColor: Colors.green, foregroundColor: Colors.white),
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('تفعيل الآن'),
          ),
        ],
      ),
    );

    if (confirm != true || !mounted) return;

    final provider = Provider.of<LoyaltyProvider>(context, listen: false);
    bool success = await provider.useVoucher(voucherId);

    if (!mounted) return;

    if (success) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('تم تفعيل السند بنجاح ✅'), backgroundColor: Colors.green),
      );
      await _fetchLoyaltyData();
    } else {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('تعذر تفعيل السند.'), backgroundColor: Colors.red),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final List<Widget> screens = [
      _buildLoyaltyTab(),
      const AiDoctorScreen(),
      TanksScreen(phoneNumber: widget.phoneNumber),
    ];

    return Scaffold(
      appBar: AppBar(
        title: const Text('متجر رشدي للطيور والأسماك', style: TextStyle(fontWeight: FontWeight.bold, fontSize: 18)),
        actions: [
          IconButton(
            icon: const Icon(Icons.qr_code_2, size: 28),
            tooltip: 'بطاقة QR الزبون',
            onPressed: () async {
              await Navigator.push(context, MaterialPageRoute(builder: (_) => const CustomerQrScreen()));
              _fetchLoyaltyData();
            },
          ),
          IconButton(
            icon: const Icon(Icons.point_of_sale),
            tooltip: 'شاشة الكاشير (مسح QR)',
            onPressed: () async {
              await Navigator.push(context, MaterialPageRoute(builder: (_) => const SellerScannerScreen()));
              _fetchLoyaltyData();
            },
          ),
        ],
      ),
      body: screens[_currentIndex],
      bottomNavigationBar: BottomNavigationBar(
        currentIndex: _currentIndex,
        onTap: (index) => setState(() => _currentIndex = index),
        items: const [
          BottomNavigationBarItem(icon: Icon(Icons.loyalty), label: 'نقاطي والعروض'),
          BottomNavigationBarItem(icon: Icon(Icons.smart_toy), label: 'طبيب AI'),
          BottomNavigationBarItem(icon: Icon(Icons.water), label: 'أحواضي'),
        ],
      ),
    );
  }

  Widget _buildLoyaltyTab() {
    if (isLoading) return const Center(child: CircularProgressIndicator());

    // حساب شريط التقدم نحو المكافأة التالية (Goal Gradient)
    int nextMilestone = loyaltyPoints < 250 ? 250 : (loyaltyPoints < 500 ? 500 : 1000);
    double progress = (loyaltyPoints / nextMilestone).clamp(0.0, 1.0);

    return RefreshIndicator(
      onRefresh: _fetchLoyaltyData,
      child: SingleChildScrollView(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.all(16.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // 1. بطاقة الرصيد النقطي وزر الـ QR السريع
            Container(
              padding: const EdgeInsets.all(20),
              decoration: BoxDecoration(
                gradient: LinearGradient(
                  colors: [Colors.blue.shade800, Colors.teal.shade600],
                  begin: Alignment.topRight,
                  end: Alignment.bottomLeft,
                ),
                borderRadius: BorderRadius.circular(18),
                boxShadow: const [BoxShadow(color: Colors.black26, blurRadius: 8, offset: Offset(0, 4))],
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                            children: [
                              const Text('رصيد نقاط الولاء', style: TextStyle(color: Colors.white70, fontSize: 14)),
                              const SizedBox(width: 8),
                              Container(
                                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
                                decoration: BoxDecoration(
                                  color: Colors.white24,
                                  borderRadius: BorderRadius.circular(10),
                                ),
                                child: Text(
                                  'الفئة: $vipTier',
                                  style: const TextStyle(color: Colors.amberAccent, fontSize: 12, fontWeight: FontWeight.bold),
                                ),
                              ),
                            ],
                          ),
                          const SizedBox(height: 4),
                          Text(
                            '$loyaltyPoints نقطة',
                            style: const TextStyle(color: Colors.white, fontSize: 30, fontWeight: FontWeight.bold),
                          ),
                          Row(
                            children: [
                              Text('معدل الكسب الحالي: $pointsPerJod نقطة / 1 د.أ',
                                  style: const TextStyle(color: Colors.amberAccent, fontSize: 12)),
                              const SizedBox(width: 10),
                              InkWell(
                                onTap: _showPointsHistorySheet,
                                child: const Text(
                                  '[عرض السجل 📜]',
                                  style: TextStyle(
                                    color: Colors.white,
                                    fontSize: 12,
                                    decoration: TextDecoration.underline,
                                    fontWeight: FontWeight.bold,
                                  ),
                                ),
                              ),
                            ],
                          ),
                  const SizedBox(height: 16),
                  ClipRRect(
                    borderRadius: BorderRadius.circular(8),
                    child: LinearProgressIndicator(
                      value: progress,
                      minHeight: 8,
                      backgroundColor: Colors.white24,
                      color: Colors.amberAccent,
                    ),
                  ),
                  const SizedBox(height: 6),
                  Text(
                    loyaltyPoints >= 1000
                        ? 'أنت في فئة VIP! يمكنك استبدال أعلى المكافآت الآن.'
                        : 'باقي ${nextMilestone - loyaltyPoints} نقطة للوصول إلى مكافأة الشريحة التالية ($nextMilestone نقطة)',
                    style: const TextStyle(color: Colors.white, fontSize: 12),
                  ),
                ],
              ),
            ),
            const SizedBox(height: 20),

            // 2. بطاقة الأختام الخمسة التفاعلية
            Card(
              elevation: 3,
              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(15)),
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Column(
                  children: [
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        const Text('بطاقة أختام الزيارات', style: TextStyle(fontSize: 17, fontWeight: FontWeight.bold)),
                        Chip(
                          label: Text('$stampsCount / 5 أختام', style: const TextStyle(fontWeight: FontWeight.bold)),
                          backgroundColor: Colors.amber.shade100,
                        ),
                      ],
                    ),
                    const SizedBox(height: 10),
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                      children: List.generate(5, (index) {
                        final isEarned = index < stampsCount;
                        return CircleAvatar(
                          radius: 24,
                          backgroundColor: isEarned ? Colors.amber.shade400 : Colors.grey.shade200,
                          child: Icon(
                            isEarned ? Icons.pets : Icons.lock_outline,
                            color: isEarned ? Colors.white : Colors.grey,
                            size: 26,
                          ),
                        );
                      }),
                    ),
                    const SizedBox(height: 12),
                    Text(
                      'تحصل على ختم مع كل فاتورة بقيمة 5 د.أ فأكثر. عند إتمام 5 أختام تحصل تلقائياً على سند خصم 15% على الأسماك والنباتات والأعلاف (بسقف 5 د.أ)!',
                      textAlign: TextAlign.center,
                      style: TextStyle(fontSize: 13, color: Colors.grey.shade700),
                    ),
                  ],
                ),
              ),
            ),
            const SizedBox(height: 24),

            // 3. متجر استبدال النقاط (شرائح المكافآت)
            const Text('استبدل نقاطك بسندات خصم فورية 🎯', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
            const SizedBox(height: 10),
            _buildRewardTierCard(
              tierId: 1,
              pointsRequired: 250,
              title: 'خصم 1.50 د.أ على مشترياتك',
              subtitle: 'يُفعل على أي فاتورة بقيمة 10 د.أ فأكثر',
              icon: Icons.local_offer,
              color: Colors.blue,
            ),
            _buildRewardTierCard(
              tierId: 2,
              pointsRequired: 500,
              title: 'خصم 3.50 د.أ (أسماك ونباتات وعلاجات)',
              subtitle: 'يُفعل على فاتورة بقيمة 15 د.أ فأكثر',
              icon: Icons.water_drop,
              color: Colors.teal,
            ),
            _buildRewardTierCard(
              tierId: 3,
              pointsRequired: 1000,
              title: 'سند VIP: خصم 8.00 د.أ شامل',
              subtitle: 'يُفعل على أي فاتورة بقيمة 25 د.أ فأكثر',
              icon: Icons.workspace_premium,
              color: Colors.deepPurple,
            ),
            const SizedBox(height: 24),

            // 4. قائمة السندات الفعالة الجاهزة للاستخدام
            const Text('سنداتي الفعالة 🎁', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
            const SizedBox(height: 10),
            vouchers.isEmpty
                ? const Card(
                    child: Padding(
                      padding: EdgeInsets.all(16.0),
                      child: Center(
                        child: Text('لا يوجد لديك سندات فعالة حالياً. اجمع النقاط أو الأختام واستبدلها!',
                            style: TextStyle(color: Colors.grey)),
                      ),
                    ),
                  )
                : ListView.builder(
                    shrinkWrap: true,
                    physics: const NeverScrollableScrollPhysics(),
                    itemCount: vouchers.length,
                    itemBuilder: (context, index) {
                      final v = vouchers[index];
                      return Card(
                        color: Colors.green.shade50,
                        margin: const EdgeInsets.only(bottom: 10),
                        shape: RoundedRectangleBorder(
                          side: BorderSide(color: Colors.green.shade300, width: 1),
                          borderRadius: BorderRadius.circular(12),
                        ),
                        child: ListTile(
                          leading: const Icon(Icons.card_giftcard, color: Colors.green, size: 36),
                          title: Text(v['title'], style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14)),
                          subtitle: Text('صالح لغاية: ${v['expiryDate']}'),
                          trailing: ElevatedButton(
                            style: ElevatedButton.styleFrom(
                              backgroundColor: Colors.green,
                              foregroundColor: Colors.white,
                            ),
                            onPressed: () => _handleUseVoucher(v['id'], v['title']),
                            child: const Text('تفعيل'),
                          ),
                        ),
                      );
                    },
                  ),
          ],
        ),
      ),
    );
  }

  Widget _buildRewardTierCard({
    required int tierId,
    required int pointsRequired,
    required String title,
    required String subtitle,
    required IconData icon,
    required Color color,
  }) {
    final bool canRedeem = loyaltyPoints >= pointsRequired;

    return Card(
      elevation: 2,
      margin: const EdgeInsets.only(bottom: 10),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: ListTile(
        leading: CircleAvatar(
          backgroundColor: color.withValues(alpha: 0.15),
          child: Icon(icon, color: color),
        ),
        title: Text(title, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14)),
        subtitle: Text('$subtitle\nالتكلفة: $pointsRequired نقطة', style: const TextStyle(fontSize: 12)),
        isThreeLine: true,
        trailing: ElevatedButton(
          style: ElevatedButton.styleFrom(
            backgroundColor: canRedeem ? color : Colors.grey.shade300,
            foregroundColor: canRedeem ? Colors.white : Colors.grey.shade600,
          ),
          onPressed: canRedeem ? () => _handleRedeemTier(tierId, pointsRequired, title) : null,
          child: const Text('استبدال'),
        ),
      ),
    );
  }

  Future<void> _showPointsHistorySheet() async {
    const storage = FlutterSecureStorage();
    final token = await storage.read(key: 'jwt_token');

    if (!mounted) return;

    showModalBottomSheet(
      context: context,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (ctx) {
        return FutureBuilder<http.Response>(
          future: http.get(
            Uri.parse('${ApiConfig.baseUrl}/Voucher/history'),
            headers: {'Authorization': 'Bearer $token'},
          ),
          builder: (context, snapshot) {
            if (snapshot.connectionState == ConnectionState.waiting) {
              return const SizedBox(height: 300, child: Center(child: CircularProgressIndicator()));
            }
            if (!snapshot.hasData || snapshot.data!.statusCode != 200) {
              return const SizedBox(height: 200, child: Center(child: Text('تعذر تحميل سجل الحركات.')));
            }

            final List<dynamic> logs = jsonDecode(snapshot.data!.body);

            return Padding(
              padding: const EdgeInsets.all(16.0),
              child: Column(
                children: [
                  const Text('كشف حساب نقاط الولاء 📜', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                  const Divider(height: 20),
                  Expanded(
                    child: logs.isEmpty
                        ? const Center(child: Text('لا توجد حركات مسجلة بعد.'))
                        : ListView.builder(
                            itemCount: logs.length,
                            itemBuilder: (context, idx) {
                              final item = logs[idx];
                              final int change = item['pointsChange'] ?? 0;
                              final bool isEarn = change > 0;
                              return ListTile(
                                leading: CircleAvatar(
                                  backgroundColor: isEarn ? Colors.green.shade50 : Colors.red.shade50,
                                  child: Icon(
                                    isEarn ? Icons.arrow_downward : Icons.redeem,
                                    color: isEarn ? Colors.green : Colors.red,
                                  ),
                                ),
                                title: Text(
                                  isEarn
                                      ? 'كسب نقاط (فاتورة: ${item['invoiceAmount']} د.أ)'
                                      : 'استبدال نقاط بمكافأة',
                                  style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14),
                                ),
                                subtitle: Text('${item['date']} | الرصيد بعدها: ${item['balanceAfter']} نقطة'),
                                trailing: Text(
                                  '${isEarn ? '+' : ''}$change',
                                  style: TextStyle(
                                    color: isEarn ? Colors.green.shade700 : Colors.red.shade700,
                                    fontWeight: FontWeight.bold,
                                    fontSize: 16,
                                  ),
                                ),
                              );
                            },
                          ),
                  ),
                ],
              ),
            );
          },
        );
      },
    );
  }
}