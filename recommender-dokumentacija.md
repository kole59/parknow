# Sistem preporuke parkinga (PARKNOW BIH)

Ovaj dokument opisuje kako aplikacija preporučuje parkinge korisniku. Brojevi, formule i tekstovi razloga su isti kao u kodu:

- `ParkNow/ParkNow.Services/Recommender/ParkingRecommendationService.cs` (algoritam)
- `ParkNow/ParkNow.Services/Recommender/RecommenderWeights.cs` (težine i Bayesov prior)
- `ParkNow/ParkNow.Services/Recommender/Haversine.cs` (udaljenost)
- `ParkNow/ParkNow.Services/Options/RecommenderOptions.cs` (radijus i period popularnosti iz `.env`)

## 1. Gdje se preporuke koriste

| Mjesto u mobilnoj aplikaciji | Poziv |
| --- | --- |
| Početni ekran, sekcija "Preporučeno za vas" | lokacija uređaja, period sada do sada + 2 h |
| Ekran rezervacije kada odabrani parking nema slobodnih mjesta ("Nema slobodnih mjesta. Preporučujemo:") | lokacija i period koje je korisnik odabrao, `excludeParkingId` = taj parking |

Endpoint (svaki prijavljeni korisnik, korisnik se uzima iz JWT tokena):

```
GET /ParkingRecommendation?latitude=43.8563&longitude=18.4131&from=2026-12-08T09:00:00Z&to=2026-12-08T11:00:00Z&excludeParkingId=4&vehicleTypeId=1&take=5
```

| Parametar | Obavezan | Značenje |
| --- | --- | --- |
| `latitude`, `longitude` | da | tačka oko koje se traži parking |
| `from`, `to` | ne | period boravka u UTC; bez njih sada do sada + 2 h; ista pravila kao kod rezervacije (min. 30 min, max. 7 dana, max. 90 dana unaprijed) |
| `excludeParkingId` | ne | parking koji se ne preporučuje (npr. onaj koji je pun) |
| `vehicleTypeId` | ne | broje se samo mjesta za taj tip vozila |
| `take` | ne | broj prijedloga, podrazumijevano 5, najviše 10 |

## 2. Vrsta sistema

Hibridni sistem sa ponderisanim skorom:

- **content-based** dio: blizina parkinga tački koju korisnik traži i kvalitet parkinga (ocjene iz recenzija);
- **lična historija** (kolaborativni signal jednog korisnika): koliko je puta korisnik već parkirao na tom parkingu;
- **popularity-based** dio: koliko rezervacija je parking imao u zadnjih 30 dana;
- **trenutno stanje**: udio slobodnih mjesta u traženom periodu.

Svi signali dolaze iz podataka koje aplikacija stvarno upisuje: koordinate parkinga (admin ih unosi na mapi), tabele `Reservation` i `ParkingSpot` (svaka rezervacija i njen status) i tabela `Review` (recenzije koje korisnici pišu nakon završene rezervacije).

## 3. Algoritam korak po korak

1. **Kandidati.** Aktivni parkinzi u krugu radijusa R oko tražene tačke (R = `Recommender__RadiusKm`, podrazumijevano 10 km). Prvo se u SQL-u filtrira pravougaonik (bounding box) oko kruga, a zatim se nad tim malim skupom računa tačna udaljenost Haversine formulom i odbacuje sve dalje od R.
2. **Slobodna mjesta.** Za kandidate se jednim upitom broje slobodna mjesta u periodu (ista logika kao kod rezervacije: preklapanje sa potvrđenim i neplaćenim rezervacijama, radno vrijeme, mjesta zadržana za događaje). Parking bez ijednog slobodnog mjesta se izbacuje.
3. **Signali.** Svaki signal je jedan grupisani upit nad svim kandidatima (nema upita u petlji):
   - ukupan broj aktivnih mjesta po parkingu;
   - broj korisnikovih rezervacija po parkingu (status Potvrđeno ili Završeno);
   - zbir i broj ocjena po parkingu;
   - broj rezervacija po parkingu kreiranih u zadnjih `Recommender__PopularityDays` dana (podrazumijevano 30, status Potvrđeno ili Završeno).
