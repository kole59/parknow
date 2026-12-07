import 'package:material_ui/material_ui.dart';

import '../models/review.dart';
import '../providers/review_provider.dart';
import '../providers/base_provider.dart';
import '../utils/ui_helpers.dart';

/// Rating 1-5 stars and a comment. New review for a completed reservation, or an edit of
/// an existing one (allowed for 48 hours). Returns true when saved.
Future<bool> showReviewDialog(BuildContext context, {int? reservationId, required String parkingName, Review? existing}) async {
  final result = await showDialog<bool>(
    context: context,
    builder: (_) => _ReviewDialog(reservationId: reservationId, parkingName: parkingName, existing: existing),
  );
  return result == true;
}

class _ReviewDialog extends StatefulWidget {
  final int? reservationId;
  final String parkingName;
  final Review? existing;

  const _ReviewDialog({required this.reservationId, required this.parkingName, required this.existing});

  @override
  State<_ReviewDialog> createState() => _ReviewDialogState();
}

class _ReviewDialogState extends State<_ReviewDialog> {
  late int _rating = widget.existing?.rating ?? 0;
  late final _comment = TextEditingController(text: widget.existing?.comment ?? '');
  bool _saving = false;
  String? _error;

  @override
  void dispose() {
    _comment.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (_rating == 0) {
      setState(() => _error = 'Odaberite ocjenu od 1 do 5 zvjezdica.');
      return;
    }
    setState(() {
      _saving = true;
      _error = null;
    });
    final comment = _comment.text.trim().isEmpty ? null : _comment.text.trim();
    final existing = widget.existing;
    final ok = await Ui.guard(
      context,
      () => (existing == null
              ? ReviewProvider().insert({'reservationId': widget.reservationId, 'rating': _rating, 'comment': comment})
              : BaseProvider.sendJson('PUT', 'Reviews/${existing.id}', {'rating': _rating, 'comment': comment}))
          .then((_) => true),
      success: existing == null ? 'Hvala na recenziji!' : 'Recenzija je izmijenjena.',
    );
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (ok == true) {
      Navigator.pop(context, true);
    }
  }

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text(widget.existing == null ? 'Recenzija: ${widget.parkingName}' : 'Izmjena recenzije'),
      content: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.center,
            children: List.generate(
              5,
              (i) => IconButton(
                tooltip: '${i + 1}',
                onPressed: () => setState(() => _rating = i + 1),
                icon: Icon(i < _rating ? Icons.star : Icons.star_border, color: Colors.amber.shade700, size: 34),
              ),
            ),
          ),
          if (_error != null) Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
          const SizedBox(height: 8),
          TextField(controller: _comment, maxLines: 3, maxLength: 1000, decoration: const InputDecoration(labelText: 'Komentar (nije obavezno)')),
        ],
      ),
      actions: [
        TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Odustani')),
        FilledButton(onPressed: _saving ? null : _save, child: const Text('Sačuvaj')),
      ],
    );
  }
}
