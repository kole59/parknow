import 'package:material_ui/material_ui.dart';

import '../models/recommendation.dart';
import '../utils/formatters.dart';

/// Colored status label (reservation and subscription statuses use the color from the API).
class StatusBadge extends StatelessWidget {
  final String text;
  final Color color;

  const StatusBadge(this.text, this.color, {super.key});

  @override
  Widget build(BuildContext context) => Container(
        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 3),
        decoration: BoxDecoration(
          color: color.withValues(alpha: 0.15),
          borderRadius: BorderRadius.circular(12),
          border: Border.all(color: color.withValues(alpha: 0.6)),
        ),
        child: Text(text, style: TextStyle(color: color, fontWeight: FontWeight.w600, fontSize: 12)),
      );
}

/// Centered icon and text for empty lists, with an optional action.
class EmptyState extends StatelessWidget {
  final IconData icon;
  final String text;
  final String? actionText;
  final VoidCallback? onAction;

  const EmptyState({super.key, required this.icon, required this.text, this.actionText, this.onAction});

  @override
  Widget build(BuildContext context) => Center(
        child: Padding(
          padding: const EdgeInsets.all(32),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(icon, size: 56, color: Theme.of(context).colorScheme.outline),
              const SizedBox(height: 12),
              Text(text, textAlign: TextAlign.center, style: Theme.of(context).textTheme.bodyLarge),
              if (actionText != null) ...[
                const SizedBox(height: 16),
                FilledButton.tonal(onPressed: onAction, child: Text(actionText!)),
              ],
            ],
          ),
        ),
      );
}

/// Five stars for a rating (read-only), e.g. 4,3.
class RatingStars extends StatelessWidget {
  final double rating;
  final double size;

  const RatingStars(this.rating, {super.key, this.size = 16});

  @override
  Widget build(BuildContext context) => Row(
        mainAxisSize: MainAxisSize.min,
        children: List.generate(5, (i) {
          final icon = rating >= i + 0.75 ? Icons.star : (rating >= i + 0.25 ? Icons.star_half : Icons.star_border);
          return Icon(icon, size: size, color: Colors.amber.shade700);
        }),
      );
}

/// Label and value in one row on detail screens.
class InfoRow extends StatelessWidget {
  final String label;
  final String value;
  final bool bold;

  const InfoRow(this.label, this.value, {super.key, this.bold = false});

  @override
  Widget build(BuildContext context) => Padding(
        padding: const EdgeInsets.symmetric(vertical: 4),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            SizedBox(width: 130, child: Text(label, style: TextStyle(color: Theme.of(context).colorScheme.outline))),
            Expanded(child: Text(value, style: bold ? const TextStyle(fontWeight: FontWeight.bold) : null)),
          ],
        ),
      );
}

/// Card section with a title, used on detail screens.
class Section extends StatelessWidget {
  final String title;
  final List<Widget> children;
  final Widget? trailing;

  const Section({super.key, required this.title, required this.children, this.trailing});

  @override
  Widget build(BuildContext context) => Card(
        margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(children: [Expanded(child: Text(title, style: Theme.of(context).textTheme.titleMedium)), ?trailing]),
              const SizedBox(height: 8),
              ...children,
            ],
          ),
        ),
      );
}

/// Why a parking is recommended: the reasons from the recommender, strongest first.
class RecommendationReasons extends StatelessWidget {
  final ParkingRecommendation item;
  final int max;

  const RecommendationReasons(this.item, {super.key, this.max = 2});

  @override
  Widget build(BuildContext context) {
    final reasons = [...item.reasons]..sort((a, b) => b.contribution.compareTo(a.contribution));
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: reasons
          .take(max)
          .map((r) => Padding(
                padding: const EdgeInsets.only(top: 2),
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Icon(Icons.check_circle_outline, size: 14, color: Colors.green.shade700),
                    const SizedBox(width: 4),
                    Expanded(child: Text(r.text, style: Theme.of(context).textTheme.bodySmall, maxLines: 2, overflow: TextOverflow.ellipsis)),
                  ],
                ),
              ))
          .toList(),
    );
  }
}

/// "4,00 KM/h · 12 slobodno" line used on parking cards.
String parkingSummary(double hourlyRate, int? free, int total) =>
    '${Fmt.money(hourlyRate)}/h · ${free == null ? '$total mjesta' : '$free od $total slobodno'}';