4. **Normalizacija** svakog signala na 0 do 1 (tabela ispod).
5. **Skor** = Σ težina × signal. Pošto težine u zbiru daju 1, skor je između 0 i 1.
6. **Rangiranje.** Sortira se po skoru, pa po udaljenosti, i vraća se prvih `take`.
7. **Cijena.** Za vraćene parkinge se dvama upitima računa osnovna cijena za traženi period (tarife parkinga i zone), bez popusta pretplate i promo koda.

## 4. Signali, formule i težine

| Signal | Naziv u odgovoru | Formula (0 do 1) | Težina |
| --- | --- | --- | --- |
| Blizina | `Proximity` | 1 − d / R, gdje je d udaljenost u km | 0,35 |
| Lična historija | `History` | broj korisnikovih rezervacija na parkingu / najveći takav broj među kandidatima (0 ako korisnik nema historiju) | 0,20 |
| Ocjena | `Rating` | Bayesov prosjek (C · m + Σ ocjena) / (C + n), podijeljen sa 5; m = 3,5, C = 5 | 0,20 |
| Popularnost | `Popularity` | broj rezervacija u zadnjih 30 dana / najveći takav broj među kandidatima | 0,15 |
| Dostupnost | `Availability` | slobodna mjesta u periodu / ukupno mjesta | 0,10 |

Zašto Bayesov prosjek: parking sa jednom ocjenom 5 ne treba biti iznad parkinga sa 40 ocjena prosjeka 4,8. Prior m = 3,5 sa težinom C = 5 povlači parkinge sa malo recenzija prema sredini, a parkinge sa mnogo recenzija ostavlja blizu njihovog stvarnog prosjeka.

Primjer: parking ima 3 ocjene sa zbirom 12 (prosjek 4,0).
(5 · 3,5 + 12) / (5 + 3) = 29,5 / 8 = 3,6875, signal = 3,6875 / 5 = 0,7375, doprinos = 0,20 · 0,7375 = 0,1475.

## 5. Objašnjenje preporuke (Reasons)

Svaki prijedlog ima listu `reasons`. Svaka stavka ima `signal`, `contribution` (težina × signal; zbir svih doprinosa je `score`) i `text` na bosanskom. Lista je sortirana po doprinosu, pa je najjači razlog prvi.

| Signal | Tekst |
| --- | --- |
| Blizina | "Udaljen 450 m od tražene lokacije" (ispod 1 km u metrima, zaokruženo na 10 m), inače "Udaljen 2,3 km od tražene lokacije" |
| Lična historija | "Ovdje ste već parkirali jednom" ili "Ovdje ste parkirali 4 puta" |
| Ocjena | "Prosječna ocjena 4,6 (23 recenzije)"; bez recenzija: "Još nema recenzija (računa se početna ocjena 3,5)" |
| Popularnost | "Popularan: 120 rezervacija u zadnjih 30 dana" |
| Dostupnost | "Slobodno 18 od 40 mjesta" |

Signal sa vrijednošću 0 ne dobija tekst. Na primjer, nov korisnik nema razlog "Ovdje ste parkirali", a parking bez rezervacija u zadnjih 30 dana nema razlog "Popularan". Doprinos takvog signala je 0, pa zbir prikazanih doprinosa i dalje daje skor.

## 6. Hladni start

- **Nov korisnik** (bez rezervacija): signal historije je 0 za sve kandidate, pa preporuke zavise od blizine, ocjene, popularnosti i dostupnosti.
- **Nov parking** (bez recenzija): dobija Bayesov prior 3,5 (signal 0,7) umjesto 0, pa nije kažnjen samo zato što je nov.
- **Nema kandidata** u radijusu ili su svi puni: vraća se prazna lista, a aplikacija prikazuje poruku da u blizini nema slobodnih parkinga.

