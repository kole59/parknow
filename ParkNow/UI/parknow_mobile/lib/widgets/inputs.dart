import 'dart:typed_data';

import 'package:file_picker/file_picker.dart';
import 'package:material_ui/material_ui.dart';

import '../providers/base_provider.dart';
import '../utils/formatters.dart';

/// Read-only field that opens a date picker. Shows the validation error below like any field.
class DateField extends FormField<DateTime> {
  DateField({
    super.key,
    required String label,
    required DateTime? value,
    required ValueChanged<DateTime?> onChanged,
    bool required = true,
    DateTime? firstDate,
    DateTime? lastDate,
    String? Function(DateTime?)? validator,
    bool withTime = false,
  }) : super(
          initialValue: value,
          validator: (v) => required && v == null ? '$label je obavezno.' : validator?.call(v),
          builder: (state) {
            Future<void> pick() async {
              final context = state.context;
              final now = DateTime.now();
              final current = state.value ?? now;
              final date = await showDatePicker(
                context: context,
                initialDate: current,
                firstDate: firstDate ?? DateTime(now.year - 2),
                lastDate: lastDate ?? DateTime(now.year + 3),
              );
              if (date == null || !context.mounted) {
                return;
              }
              var result = DateTime(date.year, date.month, date.day);
              if (withTime) {
                final time = await showTimePicker(context: context, initialTime: TimeOfDay.fromDateTime(current));
                if (time == null) {
                  return;
                }
                result = DateTime(date.year, date.month, date.day, time.hour, time.minute);
              }
              state.didChange(result);
              onChanged(result);
            }

            return InkWell(
              onTap: pick,
              child: InputDecorator(
                decoration: InputDecoration(
                  labelText: label,
                  errorText: state.errorText,
                  border: const OutlineInputBorder(),
                  suffixIcon: Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      if (!required && state.value != null)
                        IconButton(
                          tooltip: 'Ukloni',
                          icon: const Icon(Icons.clear),
                          onPressed: () {
                            state.didChange(null);
                            onChanged(null);
                          },
                        ),
                      const Padding(padding: EdgeInsets.only(right: 12), child: Icon(Icons.calendar_today)),
                    ],
                  ),
                ),
                child: Text(state.value == null ? '' : (withTime ? Fmt.dateTime(state.value) : Fmt.date(state.value))),
              ),
            );
          },
        );
}

/// Read-only field that opens a time picker; the value is "HH:mm:ss" as the API expects.
class TimeField extends FormField<String> {
  TimeField({
    super.key,
    required String label,
    required String? value,
    required ValueChanged<String?> onChanged,
    bool required = true,
  }) : super(
          initialValue: value,
          validator: (v) => required && v == null ? '$label je obavezno.' : null,
          builder: (state) {
            Future<void> pick() async {
              final parts = (state.value ?? '08:00:00').split(':');
              final time = await showTimePicker(
                context: state.context,
                initialTime: TimeOfDay(hour: int.parse(parts[0]), minute: int.parse(parts[1])),
                builder: (context, child) => MediaQuery(data: MediaQuery.of(context).copyWith(alwaysUse24HourFormat: true), child: child!),
              );
              if (time == null) {
                return;
              }
              final text = '${time.hour.toString().padLeft(2, '0')}:${time.minute.toString().padLeft(2, '0')}:00';
              state.didChange(text);
              onChanged(text);
            }

            return InkWell(
              onTap: pick,
              child: InputDecorator(
                decoration: InputDecoration(
                  labelText: label,
                  errorText: state.errorText,
                  border: const OutlineInputBorder(),
                  suffixIcon: Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      if (!required && state.value != null)
                        IconButton(
                          tooltip: 'Ukloni',
                          icon: const Icon(Icons.clear),
                          onPressed: () {
                            state.didChange(null);
                            onChanged(null);
                          },
                        ),
                      const Padding(padding: EdgeInsets.only(right: 12), child: Icon(Icons.schedule)),
                    ],
                  ),
                ),
                child: Text(Fmt.time(state.value) == '-' ? '' : Fmt.time(state.value)),
              ),
            );
          },
        );
}

/// Dropdown form field with a label and an optional "none" entry.
class SelectField<V> extends StatelessWidget {
  final String label;
  final V? value;
  final Map<V, String> items;
  final ValueChanged<V?> onChanged;
  final bool required;
  final String? noneText;

  const SelectField({
    super.key,
    required this.label,
    required this.value,
    required this.items,
    required this.onChanged,
    this.required = true,
    this.noneText,
  });

