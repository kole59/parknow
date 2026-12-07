import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/city.dart';
import '../models/parking.dart';
import '../models/recommendation.dart';
import '../models/zone.dart';
import '../providers/auth_provider.dart';
import '../providers/city_provider.dart';
import '../providers/favorite_provider.dart';
import '../providers/parking_provider.dart';
import '../providers/zone_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'parking_details_screen.dart';

/// Start tab: OpenStreetMap of BiH with parking markers (green = free spots in the next hour,
/// red = full), city and zone chips, a card for the tapped parking and "Preporučeno za vas".
/// Markers reload when the server reports a change in availability (SignalR).
class MapScreen extends StatefulWidget {
  const MapScreen({super.key});

  @override
  State<MapScreen> createState() => _MapScreenState();
}

class _MapScreenState extends State<MapScreen> {
  static const _bihCenter = LatLng(43.9, 17.8);

  final _map = MapController();
  List<City> _cities = [];
  List<Zone> _zones = [];
  List<Parking> _parkings = [];
  List<ParkingRecommendation> _recommended = [];
  int? _cityId;
  int? _zoneId;
  Parking? _selected;
  bool _loading = true;
  int _seenAvailability = 0;
  RealtimeService? _realtime;

  @override
  void initState() {
    super.initState();
    _cityId = AuthProvider.currentUser?.cityId;
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenAvailability = _realtime!.availabilityVersion;
    _loadAll();
  }

