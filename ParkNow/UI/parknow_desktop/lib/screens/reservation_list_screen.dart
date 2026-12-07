import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/reservation.dart';
import '../providers/reservation_provider.dart';
import '../providers/zone_provider.dart';
import '../utils/formatters.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';
import 'reservation_details_screen.dart';

/// All reservations with period, city, zone, status and licence plate filters.
class ReservationListScreen extends StatefulWidget {
  const ReservationListScreen({super.key});

  @override
  State<ReservationListScreen> createState() => _ReservationListScreenState();
}

class _ReservationListScreenState extends State<ReservationListScreen> {
  final _table = GlobalKey<PagedTableState<Reservation>>();
  final _text = TextEditingController();
  final _plate = TextEditingController();
  DateTime? _from;
  DateTime? _to;
  int? _cityId;
  int? _zoneId;
  int? _status;
  Map<int, String> _cities = {};
  Map<int, String> _zones = {};

  @override
  void initState() {
    super.initState();
    loadCityOptions().then((c) => mounted ? setState(() => _cities = c) : null).catchError((_) => null);
  }

  Future<void> _onCity(int? cityId) async {
    setState(() {
      _cityId = cityId;
      _zoneId = null;
      _zones = {};
    });
    if (cityId != null) {
      final zones = await ZoneProvider().get(filter: {'cityId': cityId, 'pageSize': 100});
      if (mounted) {
        setState(() => _zones = {for (final z in zones.items) z.id: z.name});
      }
    }
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _open(Reservation r) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ReservationDetailsScreen(reservationId: r.id)));
    _table.currentState?.reload();
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Rezervacije',
      selected: MenuEntry.reservations,
      child: ListPage(
        filters: [
          FilterField(controller: _text, label: 'Kod, korisnik ili parking', onSubmitted: _search),
          FilterField(controller: _plate, label: 'Registracija', onSubmitted: _search, width: 160),
          SizedBox(width: 170, child: DateField(label: 'Od datuma', value: _from, required: false, onChanged: (v) => setState(() => _from = v))),
          SizedBox(width: 170, child: DateField(label: 'Do datuma', value: _to, required: false, onChanged: (v) => setState(() => _to = v))),
          FilterDropdown<int>(label: 'Grad', value: _cityId, items: _cities, onChanged: _onCity, width: 160),
          FilterDropdown<int>(label: 'Zona', value: _zoneId, items: _zones, onChanged: (v) => setState(() => _zoneId = v), allText: 'Sve', width: 140),
          FilterDropdown<int>(label: 'Status', value: _status, items: Labels.reservationStatuses, onChanged: (v) => setState(() => _status = v), width: 160),
        ],
        onSearch: _search,
        table: PagedTable<Reservation>(
          key: _table,
          fetch: (page, size) => ReservationProvider().get(filter: {
            'fts': _text.text,
            'licensePlate': _plate.text,
            'dateFrom': _from,
            'dateTo': _to?.add(const Duration(days: 1)),
            'cityId': _cityId,
            'zoneId': _zoneId,
            'status': _status,
            'page': page,
            'pageSize': size,
          }),
          columns: const [
            TableCol('Kod'),
            TableCol('Korisnik'),
            TableCol('Parking / mjesto'),
            TableCol('Vozilo'),
            TableCol('Termin'),
            TableCol('Iznos', numeric: true),
            TableCol('Plaćeno'),
            TableCol('Status'),
          ],
          onTap: _open,
          cells: (r) => [
            Text(r.code, style: const TextStyle(fontWeight: FontWeight.w600)),
            Text(r.userFullName),
            Text('${r.parkingName} / ${r.spotLabel}'),
            Text(r.licensePlate),
            Text('${Fmt.dateTime(r.startTime)} - ${Fmt.dateTime(r.endTime).substring(12)}'),
            Text(Fmt.money(r.totalPrice)),
            Icon(r.isPaid ? Icons.check_circle : Icons.radio_button_unchecked, color: r.isPaid ? Colors.green : Colors.grey, size: 20),
            StatusChip(r.statusName, Fmt.color(r.statusColorHex)),
          ],
        ),
      ),
    );
  }
}
