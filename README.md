# PARKNOW BIH

Aplikacija za rezervaciju parking mjesta u Bosni i Hercegovini.
Seminarski rad iz predmeta Razvoj softvera II, Fakultet informacijskih tehnologija Mostar.

| Dio | Tehnologija | Folder |
| --- | --- | --- |
| REST API | ASP.NET Core (.NET 10), EF Core, SQL Server | `ParkNow/ParkNow.WebAPI` |
| Pomoćni servis (Worker) | .NET Worker, RabbitMQ (EasyNetQ) | `ParkNow/ParkNow.Worker` |
| Desktop aplikacija (administracija) | Flutter (Windows) | `ParkNow/UI/parknow_desktop` |
| Mobilna aplikacija (klijenti) | Flutter (Android) | `ParkNow/UI/parknow_mobile` |

> Projekat je u izradi. Ovaj README se dopunjuje sa svakom fazom i uvijek opisuje stvarno stanje koda.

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
├─ docker-compose.yml        SQL Server, RabbitMQ, API, Worker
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
- Izuzeci od `[Authorize]`: login, registracija, refresh, zaboravljena i reset lozinke (ograničeni na 20 zahtjeva u minuti po IP adresi) `GET /Cities` (lista gradova za registraciju prije prijave) i `/health`. U fazi 6 dodaje se Stripe webhook zaštićen potpisom.
- Admin endpointi (`/Users`, `/Roles`) vraćaju 403 za korisnika bez uloge Admin; vlastiti profil je na `/Users/Me`.

## Referentni podaci

Gradovi, zone, tipovi vozila, statusi rezervacija i planovi pretplate imaju CRUD (`/Cities`, `/Zones`, `/VehicleTypes`, `/ReservationStatuses`, `/SubscriptionPlans`): čitanje za sve prijavljene korisnike, izmjene samo za administratora. Zapis koji koriste drugi podaci se ne može obrisati; odgovor nosi `canDelete` i `deleteBlockedReason` (npr. "Grad se ne može obrisati jer je vezan za 7 parkinga."). Statusi rezervacija su vezani za tok rezervacije, pa im se mijenjaju samo naziv i boja. Favoriti (`/Favorites`) pripadaju prijavljenom korisniku.

## Parkinzi, cijene i vozila

- `/Parkings`: pretraga po nazivu/adresi, gradu, zoni, tipu vozila, slobodnim mjestima za period, favoritima i dijelu mape (granice širine i dužine); odgovor nosi broj slobodnih mjesta, prosječnu ocjenu i da li je parking u favoritima. Admin uređuje parkinge, slike (`/Parkings/{id}/Images`, najviše 10 slika do 5 MB), mjesta (`/ParkingSpots`, `/ParkingSpots/Generate` pravi npr. C01..C10) i tarife (`/Tariffs`, preklapanja se odbijaju).
- `GET /Parkings/{id}/AvailableSpots?from=&to=` i `GET /Parkings/{id}/PriceEstimate?from=&to=` daju slobodna mjesta i cijenu za period (najmanje 15 minuta, najviše 14 dana, do 90 dana unaprijed, unutar radnog vremena).
- Cijena se računa po minuti, u lokalnom vremenu (Europe/Sarajevo). Prednost ima cijena događaja, pa tarifa parkinga, pa tarifa zone; praznikom važi vikend tarifa, a ako je nema osnovna cijena. Dnevni maksimum se primjenjuje na svaki blok od 24 sata. Pravila su pokrivena testovima u `ParkNow.Tests` (`dotnet test ParkNow/ParkNow.Tests`).
- `/Vehicles`: vozila prijavljenog korisnika, registarska oznaka u formatu `A12-K-345`. Jedno vozilo je zadano; vozilo s historijom rezervacija se arhivira umjesto brisanja.
- `GET /Geocoding/Search?query=` pretvara adresu u koordinate preko Nominatim servisa (`Geocoding__BaseUrl` i `Geocoding__UserAgent` u `.env`).

## Seed podaci

Baza `230104` se kreira i puni pri prvom pokretanju API-ja (migracije `InitialCreate` i `SeedPriceFix`):
8 gradova, 18 zona, 20 parkinga sa slikama, 598 parking mjesta, tarife po zonama,
12 korisnika, ~150 historijskih rezervacija sa audit logom, plaćanjima i povratima,
recenzije, favoriti, pretplate, promo kodovi, događaji, obavijesti i notifikacije.
Slike se nalaze u `ParkNow.Services/SeedImages` i upisuju se u bazu pri prvom pokretanju.
Seed se generiše determinističkom skriptom `tools/seed-generator/gen.py`.
