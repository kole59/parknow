import 'package:material_ui/material_ui.dart';

/// Dialog shell for every add/edit form: title, "X" in the top right corner, scrollable fields,
/// and Save/Cancel buttons. [onSave] returns true when the dialog should close.
class FormDialog extends StatefulWidget {
  final String title;
  final GlobalKey<FormState> formKey;
  final List<Widget> children;
  final Future<bool> Function() onSave;
  final double width;
  final String saveText;

  const FormDialog({
    super.key,
    required this.title,
    required this.formKey,
    required this.children,
    required this.onSave,
    this.width = 520,
    this.saveText = 'Sačuvaj',
  });

  @override
  State<FormDialog> createState() => _FormDialogState();
}

class _FormDialogState extends State<FormDialog> {
  bool _saving = false;

  Future<void> _save() async {
    if (!(widget.formKey.currentState?.validate() ?? false)) {
      return;
    }
    setState(() => _saving = true);
    final close = await widget.onSave();
    if (!mounted) {
      return;
    }
    setState(() => _saving = false);
    if (close) {
      Navigator.of(context).pop(true);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Dialog(
      child: ConstrainedBox(
        constraints: BoxConstraints(maxWidth: widget.width, maxHeight: MediaQuery.of(context).size.height * 0.9),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(24, 16, 8, 8),
              child: Row(
                children: [
                  Expanded(child: Text(widget.title, style: Theme.of(context).textTheme.titleLarge)),
                  IconButton(tooltip: 'Zatvori', icon: const Icon(Icons.close), onPressed: () => Navigator.of(context).pop(false)),
                ],
              ),
            ),
            Flexible(
              child: SingleChildScrollView(
                padding: const EdgeInsets.symmetric(horizontal: 24),
                child: Form(
                  key: widget.formKey,
                  autovalidateMode: AutovalidateMode.onUserInteraction,
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      for (final child in widget.children) Padding(padding: const EdgeInsets.only(bottom: 14), child: child),
                    ],
                  ),
                ),
              ),
            ),
            Padding(
              padding: const EdgeInsets.fromLTRB(24, 4, 24, 16),
              child: Row(
                mainAxisAlignment: MainAxisAlignment.end,
                children: [
                  TextButton(onPressed: _saving ? null : () => Navigator.of(context).pop(false), child: const Text('Odustani')),
                  const SizedBox(width: 8),
                  FilledButton.icon(
                    onPressed: _saving ? null : _save,
                    icon: _saving ? const SizedBox(width: 16, height: 16, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.save),
                    label: Text(widget.saveText),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}

/// Opens a form dialog and returns true when it was saved.
Future<bool> showFormDialog(BuildContext context, Widget dialog) async =>
    await showDialog<bool>(context: context, barrierDismissible: false, builder: (_) => dialog) ?? false;