## 7. Primjer odgovora

Stvarni odgovor nad seed podacima za korisnicu `amina.hodzic`, tačka kod Skenderije u Sarajevu, sutra od 10 do 12 h (skraćeno na dva prijedloga):

```json
[
  {
    "parkingId": 4,
    "name": "Baščaršija",
    "distanceKm": 1.48,
    "freeSpots": 24,
    "totalSpots": 24,
    "averageRating": 4.0,
    "reviewCount": 3,
    "estimatedPrice": 4.0,
    "score": 0.8456,
    "reasons": [
      { "signal": "Proximity",    "contribution": 0.2981, "text": "Udaljen 1,5 km od tražene lokacije" },
      { "signal": "History",      "contribution": 0.15,   "text": "Ovdje ste parkirali 3 puta" },
      { "signal": "Popularity",   "contribution": 0.15,   "text": "Popularan: 3 rezervacije u zadnjih 30 dana" },
      { "signal": "Rating",       "contribution": 0.1475, "text": "Prosječna ocjena 4,0 (3 recenzije)" },
      { "signal": "Availability", "contribution": 0.1,    "text": "Slobodno 24 od 24 mjesta" }
    ]
  },
  {
    "parkingId": 2,
    "name": "Garaža BBI",
    "distanceKm": 0.32,
    "estimatedPrice": 6.0,
    "score": 0.7557,
    "reasons": [
      { "signal": "Proximity",    "contribution": 0.339,  "text": "Udaljen 320 m od tražene lokacije" },
      { "signal": "Rating",       "contribution": 0.1667, "text": "Prosječna ocjena 5,0 (4 recenzije)" },
      { "signal": "History",      "contribution": 0.1,    "text": "Ovdje ste parkirali 2 puta" },
      { "signal": "Availability", "contribution": 0.1,    "text": "Slobodno 36 od 36 mjesta" },
      { "signal": "Popularity",   "contribution": 0.05,   "text": "Popularan: 1 rezervacija u zadnjih 30 dana" }
    ]
  }
]
```

Baščaršija je ispred bliže Garaže BBI jer je korisnica tamo češće parkirala i jer je u zadnjih 30 dana popularnija. Upravo to piše u razlozima.

## 8. Kako se ulazni podaci upisuju

| Podatak | Ko ga upisuje i gdje |
| --- | --- |
| Koordinate parkinga | administrator, desktop forma parkinga (klik na mapu ili pretraga adrese) |
| Rezervacije i statusi | korisnik u mobilnoj aplikaciji; status mijenjaju plaćanje (Stripe webhook), otkazivanje i automatski posao koji rezervacije završava ili poništava kad istekne rok za plaćanje |
| Recenzije | korisnik nakon završene rezervacije: jedna recenzija po parkingu, najviše 7 dana nakon završetka, izmjena ili brisanje u prvih 48 h; administrator briše neprimjerene (`/Reviews`) |
| Parking mjesta | administrator, tab "Parking mjesta" u detaljima parkinga |

## 9. Testovi

`ParkNow/ParkNow.Tests/RecommenderReviewReportTests.cs` provjerava:

- Haversine udaljenost i Bayesov prosjek (isti primjeri kao u ovom dokumentu) i da težine u zbiru daju 1;
- da su prijedlozi sortirani po skoru, da svaki ima razlog blizine, da su razlozi sortirani po doprinosu i da doprinosi u zbiru daju skor;
- da se isključeni i puni parkinzi ne preporučuju;
- da nov korisnik nema razlog historije i da je lokacija obavezna;
- pravila recenzija (jedna po parkingu, samo završena rezervacija, rok od 7 dana, izmjena 48 h, brisanje od strane administratora).
