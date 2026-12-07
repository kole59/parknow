import 'package:material_ui/material_ui.dart';

import '../models/announcement.dart';
import '../providers/announcement_provider.dart';
import '../providers/auth_provider.dart';
import '../utils/formatters.dart';
import '../utils/ui_helpers.dart';
import '../widgets/common.dart';
import '../widgets/inputs.dart';

/// Announcements for the user's city and for all cities: title, image, date, text.
class AnnouncementsScreen extends StatefulWidget {
  const AnnouncementsScreen({super.key});

  @override
  State<AnnouncementsScreen> createState() => _AnnouncementsScreenState();
}

class _AnnouncementsScreenState extends State<AnnouncementsScreen> {
  List<Announcement>? _items;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    final result = await Ui.guard(context, () => AnnouncementProvider().get(filter: {'forCityId': AuthProvider.currentUser?.cityId, 'pageSize': 50}));
    if (mounted) {
      setState(() => _items = result?.items ?? _items ?? []);
    }
  }

  @override
  Widget build(BuildContext context) {
    final items = _items;
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Obavijesti')),
      body: items == null
          ? const Center(child: CircularProgressIndicator())
          : items.isEmpty
              ? const EmptyState(icon: Icons.campaign_outlined, text: 'Nema obavijesti.')
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.symmetric(vertical: 8),
                    children: items
                        .map((a) => Card(
                              margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                              clipBehavior: Clip.antiAlias,
                              child: InkWell(
                                onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => AnnouncementDetailsScreen(announcement: a))),
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.stretch,
                                  children: [
                                    if (a.hasImage) AuthImage('Announcements/${a.id}/Image', width: double.infinity, height: 130),
                                    Padding(
                                      padding: const EdgeInsets.all(12),
                                      child: Column(
                                        crossAxisAlignment: CrossAxisAlignment.start,
                                        children: [
                                          Text(a.title, style: theme.textTheme.titleMedium),
                                          Text('${Fmt.dateTime(a.publishedAt)} · ${a.cityName ?? 'Svi gradovi'}', style: theme.textTheme.bodySmall),
                                          const SizedBox(height: 4),
                                          Text(a.content, maxLines: 2, overflow: TextOverflow.ellipsis),
                                        ],
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                            ))
                        .toList(),
                  ),
                ),
    );
  }
}

class AnnouncementDetailsScreen extends StatelessWidget {
  final Announcement announcement;

  const AnnouncementDetailsScreen({super.key, required this.announcement});

  @override
  Widget build(BuildContext context) {
    final a = announcement;
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Obavijest')),
      body: ListView(
        children: [
          if (a.hasImage) AuthImage('Announcements/${a.id}/Image', width: double.infinity, height: MediaQuery.of(context).size.height * 0.3),
          Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(a.title, style: theme.textTheme.headlineSmall),
                const SizedBox(height: 4),
                Text('${Fmt.dateTime(a.publishedAt)} · ${a.cityName ?? 'Svi gradovi'}', style: theme.textTheme.bodySmall),
                const SizedBox(height: 16),
                Text(a.content, style: theme.textTheme.bodyLarge),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
