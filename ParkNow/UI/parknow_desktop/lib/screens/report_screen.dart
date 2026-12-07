import 'dart:typed_data';

import 'package:file_picker/file_picker.dart';
import 'package:material_ui/material_ui.dart';
import 'package:printing/printing.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../providers/report_provider.dart';
import '../providers/reservation_status_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/inputs.dart';
import 'reference_screens.dart';

/// The four PDF reports: pick the type, period and filters, generate, then preview, download or print.
/// The preview renders the PDF pages as images (Printing.raster), which works with material_ui.
class ReportScreen extends StatefulWidget {
  const ReportScreen({super.key});

  @override
  State<ReportScreen> createState() => _ReportScreenState();
}

class _ReportScreenState extends State<ReportScreen> {
  static const _types = {
    ReportProvider.reservationsByParking: 'Broj rezervacija po parkingu',
    ReportProvider.revenue: 'Prihodi',
    ReportProvider.occupancy: 'Iskorištenost kapaciteta',
    ReportProvider.refunds: 'Refundacije',
  };

  final _form = GlobalKey<FormState>();
  String _type = ReportProvider.reservationsByParking;
  late DateTime? _from = DateTime(DateTime.now().year, DateTime.now().month, 1);
  late DateTime? _to = DateTime(DateTime.now().year, DateTime.now().month + 1, 0);
  int? _cityId;
  int? _zoneId;
  int? _statusId;
  int? _parkingId;
  String _groupBy = 'Parking';
  String? _cancelledBy;
  Map<int, String> _cities = {};
  Map<int, String> _zones = {};
  Map<int, String> _statuses = {};
  Map<int, String> _parkings = {};

  bool _loading = false;
  Uint8List? _pdf;
  List<Uint8List> _pages = [];

  @override
  void initState() {
    super.initState();
    loadCityOptions().then((c) => mounted ? setState(() => _cities = c) : null).catchError((_) => null);
    loadParkingOptions().then((p) => mounted ? setState(() => _parkings = p) : null).catchError((_) => null);
    ReservationStatusProvider().get(filter: {'pageSize': 20}).then((r) {
      if (mounted) {
        setState(() => _statuses = {for (final s in r.items) s.id: s.name});
      }
    }).catchError((_) {});
  }

  Future<void> _onCity(int? cityId) async {
    setState(() {
      _cityId = cityId;
      _zoneId = null;
      _parkingId = null;
    });
    final zones = await Ui.guard(context, () => loadZoneOptions(cityId: cityId));
    if (!mounted) {
      return;
    }
    final parkings = await Ui.guard(context, () => loadParkingOptions(cityId: cityId));
    if (mounted) {
      setState(() {
        _zones = cityId == null ? {} : zones ?? {};
        _parkings = parkings ?? _parkings;
      });
    }
  }

  Map<String, dynamic> get _filter => {
        'from': Fmt.apiDate(_from!),
        'to': Fmt.apiDate(_to!),
        if (_type == ReportProvider.reservationsByParking) ...{'cityId': _cityId, 'zoneId': _zoneId, 'statusId': _statusId},
        if (_type == ReportProvider.revenue) 'groupBy': _groupBy,
        if (_type == ReportProvider.occupancy) ...{'cityId': _cityId, 'parkingId': _parkingId},
        if (_type == ReportProvider.refunds) 'cancelledBy': _cancelledBy,
      };

  String get _fileName => '${_type.toLowerCase()}-${Fmt.apiDate(_from!)}_${Fmt.apiDate(_to!)}.pdf';

  Future<void> _generate() async {
    if (!_form.currentState!.validate()) {
      return;
    }
    setState(() {
      _loading = true;
      _pdf = null;
      _pages = [];
    });
    final pdf = await Ui.guard(context, () => ReportProvider().download(_type, _filter));
    List<Uint8List> pages = [];
    if (pdf != null) {
      try {
        await for (final page in Printing.raster(pdf, dpi: 110)) {
          pages.add(await page.toPng());
        }
      } catch (_) {
        // Preview is optional: download and print still work.
        pages = [];
      }
    }
    if (mounted) {
      setState(() {
        _loading = false;
        _pdf = pdf;
        _pages = pages;
      });
    }
  }

  Future<void> _download() async {
    final saved = await Ui.guard(context, () => FilePicker.saveFile(fileName: _fileName, bytes: _pdf!, mimeType: 'application/pdf', allowedExtensions: ['pdf']));
    if (saved != null && mounted) {
      Ui.showSuccess(context, 'PDF je sačuvan.');
    }
  }

