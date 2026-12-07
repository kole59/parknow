import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/reservation.dart';
import '../providers/reservation_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import 'reservation_details_screen.dart';

/// My reservations, newest first, with status chips and a date range. Statuses change live (SignalR).
/// On a tablet (width ≥ 840 px) the list is on the left and the details on the right.
class ReservationListScreen extends StatefulWidget {
  const ReservationListScreen({super.key});

  @override
  State<ReservationListScreen> createState() => _ReservationListScreenState();
}

class _ReservationListScreenState extends State<ReservationListScreen> {
  static const _pageSize = 20;

  final List<Reservation> _items = [];
  int? _status;
  DateTimeRange? _range;
  int _page = 1;
  int _total = 0;
  bool _loading = false;
  int? _selectedId;
  int _seenVersion = 0;
  RealtimeService? _realtime;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenVersion = _realtime!.reservationVersion;
    _reload();
  }

  @override
  void dispose() {
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void _onRealtime() {
    if (_realtime!.reservationVersion != _seenVersion && mounted) {
      _seenVersion = _realtime!.reservationVersion;
      _reload();
    }
  }

  Future<void> _reload() async {
    _page = 1;
    await _load(replace: true);
  }

  Future<void> _load({bool replace = false}) async {
    setState(() => _loading = true);
    final result = await Ui.guard(
      context,
      () => ReservationProvider().get(filter: {
        'status': _status,
        'dateFrom': _range?.start,
        'dateTo': _range?.end.add(const Duration(days: 1)),
        'page': _page,
        'pageSize': _pageSize,
      }),
    );
    if (!mounted) {
      return;
    }
    setState(() {
      _loading = false;
      if (result != null) {
        if (replace) {
          _items.clear();
        }
        _items.addAll(result.items);
        _total = result.totalCount ?? _items.length;
      }
    });
  }

  void _loadMore() {
    _page++;
    _load();
  }

  Future<void> _pickRange() async {
    final now = DateTime.now();
    final range = await showDateRangePicker(
      context: context,
      firstDate: DateTime(now.year - 2),
      lastDate: now.add(const Duration(days: 120)),
      initialDateRange: _range,
    );
    if (range != null) {
      setState(() => _range = range);
      _reload();
    }
  }

  Future<void> _open(Reservation r, bool wide) async {
    if (wide) {
      setState(() => _selectedId = r.id);
      return;
    }
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ReservationDetailsScreen(reservationId: r.id)));
    if (mounted) {
      _reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Moje rezervacije')),
      body: LayoutBuilder(
        builder: (context, constraints) {
          final wide = constraints.maxWidth >= 840;
          final list = _list(wide);
          if (!wide) {
            return list;
          }
          return Row(
            children: [
              SizedBox(width: 380, child: list),
              const VerticalDivider(width: 1),
              Expanded(
                child: _selectedId == null
                    ? const EmptyState(icon: Icons.touch_app_outlined, text: 'Odaberite rezervaciju s liste.')
                    : ReservationDetailsView(key: ValueKey(_selectedId), reservationId: _selectedId!, onChanged: _reload),
              ),
            ],
          );
        },
      ),
    );
  }

  Widget _list(bool wide) {
    final theme = Theme.of(context);
    return Column(
      children: [
        SizedBox(
          height: 48,
          child: ListView(
            scrollDirection: Axis.horizontal,
            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
            children: [
              _statusChip(null, 'Sve'),
              for (final e in Labels.reservationStatuses.entries) _statusChip(e.key, e.value),
            ],
          ),
        ),
        Padding(
          padding: const EdgeInsets.symmetric(horizontal: 12),
          child: Row(
            children: [
              ActionChip(
                avatar: const Icon(Icons.date_range, size: 18),
                label: Text(_range == null ? 'Svi datumi' : '${Fmt.date(_range!.start)} - ${Fmt.date(_range!.end)}'),
                onPressed: _pickRange,
              ),
              if (_range != null)
                IconButton(
                  tooltip: 'Ukloni datume',
                  onPressed: () {
                    setState(() => _range = null);
                    _reload();
                  },
                  icon: const Icon(Icons.close),
                ),
              const Spacer(),
              Text('Ukupno: $_total', style: theme.textTheme.bodySmall),
            ],
          ),
        ),
        if (_loading) const LinearProgressIndicator(minHeight: 2) else const SizedBox(height: 2),
        Expanded(
          child: RefreshIndicator(
            onRefresh: _reload,
            child: _items.isEmpty && !_loading
                ? ListView(children: const [SizedBox(height: 80), EmptyState(icon: Icons.event_busy, text: 'Nema rezervacija za odabrani filter.')])
                : ListView.builder(
                    padding: const EdgeInsets.only(bottom: 16),
                    itemCount: _items.length + (_items.length < _total ? 1 : 0),
                    itemBuilder: (_, i) {
                      if (i == _items.length) {
                        return Padding(
                          padding: const EdgeInsets.all(12),
                          child: Center(child: OutlinedButton(onPressed: _loading ? null : _loadMore, child: const Text('Učitaj još'))),
                        );
                      }
                      final r = _items[i];
                      return Card(
                        margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                        color: wide && r.id == _selectedId ? theme.colorScheme.primaryContainer : null,
                        child: ListTile(
                          onTap: () => _open(r, wide),
                          title: Text(r.parkingName, style: const TextStyle(fontWeight: FontWeight.w600)),
                          subtitle: Text('${Fmt.dateTime(r.startTime)} · ${r.spotLabel}\n${r.code} · ${r.licensePlate}'),
                          isThreeLine: true,
                          trailing: Column(
                            mainAxisAlignment: MainAxisAlignment.center,
                            crossAxisAlignment: CrossAxisAlignment.end,
                            children: [
                              Text(Fmt.money(r.totalPrice), style: const TextStyle(fontWeight: FontWeight.w600)),
                              const SizedBox(height: 4),
                              StatusBadge(r.statusName, Fmt.color(r.statusColorHex)),
                            ],
                          ),
                        ),
                      );
                    },
                  ),
          ),
        ),
      ],
    );
  }

  Widget _statusChip(int? code, String label) => Padding(
        padding: const EdgeInsets.only(right: 6),
        child: ChoiceChip(
          label: Text(label),
          selected: _status == code,
          onSelected: (_) {
            setState(() => _status = code);
            _reload();
          },
        ),
      );
}
