import 'package:material_ui/material_ui.dart';

import '../models/parking.dart';
import '../models/parking_event.dart';
import '../models/review.dart';
import '../models/tariff.dart';
import '../providers/event_provider.dart';
import '../providers/favorite_provider.dart';
import '../providers/parking_provider.dart';
import '../providers/review_provider.dart';
import '../providers/tariff_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'new_reservation_screen.dart';

/// Parking details: photos (at most half of the screen), address, zone, tariffs, rating with the
/// latest reviews, upcoming events and free spots in the next hour. Favorite heart and "Rezerviši".
class ParkingDetailsScreen extends StatefulWidget {
  final int parkingId;

  const ParkingDetailsScreen({super.key, required this.parkingId});

  @override
  State<ParkingDetailsScreen> createState() => _ParkingDetailsScreenState();
}

class _ParkingDetailsScreenState extends State<ParkingDetailsScreen> {
  Parking? _parking;
  List<Tariff> _tariffs = [];
  List<Review> _reviews = [];
  List<ParkingEvent> _events = [];
  int? _freeNow;
  bool _loading = true;
  int _page = 0;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final now = DateTime.now();
    final id = widget.parkingId;
    // Independent calls run together.
    final results = await Ui.guard(
      context,
      () => Future.wait([
        ParkingProvider().getById(id),
        TariffProvider().get(filter: {'applicableToParkingId': id, 'isActive': true, 'pageSize': 50}),
        ReviewProvider().get(filter: {'parkingId': id, 'pageSize': 5}),
        EventProvider().get(filter: {'parkingId': id, 'onlyUpcoming': true, 'pageSize': 5}),
        ParkingProvider().availableSpots(id, now, now.add(const Duration(hours: 1))),
      ]),
    );
    if (!mounted) {
      return;
    }
    setState(() {
      _loading = false;
      if (results != null) {
        _parking = results[0] as Parking;
        _tariffs = (results[1] as dynamic).items as List<Tariff>;
        _reviews = (results[2] as dynamic).items as List<Review>;
        _events = (results[3] as dynamic).items as List<ParkingEvent>;
        _freeNow = (results[4] as dynamic).spots.length as int;
      }
    });
  }

  Future<void> _toggleFavorite() async {
    final p = _parking!;
    final provider = FavoriteProvider();
    final ok = await Ui.guard(context, () => (p.isFavorite ? provider.removeByParking(p.id) : provider.add(p.id)).then((_) => true),
        success: p.isFavorite ? 'Uklonjeno iz favorita.' : 'Dodano u favorite.');
    if (ok == true) {
      _load();
    }
  }

  void _reserve({ParkingEvent? event}) {
    Navigator.of(context).push(MaterialPageRoute(builder: (_) => NewReservationScreen(parking: _parking!, event: event)));
  }

  @override
  Widget build(BuildContext context) {
    final p = _parking;
    return Scaffold(
      appBar: AppBar(
        title: Text(p?.name ?? 'Parking'),
        actions: [
          if (p != null)
            IconButton(
              tooltip: p.isFavorite ? 'Ukloni iz favorita' : 'Dodaj u favorite',
              onPressed: _toggleFavorite,
              icon: Icon(p.isFavorite ? Icons.favorite : Icons.favorite_border, color: Colors.red.shade400),
            ),
        ],
      ),
      body: p == null
          ? Center(child: _loading ? const CircularProgressIndicator() : const Text('Parking nije pronađen.'))
          : RefreshIndicator(onRefresh: _load, child: _content(p)),
      bottomNavigationBar: p == null
          ? null
          : SafeArea(
              child: Padding(
                padding: const EdgeInsets.fromLTRB(16, 8, 16, 12),
                child: FilledButton.icon(
                  onPressed: p.isActive ? () => _reserve() : null,
                  style: FilledButton.styleFrom(padding: const EdgeInsets.symmetric(vertical: 14)),
                  icon: const Icon(Icons.event_available),
                  label: Text(p.isActive ? 'Rezerviši' : 'Parking trenutno nije aktivan'),
                ),
              ),
            ),
    );
  }

  Widget _content(Parking p) {
    final theme = Theme.of(context);
    final height = MediaQuery.of(context).size.height;
    final images = p.imageIds.isNotEmpty ? p.imageIds : [?p.coverImageId];

    return ListView(
      padding: const EdgeInsets.only(bottom: 16),
      children: [
        SizedBox(
          height: (height * 0.3).clamp(160, height * 0.5),
          child: images.isEmpty
              ? const Center(child: NoImage(size: 120, icon: Icons.local_parking))
              : Stack(
                  children: [
                    PageView(
                      onPageChanged: (i) => setState(() => _page = i),
                      children: images.map((id) => AuthImage('ParkingImages/$id', width: double.infinity, height: double.infinity)).toList(),
                    ),
                    if (images.length > 1)
                      Positioned(
                        bottom: 8,
                        left: 0,
                        right: 0,
                        child: Row(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: List.generate(
                            images.length,
                            (i) => Container(
                              width: 8,
                              height: 8,
                              margin: const EdgeInsets.symmetric(horizontal: 3),
                              decoration: BoxDecoration(shape: BoxShape.circle, color: i == _page ? Colors.white : Colors.white54),
                            ),
                          ),
                        ),
                      ),
                  ],
                ),
        ),
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 12, 16, 4),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(p.name, style: theme.textTheme.headlineSmall),
              Text('${p.address}, ${p.cityName}', style: theme.textTheme.bodyMedium),
              const SizedBox(height: 8),
              Wrap(
                spacing: 8,
                runSpacing: 6,
                children: [
                  Chip(avatar: Icon(Icons.layers, size: 16, color: Fmt.color(p.zoneColorHex)), label: Text(p.zoneName)),
                  Chip(
                    avatar: Icon(Icons.local_parking, size: 16, color: (_freeNow ?? 0) > 0 ? Colors.green.shade700 : Colors.red.shade700),
                    label: Text('${_freeNow ?? '-'} od ${p.totalSpots} slobodno u narednih sat'),
                  ),
                  if (p.averageRating != null)
                    Chip(avatar: Icon(Icons.star, size: 16, color: Colors.amber.shade700), label: Text('${Fmt.decimal(p.averageRating)} (${p.reviewCount})')),
                ],
              ),
              if (p.description != null && p.description!.isNotEmpty) ...[
                const SizedBox(height: 8),
                Text(p.description!),
              ],
            ],
          ),
        ),
        Section(
          title: 'Cijene',
          children: [
            InfoRow('Osnovna satnica', '${Fmt.money(p.baseHourlyRate)}/h'),
            if (p.dailyMaxPrice != null) InfoRow('Dnevni maksimum', Fmt.money(p.dailyMaxPrice)),
            InfoRow('Radno vrijeme', p.openFrom == null ? '0-24' : '${Fmt.time(p.openFrom)} - ${Fmt.time(p.openTo)}'),
            if (_tariffs.isNotEmpty) const Divider(),
            ..._tariffs.map((t) => InfoRow(
                  t.name == Labels.dayTypes[t.dayType] ? t.name : '${t.name} (${Labels.dayTypes[t.dayType] ?? ''})',
                  '${t.timeFrom == t.timeTo ? 'cijeli dan' : '${Fmt.time(t.timeFrom)} - ${Fmt.time(t.timeTo)}'} · ${Fmt.money(t.hourlyRate)}/h',
                )),
          ],
        ),
        if (_events.isNotEmpty)
          Section(
            title: 'Nadolazeći eventi',
            children: _events
                .map((e) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      leading: e.hasImage ? AuthImage('Events/${e.id}/Image', width: 56, height: 40) : const NoImage(size: 40, icon: Icons.celebration),
                      title: Text(e.name),
                      subtitle: Text('${Fmt.dateTime(e.startTime)} · ${e.isClosed ? 'parking zatvoren za javnost' : '${e.freeSpots} mjesta za event'}'),
                      trailing: !e.isClosed && e.freeSpots > 0 && p.isActive ? TextButton(onPressed: () => _reserve(event: e), child: const Text('Rezerviši')) : null,
                    ))
                .toList(),
          ),
        Section(
          title: 'Recenzije',
          trailing: p.averageRating == null ? null : RatingStars(p.averageRating!),
          children: _reviews.isEmpty
              ? [const Text('Parking još nema recenzija.')]
              : _reviews
                  .map((r) => Padding(
                        padding: const EdgeInsets.symmetric(vertical: 6),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Row(children: [
                              Expanded(child: Text(r.userDisplayName, style: const TextStyle(fontWeight: FontWeight.w600))),
                              Text(Fmt.date(r.createdAt), style: theme.textTheme.bodySmall),
                            ]),
                            RatingStars(r.rating.toDouble(), size: 14),
                            if (r.comment != null && r.comment!.isNotEmpty) Text(r.comment!),
                          ],
                        ),
                      ))
                  .toList(),
        ),
      ],
    );
  }
}