  Future<void> _print() => Ui.guard(context, () => Printing.layoutPdf(name: _fileName, onLayout: (_) async => _pdf!));

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Izvještaji',
      selected: MenuEntry.reports,
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 360,
            child: Card(
              margin: const EdgeInsets.all(16),
              child: SingleChildScrollView(
                padding: const EdgeInsets.all(16),
                child: Form(
                  key: _form,
                  autovalidateMode: AutovalidateMode.onUserInteraction,
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      SelectField<String>(label: 'Izvještaj', value: _type, items: _types, onChanged: (v) => setState(() => _type = v ?? _type)),
                      const SizedBox(height: 14),
                      DateField(label: 'Od datuma', value: _from, onChanged: (v) => setState(() => _from = v)),
                      const SizedBox(height: 14),
                      DateField(
                        label: 'Do datuma',
                        value: _to,
                        onChanged: (v) => setState(() => _to = v),
                        validator: (v) {
                          if (v == null || _from == null) {
                            return null;
                          }
                          if (v.isBefore(_from!)) {
                            return 'Datum do mora biti nakon datuma od.';
                          }
                          return v.difference(_from!).inDays >= 366 ? 'Period može biti najviše godinu dana.' : null;
                        },
                      ),
                      const SizedBox(height: 14),
                      if (_type == ReportProvider.reservationsByParking || _type == ReportProvider.occupancy) ...[
                        SelectField<int>(label: 'Grad', value: _cityId, items: _cities, required: false, noneText: 'Svi gradovi', onChanged: _onCity),
                        const SizedBox(height: 14),
                      ],
                      if (_type == ReportProvider.reservationsByParking) ...[
                        SelectField<int>(label: 'Zona', value: _zoneId, items: _zones, required: false, noneText: 'Sve zone', onChanged: (v) => setState(() => _zoneId = v)),
                        const SizedBox(height: 14),
                        SelectField<int>(label: 'Status', value: _statusId, items: _statuses, required: false, noneText: 'Svi statusi', onChanged: (v) => setState(() => _statusId = v)),
                      ],
                      if (_type == ReportProvider.occupancy)
                        SelectField<int>(label: 'Parking', value: _parkingId, items: _parkings, required: false, noneText: 'Svi parkinzi', onChanged: (v) => setState(() => _parkingId = v)),
                      if (_type == ReportProvider.revenue)
                        SelectField<String>(label: 'Grupisanje', value: _groupBy, items: const {'Parking': 'Po parkingu', 'Zone': 'Po zoni'}, onChanged: (v) => setState(() => _groupBy = v ?? 'Parking')),
                      if (_type == ReportProvider.refunds)
                        SelectField<String>(
                          label: 'Ko je otkazao',
                          value: _cancelledBy,
                          items: const {'User': 'Korisnik', 'Admin': 'Administrator'},
                          required: false,
                          noneText: 'Svi',
                          onChanged: (v) => setState(() => _cancelledBy = v),
                        ),
                      const SizedBox(height: 20),
                      FilledButton.icon(
                        onPressed: _loading ? null : _generate,
                        icon: _loading ? const SizedBox(width: 16, height: 16, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.picture_as_pdf),
                        label: const Text('Generiši'),
                      ),
                      if (_pdf != null) ...[
                        const SizedBox(height: 12),
                        OutlinedButton.icon(onPressed: _download, icon: const Icon(Icons.download), label: const Text('Preuzmi')),
                        const SizedBox(height: 8),
                        OutlinedButton.icon(onPressed: _print, icon: const Icon(Icons.print), label: const Text('Štampaj')),
                      ],
                    ],
                  ),
                ),
              ),
            ),
          ),
          Expanded(
            child: Container(
              margin: const EdgeInsets.fromLTRB(0, 16, 16, 16),
              decoration: BoxDecoration(color: Theme.of(context).colorScheme.surfaceContainerHighest, borderRadius: BorderRadius.circular(12)),
              child: _pages.isNotEmpty
                  ? ListView(
                      padding: const EdgeInsets.all(16),
                      children: _pages
                          .map((png) => Center(
                                child: Container(
                                  margin: const EdgeInsets.only(bottom: 16),
                                  decoration: const BoxDecoration(boxShadow: [BoxShadow(blurRadius: 6, color: Colors.black26)]),
                                  child: Image.memory(png, width: 800),
                                ),
                              ))
                          .toList(),
                    )
                  : Center(
                      child: Text(
                        _loading
                            ? 'Generišem izvještaj...'
                            : _pdf != null
                                ? 'Pregled nije dostupan na ovom uređaju. Izvještaj možete preuzeti ili štampati.'
                                : 'Odaberite izvještaj i period, pa kliknite "Generiši".',
                      ),
                    ),
            ),
          ),
        ],
      ),
    );
  }
}
