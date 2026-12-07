import 'package:material_ui/material_ui.dart';

import '../models/search_result.dart';
import '../utils/ui_helpers.dart';

typedef PageFetcher<T> = Future<SearchResult<T>> Function(int page, int pageSize);

/// Column of a [PagedTable]: title, optional fixed width, numbers right-aligned.
class TableCol {
  final String title;
  final double? width;
  final bool numeric;

  const TableCol(this.title, {this.width, this.numeric = false});
}

/// Paged data table used by every list screen: loads a page from the API, shows a spinner,
/// an empty message, the rows and "Prethodna / Sljedeća" paging with the total count.
class PagedTable<T> extends StatefulWidget {
  final PageFetcher<T> fetch;
  final List<TableCol> columns;
  final List<Widget> Function(T item) cells;
  final void Function(T item)? onTap;
  final int pageSize;
  final String emptyText;

  const PagedTable({
    super.key,
    required this.fetch,
    required this.columns,
    required this.cells,
    this.onTap,
    this.pageSize = 15,
    this.emptyText = 'Nema rezultata za zadanu pretragu.',
  });

  @override
  State<PagedTable<T>> createState() => PagedTableState<T>();
}

class PagedTableState<T> extends State<PagedTable<T>> {
  int _page = 1;
  bool _loading = true;
  SearchResult<T>? _result;

  @override
  void initState() {
    super.initState();
    _load();
  }

  /// Reloads the current page, or the first page after a new search.
  Future<void> reload({bool firstPage = false}) {
    if (firstPage) {
      _page = 1;
    }
    return _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final result = await Ui.guard(context, () => widget.fetch(_page, widget.pageSize));
    if (!mounted) {
      return;
    }
    setState(() {
      _loading = false;
      if (result != null) {
        _result = result;
        // A delete on the last page can leave it empty: step back one page.
        if (result.items.isEmpty && _page > 1) {
          _page--;
          _load();
        }
      }
    });
  }

  int get _pageCount {
    final total = _result?.totalCount ?? 0;
    return total == 0 ? 1 : (total / widget.pageSize).ceil();
  }

  @override
  Widget build(BuildContext context) {
    final items = _result?.items ?? <T>[];
    final theme = Theme.of(context);

    return Card(
      clipBehavior: Clip.antiAlias,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          if (_loading) const LinearProgressIndicator(minHeight: 2) else const SizedBox(height: 2),
          Expanded(
            child: items.isEmpty && !_loading
                ? Center(child: Text(widget.emptyText, style: theme.textTheme.bodyLarge))
                : SingleChildScrollView(
                    child: LayoutBuilder(
                      builder: (context, constraints) => SingleChildScrollView(
                        scrollDirection: Axis.horizontal,
                        child: ConstrainedBox(
                          constraints: BoxConstraints(minWidth: constraints.maxWidth),
                          child: DataTable(
                            showCheckboxColumn: false,
                            columnSpacing: 32,
                            headingRowColor: WidgetStatePropertyAll(theme.colorScheme.primaryContainer.withValues(alpha: 0.4)),
                            columns: widget.columns
                                .map((c) => DataColumn(
                                      numeric: c.numeric,
                                      label: SizedBox(width: c.width, child: Text(c.title, style: const TextStyle(fontWeight: FontWeight.w600))),
                                    ))
                                .toList(),
                            rows: items
                                .map((item) => DataRow(
                                      onSelectChanged: widget.onTap == null ? null : (_) => widget.onTap!(item),
                                      cells: widget.cells(item).map((w) => DataCell(w)).toList(),
                                    ))
                                .toList(),
                          ),
                        ),
                      ),
                    ),
                  ),
          ),
          const Divider(height: 1),
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
            child: Row(
              children: [
                Text('Ukupno: ${_result?.totalCount ?? 0}'),
                const Spacer(),
                IconButton(
                  tooltip: 'Prethodna stranica',
                  onPressed: _page > 1 && !_loading
                      ? () {
                          _page--;
                          _load();
                        }
                      : null,
                  icon: const Icon(Icons.chevron_left),
                ),
                Text('Stranica $_page od $_pageCount'),
                IconButton(
                  tooltip: 'Sljedeća stranica',
                  onPressed: _page < _pageCount && !_loading
                      ? () {
                          _page++;
                          _load();
                        }
                      : null,
                  icon: const Icon(Icons.chevron_right),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
