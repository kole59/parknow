import 'package:material_ui/material_ui.dart';

import '../models/parking_event.dart';
import '../providers/event_provider.dart';
import '../providers/parking_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'new_reservation_screen.dart';

/// Upcoming events with image, parking and occupancy; reserve a spot for an event.
class EventsScreen extends StatefulWidget {
  const EventsScreen({super.key});

  @override
  State<EventsScreen> createState() => _EventsScreenState();
}

class _EventsScreenState extends State<EventsScreen> {
  List<ParkingEvent>? _items;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final result = await Ui.guard(context, () => EventProvider().get(filter: {'onlyUpcoming': true, 'pageSize': 50}));
    if (mounted) {
      setState(() => _items = result?.items ?? _items ?? []);
    }
  }

  Future<void> _reserve(ParkingEvent e) async {
    final parking = await Ui.guard(context, () => ParkingProvider().getById(e.parkingId));
    if (parking != null && mounted) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => NewReservationScreen(parking: parking, event: e)));
      if (mounted) {
        _load();
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final items = _items;
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Eventi')),
      body: items == null
          ? const Center(child: CircularProgressIndicator())
          : items.isEmpty
              ? const EmptyState(icon: Icons.celebration_outlined, text: 'Nema nadolazećih eventa.')
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.symmetric(vertical: 8),
                    children: items.map((e) {
                      final total = e.reservedSpotsCount;
                      final taken = total - e.freeSpots;
                      return Card(
                        margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                        clipBehavior: Clip.antiAlias,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            e.hasImage
                                ? AuthImage('Events/${e.id}/Image', width: double.infinity, height: 140)
                                : Container(height: 80, color: theme.colorScheme.secondaryContainer, child: const Icon(Icons.celebration, size: 40)),
                            Padding(
                              padding: const EdgeInsets.all(12),
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(e.name, style: theme.textTheme.titleMedium),
                                  Text('${Fmt.dateTime(e.startTime)} - ${Fmt.dateTime(e.endTime)}', style: theme.textTheme.bodySmall),
                                  Text('${e.parkingName}, ${e.cityName}'),
                                  if (e.description != null && e.description!.isNotEmpty) ...[const SizedBox(height: 4), Text(e.description!)],
                                  const SizedBox(height: 8),
                                  if (e.isClosed)
                                    StatusBadge('Parking zatvoren za javnost', Colors.red.shade700)
                                  else ...[
                                    LinearProgressIndicator(value: total == 0 ? 0 : taken / total),
                                    const SizedBox(height: 4),
                                    Row(
                                      children: [
                                        Expanded(child: Text('Zauzeto $taken od $total mjesta za event${e.specialHourlyRate == null ? '' : ' · ${Fmt.money(e.specialHourlyRate)}/h'}')),
                                        FilledButton.tonal(onPressed: e.freeSpots > 0 ? () => _reserve(e) : null, child: Text(e.freeSpots > 0 ? 'Rezerviši' : 'Popunjeno')),
                                      ],
                                    ),
                                  ],
                                ],
                              ),
                            ),
                          ],
                        ),
                      );
                    }).toList(),
                  ),
                ),
    );
  }
}
