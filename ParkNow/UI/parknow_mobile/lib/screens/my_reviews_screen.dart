import 'package:material_ui/material_ui.dart';

import '../models/review.dart';
import '../providers/review_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import 'review_dialog.dart';

/// My reviews. Edit and delete are possible within 48 hours of writing.
class MyReviewsScreen extends StatefulWidget {
  const MyReviewsScreen({super.key});

  @override
  State<MyReviewsScreen> createState() => _MyReviewsScreenState();
}

class _MyReviewsScreenState extends State<MyReviewsScreen> {
  List<Review>? _items;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final result = await Ui.guard(context, () => ReviewProvider().get(filter: {'mine': true, 'pageSize': 50}));
    if (mounted) {
      setState(() => _items = result?.items ?? _items ?? []);
    }
  }

  Future<void> _edit(Review r) async {
    if (await showReviewDialog(context, parkingName: r.parkingName, existing: r) && mounted) {
      _load();
    }
  }

  Future<void> _delete(Review r) async {
    if (!await Ui.confirm(context, 'Brisanje recenzije', 'Obrisati recenziju za ${r.parkingName}?') || !mounted) {
      return;
    }
    final ok = await Ui.guard(context, () => ReviewProvider().remove(r.id).then((_) => true), success: 'Recenzija je obrisana.');
    if (ok == true) {
      _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final items = _items;
    return Scaffold(
      appBar: AppBar(title: const Text('Moje recenzije')),
      body: items == null
          ? const Center(child: CircularProgressIndicator())
          : items.isEmpty
              ? const EmptyState(icon: Icons.rate_review_outlined, text: 'Još niste napisali recenziju. Možete je napisati u detaljima završene rezervacije.')
              : ListView(
                  padding: const EdgeInsets.symmetric(vertical: 8),
                  children: items
                      .map((r) => Card(
                            margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                            child: ListTile(
                              title: Text(r.parkingName),
                              subtitle: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  RatingStars(r.rating.toDouble(), size: 14),
                                  if (r.comment != null && r.comment!.isNotEmpty) Text(r.comment!),
                                  Text(Fmt.date(r.createdAt), style: Theme.of(context).textTheme.bodySmall),
                                  if (!r.canEdit) Text('Rok od 48 sati za izmjenu je istekao.', style: Theme.of(context).textTheme.bodySmall),
                                ],
                              ),
                              trailing: Row(
                                mainAxisSize: MainAxisSize.min,
                                children: [
                                  IconButton(tooltip: 'Uredi', onPressed: r.canEdit ? () => _edit(r) : null, icon: const Icon(Icons.edit_outlined)),
                                  IconButton(tooltip: 'Obriši', onPressed: r.canDelete ? () => _delete(r) : null, icon: const Icon(Icons.delete_outline)),
                                ],
                              ),
                            ),
                          ))
                      .toList(),
                ),
    );
  }
}
