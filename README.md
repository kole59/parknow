# PARKNOW BIH

Aplikacija za rezervaciju parking mjesta u Bosni i Hercegovini.
Seminarski rad iz predmeta Razvoj softvera II, Fakultet informacijskih tehnologija Mostar.

| Dio | Tehnologija | Folder |
| --- | --- | --- |
| REST API | ASP.NET Core (.NET 10), EF Core, SQL Server | `ParkNow/ParkNow.WebAPI` |
| Pomoćni servis (Worker) | .NET Worker, RabbitMQ (EasyNetQ) | `ParkNow/ParkNow.Worker` |
| Desktop aplikacija (administracija) | Flutter (Windows) | `ParkNow/UI/parknow_desktop` |
| Mobilna aplikacija (klijenti) | Flutter (Android) | `ParkNow/UI/parknow_mobile` |

## Struktura rješenja

```
ParkNow/
├─ ParkNow.Model/            ugovori: requesti, responsi, search objekti, izuzeci, konstante
├─ ParkNow.Common.Services/  zajednički servisi (kriptografija)
├─ ParkNow.Services/         entiteti, DbContext, poslovna logika (bazni servisi)
├─ ParkNow.WebAPI/           kontroleri, filteri, autentifikacija, Program.cs
├─ ParkNow.Worker/           pomoćni servis koji troši RabbitMQ poruke
├─ UI/parknow_desktop/       Flutter desktop
├─ UI/parknow_mobile/        Flutter mobile
├─ docker-compose.yml        SQL Server, RabbitMQ, API, Worker, Mailpit, Stripe CLI
└─ .env-tajne.zip            konfiguracija (šifra: fit)
```

Tok zahtjeva je uvijek kontroler → servis → DbContext.

## Pokretanje

### Preduslovi

- Docker Desktop
- Flutter SDK (zadnja stabilna verzija)
- Android emulator (AVD) za mobilnu aplikaciju

### 1. Konfiguracija

Sva konfiguracija je u fajlu `ParkNow/.env`, koji je u repou spakovan kao `ParkNow/.env-tajne.zip`.
Raspakuj ga u isti folder (`ParkNow/`) sa šifrom **fit**:

```bash
cd ParkNow
unzip -P fit .env-tajne.zip
```

Na Windowsu se može raspakovati i preko 7-Zip-a; fajl `.env` mora biti u folderu `ParkNow`, pored `docker-compose.yml`.

### 2. Backend (API, Worker, RabbitMQ, SQL Server)

```bash
cd ParkNow
docker compose up -d --build
```

| Servis | Adresa |
| --- | --- |
| API | http://localhost:5121 |
| Swagger | http://localhost:5121/swagger |
| Health check | http://localhost:5121/health |
| RabbitMQ management | http://localhost:15672 (korisnik i lozinka iz `.env`) |
| SQL Server | localhost,1435 (baza `230104`) |
| Mailpit (e-mail inbox) | http://localhost:8025 |

API pri startu sam kreira bazu `230104` i primjenjuje migracije.

### 3. Desktop aplikacija

```bash
cd ParkNow/UI/parknow_desktop
flutter pub get
flutter run -d windows --dart-define=API_BASE_URL=http://localhost:5121/
```

### 4. Mobilna aplikacija

```bash
cd ParkNow/UI/parknow_mobile
flutter pub get
flutter run --dart-define=API_BASE_URL=http://10.0.2.2:5121/
```

`10.0.2.2` je adresa računara iz Android emulatora. Adresa API-ja se u aplikaciji čita preko
`String.fromEnvironment('API_BASE_URL')` u `lib/config/app_config.dart`.

### 5. Gotove aplikacije iz releasa

