import 'package:material_ui/material_ui.dart';

import '../models/parking.dart';
import '../providers/parking_provider.dart';
import '../providers/zone_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import 'map_picker_dialog.dart';
import 'reference_screens.dart';

/// Add or edit a parking. The zone list follows the chosen city; coordinates come from the map.
class ParkingFormDialog extends StatefulWidget {
  final Parking? parking;

  const ParkingFormDialog({super.key, this.parking});

  @override
  State<ParkingFormDialog> createState() => _ParkingFormDialogState();
}

class _ParkingFormDialogState extends State<ParkingFormDialog> {
  final _form = GlobalKey<FormState>();
  late final Parking? p = widget.parking;
  late final _name = TextEditingController(text: p?.name);
  late final _address = TextEditingController(text: p?.address);
  late final _description = TextEditingController(text: p?.description);
  late final _rate = TextEditingController(text: p?.baseHourlyRate.toStringAsFixed(2));
  late final _dailyMax = TextEditingController(text: p?.dailyMaxPrice?.toStringAsFixed(2));
  late int? _cityId = p?.cityId;
  late int? _zoneId = p?.zoneId;
  late String? _openFrom = p?.openFrom;
  late String? _openTo = p?.openTo;
  late bool _active = p?.isActive ?? true;
  late double? _lat = p?.latitude;
  late double? _lng = p?.longitude;
  Map<int, String> _cities = {};
  Map<int, String> _zones = {};

  @override
  void initState() {
    super.initState();
    Ui.guard(context, () => loadCityOptions()).then((c) => c != null && mounted ? setState(() => _cities = c) : null);
    if (_cityId != null) {
      _loadZones(_cityId!);
    }
  }

  Future<void> _loadZones(int cityId) async {
    final zones = await Ui.guard(context, () => ZoneProvider().get(filter: {'cityId': cityId, 'pageSize': 100}));
    if (zones != null && mounted) {
      setState(() => _zones = {for (final z in zones.items) z.id: z.name});
    }
  }

  Future<void> _pickLocation() async {
    final result = await showDialog<MapPickResult>(
      context: context,
      builder: (_) => MapPickerDialog(latitude: _lat, longitude: _lng, initialQuery: _address.text.isEmpty ? null : '${_address.text}, ${_cities[_cityId] ?? ''}'),
    );
    if (result != null) {
      setState(() {
        _lat = result.latitude;
        _lng = result.longitude;
        if (_address.text.trim().isEmpty && result.address != null) {
          _address.text = result.address!.split(',').take(2).join(',').trim();
        }
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: p == null ? 'Novi parking' : 'Uredi parking',
      formKey: _form,
      width: 640,
      onSave: () async {
        final request = {
          'name': _name.text.trim(),
          'address': _address.text.trim(),
          'description': _description.text.trim().isEmpty ? null : _description.text.trim(),
          'latitude': _lat,
          'longitude': _lng,
          'cityId': _cityId,
          'zoneId': _zoneId,
          'baseHourlyRate': Validators.parseDouble(_rate.text),
          'dailyMaxPrice': _dailyMax.text.trim().isEmpty ? null : Validators.parseDouble(_dailyMax.text),
          'openFrom': _openFrom,
          'openTo': _openTo,
          'isActive': _active,
        };
        final provider = ParkingProvider();
        final saved = await Ui.guard(context, () => p == null ? provider.insert(request) : provider.update(p!.id, request), success: 'Parking je sačuvan.');
        return saved != null;
      },
      children: [
        TextInput(controller: _name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 100)),
        TextInput(controller: _address, label: 'Adresa', validator: Validators.requiredMax('Adresa', 200)),
        Row(
          children: [
            Expanded(
              child: SelectField<int>(
                label: 'Grad',
                value: _cityId,
                items: _cities,
                onChanged: (v) {
                  setState(() {
                    _cityId = v;
                    _zoneId = null;
                    _zones = {};
                  });
                  if (v != null) {
                    _loadZones(v);
                  }
                },
              ),
            ),
            const SizedBox(width: 12),
            Expanded(child: SelectField<int>(label: 'Zona', value: _zoneId, items: _zones, onChanged: (v) => setState(() => _zoneId = v))),
          ],
        ),
        FormField<bool>(
          validator: (_) => _lat == null || _lng == null ? 'Odaberite lokaciju na mapi.' : null,
          builder: (state) => InputDecorator(
            decoration: InputDecoration(labelText: 'Lokacija', errorText: state.errorText),
            child: Row(
              children: [
                Expanded(child: Text(_lat == null ? 'Nije odabrana' : '${_lat!.toStringAsFixed(6)}, ${_lng!.toStringAsFixed(6)}')),
                OutlinedButton.icon(onPressed: _pickLocation, icon: const Icon(Icons.map_outlined), label: const Text('Odaberi na mapi')),
              ],
            ),
          ),
        ),
        Row(
          children: [
            Expanded(child: TextInput(controller: _rate, label: 'Satnica (KM)', validator: Validators.number('Satnica', min: 0, max: 100))),
            const SizedBox(width: 12),
            Expanded(
              child: TextInput(
                controller: _dailyMax,
                label: 'Dnevni maksimum (KM)',
                helper: 'Prazno = bez dnevnog maksimuma',
                validator: (v) {
                  final base = Validators.number('Dnevni maksimum', required: false, min: 0, max: 1000)(v);
                  if (base != null || v == null || v.trim().isEmpty) {
                    return base;
                  }
                  final rate = Validators.parseDouble(_rate.text);
                  return rate != null && Validators.parseDouble(v)! < rate ? 'Dnevni maksimum ne može biti manji od satnice.' : null;
                },
              ),
            ),
          ],
        ),
        Row(
          children: [
            Expanded(child: TimeField(label: 'Radi od', value: _openFrom, required: false, onChanged: (v) => setState(() => _openFrom = v))),
            const SizedBox(width: 12),
            Expanded(child: TimeField(label: 'Radi do', value: _openTo, required: false, onChanged: (v) => setState(() => _openTo = v))),
          ],
        ),
        FormField<bool>(
          validator: (_) {
            if ((_openFrom == null) != (_openTo == null)) {
              return 'Unesite i početak i kraj radnog vremena, ili ostavite oba prazna (0-24).';
            }
            return _openFrom != null && _openFrom == _openTo ? 'Početak i kraj radnog vremena ne mogu biti isti.' : null;
          },
          builder: (state) => state.hasError
              ? Text(state.errorText!, style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12))
              : Text('Radno vrijeme: ${_openFrom == null ? '0-24' : '${Fmt.time(_openFrom)} - ${Fmt.time(_openTo)}'}', style: Theme.of(context).textTheme.bodySmall),
        ),
        TextInput(controller: _description, label: 'Opis', maxLines: 3, validator: (v) => (v?.length ?? 0) > 1000 ? 'Opis može imati najviše 1000 znakova.' : null),
        SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivan (vidljiv korisnicima)'), value: _active, onChanged: (v) => setState(() => _active = v)),
      ],
    );
  }
}
