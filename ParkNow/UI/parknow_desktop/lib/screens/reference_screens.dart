import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/city.dart';
import '../models/reservation_status.dart';
import '../models/subscription_plan.dart';
import '../models/vehicle_type.dart';
import '../models/zone.dart';
import '../providers/city_provider.dart';
import '../providers/parking_provider.dart';
import '../providers/reservation_status_provider.dart';
import '../providers/subscription_plan_provider.dart';
import '../providers/vehicle_type_provider.dart';
import '../providers/zone_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';

/// Loads up to 100 cities for dropdowns (BiH has far fewer).
Future<Map<int, String>> loadCityOptions({bool onlyActive = false}) async {
  final result = await CityProvider().get(filter: {'pageSize': 100, 'sortBy': 'Name', if (onlyActive) 'isActive': true});
  return {for (final c in result.items) c.id: c.name};
}

/// Deletes a record after confirmation and reloads the table.
Future<void> confirmDelete(BuildContext context, String what, Future<void> Function() delete, GlobalKey<PagedTableState> table) async {
  if (!await Ui.confirm(context, 'Brisanje', 'Da li ste sigurni da želite obrisati $what?')) {
    return;
  }
  if (!context.mounted) {
    return;
  }
  final ok = await Ui.guard(context, () async {
    await delete();
    return true;
  }, success: 'Obrisano.');
  if (ok == true) {
    table.currentState?.reload();
  }
}

// ============================================================================ Cities

class CityListScreen extends StatefulWidget {
  const CityListScreen({super.key});

  @override
  State<CityListScreen> createState() => _CityListScreenState();
}

