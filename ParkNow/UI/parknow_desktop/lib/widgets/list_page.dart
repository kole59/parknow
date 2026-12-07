import 'package:material_ui/material_ui.dart';

/// Layout of a list screen: search filters and buttons on top, the table below.
class ListPage extends StatelessWidget {
  final List<Widget> filters;
  final VoidCallback onSearch;
  final VoidCallback? onAdd;
  final String addText;
  final Widget table;
  final List<Widget> extraActions;

  const ListPage({
    super.key,
    required this.filters,
    required this.onSearch,
    required this.table,
    this.onAdd,
    this.addText = 'Dodaj',
    this.extraActions = const [],
  });

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Wrap(
            spacing: 12,
            runSpacing: 12,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              ...filters,
              FilledButton.tonalIcon(onPressed: onSearch, icon: const Icon(Icons.search), label: const Text('Pretraži')),
              ...extraActions,
              if (onAdd != null) FilledButton.icon(onPressed: onAdd, icon: const Icon(Icons.add), label: Text(addText)),
            ],
          ),
          const SizedBox(height: 12),
          Expanded(child: table),
        ],
      ),
    );
  }
}

/// Fixed-width text field for list filters; Enter starts the search.
class FilterField extends StatelessWidget {
  final TextEditingController controller;
  final String label;
  final VoidCallback onSubmitted;
  final double width;

  const FilterField({super.key, required this.controller, required this.label, required this.onSubmitted, this.width = 220});

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: width,
      child: TextField(
        controller: controller,
        decoration: InputDecoration(labelText: label, prefixIcon: const Icon(Icons.search), isDense: true, border: const OutlineInputBorder()),
        onSubmitted: (_) => onSubmitted(),
      ),
    );
  }
}

/// Fixed-width dropdown for list filters, with an "all" entry for null.
class FilterDropdown<V> extends StatelessWidget {
  final String label;
  final V? value;
  final Map<V, String> items;
  final ValueChanged<V?> onChanged;
  final String allText;
  final double width;

  const FilterDropdown({
    super.key,
    required this.label,
    required this.value,
    required this.items,
    required this.onChanged,
    this.allText = 'Svi',
    this.width = 200,
  });

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: width,
      child: DropdownButtonFormField<V?>(
        initialValue: items.containsKey(value) ? value : null,
        isExpanded: true,
        decoration: InputDecoration(labelText: label, isDense: true, border: const OutlineInputBorder()),
        items: [
          DropdownMenuItem<V?>(value: null, child: Text(allText)),
          ...items.entries.map((e) => DropdownMenuItem<V?>(value: e.key, child: Text(e.value, overflow: TextOverflow.ellipsis))),
        ],
        onChanged: onChanged,
      ),
    );
  }
}

/// Small colored label, e.g. reservation status or active/inactive.
class StatusChip extends StatelessWidget {
  final String text;
  final Color color;

  const StatusChip(this.text, this.color, {super.key});

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(color: color.withValues(alpha: 0.15), borderRadius: BorderRadius.circular(12), border: Border.all(color: color)),
      child: Text(text, style: TextStyle(color: color, fontSize: 12, fontWeight: FontWeight.w600)),
    );
  }
}

/// Edit and delete icons for a table row. Delete is disabled with the server's reason as tooltip.
class RowActions extends StatelessWidget {
  final VoidCallback? onEdit;
  final VoidCallback? onDelete;
  final bool canDelete;
  final String? deleteBlockedReason;

  const RowActions({super.key, this.onEdit, this.onDelete, this.canDelete = true, this.deleteBlockedReason});

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        if (onEdit != null) IconButton(tooltip: 'Uredi', icon: const Icon(Icons.edit_outlined), onPressed: onEdit),
        if (onDelete != null)
          Tooltip(
            message: canDelete ? 'Obriši' : (deleteBlockedReason ?? 'Brisanje nije moguće.'),
            child: IconButton(
              icon: Icon(Icons.delete_outline, color: canDelete ? Theme.of(context).colorScheme.error : null),
              onPressed: canDelete ? onDelete : null,
            ),
          ),
      ],
    );
  }
}
