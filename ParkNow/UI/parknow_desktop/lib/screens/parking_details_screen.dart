import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/parking.dart';
import '../models/parking_image.dart';
import '../models/parking_spot.dart';
import '../providers/parking_provider.dart';
import '../providers/parking_spot_provider.dart';
import '../providers/vehicle_type_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'parking_form_dialog.dart';
import 'reference_screens.dart';

/// Parking details with tabs: basic data, images and parking spots.
class ParkingDetailsScreen extends StatefulWidget {
  final int parkingId;

  const ParkingDetailsScreen({super.key, required this.parkingId});

  @override
  State<ParkingDetailsScreen> createState() => _ParkingDetailsScreenState();
}

class _ParkingDetailsScreenState extends State<ParkingDetailsScreen> {
  Parking? _parking;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final parking = await Ui.guard(context, () => ParkingProvider().getById(widget.parkingId));
    if (parking != null && mounted) {
      setState(() => _parking = parking);
    }
  }

  Future<void> _edit() async {
    if (await showFormDialog(context, ParkingFormDialog(parking: _parking))) {
      _load();
    }
  }

  Future<void> _delete() async {
    final p = _parking!;
    if (!await Ui.confirm(context, 'Brisanje', 'Obrisati parking "${p.name}" sa svim mjestima, tarifama i slikama?')) {
      return;
    }
    if (!mounted) {
      return;
    }
    final ok = await Ui.guard(context, () async {
      await ParkingProvider().remove(p.id);
      return true;
    }, success: 'Parking je obrisan.');
    if (ok == true && mounted) {
      Navigator.of(context).pop();
    }
  }

  @override
  Widget build(BuildContext context) {
    final p = _parking;
    return MasterScreen(
      title: p == null ? 'Parking' : 'Parking: ${p.name}',
      selected: MenuEntry.parkings,
      child: p == null
          ? const Center(child: CircularProgressIndicator())
          : DefaultTabController(
              length: 3,
              child: Column(
                children: [
                  const TabBar(tabs: [Tab(text: 'Osnovni podaci'), Tab(text: 'Slike'), Tab(text: 'Parking mjesta')]),
                  Expanded(
                    child: TabBarView(
                      children: [
                        _InfoTab(parking: p, onEdit: _edit, onDelete: _delete),
                        _ImagesTab(parkingId: p.id, onChanged: _load),
                        _SpotsTab(parkingId: p.id, onChanged: _load),
                      ],
                    ),
                  ),
                ],
              ),
            ),
    );
  }
}

class _InfoTab extends StatelessWidget {
  final Parking parking;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  const _InfoTab({required this.parking, required this.onEdit, required this.onDelete});

  @override
  Widget build(BuildContext context) {
    final p = parking;
    Widget row(String label, String value) => Padding(
          padding: const EdgeInsets.symmetric(vertical: 6),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [SizedBox(width: 200, child: Text(label, style: const TextStyle(fontWeight: FontWeight.w600))), Expanded(child: Text(value))],
          ),
        );

    return ListView(
      padding: const EdgeInsets.all(24),
      children: [
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            p.coverImageId == null ? const NoImage(size: 160) : AuthImage('ParkingImages/${p.coverImageId}', width: 240, height: 160),
            const SizedBox(width: 24),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  row('Naziv', p.name),
                  row('Adresa', p.address),
                  row('Grad i zona', '${p.cityName}, ${p.zoneName}'),
                  row('Koordinate', '${p.latitude.toStringAsFixed(6)}, ${p.longitude.toStringAsFixed(6)}'),
                  row('Satnica', Fmt.money(p.baseHourlyRate)),
                  row('Dnevni maksimum', p.dailyMaxPrice == null ? 'Nema' : Fmt.money(p.dailyMaxPrice)),
                  row('Radno vrijeme', p.openFrom == null ? '0-24' : '${Fmt.time(p.openFrom)} - ${Fmt.time(p.openTo)}'),
                  row('Mjesta', '${p.totalSpots} aktivnih'),
                  row('Ocjena', p.averageRating == null ? 'Još nema recenzija' : '${Fmt.decimal(p.averageRating)} (${p.reviewCount} recenzija)'),
                  row('Status', p.isActive ? 'Aktivan' : 'Neaktivan'),
                  row('Opis', p.description ?? '-'),
                ],
              ),
            ),
          ],
        ),
        const SizedBox(height: 24),
        Row(
          children: [
            FilledButton.icon(onPressed: onEdit, icon: const Icon(Icons.edit), label: const Text('Uredi')),
            const SizedBox(width: 12),
            Tooltip(
              message: p.canDelete ? 'Obriši parking' : (p.deleteBlockedReason ?? ''),
              child: OutlinedButton.icon(
                onPressed: p.canDelete ? onDelete : null,
                icon: const Icon(Icons.delete_outline),
                label: const Text('Obriši'),
              ),
            ),
            if (!p.canDelete) ...[
              const SizedBox(width: 12),
              Expanded(child: Text(p.deleteBlockedReason ?? '', style: Theme.of(context).textTheme.bodySmall)),
            ],
          ],
        ),
      ],
    );
  }
}

