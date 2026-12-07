import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:material_ui/material_ui.dart';

import '../models/geocoding_result.dart';
import '../providers/parking_provider.dart';
import '../utils/ui_helpers.dart';

class MapPickResult {
  final double latitude;
  final double longitude;
  final String? address;

  const MapPickResult(this.latitude, this.longitude, this.address);
}

/// Modal with an OpenStreetMap map: click to place the marker or search an address (API geocoding).
class MapPickerDialog extends StatefulWidget {
  final double? latitude;
  final double? longitude;
  final String? initialQuery;

  const MapPickerDialog({super.key, this.latitude, this.longitude, this.initialQuery});

  @override
  State<MapPickerDialog> createState() => _MapPickerDialogState();
}

class _MapPickerDialogState extends State<MapPickerDialog> {
  static const _sarajevo = LatLng(43.8563, 18.4131);
  static const _minLat = 42.4, _maxLat = 45.4, _minLng = 15.6, _maxLng = 19.8;

  final _map = MapController();
  late final _query = TextEditingController(text: widget.initialQuery);
  LatLng? _point;
  String? _address;
  List<GeocodingResult> _results = [];
  bool _searching = false;

  @override
  void initState() {
    super.initState();
    if (widget.latitude != null && widget.longitude != null) {
      _point = LatLng(widget.latitude!, widget.longitude!);
    }
  }

  bool get _insideBih => _point != null && _point!.latitude >= _minLat && _point!.latitude <= _maxLat && _point!.longitude >= _minLng && _point!.longitude <= _maxLng;

  Future<void> _search() async {
    if (_query.text.trim().length < 3) {
      return;
    }
    setState(() => _searching = true);
    final results = await Ui.guard(context, () => ParkingProvider().geocode(_query.text.trim()));
    if (!mounted) {
      return;
    }
    setState(() {
      _searching = false;
      _results = results ?? [];
    });
    if (results != null && results.isEmpty) {
      Ui.showError(context, 'Adresa nije pronađena. Kliknite na mapu da odaberete lokaciju.');
    }
  }

  void _select(GeocodingResult result) {
    setState(() {
      _point = LatLng(result.latitude, result.longitude);
      _address = result.displayName;
      _results = [];
    });
    _map.move(_point!, 17);
  }

  @override
  Widget build(BuildContext context) {
    return Dialog(
      child: SizedBox(
        width: 900,
        height: 640,
        child: Column(
          children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(24, 16, 8, 8),
              child: Row(
                children: [
                  Expanded(child: Text('Lokacija parkinga', style: Theme.of(context).textTheme.titleLarge)),
                  IconButton(tooltip: 'Zatvori', icon: const Icon(Icons.close), onPressed: () => Navigator.pop(context)),
                ],
              ),
            ),
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 24),
              child: Row(
                children: [
                  Expanded(
                    child: TextField(
                      controller: _query,
                      decoration: const InputDecoration(labelText: 'Pretraga adrese', prefixIcon: Icon(Icons.search), isDense: true),
                      onSubmitted: (_) => _search(),
                    ),
                  ),
                  const SizedBox(width: 8),
                  FilledButton.tonal(onPressed: _searching ? null : _search, child: const Text('Traži')),
                ],
              ),
            ),
            if (_results.isNotEmpty)
              ConstrainedBox(
                constraints: const BoxConstraints(maxHeight: 160),
                child: ListView(
                  shrinkWrap: true,
                  padding: const EdgeInsets.symmetric(horizontal: 24),
                  children: _results.map((r) => ListTile(dense: true, leading: const Icon(Icons.place_outlined), title: Text(r.displayName), onTap: () => _select(r))).toList(),
                ),
              ),
            const SizedBox(height: 8),
            Expanded(
              child: Padding(
                padding: const EdgeInsets.symmetric(horizontal: 24),
                child: ClipRRect(
                  borderRadius: BorderRadius.circular(8),
                  child: Stack(
                    children: [
                      FlutterMap(
                        mapController: _map,
                        options: MapOptions(
                          initialCenter: _point ?? _sarajevo,
                          initialZoom: _point == null ? 12 : 16,
                          onTap: (_, latLng) => setState(() {
                            _point = latLng;
                            _address = null;
                          }),
                        ),
                        children: [
                          TileLayer(urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png', userAgentPackageName: 'ba.parknow.desktop'),
                          if (_point != null)
                            MarkerLayer(markers: [Marker(point: _point!, width: 40, height: 40, alignment: Alignment.topCenter, child: const Icon(Icons.location_on, color: Colors.red, size: 40))]),
                        ],
                      ),
                      Positioned(
                        right: 4,
                        bottom: 4,
                        child: Container(color: Colors.white70, padding: const EdgeInsets.all(2), child: const Text('© OpenStreetMap saradnici', style: TextStyle(fontSize: 11))),
                      ),
                    ],
                  ),
                ),
              ),
            ),
            Padding(
              padding: const EdgeInsets.fromLTRB(24, 8, 24, 16),
              child: Row(
                children: [
                  Expanded(
                    child: Text(
                      _point == null
                          ? 'Kliknite na mapu da postavite lokaciju.'
                          : _insideBih
                              ? '${_point!.latitude.toStringAsFixed(6)}, ${_point!.longitude.toStringAsFixed(6)}${_address == null ? '' : '\n$_address'}'
                              : 'Lokacija mora biti u Bosni i Hercegovini.',
                      style: TextStyle(color: _point != null && !_insideBih ? Theme.of(context).colorScheme.error : null),
                    ),
                  ),
                  TextButton(onPressed: () => Navigator.pop(context), child: const Text('Odustani')),
                  const SizedBox(width: 8),
                  FilledButton(
                    onPressed: _insideBih ? () => Navigator.pop(context, MapPickResult(_point!.latitude, _point!.longitude, _address)) : null,
                    child: const Text('Potvrdi lokaciju'),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