  @override
  void dispose() {
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void _onRealtime() {
    if (_realtime!.availabilityVersion != _seenAvailability && mounted) {
      _seenAvailability = _realtime!.availabilityVersion;
      _loadParkings(moveCamera: false);
    }
  }

  Future<void> _loadAll() async {
    final cities = await Ui.guard(context, () => CityProvider().get(filter: {'isActive': true, 'pageSize': 100}));
    if (!mounted) {
      return;
    }
    setState(() => _cities = cities?.items ?? []);
    await Future.wait([_loadZones(), _loadParkings()]);
    await _loadRecommendations();
  }

  Future<void> _loadZones() async {
    if (_cityId == null) {
      setState(() => _zones = []);
      return;
    }
    final zones = await Ui.guard(context, () => ZoneProvider().get(filter: {'cityId': _cityId, 'pageSize': 100}));
    if (mounted) {
      setState(() => _zones = zones?.items ?? []);
    }
  }

  Future<void> _loadParkings({bool moveCamera = true}) async {
    setState(() => _loading = true);
    final now = DateTime.now();
    final result = await Ui.guard(
      context,
      () => ParkingProvider().get(filter: {
        'isActive': true,
        'cityId': _cityId,
        'zoneId': _zoneId,
        'from': now,
        'to': now.add(const Duration(hours: 1)),
        'pageSize': 100,
      }),
    );
    if (!mounted) {
      return;
    }
    setState(() {
      _loading = false;
      if (result != null) {
        _parkings = result.items;
        if (_selected != null) {
          _selected = _parkings.where((p) => p.id == _selected!.id).firstOrNull;
        }
      }
    });
    if (moveCamera) {
      _fitCamera();
    }
  }

  Future<void> _loadRecommendations() async {
    // Without GPS the app recommends around the parkings shown for the chosen city (or the centre of BiH).
    final center = _parkings.isEmpty
        ? _bihCenter
        : LatLng(_parkings.map((p) => p.latitude).reduce((a, b) => a + b) / _parkings.length,
            _parkings.map((p) => p.longitude).reduce((a, b) => a + b) / _parkings.length);
    final now = DateTime.now();
    final items = await Ui.guard(
      context,
      () => ParkingProvider().recommendations(latitude: center.latitude, longitude: center.longitude, from: now, to: now.add(const Duration(hours: 1))),
    );
    if (mounted && items != null) {
      setState(() => _recommended = items);
    }
  }

  void _fitCamera() {
    if (_parkings.isEmpty) {
      return;
    }
    if (_parkings.length == 1) {
      _map.move(LatLng(_parkings.first.latitude, _parkings.first.longitude), 15);
      return;
    }
    final bounds = LatLngBounds.fromPoints(_parkings.map((p) => LatLng(p.latitude, p.longitude)).toList());
    _map.fitCamera(CameraFit.bounds(bounds: bounds, padding: const EdgeInsets.all(48), maxZoom: 15));
  }

  Future<void> _selectCity(int? id) async {
    setState(() {
      _cityId = id;
      _zoneId = null;
      _selected = null;
    });
    await Future.wait([_loadZones(), _loadParkings()]);
    await _loadRecommendations();
  }

  Future<void> _selectZone(int? id) async {
    setState(() {
      _zoneId = id;
      _selected = null;
    });
    await _loadParkings();
  }

  Future<void> _toggleFavorite(Parking p) async {
    final provider = FavoriteProvider();
    final ok = await Ui.guard(context, () => (p.isFavorite ? provider.removeByParking(p.id) : provider.add(p.id)).then((_) => true),
        success: p.isFavorite ? 'Uklonjeno iz favorita.' : 'Dodano u favorite.');
    if (ok == true) {
      _loadParkings(moveCamera: false);
    }
  }

  Future<void> _openDetails(int parkingId) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ParkingDetailsScreen(parkingId: parkingId)));
    if (mounted) {
      _loadParkings(moveCamera: false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: const Text('PARKNOW BIH'),
        actions: [IconButton(tooltip: 'Osvježi', onPressed: _loadAll, icon: const Icon(Icons.refresh))],
      ),
      body: Column(
        children: [
          _chips([for (final c in _cities) (c.id, c.name)], _cityId, 'Svi gradovi', _selectCity),
          if (_zones.isNotEmpty) _chips([for (final z in _zones) (z.id, z.name)], _zoneId, 'Sve zone', _selectZone),
          if (_loading) const LinearProgressIndicator(minHeight: 2) else const SizedBox(height: 2),
          Expanded(
            child: Stack(
              children: [
                FlutterMap(
                  mapController: _map,
                  options: MapOptions(
                    initialCenter: _bihCenter,
                    initialZoom: 7.3,
                    onTap: (_, _) => setState(() => _selected = null),
                  ),
                  children: [
                    TileLayer(urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png', userAgentPackageName: 'ba.parknow.parknow_mobile'),
                    MarkerLayer(markers: _parkings.map(_marker).toList()),
                  ],
                ),
                Positioned(
                  right: 4,
                  bottom: 4,
                  child: Container(
                    padding: const EdgeInsets.symmetric(horizontal: 4, vertical: 1),
                    color: Colors.white70,
                    child: const Text('© OpenStreetMap', style: TextStyle(fontSize: 10)),
                  ),
                ),
                if (!_loading && _parkings.isEmpty)
                  const Positioned(
                    top: 12,
                    left: 12,
                    right: 12,
                    child: Card(child: Padding(padding: EdgeInsets.all(12), child: Text('Nema aktivnih parkinga za odabrani filter.'))),
                  ),
                if (_selected != null) Positioned(left: 8, right: 8, bottom: 20, child: _selectedCard(_selected!)),
              ],
            ),
          ),
          if (_recommended.isNotEmpty) ...[
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 10, 16, 4),
              child: Row(children: [
                Icon(Icons.auto_awesome, size: 18, color: theme.colorScheme.primary),
                const SizedBox(width: 6),
                Text('Preporučeno za vas', style: theme.textTheme.titleSmall),
              ]),
            ),
            SizedBox(
              height: 150,
              child: ListView.separated(
                padding: const EdgeInsets.fromLTRB(12, 0, 12, 10),
                scrollDirection: Axis.horizontal,
                itemCount: _recommended.length,
                separatorBuilder: (_, _) => const SizedBox(width: 8),
                itemBuilder: (_, i) => _recommendationCard(_recommended[i]),
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _chips(List<(int, String)> items, int? selected, String allText, ValueChanged<int?> onSelect) => SizedBox(
        height: 48,
        child: ListView(
          scrollDirection: Axis.horizontal,
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          children: [
            Padding(
              padding: const EdgeInsets.only(right: 6),
              child: ChoiceChip(label: Text(allText), selected: selected == null, onSelected: (_) => onSelect(null)),
            ),
            for (final (id, name) in items)
              Padding(
                padding: const EdgeInsets.only(right: 6),
                child: ChoiceChip(label: Text(name), selected: selected == id, onSelected: (_) => onSelect(id)),
              ),
          ],
        ),
      );

  Marker _marker(Parking p) {
    final free = p.availableSpots ?? 0;
    final color = free > 0 ? Colors.green.shade700 : Colors.red.shade700;
    final isSelected = _selected?.id == p.id;
    return Marker(
      point: LatLng(p.latitude, p.longitude),
      width: isSelected ? 52 : 42,
      height: isSelected ? 52 : 42,
      alignment: Alignment.topCenter,
      child: GestureDetector(
        onTap: () => setState(() => _selected = p),
        child: Icon(Icons.location_on, color: color, size: isSelected ? 52 : 42),
      ),
    );
  }

  Widget _selectedCard(Parking p) {
    final theme = Theme.of(context);
    return Card(
      elevation: 6,
      child: InkWell(
        onTap: () => _openDetails(p.id),
        child: Padding(
          padding: const EdgeInsets.all(10),
          child: Row(
            children: [
              p.coverImageId == null ? const NoImage(size: 72) : AuthImage('ParkingImages/${p.coverImageId}', width: 88, height: 72),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(p.name, style: theme.textTheme.titleMedium, maxLines: 1, overflow: TextOverflow.ellipsis),
                    Text('${p.cityName} · ${p.zoneName}', style: theme.textTheme.bodySmall),
                    const SizedBox(height: 4),
                    Text(parkingSummary(p.baseHourlyRate, p.availableSpots, p.totalSpots)),
                    if (p.averageRating != null)
                      Row(children: [RatingStars(p.averageRating!, size: 14), Text(' ${Fmt.decimal(p.averageRating)} (${p.reviewCount})', style: theme.textTheme.bodySmall)]),
                  ],
                ),
              ),
              IconButton(
                tooltip: p.isFavorite ? 'Ukloni iz favorita' : 'Dodaj u favorite',
                onPressed: () => _toggleFavorite(p),
                icon: Icon(p.isFavorite ? Icons.favorite : Icons.favorite_border, color: Colors.red.shade400),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _recommendationCard(ParkingRecommendation r) {
    final theme = Theme.of(context);
    return SizedBox(
      width: 270,
      child: Card(
        margin: EdgeInsets.zero,
        child: InkWell(
          onTap: () => _openDetails(r.parkingId),
          child: Padding(
            padding: const EdgeInsets.all(10),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    r.coverImageId == null ? const NoImage(size: 40) : AuthImage('ParkingImages/${r.coverImageId}', width: 52, height: 40),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(r.name, style: theme.textTheme.titleSmall, maxLines: 1, overflow: TextOverflow.ellipsis),
                          Text('${r.cityName} · ${r.freeSpots} slobodno · ~${Fmt.money(r.estimatedPrice)}', style: theme.textTheme.bodySmall, maxLines: 1, overflow: TextOverflow.ellipsis),
                        ],
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 4),
                Expanded(child: RecommendationReasons(r)),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