class _ImagesTab extends StatefulWidget {
  final int parkingId;
  final VoidCallback onChanged;

  const _ImagesTab({required this.parkingId, required this.onChanged});

  @override
  State<_ImagesTab> createState() => _ImagesTabState();
}

class _ImagesTabState extends State<_ImagesTab> {
  List<ParkingImage>? _images;
  bool _busy = false;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final images = await Ui.guard(context, () => ParkingProvider().getImages(widget.parkingId));
    if (mounted) {
      setState(() => _images = images ?? _images ?? []);
    }
  }

  Future<void> _run(Future<void> Function() action, String success) async {
    setState(() => _busy = true);
    final ok = await Ui.guard(context, () async {
      await action();
      return true;
    }, success: success);
    if (!mounted) {
      return;
    }
    setState(() => _busy = false);
    if (ok == true) {
      await _load();
      widget.onChanged();
    }
  }

  Future<void> _upload() async {
    final file = await pickImage(context);
    if (file != null) {
      await _run(() => ParkingProvider().uploadImage(widget.parkingId, file.bytes, file.name), 'Slika je dodana.');
    }
  }

  @override
  Widget build(BuildContext context) {
    final images = _images;
    return Padding(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              FilledButton.icon(onPressed: _busy ? null : _upload, icon: const Icon(Icons.upload), label: const Text('Dodaj sliku')),
              const SizedBox(width: 12),
              const Text('JPG, PNG ili WEBP do 5 MB. Naslovna slika se prikazuje u listama i na mapi.'),
            ],
          ),
          const SizedBox(height: 16),
          Expanded(
            child: images == null
                ? const Center(child: CircularProgressIndicator())
                : images.isEmpty
                    ? const Center(child: Text('Parking još nema slika.'))
                    : GridView.extent(
                        maxCrossAxisExtent: 280,
                        mainAxisSpacing: 12,
                        crossAxisSpacing: 12,
                        childAspectRatio: 1.1,
                        children: images
                            .map((img) => Card(
                                  clipBehavior: Clip.antiAlias,
                                  child: Column(
                                    crossAxisAlignment: CrossAxisAlignment.stretch,
                                    children: [
                                      Expanded(child: AuthImage('ParkingImages/${img.id}', width: double.infinity, height: double.infinity)),
                                      Row(
                                        children: [
                                          const SizedBox(width: 8),
                                          if (img.isCover) const StatusChip('Naslovna', Colors.green) else Text('${(img.sizeBytes / 1024).round()} KB'),
                                          const Spacer(),
                                          if (!img.isCover)
                                            IconButton(
                                              tooltip: 'Postavi kao naslovnu',
                                              icon: const Icon(Icons.star_outline),
                                              onPressed: _busy ? null : () => _run(() => ParkingProvider().setCover(img.id), 'Naslovna slika je promijenjena.'),
                                            ),
                                          IconButton(
                                            tooltip: 'Obriši sliku',
                                            icon: Icon(Icons.delete_outline, color: Theme.of(context).colorScheme.error),
                                            onPressed: _busy
                                                ? null
                                                : () async {
                                                    if (await Ui.confirm(context, 'Brisanje slike', 'Obrisati ovu sliku?')) {
                                                      AuthImage.evict('ParkingImages/${img.id}');
                                                      await _run(() => ParkingProvider().deleteImage(img.id), 'Slika je obrisana.');
                                                    }
                                                  },
                                          ),
                                        ],
                                      ),
                                    ],
                                  ),
                                ))
                            .toList(),
                      ),
          ),
        ],
      ),
    );
  }
}

class _SpotsTab extends StatefulWidget {
  final int parkingId;
  final VoidCallback onChanged;

  const _SpotsTab({required this.parkingId, required this.onChanged});

  @override
  State<_SpotsTab> createState() => _SpotsTabState();
}

class _SpotsTabState extends State<_SpotsTab> {
  final _table = GlobalKey<PagedTableState<ParkingSpot>>();
  final _label = TextEditingController();
  int? _typeId;
  bool? _active;
  Map<int, String> _types = {};

