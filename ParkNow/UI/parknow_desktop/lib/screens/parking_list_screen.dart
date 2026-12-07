import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/parking.dart';
import '../providers/parking_provider.dart';
import '../providers/zone_provider.dart';
import '../utils/formatters.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'parking_details_screen.dart';
import 'parking_form_dialog.dart';
import 'reference_screens.dart';

/// Parkings with cover image, free/total spots for the next hour and rating.
class ParkingListScreen extends StatefulWidget {
  const ParkingListScreen({super.key});

  @override
  State<ParkingListScreen> createState() => _ParkingListScreenState();
}

class _ParkingListScreenState extends State<ParkingListScreen> {
  final _table = GlobalKey<PagedTableState<Parking>>();
  final _text = TextEditingController();
  int? _cityId;
  int? _zoneId;
  bool? _active;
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

  Future<void> _add() async {
    if (await showFormDialog(context, const ParkingFormDialog())) {
      _table.currentState?.reload();
    }
  }

  Future<void> _open(Parking parking) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ParkingDetailsScreen(parkingId: parking.id)));
    _table.currentState?.reload();
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Parkinzi',
      selected: MenuEntry.parkings,
      child: ListPage(
        filters: [
          FilterField(controller: _text, label: 'Naziv ili adresa', onSubmitted: _search),
          FilterDropdown<int>(label: 'Grad', value: _cityId, items: _cities, onChanged: _onCity),
          FilterDropdown<int>(label: 'Zona', value: _zoneId, items: _zones, onChanged: (v) => setState(() => _zoneId = v), allText: 'Sve'),
          FilterDropdown<bool>(label: 'Aktivan', value: _active, items: const {true: 'Aktivni', false: 'Neaktivni'}, onChanged: (v) => setState(() => _active = v), width: 150),
        ],
        onSearch: _search,
        onAdd: _add,
        table: PagedTable<Parking>(
          key: _table,
          fetch: (page, size) {
            final from = DateTime.now().toUtc().add(const Duration(minutes: 1));
            return ParkingProvider().get(filter: {
              'fts': _text.text,
              'cityId': _cityId,
              'zoneId': _zoneId,
              'isActive': _active,
              'from': from,
              'to': from.add(const Duration(hours: 1)),
              'page': page,
              'pageSize': size,
            });
          },
          columns: const [
            TableCol('Slika'),
            TableCol('Naziv'),
            TableCol('Grad'),
            TableCol('Zona'),
            TableCol('Satnica', numeric: true),
            TableCol('Slobodno / ukupno', numeric: true),
            TableCol('Ocjena', numeric: true),
            TableCol('Status'),
          ],
          onTap: _open,
          cells: (p) => [
            p.coverImageId == null ? const NoImage(size: 40) : AuthImage('ParkingImages/${p.coverImageId}', width: 56, height: 40),
            Column(
              mainAxisAlignment: MainAxisAlignment.center,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [Text(p.name, style: const TextStyle(fontWeight: FontWeight.w600)), Text(p.address, style: Theme.of(context).textTheme.bodySmall)],
            ),
            Text(p.cityName),
            StatusChip(p.zoneName, Fmt.color(p.zoneColorHex)),
            Text(Fmt.money(p.baseHourlyRate)),
            Text('${p.availableSpots ?? '-'} / ${p.totalSpots}'),
            Text(p.averageRating == null ? '-' : '${Fmt.decimal(p.averageRating)} (${p.reviewCount})'),
            StatusChip(p.isActive ? 'Aktivan' : 'Neaktivan', p.isActive ? Colors.green : Colors.grey),
          ],
        ),
      ),
    );
  }
}
