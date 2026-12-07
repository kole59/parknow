import 'package:material_ui/material_ui.dart';

import '../layouts/master_screen.dart';
import '../layouts/menu.dart';
import '../models/review.dart';
import '../providers/review_provider.dart';
import '../utils/formatters.dart';
import '../widgets/list_page.dart';
import '../widgets/paged_table.dart';
import 'reference_screens.dart';

/// Reviews of parkings; the admin removes inappropriate ones after confirmation.
class ReviewListScreen extends StatefulWidget {
  const ReviewListScreen({super.key});

  @override
  State<ReviewListScreen> createState() => _ReviewListScreenState();
}

class _ReviewListScreenState extends State<ReviewListScreen> {
  final _table = GlobalKey<PagedTableState<Review>>();
  final _text = TextEditingController();
  int? _parkingId;
  int? _rating;
  Map<int, String> _parkings = {};

  @override
  void initState() {
    super.initState();
    loadParkingOptions().then((p) => mounted ? setState(() => _parkings = p) : null).catchError((_) => null);
  }

  void _search() => _table.currentState?.reload(firstPage: true);

  void _show(Review r) {
    showDialog<void>(
      context: context,
      builder: (context) => AlertDialog(
        title: Row(children: [Expanded(child: Text('${r.parkingName} · ${r.userDisplayName}')), IconButton(onPressed: () => Navigator.pop(context), icon: const Icon(Icons.close))]),
        content: SizedBox(
          width: 460,
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              _Stars(r.rating),
              const SizedBox(height: 8),
              Text(r.comment ?? 'Bez komentara.'),
              const SizedBox(height: 8),
              Text('Napisano ${Fmt.dateTime(r.createdAt)}${r.updatedAt == null ? '' : ', izmijenjeno ${Fmt.dateTime(r.updatedAt)}'}', style: Theme.of(context).textTheme.bodySmall),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Recenzije',
      selected: MenuEntry.reviews,
      child: ListPage(
        filters: [
          FilterField(controller: _text, label: 'Korisnik ili komentar', onSubmitted: _search, width: 240),
          FilterDropdown<int>(label: 'Parking', value: _parkingId, items: _parkings, onChanged: (v) => setState(() => _parkingId = v), width: 240),
          FilterDropdown<int>(label: 'Ocjena', value: _rating, items: const {5: '5', 4: '4', 3: '3', 2: '2', 1: '1'}, onChanged: (v) => setState(() => _rating = v), allText: 'Sve', width: 120),
        ],
        onSearch: _search,
        table: PagedTable<Review>(
          key: _table,
          fetch: (page, size) => ReviewProvider().get(filter: {'text': _text.text, 'parkingId': _parkingId, 'rating': _rating, 'page': page, 'pageSize': size}),
          columns: const [TableCol('Parking'), TableCol('Korisnik'), TableCol('Ocjena'), TableCol('Komentar'), TableCol('Datum'), TableCol('')],
          onTap: _show,
          cells: (r) => [
            Text(r.parkingName),
            Text(r.userDisplayName),
            _Stars(r.rating),
            SizedBox(width: 360, child: Text(r.comment ?? '-', overflow: TextOverflow.ellipsis)),
            Text(Fmt.date(r.createdAt)),
            RowActions(onDelete: () => confirmDelete(context, 'recenziju korisnika ${r.userDisplayName}', () => ReviewProvider().remove(r.id), _table)),
          ],
        ),
      ),
    );
  }
}

class _Stars extends StatelessWidget {
  final int rating;

  const _Stars(this.rating);

  @override
  Widget build(BuildContext context) => Row(
        mainAxisSize: MainAxisSize.min,
        children: List.generate(5, (i) => Icon(i < rating ? Icons.star : Icons.star_border, size: 18, color: Colors.amber.shade700)),
      );
}
