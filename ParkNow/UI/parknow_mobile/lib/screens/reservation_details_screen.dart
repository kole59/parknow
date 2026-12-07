import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';
import 'package:qr_flutter/qr_flutter.dart';

import '../models/parking.dart';
import '../models/reservation.dart';
import '../providers/parking_provider.dart';
import '../providers/reservation_provider.dart';
import '../services/realtime_service.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import 'payment_screen.dart';
import 'review_dialog.dart';

/// Phone layout: the details on their own screen.
class ReservationDetailsScreen extends StatelessWidget {
  final int reservationId;

  const ReservationDetailsScreen({super.key, required this.reservationId});

  @override
  Widget build(BuildContext context) => Scaffold(
        appBar: AppBar(title: const Text('Detalji rezervacije')),
        body: ReservationDetailsView(reservationId: reservationId),
      );
}

/// Reservation details (also the right pane on a tablet): parking with a small map, spot, vehicle,
/// period, price breakdown, status history, QR code for a confirmed reservation and the actions
/// Plati / Otkaži / Napiši recenziju. Actions that are not available are disabled with the reason.
class ReservationDetailsView extends StatefulWidget {
  final int reservationId;
  final VoidCallback? onChanged;

  const ReservationDetailsView({super.key, required this.reservationId, this.onChanged});

  @override
  State<ReservationDetailsView> createState() => _ReservationDetailsViewState();
}