  @override
  void initState() {
    super.initState();
    VehicleTypeProvider().get(filter: {'pageSize': 100}).then((r) {
      if (mounted) {
        setState(() => _types = {for (final t in r.items) t.id: t.name});
      }
    }).catchError((_) {});
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  void _changed() {
    _table.currentState?.reload();
    widget.onChanged();
  }

  Future<void> _generate() async {
    final form = GlobalKey<FormState>();
    final prefix = TextEditingController(text: 'A');
    final start = TextEditingController(text: '1');
    final count = TextEditingController(text: '10');
    int? typeId = _types.keys.isEmpty ? null : _types.keys.first;
    final saved = await showFormDialog(
      context,
      StatefulBuilder(
        builder: (context, setLocal) => FormDialog(
          title: 'Dodaj više mjesta',
          formKey: form,
          saveText: 'Generiši',
          onSave: () async {
            final created = await Ui.guard(
              context,
              () => ParkingSpotProvider().generate({
                'parkingId': widget.parkingId,
                'prefix': prefix.text.trim().toUpperCase(),
                'startNumber': int.parse(start.text.trim()),
                'count': int.parse(count.text.trim()),
                'vehicleTypeId': typeId,
              }),
            );
            if (created != null && context.mounted) {
              Ui.showSuccess(context, 'Dodano mjesta: ${created.length}.');
            }
            return created != null;
          },
          children: [
            TextInput(
              controller: prefix,
              label: 'Prefiks oznake',
              helper: 'Npr. A daje oznake A01, A02...',
              validator: (v) => RegExp(r'^[A-Za-z0-9-]{0,5}$').hasMatch(v?.trim() ?? '') ? null : 'Prefiks ima najviše 5 znakova (slova, brojevi, crtica).',
            ),
            TextInput(controller: start, label: 'Početni broj', validator: Validators.integer('Početni broj', min: 0, max: 9999)),
            TextInput(controller: count, label: 'Broj mjesta', validator: Validators.integer('Broj mjesta', min: 1, max: 200)),
            SelectField<int>(label: 'Tip vozila', value: typeId, items: _types, onChanged: (v) => setLocal(() => typeId = v)),
          ],
        ),
      ),
    );
    if (saved) {
      _changed();
    }
  }

  Future<void> _edit(ParkingSpot spot) async {
    final form = GlobalKey<FormState>();
    final label = TextEditingController(text: spot.label);
    int? typeId = spot.vehicleTypeId;
    var active = spot.isActive;
    final saved = await showFormDialog(
      context,
      StatefulBuilder(
        builder: (context, setLocal) => FormDialog(
          title: 'Uredi mjesto ${spot.label}',
          formKey: form,
          onSave: () async => await Ui.guard(
                context,
                () => ParkingSpotProvider().update(spot.id, {'label': label.text.trim().toUpperCase(), 'vehicleTypeId': typeId, 'isActive': active}),
                success: 'Mjesto je sačuvano.',
              ) !=
              null,
          children: [
            TextInput(controller: label, label: 'Oznaka', validator: Validators.requiredMax('Oznaka', 10)),
            SelectField<int>(label: 'Tip vozila', value: typeId, items: _types, onChanged: (v) => setLocal(() => typeId = v)),
            SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivno'), value: active, onChanged: (v) => setLocal(() => active = v)),
          ],
        ),
      ),
    );
    if (saved) {
      _changed();
    }
  }

  Future<void> _toggle(ParkingSpot spot, bool active) async {
    final ok = await Ui.guard(context, () => ParkingSpotProvider().update(spot.id, {'label': spot.label, 'vehicleTypeId': spot.vehicleTypeId, 'isActive': active}));
    if (ok != null) {
      _changed();
    }
  }

  @override
  Widget build(BuildContext context) {
    return ListPage(
      filters: [
        FilterField(controller: _label, label: 'Oznaka', onSubmitted: _search, width: 160),
        FilterDropdown<int>(label: 'Tip vozila', value: _typeId, items: _types, onChanged: (v) => setState(() => _typeId = v)),
        FilterDropdown<bool>(label: 'Aktivno', value: _active, items: const {true: 'Aktivna', false: 'Isključena'}, onChanged: (v) => setState(() => _active = v), allText: 'Sva', width: 150),
      ],
      onSearch: _search,
      onAdd: _generate,
      addText: 'Dodaj više mjesta',
      table: PagedTable<ParkingSpot>(
        key: _table,
        pageSize: 20,
        fetch: (page, size) => ParkingSpotProvider().get(filter: {
          'parkingId': widget.parkingId,
          'label': _label.text,
          'vehicleTypeId': _typeId,
          'isActive': _active,
          'page': page,
          'pageSize': size,
          'sortBy': 'Label',
        }),
        columns: const [TableCol('Oznaka'), TableCol('Tip vozila'), TableCol('Aktivno'), TableCol('')],
        onTap: _edit,
        cells: (s) => [
          Text(s.label, style: const TextStyle(fontWeight: FontWeight.w600)),
          Text(s.vehicleTypeName),
          Switch(value: s.isActive, onChanged: (v) => _toggle(s, v)),
          RowActions(
            onEdit: () => _edit(s),
            onDelete: () => confirmDelete(context, 'mjesto ${s.label}', () => ParkingSpotProvider().remove(s.id), _table),
            canDelete: s.canDelete,
            deleteBlockedReason: s.deleteBlockedReason,
          ),
        ],
      ),
    );
  }
}
