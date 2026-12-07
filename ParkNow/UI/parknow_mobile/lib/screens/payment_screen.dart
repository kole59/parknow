import 'dart:async';

import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../models/payment_intent.dart';
import '../models/reservation.dart';
import '../models/subscription.dart';
import '../providers/payment_provider.dart';
import '../providers/reservation_provider.dart';
import '../providers/subscription_provider.dart';
import '../services/realtime_service.dart';
import '../services/stripe_service.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import 'reservation_details_screen.dart';

enum _Stage { ready, processing, paid }

/// Payment of a Pending reservation or an unpaid subscription with the Stripe Payment Sheet.
/// The app never decides that a payment succeeded: it shows "Plaćeno" only when the server says so
/// (SignalR ReservationStatusChanged, or the answer of POST /Payments/{id}/Verify).
class PaymentScreen extends StatefulWidget {
  final Reservation? reservation;
  final Subscription? subscription;

  const PaymentScreen.forReservation(Reservation this.reservation, {super.key}) : subscription = null;

  const PaymentScreen.forSubscription(Subscription this.subscription, {super.key}) : reservation = null;

  @override
  State<PaymentScreen> createState() => _PaymentScreenState();
}

class _PaymentScreenState extends State<PaymentScreen> {
  _Stage _stage = _Stage.ready;
  PaymentIntent? _intent;
  bool _busy = false;
  Timer? _timer;
  Duration? _remaining;
  RealtimeService? _realtime;
  int _seenReservationVersion = 0;