class _ReservationDetailsViewState extends State<ReservationDetailsView> {
  Reservation? _r;
  Parking? _parking;
  bool _loading = true;
  int _seenVersion = 0;
  RealtimeService? _realtime;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenVersion = _realtime!.reservationVersion;
    _load();
  }

  @override
  void dispose() {
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void _onRealtime() {
    final realtime = _realtime!;
    if (realtime.reservationVersion != _seenVersion && mounted) {
      _seenVersion = realtime.reservationVersion;
      if (realtime.lastReservationId == null || realtime.lastReservationId == widget.reservationId) {
        _load();
      }
    }
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final r = await Ui.guard(context, () => ReservationProvider().getById(widget.reservationId));
    Parking? parking = _parking;
    if (r != null && parking == null && mounted) {
      try {
        parking = await ParkingProvider().getById(r.parkingId);
      } catch (_) {
        // The map is optional.
      }
    }
    if (mounted) {
      setState(() {
        _loading = false;
        _r = r ?? _r;
        _parking = parking;
      });
    }
  }

  Future<void> _pay() async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => PaymentScreen.forReservation(_r!)));
    if (mounted) {
      _load();
      widget.onChanged?.call();
    }
  }

  Future<void> _cancel() async {
    final r = _r!;
    final preview = r.cancelRefundPreview;
    final reason = TextEditingController();
    final ok = await showDialog<bool>(
      context: context,
      builder: (dialog) => AlertDialog(
        title: const Text('Otkazivanje rezervacije'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            if (preview != null) ...[
              Text(preview.message),
              if (r.isPaid) ...[
                const SizedBox(height: 8),
                Text('Povrat: ${Fmt.money(preview.amount)} (${preview.percent} %)', style: const TextStyle(fontWeight: FontWeight.bold)),
              ],
              const SizedBox(height: 12),
            ],
            TextField(controller: reason, maxLength: 300, decoration: const InputDecoration(labelText: 'Razlog (nije obavezno)')),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(dialog, false), child: const Text('Ne')),
          FilledButton(
            style: FilledButton.styleFrom(backgroundColor: Theme.of(dialog).colorScheme.error),
            onPressed: () => Navigator.pop(dialog, true),
            child: const Text('Otkaži rezervaciju'),
          ),
        ],
      ),
    );
    final text = reason.text.trim();
    reason.dispose();
    if (ok != true || !mounted) {
      return;
    }
    final result = await Ui.guard(context, () => ReservationProvider().cancel(r.id, text), success: 'Rezervacija je otkazana.');
    if (result != null && mounted) {
      _load();
      widget.onChanged?.call();
    }
  }

  Future<void> _review() async {
    final saved = await showReviewDialog(context, reservationId: _r!.id, parkingName: _r!.parkingName);
    if (saved && mounted) {
      _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final r = _r;
    if (r == null) {
      return Center(child: _loading ? const CircularProgressIndicator() : const Text('Rezervacija nije pronađena.'));
    }
    return RefreshIndicator(onRefresh: _load, child: _content(r));
  }

  Widget _content(Reservation r) {
    final theme = Theme.of(context);
    final canPay = r.allowedActions.contains('Pay') && !r.isPaid;
    final canCancel = r.allowedActions.contains('Cancel');
    final confirmed = r.statusCode == 2;

    return ListView(
      padding: const EdgeInsets.only(bottom: 24),
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 16, 16, 4),
          child: Row(
            children: [
              Expanded(child: Text(r.code, style: theme.textTheme.headlineSmall)),
              StatusBadge(r.statusName, Fmt.color(r.statusColorHex)),
            ],
          ),
        ),
        if (confirmed)
          Center(
            child: Padding(
              padding: const EdgeInsets.all(12),
              child: Column(
                children: [
                  Container(
                    color: Colors.white,
                    padding: const EdgeInsets.all(8),
                    child: QrImageView(data: r.code, size: 180),
                  ),
                  const SizedBox(height: 4),
                  Text('Pokažite kod na ulazu u parking', style: theme.textTheme.bodySmall),
                ],
              ),
            ),
          ),
        if (canPay && r.paymentDeadline != null)
          Card(
            margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
            color: theme.colorScheme.tertiaryContainer,
            child: ListTile(
              leading: const Icon(Icons.timer_outlined),
              title: const Text('Rezervacija čeka plaćanje'),
              subtitle: Text('Platite do ${Fmt.dateTime(r.paymentDeadline)}, inače se rezervacija otkazuje.'),
            ),
          ),
        Section(
          title: 'Parking',
          children: [
            InfoRow('Parking', r.parkingName),
            InfoRow('Adresa', '${r.parkingAddress}, ${r.cityName}'),
            InfoRow('Zona', r.zoneName),
            InfoRow('Mjesto', r.spotLabel),
            if (_parking != null) ...[
              const SizedBox(height: 8),
              ClipRRect(
                borderRadius: BorderRadius.circular(8),
                child: SizedBox(
                  height: 160,
                  child: FlutterMap(
                    options: MapOptions(
                      initialCenter: LatLng(_parking!.latitude, _parking!.longitude),
                      initialZoom: 15,
                      interactionOptions: const InteractionOptions(flags: InteractiveFlag.pinchZoom | InteractiveFlag.drag),
                    ),
                    children: [
                      TileLayer(urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png', userAgentPackageName: 'ba.parknow.parknow_mobile'),
                      MarkerLayer(markers: [
                        Marker(
                          point: LatLng(_parking!.latitude, _parking!.longitude),
                          width: 40,
                          height: 40,
                          alignment: Alignment.topCenter,
                          child: Icon(Icons.location_on, color: Colors.red.shade700, size: 40),
                        ),
                      ]),
                    ],
                  ),
                ),
              ),
              Align(alignment: Alignment.centerRight, child: Text('© OpenStreetMap', style: theme.textTheme.labelSmall)),
            ],
          ],
        ),
        Section(
          title: 'Termin i vozilo',
          children: [
            InfoRow('Dolazak', Fmt.dateTime(r.startTime)),
            InfoRow('Odlazak', Fmt.dateTime(r.endTime)),
            InfoRow('Trajanje', _duration(r.endTime.difference(r.startTime))),
            InfoRow('Vozilo', '${r.licensePlate} (${r.vehicleTypeName})'),
            if (r.eventName != null) InfoRow('Event', r.eventName!),
          ],
        ),
        Section(
          title: 'Cijena',
          children: [
            if (r.appliedTariffSummary != null) InfoRow('Tarifa', r.appliedTariffSummary!),
            InfoRow('Osnovna cijena', Fmt.money(r.basePrice)),
            if (r.subscriptionDiscount > 0) InfoRow('Popust pretplate', '-${Fmt.money(r.subscriptionDiscount)}'),
            if (r.promoDiscount > 0) InfoRow('Promo ${r.promoCode ?? ''}', '-${Fmt.money(r.promoDiscount)}'),
            InfoRow('Ukupno', Fmt.money(r.totalPrice), bold: true),
            InfoRow('Plaćeno', r.isPaid ? Fmt.money(r.amountPaid) : 'nije plaćeno'),
            if ((r.amountRefunded ?? 0) > 0) InfoRow('Vraćeno', Fmt.money(r.amountRefunded)),
          ],
        ),
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              if (canPay) FilledButton.icon(onPressed: _pay, icon: const Icon(Icons.credit_card), label: const Text('Plati')),
              if (canPay) const SizedBox(height: 8),
              OutlinedButton.icon(
                onPressed: canCancel ? _cancel : null,
                icon: const Icon(Icons.cancel_outlined),
                label: const Text('Otkaži rezervaciju'),
              ),
              if (!canCancel) _reason(_cancelBlockedReason(r)),
              const SizedBox(height: 8),
              OutlinedButton.icon(
                onPressed: r.canReview ? _review : null,
                icon: const Icon(Icons.rate_review_outlined),
                label: const Text('Napiši recenziju'),
              ),
              if (!r.canReview) _reason(_reviewBlockedReason(r)),
            ],
          ),
        ),
        if (r.auditLog != null && r.auditLog!.isNotEmpty)
          Section(
            title: 'Historija statusa',
            children: r.auditLog!
                .map((a) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      dense: true,
                      leading: Icon(Icons.circle, size: 14, color: Fmt.color(a.toStatusColorHex)),
                      title: Text(a.fromStatusName == null ? a.toStatusName : '${a.fromStatusName} → ${a.toStatusName}'),
                      subtitle: Text('${Fmt.dateTime(a.changedAt)} · ${a.changedBy}${a.reason == null ? '' : ' · ${a.reason}'}'),
                    ))
                .toList(),
          ),
      ],
    );
  }

  Widget _reason(String text) => Padding(
        padding: const EdgeInsets.only(top: 2, left: 4),
        child: Text(text, style: Theme.of(context).textTheme.bodySmall),
      );

  static String _cancelBlockedReason(Reservation r) => switch (r.statusCode) {
        3 => 'Završena rezervacija se ne može otkazati.',
        4 => 'Rezervacija je već otkazana.',
        _ => 'Termin je već počeo, pa otkazivanje nije moguće.',
      };

  static String _reviewBlockedReason(Reservation r) {
    if (r.statusCode != 3) {
      return 'Recenziju možete napisati nakon završene rezervacije.';
    }
    return 'Recenzija je već napisana ili je prošlo više od 7 dana od završetka.';
  }

  static String _duration(Duration d) {
    final h = d.inHours;
    final m = d.inMinutes % 60;
    return h >= 24 ? '${h ~/ 24} d ${h % 24} h' : '$h h${m > 0 ? ' $m min' : ''}';
  }
}
