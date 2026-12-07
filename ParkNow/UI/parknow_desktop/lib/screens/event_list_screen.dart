import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/parking_event.dart';
import '../providers/event_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// Events at parkings (concerts, matches): reserved spots, special rate or closed parking.
class EventListScreen extends StatefulWidget {
  const EventListScreen({super.key});

  @override
  State<EventListScreen> createState() => _EventListScreenState();
}

class _EventListScreenState extends State<EventListScreen> {
  final _table = GlobalKey<PagedTableState<ParkingEvent>>();
  final _name = TextEditingController();
  int? _parkingId;
  DateTime? _from;
  DateTime? _to;
  Map<int, String> _parkings = {};

  @override
  void initState() {
    super.initState();
    loadParkingOptions().then((p) => mounted ? setState(() => _parkings = p) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([ParkingEvent? event]) async {
    if (await showFormDialog(context, EventFormDialog(event: event, parkings: _parkings))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Eventi',
      selected: MenuEntry.events,
      child: ListPage(
        filters: [
          FilterField(controller: _name, label: 'Naziv', onSubmitted: _search),
          FilterDropdown<int>(label: 'Parking', value: _parkingId, items: _parkings, onChanged: (v) => setState(() => _parkingId = v), width: 240),
          SizedBox(width: 170, child: DateField(label: 'Od datuma', value: _from, required: false, onChanged: (v) => setState(() => _from = v))),
          SizedBox(width: 170, child: DateField(label: 'Do datuma', value: _to, required: false, onChanged: (v) => setState(() => _to = v))),
        ],
        onSearch: _search,
        onAdd: _parkings.isEmpty ? null : () => _edit(),
        table: PagedTable<ParkingEvent>(
          key: _table,
          fetch: (page, size) => EventProvider().get(filter: {
            'name': _name.text,
            'parkingId': _parkingId,
            'dateFrom': _from,
            'dateTo': _to?.add(const Duration(days: 1)),
            'page': page,
            'pageSize': size,
          }),
          columns: const [TableCol('Slika'), TableCol('Naziv'), TableCol('Parking'), TableCol('Period'), TableCol('Popunjenost'), TableCol('Satnica', numeric: true), TableCol('Parking'), TableCol('')],
          onTap: _edit,
          cells: (e) => [
            e.hasImage ? AuthImage('Events/${e.id}/Image', width: 56, height: 40) : const NoImage(size: 40),
            Text(e.name, style: const TextStyle(fontWeight: FontWeight.w600)),
            Text('${e.parkingName}, ${e.cityName}'),
            Text('${Fmt.dateTime(e.startTime)} - ${Fmt.dateTime(e.endTime)}'),
            Text(e.isClosed ? '-' : '${e.reservationsCount} / ${e.reservedSpotsCount} (slobodno ${e.freeSpots})'),
            Text(e.specialHourlyRate == null ? 'Redovna' : Fmt.money(e.specialHourlyRate)),
            e.isClosed ? const StatusChip('Zatvoren', Colors.red) : const StatusChip('Otvoren', Colors.green),
            RowActions(
              onEdit: () => _edit(e),
              onDelete: () => confirmDelete(context, 'event "${e.name}"', () => EventProvider().remove(e.id), _table),
              canDelete: e.canDelete,
              deleteBlockedReason: e.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

class EventFormDialog extends StatefulWidget {
  final ParkingEvent? event;
  final Map<int, String> parkings;

  const EventFormDialog({super.key, this.event, required this.parkings});

  @override
  State<EventFormDialog> createState() => _EventFormDialogState();
}

class _EventFormDialogState extends State<EventFormDialog> {
  final _form = GlobalKey<FormState>();
  late ParkingEvent? e = widget.event;
  late final _name = TextEditingController(text: e?.name);
  late final _description = TextEditingController(text: e?.description);
  late final _spots = TextEditingController(text: (e?.reservedSpotsCount ?? 0).toString());
  late final _rate = TextEditingController(text: e?.specialHourlyRate == null ? '' : Fmt.decimal(e!.specialHourlyRate, 2));
  late int? _parkingId = e?.parkingId;
  late DateTime? _start = e?.startTime.toLocal();
  late DateTime? _end = e?.endTime.toLocal();
  late bool _closed = e?.isClosed ?? false;

  Future<void> _image() async {
    final file = await pickImage(context);
    if (file == null || e == null || !mounted) {
      return;
    }
    final updated = await Ui.guard(context, () => EventProvider().setImage(e!.id, file.bytes, file.name), success: 'Slika je postavljena.');
    if (updated != null && mounted) {
      AuthImage.evict('Events/${e!.id}/Image');
      setState(() => e = updated);
    }
  }

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: e == null ? 'Novi event' : 'Uredi event',
      formKey: _form,
      width: 600,
      onSave: () async {
        final request = {
          'name': _name.text.trim(),
          'description': _description.text.trim().isEmpty ? null : _description.text.trim(),
          'parkingId': _parkingId,
          'startTime': _start!.toUtc().toIso8601String(),
          'endTime': _end!.toUtc().toIso8601String(),
          'reservedSpotsCount': _closed ? 0 : int.parse(_spots.text.trim()),
          'specialHourlyRate': _closed || _rate.text.trim().isEmpty ? null : Validators.parseDouble(_rate.text),
          'isClosed': _closed,
        };
        final provider = EventProvider();
        return await Ui.guard(context, () => e == null ? provider.insert(request) : provider.update(e!.id, request), success: 'Event je sačuvan.') != null;
      },
      children: [
        if (e != null)
          Row(
            children: [
              e!.hasImage ? AuthImage('Events/${e!.id}/Image', width: 120, height: 80) : const NoImage(size: 80),
              const SizedBox(width: 12),
              OutlinedButton.icon(onPressed: _image, icon: const Icon(Icons.image_outlined), label: Text(e!.hasImage ? 'Promijeni sliku' : 'Dodaj sliku')),
            ],
          )
        else
          Text('Sliku možete dodati nakon što sačuvate event.', style: Theme.of(context).textTheme.bodySmall),
        TextInput(controller: _name, label: 'Naziv', validator: Validators.requiredMax('Naziv', 100)),
        TextInput(controller: _description, label: 'Opis', maxLines: 3, validator: (v) => (v?.length ?? 0) > 1000 ? 'Opis može imati najviše 1000 znakova.' : null),
        SelectField<int>(label: 'Parking', value: _parkingId, items: widget.parkings, onChanged: (v) => setState(() => _parkingId = v)),
        Row(
          children: [
            Expanded(child: DateField(label: 'Početak', value: _start, withTime: true, onChanged: (v) => setState(() => _start = v))),
            const SizedBox(width: 12),
            Expanded(
              child: DateField(
                label: 'Kraj',
                value: _end,
                withTime: true,
                onChanged: (v) => setState(() => _end = v),
                validator: (v) {
                  if (v == null || _start == null) {
                    return null;
                  }
                  if (!v.isAfter(_start!)) {
                    return 'Kraj događaja mora biti nakon početka.';
                  }
                  return v.difference(_start!).inDays > 14 ? 'Događaj može trajati najviše 14 dana.' : null;
                },
              ),
            ),
          ],
        ),
        SwitchListTile(
          contentPadding: EdgeInsets.zero,
          title: const Text('Zatvori parking za javnost'),
          subtitle: const Text('Za vrijeme eventa niko ne može rezervisati mjesto na ovom parkingu.'),
          value: _closed,
          onChanged: (v) => setState(() => _closed = v),
        ),
        if (!_closed)
          Row(
            children: [
              Expanded(child: TextInput(controller: _spots, label: 'Mjesta za posjetioce eventa', validator: Validators.integer('Broj mjesta', min: 0))),
              const SizedBox(width: 12),
              Expanded(child: TextInput(controller: _rate, label: 'Posebna satnica (KM)', helper: 'Prazno = redovne tarife', validator: Validators.number('Satnica', required: false, min: 0, max: 100))),
            ],
          ),
      ],
    );
  }
}
