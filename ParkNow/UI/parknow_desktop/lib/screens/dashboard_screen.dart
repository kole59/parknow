import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/dashboard.dart';
import '../providers/notification_provider.dart';
import '../providers/report_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/list_page.dart';
import 'reservation_details_screen.dart';

/// Cards, 14-day trend, top 5 parkings and the latest reservations.
/// Reloads by itself when the API sends AdminDashboardChanged over SignalR.
class DashboardScreen extends StatefulWidget {
  const DashboardScreen({super.key});

  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  Dashboard? _data;
  bool _loading = true;
  late final RealtimeService _realtime;
  int _seenVersion = 0;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>();
    _seenVersion = _realtime.dashboardVersion;
    _realtime.addListener(_onRealtime);
    _load();
  }

  @override
  void dispose() {
    _realtime.removeListener(_onRealtime);
    super.dispose();
  }

  void _onRealtime() {
    if (_realtime.dashboardVersion != _seenVersion) {
      _seenVersion = _realtime.dashboardVersion;
      _load();
    }
    if (_realtime.notificationVersion > 0) {
      context.read<NotificationProvider>().refreshUnread();
    }
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final data = await Ui.guard(context, () => ReportProvider().dashboard());
    if (mounted) {
      setState(() {
        _loading = false;
        _data = data ?? _data;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    final data = _data;
    return MasterScreen(
      title: 'Dashboard',
      selected: MenuEntry.dashboard,
      actions: [IconButton(tooltip: 'Osvježi', onPressed: _load, icon: const Icon(Icons.refresh))],
      child: data == null
          ? Center(child: _loading ? const CircularProgressIndicator() : const Text('Podaci nisu učitani.'))
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                if (_loading) const LinearProgressIndicator(minHeight: 2),
                Wrap(
                  spacing: 16,
                  runSpacing: 16,
                  children: [
                    _StatCard(icon: Icons.today, title: 'Rezervacije danas', value: '${data.reservationsToday}'),
                    _StatCard(icon: Icons.directions_car, title: 'Aktivne sada', value: '${data.activeNow}'),
                    _StatCard(icon: Icons.hourglass_top, title: 'Čekaju plaćanje', value: '${data.pendingPayment}'),
                    _StatCard(icon: Icons.payments_outlined, title: 'Prihod ovaj mjesec', value: Fmt.money(data.revenueThisMonth)),
                    _StatCard(
                      icon: Icons.pie_chart_outline,
                      title: 'Popunjenost sada',
                      value: '${Fmt.decimal(data.occupancyNowPercent)} %',
                      subtitle: '${data.activeNow} od ${data.activeSpots} mjesta',
                    ),
                  ],
                ),
                const SizedBox(height: 16),
                _Section(
                  title: 'Nove rezervacije po danu (zadnjih 14 dana)',
                  child: _DayChart(days: data.reservationsByDay),
                ),
                const SizedBox(height: 16),
                Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Expanded(
                      flex: 2,
                      child: _Section(
                        title: 'Top 5 parkinga (zadnjih 30 dana)',
                        child: data.topParkings.isEmpty
                            ? const Padding(padding: EdgeInsets.all(16), child: Text('Nema rezervacija u zadnjih 30 dana.'))
                            : DataTable(
                                columns: const [DataColumn(label: Text('Parking')), DataColumn(label: Text('Grad')), DataColumn(label: Text('Rez.'), numeric: true), DataColumn(label: Text('Ocjena'), numeric: true)],
                                rows: data.topParkings
                                    .map((p) => DataRow(cells: [
                                          DataCell(Text(p.name)),
                                          DataCell(Text(p.cityName)),
                                          DataCell(Text('${p.reservations}')),
                                          DataCell(Text(p.averageRating == null ? '-' : Fmt.decimal(p.averageRating))),
                                        ]))
                                    .toList(),
                              ),
                      ),
                    ),
                    const SizedBox(width: 16),
                    Expanded(
                      flex: 3,
                      child: _Section(
                        title: 'Zadnjih 10 rezervacija',
                        child: DataTable(
                          showCheckboxColumn: false,
                          columns: const [
                            DataColumn(label: Text('Kod')),
                            DataColumn(label: Text('Korisnik')),
                            DataColumn(label: Text('Parking')),
                            DataColumn(label: Text('Početak')),
                            DataColumn(label: Text('Status')),
                            DataColumn(label: Text('Iznos'), numeric: true),
                          ],
                          rows: data.latestReservations
                              .map((r) => DataRow(
                                    onSelectChanged: (_) async {
                                      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ReservationDetailsScreen(reservationId: r.id)));
                                      _load();
                                    },
                                    cells: [
                                      DataCell(Text(r.code)),
                                      DataCell(Text(r.userFullName)),
                                      DataCell(Text(r.parkingName)),
                                      DataCell(Text(Fmt.dateTime(r.startTime))),
                                      DataCell(StatusChip(r.statusName, Fmt.color(r.statusColorHex))),
                                      DataCell(Text(Fmt.money(r.totalPrice))),
                                    ],
                                  ))
                              .toList(),
                        ),
                      ),
                    ),
                  ],
                ),
              ],
            ),
    );
  }
}

class _StatCard extends StatelessWidget {
  final IconData icon;
  final String title;
  final String value;
  final String? subtitle;

  const _StatCard({required this.icon, required this.title, required this.value, this.subtitle});

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return SizedBox(
      width: 230,
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Row(
            children: [
              CircleAvatar(backgroundColor: theme.colorScheme.primaryContainer, child: Icon(icon, color: theme.colorScheme.primary)),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(title, style: theme.textTheme.bodySmall),
                    Text(value, style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.bold)),
                    if (subtitle != null) Text(subtitle!, style: theme.textTheme.bodySmall),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _Section extends StatelessWidget {
  final String title;
  final Widget child;

  const _Section({required this.title, required this.child});

  @override
  Widget build(BuildContext context) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text(title, style: Theme.of(context).textTheme.titleMedium),
            const SizedBox(height: 8),
            SingleChildScrollView(scrollDirection: Axis.horizontal, child: child),
          ],
        ),
      ),
    );
  }
}

/// Simple column chart drawn with containers.
class _DayChart extends StatelessWidget {
  final List<DashboardDayCount> days;

  const _DayChart({required this.days});

  @override
  Widget build(BuildContext context) {
    final max = days.fold<int>(0, (m, d) => d.count > m ? d.count : m);
    final color = Theme.of(context).colorScheme.primary;
    return SizedBox(
      height: 150,
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.end,
        children: days
            .map((d) => Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 6),
                  child: Column(
                    mainAxisAlignment: MainAxisAlignment.end,
                    children: [
                      Text('${d.count}', style: const TextStyle(fontSize: 11)),
                      const SizedBox(height: 2),
                      Container(width: 34, height: max == 0 ? 2 : 2 + 98 * d.count / max, color: color),
                      const SizedBox(height: 4),
                      Text('${d.date.day}.${d.date.month}.', style: const TextStyle(fontSize: 11)),
                    ],
                  ),
                ))
            .toList(),
      ),
    );
  }
}
