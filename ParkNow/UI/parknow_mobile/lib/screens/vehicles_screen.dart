import 'package:material_ui/material_ui.dart';

import '../models/vehicle.dart';
import '../models/vehicle_type.dart';
import '../providers/vehicle_provider.dart';
import '../providers/vehicle_type_provider.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';

/// My vehicles: plate, type, color, default vehicle. Delete is disabled while the vehicle has active reservations.
class VehiclesScreen extends StatefulWidget {
  const VehiclesScreen({super.key});

  @override
  State<VehiclesScreen> createState() => _VehiclesScreenState();
}

class _VehiclesScreenState extends State<VehiclesScreen> {
  List<Vehicle>? _items;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final result = await Ui.guard(context, () => VehicleProvider().get(filter: {'isActive': true, 'pageSize': 50}));
    if (mounted) {
      setState(() => _items = result?.items ?? _items ?? []);
    }
  }

  Future<void> _edit([Vehicle? vehicle]) async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => VehicleFormScreen(vehicle: vehicle)));
    if (saved == true && mounted) {
      _load();
    }
  }

  Future<void> _delete(Vehicle v) async {
    if (!await Ui.confirm(context, 'Brisanje vozila', 'Obrisati vozilo ${v.licensePlate}?')) {
      return;
    }
    if (!mounted) {
      return;
    }
    final ok = await Ui.guard(context, () => VehicleProvider().remove(v.id).then((_) => true), success: 'Vozilo ${v.licensePlate} je obrisano.');
    if (ok == true) {
      _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final items = _items;
    return Scaffold(
      appBar: AppBar(title: const Text('Moja vozila')),
      floatingActionButton: FloatingActionButton.extended(onPressed: () => _edit(), icon: const Icon(Icons.add), label: const Text('Dodaj vozilo')),
      body: items == null
          ? const Center(child: CircularProgressIndicator())
          : items.isEmpty
              ? const EmptyState(icon: Icons.directions_car_outlined, text: 'Još niste dodali vozilo.')
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.only(bottom: 88),
                    children: items
                        .map((v) => Card(
                              margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                              child: ListTile(
                                onTap: () => _edit(v),
                                leading: CircleAvatar(child: Icon(v.vehicleTypeName.toLowerCase().contains('motor') ? Icons.two_wheeler : Icons.directions_car)),
                                title: Row(children: [
                                  Text(v.licensePlate, style: const TextStyle(fontWeight: FontWeight.bold)),
                                  if (v.isDefault) ...[const SizedBox(width: 8), StatusBadge('Zadano', Colors.blue.shade700)],
                                ]),
                                subtitle: Text([v.vehicleTypeName, v.color, ?v.nickname].join(' · ')),
                                trailing: Tooltip(
                                  message: v.canDelete ? 'Obriši' : (v.deleteBlockedReason ?? 'Brisanje nije moguće'),
                                  child: IconButton(onPressed: v.canDelete ? () => _delete(v) : null, icon: const Icon(Icons.delete_outline)),
                                ),
                              ),
                            ))
                        .toList(),
                  ),
                ),
    );
  }
}

/// Add or edit a vehicle. Plate format is checked as in BiH: A12-K-345.
class VehicleFormScreen extends StatefulWidget {
  final Vehicle? vehicle;

  const VehicleFormScreen({super.key, this.vehicle});

  @override
  State<VehicleFormScreen> createState() => _VehicleFormScreenState();
}

class _VehicleFormScreenState extends State<VehicleFormScreen> {
  static final _plate = RegExp(r'^[AEJKMOT][0-9]{2}-[AEJKMOT]-[0-9]{3}$');

  final _formKey = GlobalKey<FormState>();
  late final _licensePlate = TextEditingController(text: widget.vehicle?.licensePlate ?? '');
  late final _color = TextEditingController(text: widget.vehicle?.color ?? '');
  late final _nickname = TextEditingController(text: widget.vehicle?.nickname ?? '');
  late int? _typeId = widget.vehicle?.vehicleTypeId;
  late bool _isDefault = widget.vehicle?.isDefault ?? false;
  List<VehicleType> _types = [];
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    _loadTypes();
  }

  Future<void> _loadTypes() async {
    final result = await Ui.guard(context, () => VehicleTypeProvider().get(filter: {'pageSize': 100}));
    if (mounted && result != null) {
      setState(() {
        _types = result.items;
        _typeId ??= _types.firstOrNull?.id;
      });
    }
  }

  @override
  void dispose() {
    _licensePlate.dispose();
    _color.dispose();
    _nickname.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) {
      return;
    }
    setState(() => _saving = true);
    final request = {
      'vehicleTypeId': _typeId,
      'licensePlate': _licensePlate.text.trim().toUpperCase(),
      'color': _color.text.trim(),
      'nickname': _nickname.text.trim().isEmpty ? null : _nickname.text.trim(),
      'isDefault': _isDefault,
    };
    final provider = VehicleProvider();
    final v = widget.vehicle;
    final saved = await Ui.guard(
      context,
      () => v == null ? provider.insert(request) : provider.update(v.id, request),
      success: v == null ? 'Vozilo ${request['licensePlate']} je dodano.' : 'Vozilo je sačuvano.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (saved != null) {
      Navigator.of(context).pop(true);
    }
  }

  @override
  Widget build(BuildContext context) {
    const gap = SizedBox(height: 14);
    return Scaffold(
      appBar: AppBar(title: Text(widget.vehicle == null ? 'Novo vozilo' : 'Uredi vozilo')),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(20),
          children: [
            TextFormField(
              controller: _licensePlate,
              textCapitalization: TextCapitalization.characters,
              decoration: const InputDecoration(labelText: 'Registarska oznaka', hintText: 'A12-K-345', helperText: 'Format A12-K-345 (slova A, E, J, K, M, O, T)'),
              validator: (value) {
                final plate = (value ?? '').trim().toUpperCase();
                if (plate.isEmpty) {
                  return 'Registarska oznaka je obavezna.';
                }
                return _plate.hasMatch(plate) ? null : 'Oznaka mora biti u formatu A12-K-345 (slova A, E, J, K, M, O, T).';
              },
            ),
            gap,
            SelectField<int>(label: 'Tip vozila', value: _typeId, items: {for (final t in _types) t.id: t.name}, onChanged: (v) => setState(() => _typeId = v)),
            gap,
            TextFormField(controller: _color, decoration: const InputDecoration(labelText: 'Boja', hintText: 'npr. Bijela'), validator: Validators.requiredMax('Boja', 30)),
            gap,
            TextFormField(
              controller: _nickname,
              decoration: const InputDecoration(labelText: 'Nadimak (nije obavezno)', hintText: 'npr. Porodični auto'),
              validator: (v) => (v ?? '').trim().length > 50 ? 'Nadimak može imati najviše 50 znakova.' : null,
            ),
            gap,
            SwitchListTile(
              contentPadding: EdgeInsets.zero,
              title: const Text('Zadano vozilo'),
              subtitle: const Text('Unaprijed se bira pri novoj rezervaciji.'),
              value: _isDefault,
              onChanged: (v) => setState(() => _isDefault = v),
            ),
            const SizedBox(height: 20),
            FilledButton(onPressed: _saving ? null : _save, child: const Text('Sačuvaj')),
          ],
        ),
      ),
    );
  }
}
