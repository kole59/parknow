import 'package:material_ui/material_ui.dart';

import '../models/parking.dart';
import '../models/parking_event.dart';
import '../models/parking_spot.dart';
import '../models/quote.dart';
import '../models/recommendation.dart';
import '../models/vehicle.dart';
import '../providers/parking_provider.dart';
import '../providers/reservation_provider.dart';
import '../providers/vehicle_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';
import 'parking_details_screen.dart';
import 'payment_screen.dart';
import 'vehicles_screen.dart';

/// New reservation: arrival and departure, vehicle (default preselected), a free spot for that period,
/// promo code and a live price breakdown from POST /Reservations/Quote. The price is always computed
/// on the server; after confirmation the reservation is Pending and the user goes to payment.
class NewReservationScreen extends StatefulWidget {
  final Parking parking;
  final ParkingEvent? event;

  const NewReservationScreen({super.key, required this.parking, this.event});

  @override
  State<NewReservationScreen> createState() => _NewReservationScreenState();
}

class _NewReservationScreenState extends State<NewReservationScreen> {
  final _promo = TextEditingController();
  late DateTime _start;
  late DateTime _end;
  List<Vehicle>? _vehicles;
  Vehicle? _vehicle;
  List<ParkingSpot> _spots = [];
  ParkingSpot? _spot;
  bool _loadingSpots = false;
  String? _periodError;
  String? _appliedPromo;
  ReservationQuote? _quote;
  String? _quoteError;
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    final event = widget.event;
    if (event != null) {
      _start = event.startTime.toLocal();
      _end = event.endTime.toLocal();
    } else {
      // First full quarter hour at least 10 minutes from now (the server needs 5), two hours long.
      final soon = DateTime.now().add(const Duration(minutes: 10));
      _start = DateTime(soon.year, soon.month, soon.day, soon.hour).add(Duration(minutes: ((soon.minute + 14) ~/ 15) * 15));
      _end = _start.add(const Duration(hours: 2));
    }
    _loadVehicles();
  }

  @override
  void dispose() {
    _promo.dispose();
    super.dispose();
  }

  Future<void> _loadVehicles() async {
    final result = await Ui.guard(context, () => VehicleProvider().get(filter: {'isActive': true, 'pageSize': 50}));
    if (!mounted || result == null) {
      return;
    }
    setState(() {
      _vehicles = result.items;
      _vehicle = result.items.where((v) => v.isDefault).firstOrNull ?? result.items.firstOrNull;
    });
    _refresh();
  }

  Future<void> _addVehicle() async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const VehicleFormScreen()));
    if (mounted) {
      _loadVehicles();
    }
  }

  /// Free spots and price for the current period, vehicle and promo code.
  Future<void> _refresh() async {
    await Future.wait([_loadSpots(), _loadQuote()]);
  }

  Future<void> _loadSpots() async {
    if (_vehicle == null) {
      return;
    }
    setState(() {
      _loadingSpots = true;
      _periodError = null;
    });
    try {
      final result = await ParkingProvider().availableSpots(widget.parking.id, _start, _end, vehicleTypeId: _vehicle!.vehicleTypeId);
      if (!mounted) {
        return;
      }
      setState(() {
        _spots = result.spots;
        if (_spot == null || !_spots.any((s) => s.id == _spot!.id)) {
          _spot = _spots.firstOrNull;
        }
      });
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _spots = [];
          _spot = null;
          _periodError = e.message;
        });
      }
    } finally {
      if (mounted) {
        setState(() => _loadingSpots = false);
      }
    }
  }

  Future<void> _loadQuote() async {
    try {
      final quote = await ReservationProvider().quote(parkingId: widget.parking.id, start: _start, end: _end, eventId: widget.event?.id, promoCode: _appliedPromo);
      if (mounted) {
        setState(() {
          _quote = quote;
          _quoteError = null;
        });
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _quote = null;
          _quoteError = e.message;
        });
      }
    }
  }

  Future<void> _applyPromo() async {
    final code = _promo.text.trim().toUpperCase();
    setState(() => _appliedPromo = code.isEmpty ? null : code);
    await _loadQuote();
    if (mounted && code.isNotEmpty && _quoteError != null) {
      // Keep the price without the invalid code and show why.
      final message = _quoteError!;
      setState(() => _appliedPromo = null);
      await _loadQuote();
      if (mounted) {
        Ui.showError(context, ApiClientException(message));
      }
    } else if (mounted && code.isNotEmpty) {
      Ui.showSuccess(context, 'Promo kod $code je primijenjen.');
    }
  }

  void _setStart(DateTime? value) {
    if (value == null) {
      return;
    }
    final length = _end.difference(_start);
    setState(() {
      _start = value;
      _end = value.add(length.isNegative ? const Duration(hours: 2) : length);
    });
    _refresh();
  }

  void _setEnd(DateTime? value) {
    if (value == null) {
      return;
    }
    setState(() => _end = value);
    _refresh();
  }

  Future<void> _showAlternatives() async {
    final items = await Ui.guard(
      context,
      () => ParkingProvider().recommendations(latitude: widget.parking.latitude, longitude: widget.parking.longitude, from: _start, to: _end, excludeParkingId: widget.parking.id, vehicleTypeId: _vehicle?.vehicleTypeId),
    );
    if (!mounted || items == null) {
      return;
    }
    await showModalBottomSheet<void>(
      context: context,
      showDragHandle: true,
      builder: (sheet) => _AlternativesSheet(
        items: items,
        onOpen: (r) {
          Navigator.pop(sheet);
          Navigator.of(context).pushReplacement(MaterialPageRoute(builder: (_) => ParkingDetailsScreen(parkingId: r.parkingId)));
        },
      ),
    );
  }

  Future<void> _confirm() async {
    final quote = _quote;
    if (quote == null || _spot == null || _vehicle == null) {
      return;
    }
    final ok = await showDialog<bool>(
      context: context,
      builder: (dialog) => AlertDialog(
        title: const Text('Potvrda rezervacije'),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              InfoRow('Parking', widget.parking.name),
              InfoRow('Mjesto', _spot!.label),
              InfoRow('Vozilo', _vehicle!.licensePlate),
              InfoRow('Dolazak', Fmt.dateTime(_start)),
              InfoRow('Odlazak', Fmt.dateTime(_end)),
              if (widget.event != null) InfoRow('Event', widget.event!.name),
              InfoRow('Cijena', Fmt.money(quote.basePrice)),
              if (quote.subscriptionDiscount > 0) InfoRow('Popust pretplate', '-${Fmt.money(quote.subscriptionDiscount)}'),
              if (quote.promoDiscount > 0) InfoRow('Promo popust', '-${Fmt.money(quote.promoDiscount)}'),
              InfoRow('Ukupno', Fmt.money(quote.totalPrice), bold: true),
              const SizedBox(height: 8),
              const Text('Mjesto je rezervisano za vas 15 minuta. Ako u tom roku ne platite, rezervacija se otkazuje.'),
            ],
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(dialog, false), child: const Text('Odustani')),
          FilledButton(onPressed: () => Navigator.pop(dialog, true), child: const Text('Plati')),
        ],
      ),
    );
    if (ok != true || !mounted) {
      return;
    }

    setState(() => _saving = true);
    final reservation = await Ui.guard(
      context,
      () => ReservationProvider().create(spotId: _spot!.id, vehicleId: _vehicle!.id, start: _start, end: _end, eventId: widget.event?.id, promoCode: _appliedPromo),
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (reservation == null) {
      _refresh();
      return;
    }
    Navigator.of(context).pushReplacement(MaterialPageRoute(builder: (_) => PaymentScreen.forReservation(reservation)));
  }

  @override
  Widget build(BuildContext context) {
    final vehicles = _vehicles;
    return Scaffold(
      appBar: AppBar(title: Text('Rezervacija: ${widget.parking.name}')),
      body: vehicles == null
          ? const Center(child: CircularProgressIndicator())
          : vehicles.isEmpty
              ? EmptyState(
                  icon: Icons.directions_car_outlined,
                  text: 'Za rezervaciju je potrebno vozilo. Dodajte svoje vozilo pa nastavite.',
                  actionText: 'Dodaj vozilo',
                  onAction: _addVehicle,
                )
              : _form(vehicles),
      bottomNavigationBar: vehicles == null || vehicles.isEmpty
          ? null
          : SafeArea(
              child: Padding(
                padding: const EdgeInsets.fromLTRB(16, 8, 16, 12),
                child: FilledButton(
                  onPressed: _saving || _quote == null || _spot == null ? null : _confirm,
                  style: FilledButton.styleFrom(padding: const EdgeInsets.symmetric(vertical: 14)),
                  child: Text(_quote == null ? 'Rezerviši' : 'Rezerviši za ${Fmt.money(_quote!.totalPrice)}'),
                ),
              ),
            ),
    );
  }

  Widget _form(List<Vehicle> vehicles) {
    final theme = Theme.of(context);
    final now = DateTime.now();
    return ListView(
      padding: const EdgeInsets.symmetric(vertical: 8),
      children: [
        if (widget.event != null)
          Card(
            margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
            color: theme.colorScheme.secondaryContainer,
            child: ListTile(leading: const Icon(Icons.celebration), title: Text(widget.event!.name), subtitle: const Text('Rezervacija mjesta za event')),
          ),
        Section(
          title: 'Termin',
          children: [
            DateField(
              key: ValueKey('start-$_start'),
              label: 'Dolazak',
              value: _start,
              withTime: true,
              firstDate: DateTime(now.year, now.month, now.day),
              lastDate: now.add(const Duration(days: 90)),
              onChanged: _setStart,
            ),
            const SizedBox(height: 12),
            DateField(
              key: ValueKey('end-$_end'),
              label: 'Odlazak',
              value: _end,
              withTime: true,
              firstDate: DateTime(now.year, now.month, now.day),
              lastDate: now.add(const Duration(days: 97)),
              onChanged: _setEnd,
            ),
            const SizedBox(height: 6),
            Text('Trajanje: ${_duration(_end.difference(_start))}', style: theme.textTheme.bodySmall),
          ],
        ),
        Section(
          title: 'Vozilo',
          trailing: TextButton.icon(onPressed: _addVehicle, icon: const Icon(Icons.add, size: 18), label: const Text('Novo')),
          children: [
            SelectField<int>(
              label: 'Vozilo',
              value: _vehicle?.id,
              items: {for (final v in vehicles) v.id: '${v.licensePlate} · ${v.vehicleTypeName}${v.nickname == null ? '' : ' (${v.nickname})'}'},
              onChanged: (id) {
                setState(() => _vehicle = vehicles.firstWhere((v) => v.id == id));
                _loadSpots();
              },
            ),
          ],
        ),
        Section(
          title: 'Parking mjesto',
          children: [
            if (_loadingSpots)
              const Padding(padding: EdgeInsets.all(8), child: LinearProgressIndicator())
            else if (_periodError != null)
              Text(_periodError!, style: TextStyle(color: theme.colorScheme.error))
            else if (_spots.isEmpty) ...[
              const Text('Za odabrani termin i vozilo nema slobodnih mjesta na ovom parkingu.'),
              const SizedBox(height: 8),
              FilledButton.tonalIcon(onPressed: _showAlternatives, icon: const Icon(Icons.auto_awesome), label: const Text('Prikaži slične parkinge')),
            ] else
              Wrap(
                spacing: 8,
                runSpacing: 8,
                children: _spots
                    .map((s) => ChoiceChip(
                          label: Text(s.label),
                          selected: _spot?.id == s.id,
                          onSelected: (_) => setState(() => _spot = s),
                        ))
                    .toList(),
              ),
          ],
        ),
        Section(
          title: 'Promo kod',
          children: [
            Row(
              children: [
                Expanded(
                  child: TextField(
                    controller: _promo,
                    textCapitalization: TextCapitalization.characters,
                    decoration: const InputDecoration(labelText: 'Kod (nije obavezno)', isDense: true),
                  ),
                ),
                const SizedBox(width: 8),
                OutlinedButton(onPressed: _applyPromo, child: const Text('Primijeni')),
              ],
            ),
          ],
        ),
        Section(
          title: 'Cijena',
          children: [
            if (_quoteError != null)
              Text(_quoteError!, style: TextStyle(color: theme.colorScheme.error))
            else if (_quote == null)
              const LinearProgressIndicator()
            else ...[
              ..._quote!.segments.map((s) => InfoRow(s.tariffName, '${_duration(Duration(minutes: s.minutes))} × ${Fmt.money(s.hourlyRate)}/h = ${Fmt.money(s.amount)}')),
              if (_quote!.dailyCapsApplied > 0) InfoRow('Dnevni maksimum', 'primijenjen ${_quote!.dailyCapsApplied}×'),
              InfoRow('Osnovna cijena', Fmt.money(_quote!.basePrice)),
              if (_quote!.subscriptionDiscount > 0) InfoRow('Pretplata', '-${Fmt.money(_quote!.subscriptionDiscount)} (${_quote!.subscriptionName ?? ''})'),
              if (_quote!.promoDiscount > 0) InfoRow('Promo ${_quote!.promoCode ?? ''}', '-${Fmt.money(_quote!.promoDiscount)}'),
              const Divider(),
              InfoRow('Ukupno', Fmt.money(_quote!.totalPrice), bold: true),
            ],
          ],
        ),
      ],
    );
  }

  static String _duration(Duration d) {
    if (d.isNegative) {
      return '-';
    }
    final days = d.inDays;
    final hours = d.inHours % 24;
    final minutes = d.inMinutes % 60;
    return [if (days > 0) '$days d', if (hours > 0) '$hours h', if (minutes > 0 || d.inMinutes == 0) '$minutes min'].join(' ');
  }
}

