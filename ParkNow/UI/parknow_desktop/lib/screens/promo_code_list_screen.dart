import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/promo_code.dart';
import '../providers/promo_code_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/form_dialog.dart';
import '../widgets/inputs.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// Promo codes with usage statistics (times used, total discount given).
class PromoCodeListScreen extends StatefulWidget {
  const PromoCodeListScreen({super.key});

  @override
  State<PromoCodeListScreen> createState() => _PromoCodeListScreenState();
}

class _PromoCodeListScreenState extends State<PromoCodeListScreen> {
  final _table = GlobalKey<PagedTableState<PromoCode>>();
  final _code = TextEditingController();
  bool? _active;
  DateTime? _validOn;

  void _search() => _table.currentState?.reload(firstPage: true);

  Future<void> _edit([PromoCode? promo]) async {
    if (await showFormDialog(context, PromoCodeFormDialog(promo: promo))) {
      _table.currentState?.reload();
    }
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Promo kodovi',
      selected: MenuEntry.promoCodes,
      child: ListPage(
        filters: [
          FilterField(controller: _code, label: 'Kod', onSubmitted: _search, width: 180),
          FilterDropdown<bool>(label: 'Aktivan', value: _active, items: const {true: 'Aktivni', false: 'Neaktivni'}, onChanged: (v) => setState(() => _active = v), width: 160),
          SizedBox(width: 190, child: DateField(label: 'Važeći na datum', value: _validOn, required: false, onChanged: (v) => setState(() => _validOn = v))),
        ],
        onSearch: _search,
        onAdd: () => _edit(),
        table: PagedTable<PromoCode>(
          key: _table,
          fetch: (page, size) => PromoCodeProvider().get(filter: {'code': _code.text, 'isActive': _active, 'validOn': _validOn?.add(const Duration(hours: 12)), 'page': page, 'pageSize': size}),
          columns: const [TableCol('Kod'), TableCol('Popust'), TableCol('Važi'), TableCol('Korišten', numeric: true), TableCol('Ukupan popust', numeric: true), TableCol('Status'), TableCol('')],
          onTap: _edit,
          cells: (p) => [
            Text(p.code, style: const TextStyle(fontWeight: FontWeight.w600, letterSpacing: 1)),
            Text(p.discountType == 1 ? '${Fmt.decimal(p.discountValue, 0)} %' : Fmt.money(p.discountValue)),
            Text('${Fmt.date(p.validFrom)} - ${Fmt.date(p.validTo)}'),
            Text(p.maxUses == null ? '${p.usedCount}' : '${p.usedCount} / ${p.maxUses}'),
            Text(Fmt.money(p.totalDiscount)),
            p.isValidNow ? const StatusChip('Važeći', Colors.green) : StatusChip(p.isActive ? 'Nije u periodu' : 'Neaktivan', Colors.grey),
            RowActions(
              onEdit: () => _edit(p),
              onDelete: () => confirmDelete(context, 'promo kod ${p.code}', () => PromoCodeProvider().remove(p.id), _table),
              canDelete: p.canDelete,
              deleteBlockedReason: p.deleteBlockedReason,
            ),
          ],
        ),
      ),
    );
  }
}

class PromoCodeFormDialog extends StatefulWidget {
  final PromoCode? promo;

  const PromoCodeFormDialog({super.key, this.promo});

  @override
  State<PromoCodeFormDialog> createState() => _PromoCodeFormDialogState();
}

class _PromoCodeFormDialogState extends State<PromoCodeFormDialog> {
  final _form = GlobalKey<FormState>();
  late final PromoCode? p = widget.promo;
  late final _code = TextEditingController(text: p?.code);
  late final _description = TextEditingController(text: p?.description);
  late final _value = TextEditingController(text: p == null ? '' : Fmt.decimal(p!.discountValue, 2));
  late final _maxUses = TextEditingController(text: p?.maxUses?.toString());
  late final _minAmount = TextEditingController(text: p?.minReservationAmount == null ? '' : Fmt.decimal(p!.minReservationAmount, 2));
  late int? _type = p?.discountType ?? 1;
  late DateTime? _from = p?.validFrom.toLocal() ?? DateTime.now();
  late DateTime? _to = p?.validTo.toLocal() ?? DateTime.now().add(const Duration(days: 30));
  late bool _active = p?.isActive ?? true;

  @override
  Widget build(BuildContext context) {
    return FormDialog(
      title: p == null ? 'Novi promo kod' : 'Uredi promo kod',
      formKey: _form,
      onSave: () async {
        final request = {
          'code': _code.text.trim().toUpperCase(),
          'description': _description.text.trim().isEmpty ? null : _description.text.trim(),
          'discountType': _type,
          'discountValue': Validators.parseDouble(_value.text),
          'validFrom': DateTime(_from!.year, _from!.month, _from!.day).toUtc().toIso8601String(),
          'validTo': DateTime(_to!.year, _to!.month, _to!.day, 23, 59, 59).toUtc().toIso8601String(),
          'maxUses': _maxUses.text.trim().isEmpty ? null : int.parse(_maxUses.text.trim()),
          'minReservationAmount': _minAmount.text.trim().isEmpty ? null : Validators.parseDouble(_minAmount.text),
          'isActive': _active,
        };
        final provider = PromoCodeProvider();
        return await Ui.guard(context, () => p == null ? provider.insert(request) : provider.update(p!.id, request), success: 'Promo kod je sačuvan.') != null;
      },
      children: [
        TextInput(
          controller: _code,
          label: 'Kod',
          validator: (v) => RegExp(r'^[A-Za-z0-9]{3,30}$').hasMatch(v?.trim() ?? '') ? null : 'Kod može imati 3 do 30 slova i brojeva, bez razmaka.',
        ),
        TextInput(controller: _description, label: 'Opis', maxLines: 2, validator: (v) => (v?.length ?? 0) > 300 ? 'Opis može imati najviše 300 znakova.' : null),
        Row(
          children: [
            Expanded(child: SelectField<int>(label: 'Tip popusta', value: _type, items: Labels.discountTypes, onChanged: (v) => setState(() => _type = v))),
            const SizedBox(width: 12),
            Expanded(
              child: TextInput(
                controller: _value,
                label: _type == 1 ? 'Vrijednost (%)' : 'Vrijednost (KM)',
                validator: _type == 1 ? Validators.number('Vrijednost', min: 0.01, max: 100) : Validators.number('Vrijednost', min: 0.01, max: 1000),
              ),
            ),
          ],
        ),
        Row(
          children: [
            Expanded(child: DateField(label: 'Važi od', value: _from, onChanged: (v) => setState(() => _from = v))),
            const SizedBox(width: 12),
            Expanded(
              child: DateField(
                label: 'Važi do',
                value: _to,
                onChanged: (v) => setState(() => _to = v),
                validator: (v) => v != null && _from != null && v.isBefore(_from!) ? 'Kraj važenja mora biti nakon početka.' : null,
              ),
            ),
          ],
        ),
        Row(
          children: [
            Expanded(child: TextInput(controller: _maxUses, label: 'Najviše korištenja', helper: 'Prazno = neograničeno', validator: Validators.integer('Broj korištenja', required: false, min: 1))),
            const SizedBox(width: 12),
            Expanded(child: TextInput(controller: _minAmount, label: 'Minimalan iznos (KM)', helper: 'Prazno = bez minimuma', validator: Validators.number('Minimalan iznos', required: false, min: 0))),
          ],
        ),
        SwitchListTile(contentPadding: EdgeInsets.zero, title: const Text('Aktivan'), value: _active, onChanged: (v) => setState(() => _active = v)),
      ],
    );
  }
}
