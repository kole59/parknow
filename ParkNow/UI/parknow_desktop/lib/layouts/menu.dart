import 'package:material_ui/material_ui.dart';

import '../screens/announcement_list_screen.dart';
import '../screens/dashboard_screen.dart';
import '../screens/event_list_screen.dart';
import '../screens/notification_list_screen.dart';
import '../screens/parking_list_screen.dart';
import '../screens/profile_screen.dart';
import '../screens/promo_code_list_screen.dart';
import '../screens/reference_screens.dart';
import '../screens/report_screen.dart';
import '../screens/reservation_list_screen.dart';
import '../screens/review_list_screen.dart';
import '../screens/subscription_list_screen.dart';
import '../screens/tariff_list_screen.dart';
import '../screens/user_list_screen.dart';

/// Every entry of the side menu with its title, icon and screen.
enum MenuEntry {
  dashboard('Dashboard', Icons.dashboard_outlined),
  notifications('Notifikacije', Icons.notifications_outlined),
  reservations('Rezervacije', Icons.event_note_outlined),
  parkings('Parkinzi', Icons.local_parking_outlined),
  tariffs('Tarife', Icons.price_change_outlined),
  events('Eventi', Icons.celebration_outlined),
  promoCodes('Promo kodovi', Icons.confirmation_number_outlined),
  subscriptions('Pretplate', Icons.card_membership_outlined),
  reviews('Recenzije', Icons.star_outline),
  announcements('Obavijesti', Icons.campaign_outlined),
  users('Korisnici', Icons.people_outline),
  reports('Izvještaji', Icons.picture_as_pdf_outlined),
  cities('Gradovi', Icons.location_city_outlined),
  zones('Zone', Icons.layers_outlined),
  vehicleTypes('Tipovi vozila', Icons.directions_car_outlined),
  reservationStatuses('Statusi rezervacije', Icons.flag_outlined),
  subscriptionPlans('Planovi pretplate', Icons.workspace_premium_outlined),
  profile('Moj profil', Icons.account_circle_outlined);

  final String title;
  final IconData icon;

  const MenuEntry(this.title, this.icon);

  Widget get screen => switch (this) {
        MenuEntry.dashboard => const DashboardScreen(),
        MenuEntry.notifications => const NotificationListScreen(),
        MenuEntry.reservations => const ReservationListScreen(),
        MenuEntry.parkings => const ParkingListScreen(),
        MenuEntry.tariffs => const TariffListScreen(),
        MenuEntry.events => const EventListScreen(),
        MenuEntry.promoCodes => const PromoCodeListScreen(),
        MenuEntry.subscriptions => const SubscriptionListScreen(),
        MenuEntry.reviews => const ReviewListScreen(),
        MenuEntry.announcements => const AnnouncementListScreen(),
        MenuEntry.users => const UserListScreen(),
        MenuEntry.reports => const ReportScreen(),
        MenuEntry.cities => const CityListScreen(),
        MenuEntry.zones => const ZoneListScreen(),
        MenuEntry.vehicleTypes => const VehicleTypeListScreen(),
        MenuEntry.reservationStatuses => const ReservationStatusListScreen(),
        MenuEntry.subscriptionPlans => const SubscriptionPlanListScreen(),
        MenuEntry.profile => const ProfileScreen(),
      };
}

class MenuGroup {
  final String title;
  final List<MenuEntry> entries;

  const MenuGroup(this.title, this.entries);
}

const menuGroups = [
  MenuGroup('Pregled', [MenuEntry.dashboard, MenuEntry.notifications, MenuEntry.reports]),
  MenuGroup('Poslovanje', [
    MenuEntry.reservations,
    MenuEntry.parkings,
    MenuEntry.tariffs,
    MenuEntry.events,
    MenuEntry.promoCodes,
    MenuEntry.subscriptions,
    MenuEntry.reviews,
    MenuEntry.announcements,
  ]),
  MenuGroup('Korisnici', [MenuEntry.users, MenuEntry.profile]),
  MenuGroup('Šifarnici', [MenuEntry.cities, MenuEntry.zones, MenuEntry.vehicleTypes, MenuEntry.reservationStatuses, MenuEntry.subscriptionPlans]),
];

/// Menu navigation replaces the whole stack, so Back only goes back inside one section.
void openMenuEntry(BuildContext context, MenuEntry entry) {
  Navigator.of(context).pushAndRemoveUntil(
    PageRouteBuilder(pageBuilder: (_, _, _) => entry.screen, transitionDuration: Duration.zero, reverseTransitionDuration: Duration.zero),
    (_) => false,
  );
}
