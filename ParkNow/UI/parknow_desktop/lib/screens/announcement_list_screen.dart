import 'dart:typed_data';

import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/announcement.dart';
import '../providers/announcement_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// News for users. Publishing sends a notification to users of the chosen city (or everyone).
class AnnouncementListScreen extends StatefulWidget {
  const AnnouncementListScreen({super.key});

  @override
  State<AnnouncementListScreen> createState() => _AnnouncementListScreenState();
}

class _AnnouncementListScreenState extends State<AnnouncementListScreen> {
  final _table = GlobalKey<PagedTableState<Announcement>>();
  final _title = TextEditingController();
  int? _cityId;
  DateTime? _from;
  Map<int, String> _cities = {};

  @override
  void initState() {
    super.initState();
    loadCityOptions().then((c) => mounted ? setState(() => _cities = c) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([Announcement? a]) async {
    if (await showFormDialog(context, AnnouncementFormDialog(announcement: a, cities: _cities))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Obavijesti',
      selected: MenuEntry.announcements,
      child: ListPage(
        filters: [
          FilterField(controller: _title, label: 'Naslov', onSubmitted: _search),
          FilterDropdown<int>(label: 'Grad', value: _cityId, items: _cities, onChanged: (v) => setState(() => _cityId = v)),
          SizedBox(width: 170, child: DateField(label: 'Objavljeno od', value: _from, required: false, onChanged: (v) => setState(() => _from = v))),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        addText: 'Nova obavijest',
        table: PagedTable<Announcement>(
          key: _table,
          fetch: (page, size) => AnnouncementProvider().get(filter: {'title': _title.text, 'cityId': _cityId, 'dateFrom': _from, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Slika'), TableCol('Naslov'), TableCol('Grad'), TableCol('Objavljeno'), TableCol('Autor'), TableCol('')],
          onTap: _edit,
          cells: (a) => [
            a.hasImage ? AuthImage('Announcements/${a.id}/Image', width: 56, height: 40) : const NoImage(size: 40),
            SizedBox(width: 320, child: Text(a.title, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.w600))),
            Text(a.cityName ?? 'Svi gradovi'),
            Text(Fmt.dateTime(a.publishedAt)),
            Text(a.createdByName),
            RowActions(onEdit: () => _edit(a), onDelete: () => confirmDelete(context, 'obavijest "${a.title}"', () => AnnouncementProvider().remove(a.id), _table)),
          ],
        ),
      ),
    );
  }
}

class AnnouncementFormDialog extends StatefulWidget {
  final Announcement? announcement;
  final Map<int, String> cities;

  const AnnouncementFormDialog({super.key, this.announcement, required this.cities});

  @override
  State<AnnouncementFormDialog> createState() => _AnnouncementFormDialogState();
}

class _AnnouncementFormDialogState extends State<AnnouncementFormDialog> {
  final _form = GlobalKey<FormState>();
  late Announcement? a = widget.announcement;
  late final _title = TextEditingController(text: a?.title);
  late final _content = TextEditingController(text: a?.content);
  late int? _cityId = a?.cityId;
  ({Uint8List bytes, String name})? _newImage;

  Future<void> _pick() async {
    final file = await pickImage(context);
    if (file != null) {
      setState(() => _newImage = (bytes: file.bytes, name: file.name));
    }
  }

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: a == null ? 'Nova obavijest' : 'Uredi obavijest',
      formKey: _form,
      width: 620,
      saveText: a == null ? 'Objavi' : 'Sačuvaj',
      onSave: () async {
        final request = {'title': _title.text.trim(), 'content': _content.text.trim(), 'cityId': _cityId};
        final provider = AnnouncementProvider();
        final saved = await Ui.guard(context, () => a == null ? provider.insert(request) : provider.update(a!.id, request));
        if (saved == null || !context.mounted) {
          return false;
        }
        final image = _newImage;
        if (image != null) {
          AuthImage.evict('Announcements/${saved.id}/Image');
          await Ui.guard(context, () => provider.setImage(saved.id, image.bytes, image.name));
        }
        if (context.mounted) {
          Ui.showSuccess(context, a == null ? 'Obavijest je objavljena i korisnici su obaviješteni.' : 'Obavijest je sačuvana.');
        }
        return true;
      },
      children: [
        TextInput(controller: _title, label: 'Naslov', validator: Validators.requiredMax('Naslov', 100)),
        TextInput(controller: _content, label: 'Tekst', maxLines: 6, validator: Validators.requiredMax('Tekst', 4000)),
        SelectField<int>(
          label: 'Grad',
          value: _cityId,
          items: widget.cities,
          required: false,
          noneText: 'Svi gradovi',
          onChanged: (v) => setState(() => _cityId = v),
        ),
        Row(
          children: [
            if (_newImage != null)
              const Icon(Icons.check_circle, color: Colors.green)
            else if (a?.hasImage == true)
              AuthImage('Announcements/${a!.id}/Image', width: 100, height: 66)
            else
              const NoImage(size: 66),
            const SizedBox(width: 12),
            OutlinedButton.icon(onPressed: _pick, icon: const Icon(Icons.image_outlined), label: Text(_newImage != null ? _newImage!.name : 'Odaberi sliku')),
          ],
        ),
        if (a == null) Text('Objava šalje notifikaciju korisnicima odabranog grada, ili svima ako grad nije odabran.', style: Theme.of(context).textTheme.bodySmall),
      ],
    );
  }
}