  Reservation? get _reservation => widget.reservation;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<RealtimeService>()..addListener(_onRealtime);
    _seenReservationVersion = _realtime!.reservationVersion;
    _startCountdown(_reservation?.paymentDeadline);
  }

  @override
  void dispose() {
    _timer?.cancel();
    _realtime?.removeListener(_onRealtime);
    super.dispose();
  }

  void _startCountdown(DateTime? deadline) {
    _timer?.cancel();
    if (deadline == null) {
      return;
    }
    void tick() {
      final left = deadline.toLocal().difference(DateTime.now());
      if (mounted) {
        setState(() => _remaining = left.isNegative ? Duration.zero : left);
      }
    }

    tick();
    _timer = Timer.periodic(const Duration(seconds: 1), (_) => tick());
  }

  /// The server pushes the status change after the webhook; reload the reservation and show "Plaćeno".
  Future<void> _onRealtime() async {
    final realtime = _realtime!;
    if (_reservation == null || realtime.reservationVersion == _seenReservationVersion) {
      return;
    }
    _seenReservationVersion = realtime.reservationVersion;
    if (realtime.lastReservationId != null && realtime.lastReservationId != _reservation!.id) {
      return;
    }
    try {
      final fresh = await ReservationProvider().getById(_reservation!.id);
      if (fresh.isPaid && mounted) {
        _markPaid();
      }
    } catch (_) {}
  }

  void _markPaid() {
    _timer?.cancel();
    setState(() {
      _stage = _Stage.paid;
      _busy = false;
    });
  }

  Future<void> _pay() async {
    setState(() => _busy = true);
    try {
      final intent = _intent ??= await PaymentProvider().createIntent(reservationId: _reservation?.id, subscriptionId: widget.subscription?.id);
      _startCountdown(intent.paymentDeadline ?? _reservation?.paymentDeadline);
      final completed = await StripeService.presentPaymentSheet(intent);
      if (!mounted) {
        return;
      }
      if (!completed) {
        setState(() => _busy = false);
        return;
      }
      setState(() => _stage = _Stage.processing);
      await _verify();
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() => _busy = false);
        Ui.showError(context, e);
      }
    }
  }

  /// Backup path when the webhook is late (e.g. local setup): the server asks Stripe itself.
  Future<void> _verify() async {
    final intent = _intent;
    if (intent == null) {
      return;
    }
    try {
      final paid = await PaymentProvider().verify(intent.paymentId);
      if (!mounted) {
        return;
      }
      if (paid) {
        _markPaid();
      } else {
        setState(() => _busy = false);
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() => _busy = false);
        Ui.showError(context, e);
      }
    }
  }

  void _openReservation() {
    Navigator.of(context).pushReplacement(MaterialPageRoute(builder: (_) => ReservationDetailsScreen(reservationId: _reservation!.id)));
  }

  @override
  Widget build(BuildContext context) {
    return PopScope(
      canPop: _stage != _Stage.processing,
      child: Scaffold(
        appBar: AppBar(title: const Text('Plaćanje')),
        body: SafeArea(
          child: ListView(
            padding: const EdgeInsets.symmetric(vertical: 12),
            children: [
              _summary(),
              const SizedBox(height: 12),
              Padding(padding: const EdgeInsets.symmetric(horizontal: 16), child: _stageView()),
            ],
          ),
        ),
      ),
    );
  }

  Widget _summary() {
    final r = _reservation;
    final s = widget.subscription;
    if (r != null) {
      return Section(
        title: 'Rezervacija ${r.code}',
        children: [
          InfoRow('Parking', '${r.parkingName}, ${r.spotLabel}'),
          InfoRow('Vozilo', r.licensePlate),
          InfoRow('Termin', '${Fmt.dateTime(r.startTime)} - ${Fmt.dateTime(r.endTime)}'),
          if (r.subscriptionDiscount > 0) InfoRow('Popust pretplate', '-${Fmt.money(r.subscriptionDiscount)}'),
          if (r.promoDiscount > 0) InfoRow('Promo popust', '-${Fmt.money(r.promoDiscount)}'),
          InfoRow('Za platiti', Fmt.money(r.totalPrice), bold: true),
        ],
      );
    }
    return Section(
      title: 'Pretplata: ${s!.planName}',
      children: [
        InfoRow('Vrijedi za', s.parkingName ?? s.zoneName ?? '-'),
        InfoRow('Trajanje', '${s.durationDays} dana od plaćanja'),
        InfoRow('Popust', '${s.discountPercent} % na rezervacije'),
        InfoRow('Za platiti', Fmt.money(s.pricePaid), bold: true),
      ],
    );
  }

  Widget _stageView() {
    final theme = Theme.of(context);
    switch (_stage) {
      case _Stage.processing:
        return Column(
          children: [
            const SizedBox(height: 16),
            const CircularProgressIndicator(),
            const SizedBox(height: 16),
            Text('Obrada plaćanja...', style: theme.textTheme.titleMedium),
            const SizedBox(height: 8),
            const Text('Čekamo potvrdu od servera. To obično traje nekoliko sekundi.', textAlign: TextAlign.center),
            const SizedBox(height: 16),
            OutlinedButton(onPressed: _busy ? null : _verify, child: const Text('Provjeri ponovo')),
          ],
        );
      case _Stage.paid:
        return Column(
          children: [
            Icon(Icons.check_circle, size: 72, color: Colors.green.shade600),
            const SizedBox(height: 8),
            Text('Plaćeno', style: theme.textTheme.headlineSmall),
            const SizedBox(height: 8),
            Text(_reservation != null ? 'Rezervacija je potvrđena. Potvrda je poslana i na e-mail.' : 'Pretplata je aktivna.', textAlign: TextAlign.center),
            const SizedBox(height: 20),
            if (_reservation != null)
              FilledButton(onPressed: _openReservation, child: const Text('Prikaži rezervaciju'))
            else
              FilledButton(onPressed: () => Navigator.of(context).pop(true), child: const Text('Nazad na pretplate')),
          ],
        );
      case _Stage.ready:
        final expired = _remaining != null && _remaining == Duration.zero;
        return Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            if (_remaining != null)
              Card(
                color: expired ? theme.colorScheme.errorContainer : theme.colorScheme.secondaryContainer,
                child: ListTile(
                  leading: const Icon(Icons.timer_outlined),
                  title: Text(expired ? 'Rok za plaćanje je istekao' : 'Preostalo vrijeme za plaćanje: ${_format(_remaining!)}'),
                  subtitle: Text(expired ? 'Rezervacija će biti otkazana. Napravite novu.' : 'Nakon isteka roka mjesto se oslobađa.'),
                ),
              ),
            const SizedBox(height: 12),
            FilledButton.icon(
              onPressed: _busy || expired || !StripeService.isSupported ? null : _pay,
              style: FilledButton.styleFrom(padding: const EdgeInsets.symmetric(vertical: 14)),
              icon: _busy ? const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.credit_card),
              label: const Text('Plati karticom'),
            ),
            const SizedBox(height: 8),
            Text(
              StripeService.isSupported
                  ? 'Plaćanje ide preko Stripe-a (testni način rada). Testna kartica: 4242 4242 4242 4242, bilo koji budući datum i CVC.'
                  : 'Plaćanje karticom radi u Android aplikaciji.',
              style: theme.textTheme.bodySmall,
              textAlign: TextAlign.center,
            ),
            if (_reservation != null) ...[
              const SizedBox(height: 12),
              TextButton(onPressed: _openReservation, child: const Text('Platit ću kasnije (do isteka roka)')),
            ],
          ],
        );
    }
  }

  static String _format(Duration d) => '${d.inMinutes.toString().padLeft(2, '0')}:${(d.inSeconds % 60).toString().padLeft(2, '0')}';
}

/// Starts payment for a subscription: creates it on the server, then opens the payment screen.
Future<bool> buyAndPaySubscription(BuildContext context, {required int planId, int? parkingId, int? zoneId}) async {
  final subscription = await Ui.guard(context, () => SubscriptionProvider().buy(planId: planId, parkingId: parkingId, zoneId: zoneId));
  if (subscription == null || !context.mounted) {
    return false;
  }
  final paid = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => PaymentScreen.forSubscription(subscription)));
  return paid == true;
}
