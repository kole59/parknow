import 'package:material_ui/material_ui.dart';

import '../models/favorite.dart';
import '../models/parking.dart';
import '../providers/favorite_provider.dart';
import '../providers/parking_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'new_reservation_screen.dart';
import 'parking_details_screen.dart';

/// Favorite parkings with photo: open details, reserve, remove. An inactive parking is marked.
class FavoritesScreen extends StatefulWidget {
  const FavoritesScreen({super.key});

  @override
  State<FavoritesScreen> createState() => _FavoritesScreenState();
}

class _FavoritesScreenState extends State<FavoritesScreen> {
  List<Favorite>? _favorites;
  Map<int, Parking> _parkings = {};

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final now = DateTime.now();
    // Users see only active parkings, so a favorite without a parking here is inactive.
    final results = await Ui.guard(
      context,
      () => Future.wait([
        FavoriteProvider().get(filter: {'pageSize': 100}),
        ParkingProvider().get(filter: {'onlyFavorites': true, 'from': now, 'to': now.add(const Duration(hours: 1)), 'pageSize': 100}),
      ]),
    );
    if (mounted && results != null) {
      setState(() {
        _favorites = (results[0] as dynamic).items as List<Favorite>;
        _parkings = {for (final p in (results[1] as dynamic).items as List<Parking>) p.id: p};
      });
    } else if (mounted) {
      setState(() => _favorites ??= []);
    }
  }

  Future<void> _remove(int parkingId, String name) async {
    final ok = await Ui.guard(context, () => FavoriteProvider().removeByParking(parkingId).then((_) => true), success: '$name je uklonjen iz favorita.');
    if (ok == true) {
      _load();
    }
  }

  Future<void> _go(Widget screen) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => screen));
    if (mounted) {
      _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final items = _favorites;
    return Scaffold(
      appBar: AppBar(title: const Text('Favoriti'), actions: [IconButton(tooltip: 'Osvježi', onPressed: _load, icon: const Icon(Icons.refresh))]),
      body: items == null
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _load,
              child: items.isEmpty
                  ? ListView(children: const [SizedBox(height: 80), EmptyState(icon: Icons.favorite_border, text: 'Nemate omiljenih parkinga. Dodajte ih srcem na mapi ili u detaljima parkinga.')])
                  : ListView(
                      padding: const EdgeInsets.symmetric(vertical: 8),
                      children: items.map((f) => _parkings[f.parkingId] == null ? _inactiveCard(f) : _card(_parkings[f.parkingId]!)).toList(),
                    ),
            ),
    );
  }

  Widget _card(Parking p) {
    final theme = Theme.of(context);
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: () => _go(ParkingDetailsScreen(parkingId: p.id)),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Stack(
              children: [
                p.coverImageId == null
                    ? Container(height: 140, color: theme.colorScheme.surfaceContainerHighest, child: const Icon(Icons.local_parking, size: 48))
                    : AuthImage('ParkingImages/${p.coverImageId}', width: double.infinity, height: 140),
              ],
            ),
            Padding(
              padding: const EdgeInsets.fromLTRB(12, 8, 4, 8),
              child: Row(
                children: [
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(p.name, style: theme.textTheme.titleMedium),
                        Text('${p.address}, ${p.cityName}', style: theme.textTheme.bodySmall),
                        Text(parkingSummary(p.baseHourlyRate, p.availableSpots, p.totalSpots)),
                        if (p.averageRating != null) Text('Ocjena ${Fmt.decimal(p.averageRating)} (${p.reviewCount})', style: theme.textTheme.bodySmall),
                      ],
                    ),
                  ),
                  IconButton(tooltip: 'Ukloni iz favorita', onPressed: () => _remove(p.id, p.name), icon: Icon(Icons.favorite, color: Colors.red.shade400)),
                  FilledButton.tonal(onPressed: () => _go(NewReservationScreen(parking: p)), child: const Text('Rezerviši')),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _inactiveCard(Favorite f) => Card(
        margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
        child: ListTile(
          leading: const NoImage(size: 48, icon: Icons.local_parking),
          title: Row(children: [Flexible(child: Text(f.parkingName)), const SizedBox(width: 8), StatusBadge('Neaktivan', Colors.grey.shade700)]),
          subtitle: Text('${f.parkingAddress}, ${f.cityName}\nParking trenutno ne prima rezervacije.'),
          isThreeLine: true,
          trailing: IconButton(tooltip: 'Ukloni iz favorita', onPressed: () => _remove(f.parkingId, f.parkingName), icon: const Icon(Icons.delete_outline)),
        ),
      );
}
