import '../models/announcement.dart';
import 'base_provider.dart';

class AnnouncementProvider extends BaseProvider<Announcement> {
  AnnouncementProvider() : super('Announcements');

  @override
  Announcement fromJson(Map<String, dynamic> json) => Announcement.fromJson(json);
}
