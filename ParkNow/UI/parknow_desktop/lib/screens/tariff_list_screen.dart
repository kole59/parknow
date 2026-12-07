import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/tariff.dart';
import '../providers/tariff_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// Time-based tariffs of zones and parkings. The server refuses overlapping tariffs.
class TariffListScreen extends StatefulWidget {
  const TariffListScreen({super.key});

  @override
  State<TariffListScreen> createState() => _TariffListScreenState();
}

class _TariffListScreenState extends State<TariffListScreen> {
  final _table = GlobalKey<PagedTableState<Tariff>>();
  int? _zoneId;
  int? _parkingId;
  int? _dayType;
  Map<int, String> _zones = {};
  Map<int, String> _parkings = {};

  @override
  void initState() {
    super.initState();
    loadZoneOptions().then((z) => mounted ? setState(() => _zones = z) : null).catchError((_) => null);
    loadParkingOptions().then((p) => mounted ? setState(() => _parkings = p) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([Tariff? tariff]) async {
    if (await showFormDialog(context, TariffFormDialog(tariff: tariff, zones: _zones, parkings: _parkings))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Tarife',
      selected: MenuEntry.tariffs,
      child: ListPage(
        filters: [
          FilterDropdown<int>(label: 'Zona', value: _zoneId, items: _zones, onChanged: (v) => setState(() => _zoneId = v), allText: 'Sve', width: 220),
          FilterDropdown<int>(label: 'Parking', value: _parkingId, items: _parkings, onChanged: (v) => setState(() => _parkingId = v), width: 240),
          FilterDropdown<int>(label: 'Tip dana', value: _dayType, items: Labels.dayTypes, onChanged: (v) => setState(() => _dayType = v), width: 160),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<Tariff>(
          key: _table,
          fetch: (page, size) => TariffProvider().get(filter: {'zoneId': _zoneId, 'parkingId': _parkingId, 'dayType': _dayType, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Naziv'), TableCol('Vrijedi za'), TableCol('Tip dana'), TableCol('Vrijeme'), TableCol('Satnica', numeric: true), TableCol('Važi'), TableCol('Status'), TableCol('')],
          onTap: _edit,
          cells: (t) => [
            Text(t.name),
            Text(t.parkingName != null ? 'Parking: ${t.parkingName}' : 'Zona: ${t.cityName} - ${t.zoneName}'),
            Text(Labels.dayTypes[t.dayType] ?? '-'),
            Text(t.timeFrom == t.timeTo ? 'Cijeli dan' : '${Fmt.time(t.timeFrom)} - ${Fmt.time(t.timeTo)}'),
            Text(Fmt.money(t.hourlyRate)),
            Text('${Fmt.date(t.validFrom)} - ${t.validTo == null ? 'neograničeno' : Fmt.date(t.validTo)}'),
            StatusChip(t.isActive ? 'Aktivna' : 'Neaktivna', t.isActive ? Colors.green : Colors.grey),
            RowActions(onEdit: () => _edit(t), onDelete: () => confirmDelete(context, 'tarifu "${t.name}"', () => TariffProvider().remove(t.id), _table)),
          ],
        ),
      ),
    );
  }
}

class TariffFormDialog extends StatefulWidget {
  final Tariff? tariff;
  final Map<int, String> zones;
  final Map<int, String> parkings;

  const TariffFormDialog({super.key, this.tariff, required this.zones, required this.parkings});

  @override
  State<TariffFormDialog> createState() => _TariffFormDialogState();
}

class _TariffFormDialogState extends State<TariffFormDialog> {
  final _form = GlobalKey<FormState>();
  late final Tariff? t = widget.tariff;
  late final _name = TextEditingController(text: t?.name);
  late final _rate = TextEditingController(text: t?.hourlyRate.toStringAsFixed(2));
  late bool _forParking = t?.parkingId != null;
  late int? _zoneId = t?.zoneId;
  late int? _parkingId = t?.parkingId;
  late int? _dayType = t?.dayType ?? 1;
  late String? _from = t?.timeFrom ?? '07:00:00';
  late String? _to = t?.timeTo ?? '21:00:00';
  late DateTime? _validFrom = t?.validFrom.toLocal() ?? DateTime.now();
  late DateTime? _validTo = t?.validTo?.toLocal();
  late bool _active = t?.isActive ?? true;

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: t == null ? 'Nova tarifa' : 'Uredi tarifu',
      formKey: _form,
      width: 580,
      onSave: () async {
        final request = {
          'name': _name.text.trim(),
          'zoneId': _forParking ? null : _zoneId,
          'parkingId': _forParking ? _parkingId : null,
          'dayType': _dayType,
          'timeFrom': _from,
          'timeTo': _to,
          'hourlyRate': Validators.parseDouble(_rate.text),
          'validFrom': DateTime(_validFrom!.year, _validFrom!.month, _validFrom!.day).toUtc().toIso8601String(),
          'validTo': _validTo == null ? null : DateTime(_validTo!.year, _validTo!.month, _validTo!.day).toUtc().toIso8601String(),
          'isActive': _active,
        };
        final provider = TariffProvider();
        return await Ui.guard(context, () => t == null ? provider.insert(request) : provider.update(t!.id, request), success: 'Tarifa je sačuvana.') != null;
      },
      children: [
        TextInput(controller: _name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 50)),
        SegmentedButton<bool>(
          segments: const [ButtonSegment(value: false, label: Text('Za zonu'), icon: Icon(Icons.layers_outlined)), ButtonSegment(value: true, label: Text('Za parking'), icon: Icon(Icons.local_parking))],
          selected: {_forParking},
          onSelectionChanged: (s) => setState(() => _forParking = s.first),
        ),
        if (_forParking)
          SelectField<int>(key: const ValueKey('parking'), label: 'Parking', value: _parkingId, items: widget.parkings, onChanged: (v) => setState(() => _parkingId = v))
        else
          SelectField<int>(key: const ValueKey('zone'), label: 'Zona', value: _zoneId, items: widget.zones, onChanged: (v) => setState(() => _zoneId = v)),
        SelectField<int>(label: 'Tip dana', value: _dayType, items: Labels.dayTypes, onChanged: (v) => setState(() => _dayType = v)),
        Row(
          children: [
            Expanded(child: TimeField(label: 'Od', value: _from, onChanged: (v) => setState(() => _from = v))),
            const SizedBox(width: 12),
            Expanded(child: TimeField(label: 'Do', value: _to, onChanged: (v) => setState(() => _to = v))),
          ],
        ),
        Text('Vrijeme do manje od vremena od znači tarifu preko ponoći (npr. 21:00 - 07:00).', style: Theme.of(context).textTheme.bodySmall),
        TextInput(controller: _rate, label: 'Satnica (KM)', validator: Validators.number('Satnica', min: 0, max: 100)),
        Row(
          children: [
            Expanded(child: DateField(label: 'Važi od', value: _validFrom, onChanged: (v) => setState(() => _validFrom = v))),
            const SizedBox(width: 12),
            Expanded(
              child: DateField(
                label: 'Važi do',
                value: _validTo,
                required: false,
                onChanged: (v) => setState(() => _validTo = v),
                validator: (v) => v != null && _validFrom != null && !v.isAfter(_validFrom!) ? 'Kraj važenja mora biti nakon početka.' : null,
              ),
            ),
          ],
        ),
        SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivna'), value: _active, onChanged: (v) => setState(() => _active = v)),
      ],
    );
  }
}