/// Bottom sheet with recommended parkings when the chosen one has no free spot.
class _AlternativesSheet extends StatelessWidget {
  final List<ParkingRecommendation> items;
  final ValueChanged<ParkingRecommendation> onOpen;

  const _AlternativesSheet({required this.items, required this.onOpen});

  @override
  Widget build(BuildContext context) {
    if (items.isEmpty) {
      return const SizedBox(height: 160, child: EmptyState(icon: Icons.search_off, text: 'Nema slobodnih parkinga u blizini za ovaj termin.'));
    }
    return ListView(
      shrinkWrap: true,
      padding: const EdgeInsets.fromLTRB(16, 0, 16, 24),
      children: [
        Text('Slobodni parkinzi za isti termin', style: Theme.of(context).textTheme.titleMedium),
        const SizedBox(height: 8),
        ...items.map((r) => Card(
              child: ListTile(
                onTap: () => onOpen(r),
                leading: r.coverImageId == null ? const NoImage(size: 44) : AuthImage('ParkingImages/${r.coverImageId}', width: 56, height: 44),
                title: Text(r.name),
                subtitle: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('${r.cityName} · ${Fmt.decimal(r.distanceKm)} km · ${r.freeSpots} slobodno · ~${Fmt.money(r.estimatedPrice)}'),
                    RecommendationReasons(r),
                  ],
                ),
                isThreeLine: true,
              ),
            )),
      ],
    );
  }
}