Na stranici [Releases](https://github.com/kole59/parknow/releases) su gotove verzije, pa Flutter nije potreban:

- `parknow-mobile.apk`: u Android emulatoru (AVD) obrisati staru verziju aplikacije, pa APK prevući u prozor emulatora. Aplikacija se spaja na `http://10.0.2.2:5121/`, odnosno na API pokrenut na istom računaru.
- `parknow-desktop-windows.zip`: raspakovati i pokrenuti `parknow_desktop.exe`. Aplikacija se spaja na `http://localhost:5121/`.

Oba fajla pravi GitHub Actions (`.github/workflows/build-apps.yml`) i sam ih kači na svaki objavljeni release.

### Testovi

```bash
dotnet test ParkNow/ParkNow.Tests
cd ParkNow/UI/parknow_desktop && flutter test
cd ParkNow/UI/parknow_mobile && flutter test
```

## Desktop aplikacija (administracija)

`ParkNow/UI/parknow_desktop`, Flutter za Windows. Prijava je dozvoljena samo korisnicima s ulogom Admin (npr. `desktop` / `test`).

- **Pregled:** dashboard (kartice, graf zadnjih 14 dana, top 5 parkinga, zadnje rezervacije, osvježava se uživo preko SignalR-a), notifikacije administratora, PDF izvještaji (pregled, preuzimanje i štampa).
- **Poslovanje:** rezervacije (pretraga, detalji s cijenom, plaćanjem i historijom statusa, otkazivanje uz pregled povrata), parkinzi (mapa za lokaciju, slike, generisanje parking mjesta), tarife za zone i parkinge, eventi, promo kodovi, pretplate, recenzije i obavijesti.
- **Korisnici:** pretraga, dodavanje, uloge, blokiranje i promjena lozinke; moj profil.
- **Šifarnici:** gradovi, zone, tipovi vozila, statusi rezervacije i planovi pretplate (CRUD).
- Sve liste imaju pretragu, filtere i straničenje (15 po stranici). Brisanje je onemogućeno uz objašnjenje kad je zapis vezan za druge podatke.
- Struktura prati referentni projekt: `models/` (json_serializable), `providers/` (`BaseProvider` s JWT-om i automatskim osvježavanjem tokena), `screens/`, `widgets/`, `layouts/master_screen.dart`.
- Flutter 3.50 koristi paket `material_ui` umjesto `package:flutter/material.dart`. Paketi građeni na starom `material` API-ju (npr. `flutter_form_builder`, `PdfPreview` iz `printing`) nisu kompatibilni, pa su forme rađene s običnim `Form` validatorima, a pregled PDF-a crta stranice preko `Printing.raster`.
- Testovi: `flutter test` (formatiranje, validatori, ekran za prijavu).

## Mobilna aplikacija (korisnici)

`ParkNow/UI/parknow_mobile`, Flutter za Android. Prijava je za korisnike s ulogom User (npr. `mobile` / `test`); novi korisnik se može registrovati u aplikaciji.

- **Donja navigacija:** Mapa, Rezervacije, Favoriti, Notifikacije (broj nepročitanih) i Profil.
- **Mapa:** OpenStreetMap s markerima (zeleno ima slobodnih mjesta u narednih sat, crveno popunjeno), filteri grad i zona, kartica parkinga na dodir i "Preporučeno za vas" s razlozima. Markeri se osvježavaju uživo kad se promijeni zauzetost.
- **Rezervacija:** termin, vozilo (zadano je unaprijed odabrano), slobodno mjesto, promo kod i razrada cijene sa servera (`POST /Reservations/Quote`). Ako nema slobodnih mjesta, aplikacija nudi slične parkinge. Nakon potvrde rezervacija čeka plaćanje 15 minuta.
- **Plaćanje:** Stripe Payment Sheet u aplikaciji (testna kartica `4242 4242 4242 4242`). "Plaćeno" se prikazuje tek kad server potvrdi uplatu (webhook ili `/Payments/{id}/Verify`).
- **Rezervacije:** lista sa statusima u boji, filter po statusu i datumu, detalji s mapom, QR kodom za potvrđenu rezervaciju, historijom statusa, otkazivanjem uz iznos povrata i recenzijom. Na tabletu (širina od 840 px) lista i detalji su jedno pored drugog.
- **Ostalo:** vozila (BiH format oznake A12-K-345), favoriti, pretplate (kupovina i obnova uz plaćanje), eventi, notifikacije, obavijesti, moje recenzije, profil sa slikom i statistikom (`GET /Users/Me/Stats`), promjena lozinke, zaboravljena lozinka (kod na e-mail), deaktivacija naloga.
- Testovi: `flutter test`.

## Pristupni podaci

Nalozi se kreiraju automatski pri prvom pokretanju API-ja (migracija sa seed podacima).

| Kontekst | Korisničko ime | Lozinka |
| --- | --- | --- |
| Desktop verzija | desktop | test |
| Mobilna verzija | mobile | test |

Ostali seed korisnici (npr. `amina.hodzic`, `lejla.kovacevic`) također imaju lozinku `test`.

## Autentifikacija

- `POST /Access/Login` vraća access token (JWT, 15 min) i refresh token (7 dana). Polje `client` (`desktop` ili `mobile`) provjerava ulogu: desktop prima samo administratore.
- `POST /Access/Refresh` mijenja refresh token novim (stari postaje nevažeći), `POST /Access/Logout` poništava i access i refresh token na serveru.
- `POST /Access/ForgotPassword` šalje 6-cifreni kod (važi 15 minuta) preko RabbitMQ-a, a Worker ga šalje e-mailom; `POST /Access/ResetPassword` postavlja novu lozinku.
- Izuzeci od `[Authorize]`: login, registracija, refresh, zaboravljena i reset lozinke (ograničeni na 20 zahtjeva u minuti po IP adresi), `GET /Cities` (lista gradova za registraciju prije prijave), `/health` i `POST /Payments/Webhook`. Webhook zove Stripe, pa umjesto JWT-a odbija svaki zahtjev bez ispravnog `Stripe-Signature` potpisa.
- Admin endpointi (`/Users`, `/Roles`) vraćaju 403 za korisnika bez uloge Admin; vlastiti profil je na `/Users/Me`.

## Referentni podaci

Gradovi, zone, tipovi vozila, statusi rezervacija i planovi pretplate imaju CRUD (`/Cities`, `/Zones`, `/VehicleTypes`, `/ReservationStatuses`, `/SubscriptionPlans`): čitanje za sve prijavljene korisnike, izmjene samo za administratora. Zapis koji koriste drugi podaci se ne može obrisati; odgovor nosi `canDelete` i `deleteBlockedReason` (npr. "Grad se ne može obrisati jer je vezan za 7 parkinga."). Statusi rezervacija su vezani za tok rezervacije, pa im se mijenjaju samo naziv i boja. Favoriti (`/Favorites`) pripadaju prijavljenom korisniku.

## Parkinzi, cijene i vozila

- `/Parkings`: pretraga po nazivu/adresi, gradu, zoni, tipu vozila, slobodnim mjestima za period, favoritima i dijelu mape (granice širine i dužine); odgovor nosi broj slobodnih mjesta, prosječnu ocjenu i da li je parking u favoritima. Admin uređuje parkinge, slike (`/Parkings/{id}/Images`, najviše 10 slika do 5 MB), mjesta (`/ParkingSpots`, `/ParkingSpots/Generate` pravi npr. C01..C10) i tarife (`/Tariffs`, preklapanja se odbijaju).
- `GET /Parkings/{id}/AvailableSpots?from=&to=` i `GET /Parkings/{id}/PriceEstimate?from=&to=` daju slobodna mjesta i cijenu za period (po zadanim vrijednostima iz `.env`: najmanje 30 minuta, najviše 7 dana, do 90 dana unaprijed, unutar radnog vremena).
- Cijena se računa po minuti, u lokalnom vremenu (Europe/Sarajevo). Prednost ima cijena događaja, pa tarifa parkinga, pa tarifa zone; praznikom važi vikend tarifa, a ako je nema osnovna cijena. Dnevni maksimum se primjenjuje na svaki blok od 24 sata. Pravila su pokrivena testovima u `ParkNow.Tests` (`dotnet test ParkNow/ParkNow.Tests`).
- `/Vehicles`: vozila prijavljenog korisnika, registarska oznaka u formatu `A12-K-345`. Jedno vozilo je zadano; vozilo s historijom rezervacija se arhivira umjesto brisanja.
- `GET /Geocoding/Search?query=` pretvara adresu u koordinate preko Nominatim servisa (`Geocoding__BaseUrl` i `Geocoding__UserAgent` u `.env`).

## Rezervacije

- Statusi: **Na čekanju → Potvrđeno → Završeno**, a **Otkazano** je dostupno iz prva dva. Logika je u `ReservationStateMachine/`: svako stanje dozvoljava samo svoje akcije, a nedozvoljena vraća 400 (npr. "Rezervacija u statusu Završeno se ne može otkazati."). Svaka promjena upisuje audit (stari i novi status, ko, kada, razlog) i notifikaciju, u jednoj transakciji.
- `POST /Reservations/Quote` daje razradu cijene (tarife, popust pretplate, promo kod, ukupno). `POST /Reservations` (uloga User) pravi rezervaciju na čekanju; cijenu računa server, a mjesto je blokirano do roka za plaćanje (15 min). Provjera zauzetosti i upis su u serializable transakciji, pa dvije istovremene rezervacije istog mjesta ne mogu proći.
- `POST /Reservations/{id}/Cancel`: vlasnik otkazuje bez razloga, administrator mora unijeti razlog. Plaćena rezervacija se otkazuje kroz Stripe povrat: 100% ako je 2 h ili više do početka, 50% ako je manje, 0% nakon početka, a administrator uvijek vraća 100%. Iznos se računa od stvarno naplaćenog iznosa. Odgovor nosi `allowedActions`, `isPaid`, `canReview` i `cancelRefundPreview`, pa aplikacije ne računaju pravila same.
- Potvrda rezervacije dešava se samo na serveru nakon plaćanja, nikad kroz endpoint (vidi Plaćanje).
- `ReservationLifecycleService` svake minute otkazuje neplaćene rezervacije kojima je istekao rok ("Isteklo vrijeme za plaćanje"), završava plaćene kojima je prošao kraj i šalje notifikaciju 15 minuta prije kraja.
- Promo kodovi (`/PromoCodes`, samo admin): procenat ili fiksni iznos, period važenja, najveći broj korištenja i minimalan iznos. Broj korištenja raste tek kad je rezervacija plaćena.
- Događaji (`/Events`, slika na `/Events/{id}/Image`): otvoren događaj čuva zadani broj mjesta za rezervacije kroz događaj (`eventId`), po posebnoj satnici ako je zadana; zatvoren događaj zatvara parking za javnost u tom periodu.
- Pravila (rokovi, trajanje, povrat) su u `.env` pod `Reservations__*` i `Refunds__*`.

## Plaćanje (Stripe sandbox)

- `POST /Payments/CreateIntent` (`reservationId` ili `subscriptionId`) pravi Stripe PaymentIntent za iznos iz baze, u valuti BAM, i vraća `clientSecret` i `publishableKey` za Payment Sheet u mobilnoj aplikaciji. Ako već postoji otvoreno plaćanje, vraća njega, pa se ne može platiti dvaput.
- Uspjeh evidentira samo server, na dva načina koji zovu istu idempotentnu potvrdu:
  - Stripe webhook `POST /Payments/Webhook` (provjera potpisa; `payment_intent.succeeded`, `payment_intent.payment_failed`, `charge.refunded`, `refund.updated`);
  - `POST /Payments/{id}/Verify`, koji aplikacija zove nakon zatvaranja Payment Sheet-a, a server sam pita Stripe za status.
- Potvrda provjerava da je Stripe primio puni iznos, upisuje plaćanje i potvrđuje rezervaciju (ili aktivira pretplatu) u istoj transakciji. Ako plaćanje stigne nakon isteka rezervacije, novac se automatski vraća.
- Test kartica: `4242 4242 4242 4242`, bilo koji budući datum i CVC.
- `docker compose up` diže i `parknow-stripe-cli`, koji prosljeđuje webhookove sa Stripe-a na API i sam upisuje tajnu za provjeru potpisa u zajednički volumen. Za pokretanje API-ja van Dockera tajna se upisuje u `Stripe__WebhookSecret` (`stripe listen --print-secret`).
- Pretplate: `POST /Subscriptions` (plan + parking ili zona) pravi pretplatu koja čeka plaćanje, plaća se istim tokom, a nakon potvrde važi od tog trenutka (ili od kraja trenutne pretplate, kod obnove) onoliko dana koliko plan traje. Plaćena pretplata se ne otkazuje nego ističe.
- `GET /Payments` i `GET /Subscriptions`: korisnik vidi svoje, administrator sve.

## Notifikacije u realnom vremenu i obavijesti

- SignalR hub `/hubs/notifications` (JWT kao `access_token` u query stringu, samo za ovu putanju). Događaji: `NotificationReceived` (vlasniku), `ReservationStatusChanged` (vlasniku, onima koji prate rezervaciju i administratorima), `ParkingAvailabilityChanged` (svima), `AdminDashboardChanged` (administratorima). Jedini poziv sa klijenta je `WatchReservation(id)`, uz provjeru da je korisnik vlasnik ili administrator.
- Događaji se šalju tek nakon uspješnog commita, pa poništena promjena (npr. odbijen povrat) nikad ne stigne do aplikacije.
- `GET /Notifications` (samo vlastite, filter `isRead`), `GET /Notifications/UnreadCount`, `PUT /Notifications/{id}/MarkAsRead`, `PUT /Notifications/MarkAllAsRead`. Administratori u istom inboxu dobijaju povrate novca i neuspjela plaćanja.
- Obavijesti (`/Announcements`, slika na `/Announcements/{id}/Image`): administrator objavljuje naslov, tekst, sliku i opcionalno grad; objava šalje notifikaciju korisnicima tog grada (ili svima). Mobilna aplikacija koristi `forCityId` za obavijesti svog grada i one za sve.

## Recenzije

- Korisnik ocjenjuje parking (1 do 5 zvjezdica i komentar) iz završene rezervacije, najviše 7 dana nakon kraja (`Reservations__ReviewWindowDays`). Jedan korisnik ostavlja jednu recenziju po parkingu.
- Autor može izmijeniti ili obrisati recenziju u prvih 48 sati. Administrator briše neprimjerene recenzije.
- `GET /Reviews` (filteri `parkingId`, `userId`, `mine`, `rating`, `text`), `POST /Reviews`, `PUT /Reviews/{id}`, `DELETE /Reviews/{id}`. Rezervacija u odgovoru ima `canReview`, a recenzija `canEdit` i `canDelete`.

## Preporuke parkinga

- `GET /ParkingRecommendation?latitude=&longitude=&from=&to=&excludeParkingId=&take=` vraća najbolje parkinge sa slobodnim mjestima u blizini, sa skorom i razlozima ("Udaljen 450 m", "Ovdje ste parkirali 4 puta", "Prosječna ocjena 4,6 (23 recenzije)"...).
- Hibridni model: blizina 0,35, lična historija 0,20, Bayesova ocjena 0,20, popularnost 0,15, dostupnost 0,10. Radijus i period popularnosti su u `.env` (`Recommender__RadiusKm`, `Recommender__PopularityDays`).
- Detaljan opis, formule i primjer: [recommender-dokumentacija.md](recommender-dokumentacija.md).

## PDF izvještaji i dashboard

Samo za administratora. Svi izvještaji primaju period `from` i `to` (lokalni datumi, oba dana uključena, najviše godinu dana; bez njih tekući mjesec) i vraćaju `application/pdf` (QuestPDF, Community licenca).

| Izvještaj | Endpoint | Dodatni filteri |
| --- | --- | --- |
| Broj rezervacija po parkingu | `GET /Reports/ReservationsByParking` | `cityId`, `zoneId`, `statusId` |
| Prihodi (naplaćeno, vraćeno, neto, po mjesecima) | `GET /Reports/Revenue` | `groupBy=Parking` ili `Zone` |
| Iskorištenost kapaciteta | `GET /Reports/Occupancy` | `cityId`, `parkingId` |
| Refundacije | `GET /Reports/Refunds` | `cancelledBy=User` ili `Admin` |

`GET /Dashboard` vraća kartice (rezervacije danas, aktivne sada, čekaju plaćanje, prihod ovaj mjesec, trenutna popunjenost), top 5 parkinga u zadnjih 30 dana, zadnjih 10 rezervacija i broj rezervacija po danu za zadnjih 14 dana. Desktop ga osvježava kad stigne SignalR događaj `AdminDashboardChanged`.

## Worker i e-mail

- `ParkNow.Worker` sluša RabbitMQ poruke i šalje e-mail preko SMTP-a (MailKit). Za razvoj i testiranje koristi se Mailpit kontejner: sve poslane poruke vide se na http://localhost:8025, nijedna ne ide na stvarne adrese.
- Poruke: `PasswordResetRequested` (kod za reset lozinke), `ReservationStatusChanged` (kreirana, potvrđena, otkazana uz iznos povrata, istekla, završena uz poziv na recenziju), `ReservationEndingSoon` (podsjetnik 15 minuta prije kraja), `PaymentSucceeded`, `RefundIssued` i `ServerErrorOccurred` (administratoru, kad API vrati grešku 500).
- E-mailovi su HTML na bosanskom, vrijeme je po Sarajevu, a iznosi u formatu `4,00 KM`.
- Ako slanje ne uspije, Worker pokuša ponovo 4 puta (1, 2, 4 i 8 sekundi). Nakon toga poruka ide u EasyNetQ error red, pa se ništa ne izgubi bez traga.
- Postavke su u `.env`: `Smtp__Host`, `Smtp__Port`, `Smtp__Username`, `Smtp__Password`, `Smtp__UseSsl`, `Smtp__FromAddress`, `Smtp__FromName`, `Smtp__AdminEmail`. U docker-compose host i port se prepisuju na `parknow-mailpit:1025`.

## Seed podaci

Baza `230104` se kreira i puni pri prvom pokretanju API-ja (migracije `InitialCreate` i `SeedPriceFix`):
8 gradova, 18 zona, 20 parkinga sa slikama, 598 parking mjesta, tarife po zonama,
12 korisnika, ~150 historijskih rezervacija sa audit logom, plaćanjima i povratima,
recenzije, favoriti, pretplate, promo kodovi, događaji, obavijesti i notifikacije.
Slike se nalaze u `ParkNow.Services/SeedImages` i upisuju se u bazu pri prvom pokretanju.
Seed se generiše determinističkom skriptom `tools/seed-generator/gen.py`.