  @override
  Widget build(BuildContext context) {
    return DropdownButtonFormField<V?>(
      initialValue: items.containsKey(value) ? value : null,
      isExpanded: true,
      decoration: InputDecoration(labelText: label, border: const OutlineInputBorder()),
      validator: (v) => required && v == null ? '$label je obavezno.' : null,
      items: [
        if (noneText != null) DropdownMenuItem<V?>(value: null, child: Text(noneText!)),
        ...items.entries.map((e) => DropdownMenuItem<V?>(value: e.key, child: Text(e.value, overflow: TextOverflow.ellipsis))),
      ],
      onChanged: onChanged,
    );
  }
}

/// Text form field with an outline border.
class TextInput extends StatelessWidget {
  final TextEditingController controller;
  final String label;
  final String? Function(String?)? validator;
  final int maxLines;
  final bool obscure;
  final bool enabled;
  final String? helper;
  final TextInputType? keyboardType;

  const TextInput({
    super.key,
    required this.controller,
    required this.label,
    this.validator,
    this.maxLines = 1,
    this.obscure = false,
    this.enabled = true,
    this.helper,
    this.keyboardType,
  });

  @override
  Widget build(BuildContext context) {
    return TextFormField(
      controller: controller,
      enabled: enabled,
      obscureText: obscure,
      maxLines: obscure ? 1 : maxLines,
      keyboardType: keyboardType,
      decoration: InputDecoration(labelText: label, helperText: helper, border: const OutlineInputBorder()),
      validator: validator,
    );
  }
}

/// Image loaded from an API endpoint with the auth header; cached for the session.
class AuthImage extends StatefulWidget {
  final String path;
  final double width;
  final double height;
  final IconData placeholder;

  const AuthImage(this.path, {super.key, this.width = 48, this.height = 48, this.placeholder = Icons.image_outlined});

  static final Map<String, Uint8List> _cache = {};

  static void evict(String path) => _cache.remove(path);

  @override
  State<AuthImage> createState() => _AuthImageState();
}

class _AuthImageState extends State<AuthImage> {
  Uint8List? _bytes;
  bool _failed = false;

  @override
  void initState() {
    super.initState();
    _load();
  }

  @override
  void didUpdateWidget(covariant AuthImage oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.path != widget.path) {
      _bytes = null;
      _failed = false;
      _load();
    }
  }

  Future<void> _load() async {
    final cached = AuthImage._cache[widget.path];
    if (cached != null) {
      setState(() => _bytes = cached);
      return;
    }
    try {
      final bytes = await BaseProvider.getBytes(widget.path);
      AuthImage._cache[widget.path] = bytes;
      if (mounted) {
        setState(() => _bytes = bytes);
      }
    } catch (_) {
      if (mounted) {
        setState(() => _failed = true);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final box = Theme.of(context).colorScheme.surfaceContainerHighest;
    return ClipRRect(
      borderRadius: BorderRadius.circular(6),
      child: SizedBox(
        width: widget.width,
        height: widget.height,
        child: _bytes != null
            ? Image.memory(_bytes!, fit: BoxFit.cover, gaplessPlayback: true)
            : Container(
                color: box,
                child: _failed ? Icon(widget.placeholder, color: Colors.grey) : const Center(child: SizedBox(width: 16, height: 16, child: CircularProgressIndicator(strokeWidth: 2))),
              ),
      ),
    );
  }
}

/// Placeholder square shown when an entity has no image.
class NoImage extends StatelessWidget {
  final double size;
  final IconData icon;

  const NoImage({super.key, this.size = 48, this.icon = Icons.image_not_supported_outlined});

  @override
  Widget build(BuildContext context) => Container(
        width: size,
        height: size,
        decoration: BoxDecoration(color: Theme.of(context).colorScheme.surfaceContainerHighest, borderRadius: BorderRadius.circular(6)),
        child: Icon(icon, color: Colors.grey, size: size * 0.5),
      );
}

/// Opens the system file picker for one JPG/PNG/WEBP image up to [maxMb] MB. The API checks the content again.
Future<({Uint8List bytes, String name})?> pickImage(BuildContext context, {int maxMb = 5}) async {
  final files = await FilePicker.pickFiles(type: FileType.custom, allowedExtensions: ['jpg', 'jpeg', 'png', 'webp']);
  if (files.isEmpty) {
    return null;
  }
  final file = files.first;
  final bytes = await file.xFile.readAsBytes();
  if (bytes.length > maxMb * 1024 * 1024) {
    if (context.mounted) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Slika može imati najviše $maxMb MB.')));
    }
    return null;
  }
  return (bytes: bytes, name: file.name);
}
