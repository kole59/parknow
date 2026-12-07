import 'dart:typed_data';

import '../models/announcement.dart';
import 'base_provider.dart';

class AnnouncementProvider extends BaseProvider<Announcement> {
  AnnouncementProvider() : super('Announcements');

  @override
  Announcement fromJson(Map<String, dynamic> json) => Announcement.fromJson(json);

  Future<Announcement> setImage(int id, Uint8List bytes, String fileName) async =>
      Announcement.fromJson(await BaseProvider.upload('PUT', 'Announcements/$id/Image', bytes, fileName) as Map<String, dynamic>);

  Future<Announcement> removeImage(int id) async =>
      Announcement.fromJson(await BaseProvider.sendJson('DELETE', 'Announcements/$id/Image') as Map<String, dynamic>);
}