class _CityListScreenState extends State<CityListScreen> {
  final _table = GlobalKey<PagedTableState<City>>();
  final _name = TextEditingController();
  bool? _active;

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([City? city]) async {
    if (await showFormDialog(context, CityFormDialog(city: city))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Gradovi',
      selected: MenuEntry.cities,
      child: ListPage(
        filters: [
          FilterField(controller: _name, label: 'Naziv', onSubmitted: _search),
          FilterDropdown<bool>(label: 'Aktivan', value: _active, items: const {true: 'Aktivni', false: 'Neaktivni'}, onChanged: (v) => setState(() => _active = v)),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<City>(
          key: _table,
          fetch: (page, size) => CityProvider().get(filter: {'name': _name.text, 'isActive': _active, 'page': page, 'pageSize': size, 'sortBy': 'Name'}),
          columns: const [TableCol('Naziv'), TableCol('Poštanski broj'), TableCol('Zone', numeric: true), TableCol('Parkinzi', numeric: true), TableCol('Status'), TableCol('')],
          onTap: _edit,
          cells: (c) => [
            Text(c.name),
            Text(c.postalCode ?? '-'),
            Text('${c.zoneCount}'),
            Text('${c.parkingCount}'),
            StatusChip(c.isActive ? 'Aktivan' : 'Neaktivan', c.isActive ? Colors.green : Colors.grey),
            RowActions(
              onEdit: () => _edit(c),
              onDelete: () => confirmDelete(context, 'grad "${c.name}"', () => CityProvider().remove(c.id), _table),
              canDelete: c.canDelete,
              deleteBlockedReason: c.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

class CityFormDialog extends StatefulWidget {
  final City? city;

  const CityFormDialog({super.key, this.city});

  @override
  State<CityFormDialog> createState() => _CityFormDialogState();
}

class _CityFormDialogState extends State<CityFormDialog> {
  final _form = GlobalKey<FormState>();
  late final _name = TextEditingController(text: widget.city?.name);
  late final _postal = TextEditingController(text: widget.city?.postalCode);
  late bool _active = widget.city?.isActive ?? true;

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: widget.city == null ? 'Novi grad' : 'Uredi grad',
      formKey: _form,
      onSave: () async {
        final request = {'name': _name.text.trim(), 'postalCode': _postal.text.trim().isEmpty ? null : _postal.text.trim(), 'isActive': _active};
        final provider = CityProvider();
        final saved = await Ui.guard(context, () => widget.city == null ? provider.insert(request) : provider.update(widget.city!.id, request), success: 'Grad je sačuvan.');
        if (saved != null && context.mounted && widget.city == null) {
          // Returned to the caller (e.g. "Dodaj grad" inside the zone form).
          Navigator.of(context).pop(saved);
          return false;
        }
        return saved != null;
      },
      children: [
        TextInput(controller: _name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 100)),
        TextInput(
          controller: _postal,
          label: 'Poštanski broj',
          validator: (v) => v == null || v.trim().isEmpty || RegExp(r'^\d{5}$').hasMatch(v.trim()) ? null : 'Poštanski broj ima 5 cifara.',
        ),
        SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivan'), value: _active, onChanged: (v) => setState(() => _active = v)),
      ],
    );
  }
}

// ============================================================================ Zones

class ZoneListScreen extends StatefulWidget {
  const ZoneListScreen({super.key});

  @override
  State<ZoneListScreen> createState() => _ZoneListScreenState();
}

class _ZoneListScreenState extends State<ZoneListScreen> {
  final _table = GlobalKey<PagedTableState<Zone>>();
  final _name = TextEditingController();
  int? _cityId;
  Map<int, String> _cities = {};

  @override
  void initState() {
    super.initState();
    loadCityOptions().then((c) => mounted ? setState(() => _cities = c) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([Zone? zone]) async {
    if (await showFormDialog(context, ZoneFormDialog(zone: zone))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Zone',
      selected: MenuEntry.zones,
      child: ListPage(
        filters: [
          FilterField(controller: _name, label: 'Naziv', onSubmitted: _search),
          FilterDropdown<int>(label: 'Grad', value: _cityId, items: _cities, onChanged: (v) => setState(() => _cityId = v)),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<Zone>(
          key: _table,
          fetch: (page, size) => ZoneProvider().get(filter: {'name': _name.text, 'cityId': _cityId, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Boja'), TableCol('Naziv'), TableCol('Grad'), TableCol('Opis'), TableCol('Parkinzi', numeric: true), TableCol('')],
          onTap: _edit,
          cells: (z) => [
            CircleAvatar(radius: 10, backgroundColor: Fmt.color(z.colorHex)),
            Text(z.name),
            Text(z.cityName),
            SizedBox(width: 260, child: Text(z.description ?? '-', overflow: TextOverflow.ellipsis)),
            Text('${z.parkingCount}'),
            RowActions(
              onEdit: () => _edit(z),
              onDelete: () => confirmDelete(context, 'zonu "${z.name}"', () => ZoneProvider().remove(z.id), _table),
              canDelete: z.canDelete,
              deleteBlockedReason: z.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

class ZoneFormDialog extends StatefulWidget {
  final Zone? zone;

  const ZoneFormDialog({super.key, this.zone});

  @override
  State<ZoneFormDialog> createState() => _ZoneFormDialogState();
}

class _ZoneFormDialogState extends State<ZoneFormDialog> {
  final _form = GlobalKey<FormState>();
  late final _name = TextEditingController(text: widget.zone?.name);
  late final _description = TextEditingController(text: widget.zone?.description);
  late final _color = TextEditingController(text: widget.zone?.colorHex ?? '#1565C0');
  late int? _cityId = widget.zone?.cityId;
  Map<int, String> _cities = {};
  static const _palette = ['#1565C0', '#2E7D32', '#C62828', '#F9A825', '#6A1B9A', '#00838F', '#EF6C00', '#455A64'];

  @override
  void initState() {
    super.initState();
    _loadCities();
  }

  Future<void> _loadCities() async {
    final cities = await Ui.guard(context, () => loadCityOptions());
    if (cities != null && mounted) {
      setState(() => _cities = cities);
    }
  }

  /// "Dodaj grad" without leaving the zone form.
  Future<void> _addCity() async {
    final created = await showDialog<Object?>(context: context, barrierDismissible: false, builder: (_) => const CityFormDialog());
    if (created is City && mounted) {
      await _loadCities();
      setState(() => _cityId = created.id);
    }
  }

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: widget.zone == null ? 'Nova zona' : 'Uredi zonu',
      formKey: _form,
      onSave: () async {
        final request = {
          'name': _name.text.trim(),
          'description': _description.text.trim().isEmpty ? null : _description.text.trim(),
          'cityId': _cityId,
          'colorHex': _color.text.trim().toUpperCase(),
        };
        final provider = ZoneProvider();
        final saved = await Ui.guard(context, () => widget.zone == null ? provider.insert(request) : provider.update(widget.zone!.id, request), success: 'Zona je sačuvana.');
        return saved != null;
      },
      children: [
        TextInput(controller: _name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 50)),
        Row(
          children: [
            Expanded(child: SelectField<int>(label: 'Grad', value: _cityId, items: _cities, onChanged: (v) => setState(() => _cityId = v))),
            const SizedBox(width: 8),
            OutlinedButton.icon(onPressed: _addCity, icon: const Icon(Icons.add), label: const Text('Dodaj grad')),
          ],
        ),
        TextInput(controller: _description, label: 'Opis', maxLines: 3, validator: (v) => (v?.length ?? 0) > 300 ? 'Opis može imati najviše 300 znakova.' : null),
        TextFormField(
          controller: _color,
          decoration: InputDecoration(
            labelText: 'Boja (#RRGGBB)',
            prefixIcon: Padding(padding: const EdgeInsets.all(12), child: CircleAvatar(radius: 10, backgroundColor: Fmt.color(_color.text))),
          ),
          validator: Validators.hexColor,
          onChanged: (_) => setState(() {}),
        ),
        Wrap(
          spacing: 8,
          children: _palette
              .map((hex) => InkWell(
                    onTap: () => setState(() => _color.text = hex),
                    child: CircleAvatar(radius: 14, backgroundColor: Fmt.color(hex), child: _color.text.toUpperCase() == hex ? const Icon(Icons.check, size: 16, color: Colors.white) : null),
                  ))
              .toList(),
        ),
      ],
    );
  }
}

// ============================================================================ Vehicle types

class VehicleTypeListScreen extends StatefulWidget {
  const VehicleTypeListScreen({super.key});

  @override
  State<VehicleTypeListScreen> createState() => _VehicleTypeListScreenState();
}

class _VehicleTypeListScreenState extends State<VehicleTypeListScreen> {
  final _table = GlobalKey<PagedTableState<VehicleType>>();
  final _name = TextEditingController();

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([VehicleType? type]) async {
    final form = GlobalKey<FormState>();
    final name = TextEditingController(text: type?.name);
    final saved = await showFormDialog(
      context,
      FormDialog(
        title: type == null ? 'Novi tip vozila' : 'Uredi tip vozila',
        formKey: form,
        onSave: () async {
          final request = {'name': name.text.trim()};
          final provider = VehicleTypeProvider();
          return await Ui.guard(context, () => type == null ? provider.insert(request) : provider.update(type.id, request), success: 'Tip vozila je sačuvan.') != null;
        },
        children: [TextInput(controller: name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 50))],
      ),
    );
    if (saved) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Tipovi vozila',
      selected: MenuEntry.vehicleTypes,
      child: ListPage(
        filters: [FilterField(controller: _name, label: 'Naziv', onSubmitted: _search)],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<VehicleType>(
          key: _table,
          fetch: (page, size) => VehicleTypeProvider().get(filter: {'name': _name.text, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Naziv'), TableCol('')],
          onTap: _edit,
          cells: (t) => [
            Text(t.name),
            RowActions(
              onEdit: () => _edit(t),
              onDelete: () => confirmDelete(context, 'tip vozila "${t.name}"', () => VehicleTypeProvider().remove(t.id), _table),
              canDelete: t.canDelete,
              deleteBlockedReason: t.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

// ============================================================================ Reservation statuses

/// The four statuses drive the state machine: their code is locked and they cannot be deleted.
class ReservationStatusListScreen extends StatefulWidget {
  const ReservationStatusListScreen({super.key});

  @override
  State<ReservationStatusListScreen> createState() => _ReservationStatusListScreenState();
}

class _ReservationStatusListScreenState extends State<ReservationStatusListScreen> {
  final _table = GlobalKey<PagedTableState<ReservationStatus>>();
  final _name = TextEditingController();

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit(ReservationStatus status) async {
    final form = GlobalKey<FormState>();
    final name = TextEditingController(text: status.name);
    final color = TextEditingController(text: status.colorHex);
    final saved = await showFormDialog(
      context,
      FormDialog(
        title: 'Uredi status',
        formKey: form,
        onSave: () async {
          final request = {'name': name.text.trim(), 'colorHex': color.text.trim().toUpperCase()};
          return await Ui.guard(context, () => ReservationStatusProvider().update(status.id, request), success: 'Status je sačuvan.') != null;
        },
        children: [
          InputDecorator(
            decoration: const InputDecoration(labelText: 'Kod (zaključan)', helperText: 'Kod određuje ponašanje rezervacije i ne mijenja se.'),
            child: Text(Labels.reservationStatuses[status.code] ?? '${status.code}'),
          ),
          TextInput(controller: name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 50)),
          TextInput(controller: color, label: 'Boja (#RRGGBB)', validator: Validators.hexColor),
        ],
      ),
    );
    if (saved) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Statusi rezervacije',
      selected: MenuEntry.reservationStatuses,
      child: ListPage(
        filters: [FilterField(controller: _name, label: 'Naziv', onSubmitted: _search)],
        onSearch: _search,
        table: PagedTable<ReservationStatus>(
          key: _table,
          fetch: (page, size) => ReservationStatusProvider().get(filter: {'name': _name.text, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Prikaz'), TableCol('Kod'), TableCol('Naziv'), TableCol('')],
          onTap: _edit,
          cells: (s) => [
            StatusChip(s.name, Fmt.color(s.colorHex)),
            Text(Labels.reservationStatuses[s.code] ?? '${s.code}'),
            Text(s.name),
            RowActions(onEdit: () => _edit(s), onDelete: () {}, canDelete: false, deleteBlockedReason: s.deleteBlockedReason ?? 'Sistemski status se ne može obrisati.'),
          ],
        ),
      ),
    );
  }
}

// ============================================================================ Subscription plans

class SubscriptionPlanListScreen extends StatefulWidget {
  const SubscriptionPlanListScreen({super.key});

  @override
  State<SubscriptionPlanListScreen> createState() => _SubscriptionPlanListScreenState();
}

class _SubscriptionPlanListScreenState extends State<SubscriptionPlanListScreen> {
  final _table = GlobalKey<PagedTableState<SubscriptionPlan>>();
  final _name = TextEditingController();
  bool? _active;

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([SubscriptionPlan? plan]) async {
    final form = GlobalKey<FormState>();
    final name = TextEditingController(text: plan?.name);
    final days = TextEditingController(text: plan?.durationDays.toString());
    final price = TextEditingController(text: plan?.price.toStringAsFixed(2));
    final discount = TextEditingController(text: plan?.discountPercent.toString());
    var active = plan?.isActive ?? true;
    final saved = await showFormDialog(
      context,
      StatefulBuilder(
        builder: (context, setLocal) => FormDialog(
          title: plan == null ? 'Novi plan pretplate' : 'Uredi plan pretplate',
          formKey: form,
          onSave: () async {
            final request = {
              'name': name.text.trim(),
              'durationDays': int.parse(days.text.trim()),
              'price': Validators.parseDouble(price.text),
              'discountPercent': int.parse(discount.text.trim()),
              'isActive': active,
            };
            final provider = SubscriptionPlanProvider();
            return await Ui.guard(context, () => plan == null ? provider.insert(request) : provider.update(plan.id, request), success: 'Plan je sačuvan.') != null;
          },
          children: [
            TextInput(controller: name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 50)),
            TextInput(controller: days, label: 'Trajanje (dana)', validator: Validators.integer('Trajanje', min: 1, max: 366)),
            TextInput(controller: price, label: 'Cijena (KM)', validator: Validators.number('Cijena', min: 0.5, max: 10000)),
            TextInput(controller: discount, label: 'Popust na rezervacije (%)', validator: Validators.integer('Popust', min: 0, max: 100)),
            SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivan (dostupan za kupovinu)'), value: active, onChanged: (v) => setLocal(() => active = v)),
          ],
        ),
      ),
    );
    if (saved) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Planovi pretplate',
      selected: MenuEntry.subscriptionPlans,
      child: ListPage(
        filters: [
          FilterField(controller: _name, label: 'Naziv', onSubmitted: _search),
          FilterDropdown<bool>(label: 'Aktivan', value: _active, items: const {true: 'Aktivni', false: 'Neaktivni'}, onChanged: (v) => setState(() => _active = v)),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<SubscriptionPlan>(
          key: _table,
          fetch: (page, size) => SubscriptionPlanProvider().get(filter: {'name': _name.text, 'isActive': _active, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Naziv'), TableCol('Trajanje', numeric: true), TableCol('Cijena', numeric: true), TableCol('Popust', numeric: true), TableCol('Aktivne pretplate', numeric: true), TableCol('Status'), TableCol('')],
          onTap: _edit,
          cells: (p) => [
            Text(p.name),
            Text('${p.durationDays} dana'),
            Text(Fmt.money(p.price)),
            Text('${p.discountPercent} %'),
            Text('${p.activeSubscriptionCount}'),
            StatusChip(p.isActive ? 'Aktivan' : 'Neaktivan', p.isActive ? Colors.green : Colors.grey),
            RowActions(
              onEdit: () => _edit(p),
              onDelete: () => confirmDelete(context, 'plan "${p.name}"', () => SubscriptionPlanProvider().remove(p.id), _table),
              canDelete: p.canDelete,
              deleteBlockedReason: p.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

/// Parkings (id -> "name, city") for dropdowns, optionally of one city.
Future<Map<int, String>> loadParkingOptions({int? cityId}) async {
  final result = await ParkingProvider().get(filter: {'pageSize': 100, 'cityId': cityId});
  final items = [...result.items]..sort((a, b) => a.name.compareTo(b.name));
  return {for (final p in items) p.id: '${p.name}, ${p.cityName}'};
}

/// Zones (id -> "city - zone") for dropdowns.
Future<Map<int, String>> loadZoneOptions({int? cityId}) async {
  final result = await ZoneProvider().get(filter: {'pageSize': 100, 'cityId': cityId});
  return {for (final z in result.items) z.id: '${z.cityName} - ${z.name}'};
}
