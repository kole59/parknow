"""Generates ParkNow seed C# partial files and seed images.

Usage (from repo root): python3 tools/seed-generator/gen.py ParkNow/ParkNow.Services
Requires Python 3.11+ and Pillow.
Deterministic: fixed RNG seed, fixed anchor date 2026-12-07.
"""
import base64
import hashlib
import os
import random
import sys
from datetime import datetime, timedelta, timezone
from decimal import Decimal, ROUND_HALF_UP
from zoneinfo import ZoneInfo

sys.path.insert(0, os.path.dirname(__file__))
import images as im

SERVICES = sys.argv[1]
DB_DIR = os.path.join(SERVICES, "Database", "Seed")
IMG_DIR = os.path.join(SERVICES, "SeedImages")
os.makedirs(DB_DIR, exist_ok=True)
os.makedirs(IMG_DIR, exist_ok=True)

rng = random.Random(230104)
TZ = ZoneInfo("Europe/Sarajevo")
ANCHOR = datetime(2026, 12, 7, tzinfo=TZ)


def D(x):
    return Decimal(str(x)).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP)


def cs_dec(x):
    return f"{D(x)}m"


def cs_str(s):
    if s is None:
        return "null"
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def to_utc(local):
    if local.tzinfo is None:
        local = local.replace(tzinfo=TZ)
    return local.astimezone(timezone.utc)


def cs_dt(dt):
    if dt is None:
        return "null"
    u = to_utc(dt)
    if u.second:
        return f"Utc({u.year}, {u.month}, {u.day}, {u.hour}, {u.minute}, {u.second})"
    return f"Utc({u.year}, {u.month}, {u.day}, {u.hour}, {u.minute})"


def cs_time(h, m=0):
    return f"new TimeOnly({h}, {m})"


# ---------------------------------------------------------------- reference
CITIES = [
    (1, "Sarajevo", "71000"), (2, "Mostar", "88000"), (3, "Banja Luka", "78000"), (4, "Tuzla", "75000"),
    (5, "Zenica", "72000"), (6, "Bihać", "77000"), (7, "Trebinje", "89101"), (8, "Brčko", "76100"),
]
CITY_NAME = {c[0]: c[1] for c in CITIES}

# zone kinds: A = city centre, B = wider centre, P = premium garage zone
ZONE_RATE = {"A": D(2.00), "B": D(1.00), "P": D(3.00)}
SMALL_CITY_FACTOR = {1: 1.0, 2: 1.0, 3: 1.0, 4: 0.8, 5: 0.8, 6: 0.7, 7: 0.7, 8: 0.7}
ZONES = []  # id, name, desc, city, color, kind
for cid, cname, _ in CITIES:
    ZONES.append((2 * cid - 1, "Zona A", f"Uži centar grada {cname}", cid, "#D32F2F", "A"))
    ZONES.append((2 * cid, "Zona B", f"Šire gradsko područje, {cname}", cid, "#FBC02D", "B"))
ZONES.append((17, "Premium", "Garaže u samom centru Sarajeva", 1, "#6A1B9A", "P"))
ZONES.append((18, "Premium", "Garaže u samom centru Mostara", 2, "#6A1B9A", "P"))
ZONE = {z[0]: z for z in ZONES}


def zone_rate(zid):
    z = ZONE[zid]
    return D(ZONE_RATE[z[5]] * Decimal(str(SMALL_CITY_FACTOR[z[3]])))


def zone_id(city, kind):
    if kind == "P":
        return 17 if city == 1 else 18
    return 2 * city - 1 if kind == "A" else 2 * city


VEHICLE_TYPES = [(1, "Osobni automobil"), (2, "Kombi"), (3, "Motocikl")]
STATUSES = [(1, "Pending", "Na čekanju", "#F9A825"), (2, "Confirmed", "Potvrđeno", "#2E7D32"),
            (3, "Completed", "Završeno", "#757575"), (4, "Cancelled", "Otkazano", "#C62828")]
ST_PENDING, ST_CONFIRMED, ST_COMPLETED, ST_CANCELLED = 1, 2, 3, 4
PLANS = [(1, "Mjesečna", 30, D(60), 20), (2, "Godišnja", 365, D(600), 30)]

# ---------------------------------------------------------------- users
PASSWORD = "test"
USERS = [
    # id, first, last, username, email, phone, city, roles
    (1, "Admin", "Desktop", "desktop", "desktop@parknow.ba", "+38761000001", 1, ["Admin"]),
    (2, "Mobilni", "Korisnik", "mobile", "mobile@parknow.ba", "+38761000002", 1, ["User"]),
    (3, "Amina", "Hodžić", "amina.hodzic", "amina.hodzic@parknow.ba", "+38761123456", 1, ["User"]),
    (4, "Emir", "Begić", "emir.begic", "emir.begic@parknow.ba", "+38762234567", 1, ["User"]),
    (5, "Lejla", "Kovačević", "lejla.kovacevic", "lejla.kovacevic@parknow.ba", "+38763345678", 2, ["User"]),
    (6, "Tarik", "Mehmedović", "tarik.mehmedovic", "tarik.mehmedovic@parknow.ba", "+38761456789", 2, ["User"]),
    (7, "Ivana", "Marić", "ivana.maric", "ivana.maric@parknow.ba", "+38763567890", 2, ["User"]),
    (8, "Nikola", "Petrović", "nikola.petrovic", "nikola.petrovic@parknow.ba", "+38765678901", 3, ["User"]),
    (9, "Selma", "Alić", "selma.alic", "selma.alic@parknow.ba", "+38762789012", 4, ["User"]),
    (10, "Haris", "Mujić", "haris.mujic", "haris.mujic@parknow.ba", "+38761890123", 5, ["User"]),
    (11, "Marko", "Jurić", "marko.juric", "marko.juric@parknow.ba", "+38763901234", 7, ["User"]),
    (12, "Dženana", "Softić", "dzenana.softic", "dzenana.softic@parknow.ba", "+38762012345", 1, ["Admin", "User"]),
]
CUSTOMERS = [u[0] for u in USERS if "User" in u[7]]


def pw(salt_rng):
    salt = bytes(salt_rng.getrandbits(8) for _ in range(16))
    h = hashlib.pbkdf2_hmac("sha256", PASSWORD.encode(), salt, 100_000, 32)
    return base64.b64encode(h).decode(), base64.b64encode(salt).decode()


salt_rng = random.Random(4242)
USER_PW = {u[0]: pw(salt_rng) for u in USERS}
USER_CREATED = {u[0]: datetime(2026, 1, 10, 9, 0) + timedelta(days=11 * (u[0] - 1), hours=u[0]) for u in USERS}

# vehicles: id, user, type, plate, color, nickname, default
VEHICLES = []
COLORS = ["Bijela", "Crna", "Siva", "Plava", "Crvena", "Srebrna", "Zelena"]
LETTERS = "AEJKMOT"
vid = 1
for u in CUSTOMERS:
    n = 2 if u in (2, 4, 6, 12) else 1
    for k in range(n):
        vtype = 1
        if k == 1 and u == 6:
            vtype = 3
        if k == 1 and u == 12:
            vtype = 2
        plate = f"{rng.choice(LETTERS)}{rng.randint(10, 99)}-{rng.choice(LETTERS)}-{rng.randint(100, 999)}"
        nick = {1: "Moj auto", 2: "Službeni kombi", 3: "Motor"}[vtype] if k == 0 or vtype != 1 else "Drugi auto"
        VEHICLES.append((vid, u, vtype, plate, rng.choice(COLORS), nick, k == 0))
        vid += 1
DEFAULT_CAR = {v[1]: v[0] for v in VEHICLES if v[6]}

# ---------------------------------------------------------------- parkings
# id, city, name, address, lat, lon, kind, garage, spots, description
PARKINGS = [
    (1, 1, "Skenderija", "Terezija bb", 43.8547, 18.4107, "A", False, 40, "Otvoreni parking uz Dom mladih i Skenderiju, blizu Miljacke."),
    (2, 1, "Garaža BBI", "Trg djece Sarajeva 1", 43.8591, 18.4125, "P", True, 36, "Podzemna garaža u centru grada, direktan ulaz u tržni centar."),
    (3, 1, "Marijin Dvor", "Zmaja od Bosne 4", 43.8562, 18.4015, "A", False, 30, "Parking uz poslovne zgrade na Marijin Dvoru."),
    (4, 1, "Baščaršija", "Obala Kulina bana 20", 43.8597, 18.4310, "A", False, 24, "Najbliži parking starom gradu i Sebilju."),
    (5, 1, "Grbavica", "Zagrebačka 12", 43.8484, 18.3920, "B", False, 30, "Stambeno naselje, mirna lokacija sa dosta mjesta."),
    (6, 1, "Otoka", "Bulevar Meše Selimovića 85", 43.8495, 18.3560, "B", False, 28, "Parking uz glavnu saobraćajnicu i tramvajsku stanicu."),
    (7, 2, "Stari Most", "Rade Bitange 2", 43.3375, 17.8150, "A", False, 24, "Parking na nekoliko minuta hoda od Starog mosta."),
    (8, 2, "Garaža Rondo", "Kralja Petra Krešimira IV 5", 43.3460, 17.8020, "P", True, 32, "Natkrivena garaža kod Ronda, video nadzor 0-24."),
    (9, 2, "Bulevar", "Bulevar narodne revolucije 30", 43.3420, 17.8085, "B", False, 30, "Parking duž Bulevara, pogodan za cjelodnevno parkiranje."),
    (10, 2, "Stadion Bijeli Brijeg", "Bijeli Brijeg bb", 43.3500, 17.7990, "B", False, 40, "Veliki otvoreni parking uz stadion."),
    (11, 3, "Gospodska", "Gospodska ulica 8", 44.7735, 17.1910, "A", False, 26, "Parking u pješačkoj zoni centra Banje Luke."),
    (12, 3, "Kastel", "Kralja Petra I Karađorđevića 3", 44.7690, 17.1930, "A", False, 30, "Parking uz tvrđavu Kastel i obalu Vrbasa."),
    (13, 3, "Borik", "Bulevar vojvode Živojina Mišića 20", 44.7810, 17.2090, "B", False, 28, "Parking uz sportsku dvoranu Borik."),
    (14, 4, "Trg slobode", "Trg slobode 4", 44.5385, 18.6760, "A", False, 24, "Centralni parking Tuzle, blizu Panonskih jezera."),
    (15, 4, "Mejdan", "Mejdan bb", 44.5300, 18.6900, "B", False, 34, "Parking uz sportsko-rekreativni centar Mejdan."),
    (16, 5, "Kamberovića polje", "Kamberovića polje bb", 44.2020, 17.9070, "A", False, 30, "Parking u centru Zenice, uz šetalište."),
    (17, 6, "Centar Bihać", "Bosanska 10", 44.8160, 15.8700, "A", False, 24, "Parking u centru Bihaća, blizu Une."),
    (18, 7, "Platani", "Trg slobode 2", 42.7110, 18.3440, "A", False, 22, "Parking ispod platana u starom dijelu Trebinja."),
    (19, 8, "Distrikt centar", "Bulevar mira 1", 44.8720, 18.8100, "A", False, 26, "Parking u centru Brčkog, uz zgradu Vlade Distrikta."),
    (20, 1, "Aerodrom", "Kurta Schorka 36", 43.8247, 18.3315, "B", False, 40, "Parking za duži boravak uz Međunarodni aerodrom Sarajevo."),
]
PARKING = {p[0]: p for p in PARKINGS}
PARKING_ZONE = {p[0]: zone_id(p[1], p[6]) for p in PARKINGS}


def parking_base_rate(pid):
    return zone_rate(PARKING_ZONE[pid])


SPOT_COUNTS = [p[8] for p in PARKINGS]


def spot_label(i):
    return f"{chr(65 + i // 10)}{i % 10 + 1:02d}"


def spot_vehicle_type(i, count):
    # last two spots are for motorcycles, the one before for vans
    if i >= count - 2:
        return 3
    if i == count - 3:
        return 2
    return 1


SPOTS = []  # id, parking, label, type
sid = 1
for idx, cnt in enumerate(SPOT_COUNTS):
    for i in range(cnt):
        SPOTS.append((sid, idx + 1, spot_label(i), spot_vehicle_type(i, cnt)))
        sid += 1
SPOTS_BY = {}
for s in SPOTS:
    SPOTS_BY.setdefault((s[1], s[3]), []).append(s[0])

# tariffs: id, name, zone, parking, daytype, from(h), to(h), rate
VALID_FROM = datetime(2026, 1, 1)
TARIFFS = []
tid = 1
for z in ZONES:
    r = zone_rate(z[0])
    for name, day, f, t, factor in [("Jutarnja", 1, 6, 10, 0.8), ("Dnevna", 1, 10, 20, 1.0),
                                    ("Noćna", 1, 20, 6, 0.5), ("Vikend", 2, 0, 0, 0.7),
                                    ("Praznik", 3, 0, 0, 0.5)]:
        TARIFFS.append((tid, name, z[0], None, day, f, t, D(r * Decimal(str(factor)))))
        tid += 1
# parking-specific overrides
TARIFFS.append((tid, "Aerodrom radni dan", None, 20, 1, 0, 0, D(1.50))); tid += 1
TARIFFS.append((tid, "Aerodrom vikend", None, 20, 2, 0, 0, D(1.20))); tid += 1
TARIFFS.append((tid, "BBI večernja", None, 2, 1, 18, 23, D(2.50))); tid += 1

HOLIDAYS = {(1, 1), (1, 2), (3, 1), (5, 1), (5, 2), (11, 25)}


def in_range(h, f, t):
    if f == t:
        return True
    if f < t:
        return f <= h < t
    return h >= f or h < t


def tariff_for(pid, local_dt):
    day = 3 if (local_dt.month, local_dt.day) in HOLIDAYS else (2 if local_dt.weekday() >= 5 else 1)
    h = local_dt.hour
    cands = [t for t in TARIFFS if t[3] == pid and t[4] == day and in_range(h, t[5], t[6])]
    if not cands:
        cands = [t for t in TARIFFS if t[2] == PARKING_ZONE[pid] and t[4] == day and in_range(h, t[5], t[6])]
    if not cands:
        cands = [t for t in TARIFFS if t[2] == PARKING_ZONE[pid] and t[4] == 1 and in_range(h, t[5], t[6])]
    return cands[0]


def price(pid, start, end):
    """Mirrors ParkNow.Services.Pricing.PriceCalculator for whole-hour stays:
    walks real elapsed hours (UTC), picks the tariff by local time and caps every 24-hour block."""
    start_utc, end_utc = to_utc(start), to_utc(end)
    real_hours = int((end_utc - start_utc).total_seconds() // 3600)
    cap = PARKING_DAILY_MAX[pid]
    total = D(0)
    parts = {}
    caps = 0
    for block_start in range(0, real_hours, 24):
        block_total = D(0)
        block_parts = {}
        for k in range(block_start, min(block_start + 24, real_hours)):
            local = (start_utc + timedelta(hours=k)).astimezone(TZ).replace(tzinfo=None)
            t = tariff_for(pid, local)
            block_total += t[7]
            key = (t[1], t[7])
            block_parts[key] = block_parts.get(key, 0) + 1
        if cap is not None and block_total > cap:
            total += cap
            caps += 1
        else:
            total += block_total
            for key, h in block_parts.items():
                parts[key] = parts.get(key, 0) + h
    items = [f"{n} {h} h × {fmt_km(r)} KM" for (n, r), h in parts.items()]
    if caps:
        items.append(f"Dnevni maksimum × {caps} ({fmt_km(cap)} KM)")
    return D(total), ", ".join(items)


def fmt_km(value):
    return f"{D(value):,.2f}".replace(",", "X").replace(".", ",").replace("X", ".")


PARKING_DAILY_MAX = {p[0]: (D(parking_base_rate(p[0]) * 10) if p[0] != 20 else D(25)) for p in PARKINGS}

# ---------------------------------------------------------------- promo codes / subscriptions
PROMOS = [
    # id, code, desc, type, value, from, to, max, minAmount, active
    (1, "PARKNOW10", "10% popusta na sve rezervacije", 1, D(10), datetime(2026, 1, 1), datetime(2027, 12, 31, 23, 59), None, None, True),
    (2, "DOBRODOSLI5", "5 KM popusta za nove korisnike", 2, D(5), datetime(2026, 1, 1), datetime(2027, 12, 31, 23, 59), 500, D(8), True),
    (3, "LJETO20", "Ljetna akcija 20%", 1, D(20), datetime(2026, 6, 1), datetime(2026, 8, 31, 23, 59), 200, None, True),
    (4, "EVENT15", "15% popusta za rezervacije na događajima", 1, D(15), datetime(2026, 12, 1), datetime(2027, 6, 30, 23, 59), 300, None, True),
]

SUBSCRIPTIONS = [
    # id, user, plan, parking, zone, start, status
    (1, 2, 1, None, 1, datetime(2026, 11, 20, 9, 0), 2),     # mobile: monthly Sarajevo zone A, active
    (2, 5, 2, 8, None, datetime(2026, 3, 1, 8, 0), 2),       # yearly Garaža Rondo, active
    (3, 3, 1, None, 1, datetime(2026, 8, 1, 10, 0), 3),      # expired monthly
    (4, 9, 1, 14, None, datetime(2026, 11, 2, 12, 0), 2),    # Tuzla Trg slobode, active
]
PLAN = {p[0]: p for p in PLANS}
SUB_ROWS = []
for s in SUBSCRIPTIONS:
    plan = PLAN[s[2]]
    end = s[5] + timedelta(days=plan[2])
    SUB_ROWS.append(dict(id=s[0], user=s[1], plan=s[2], parking=s[3], zone=s[4], start=s[5], end=end,
                         status=s[6], price=plan[3], disc=plan[4], created=s[5] - timedelta(minutes=5)))


def subscription_for(user, pid, start):
    for s in SUB_ROWS:
        if s["user"] != user or not (s["start"] <= start < s["end"]):
            continue
        if s["parking"] == pid or (s["zone"] is not None and s["zone"] == PARKING_ZONE[pid]):
            return s
    return None


# ---------------------------------------------------------------- reservations
# popularity / quality per parking drives distribution and ratings
POPULARITY = {1: 10, 2: 9, 3: 7, 4: 9, 5: 4, 6: 4, 7: 8, 8: 7, 9: 5, 10: 4, 11: 6, 12: 5, 13: 3,
              14: 5, 15: 3, 16: 4, 17: 3, 18: 3, 19: 3, 20: 6}
QUALITY = {1: 4.3, 2: 4.7, 3: 3.9, 4: 4.0, 5: 3.6, 6: 3.4, 7: 4.4, 8: 4.6, 9: 3.7, 10: 3.2, 11: 4.2,
           12: 4.1, 13: 3.5, 14: 4.0, 15: 3.6, 16: 3.8, 17: 3.9, 18: 4.5, 19: 3.7, 20: 4.1}
HOME_PARKINGS = {c: [p[0] for p in PARKINGS if p[1] == c] for c in CITY_NAME}
USER_CITY = {u[0]: u[6] for u in USERS}

busy = {}  # spot -> list of (start, end)


def free_spot(pid, vtype, start, end):
    spots = SPOTS_BY.get((pid, vtype), [])
    order = spots[:]
    rng.shuffle(order)
    for s in order:
        if all(end <= a or start >= b for a, b in busy.get(s, [])):
            busy.setdefault(s, []).append((start, end))
            return s
    return None


RES = []
code_seen = set()
CODE_CHARS = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"


def new_code():
    while True:
        c = "PN-" + "".join(rng.choice(CODE_CHARS) for _ in range(6))
        if c not in code_seen:
            code_seen.add(c)
            return c


plan_counts = {2: 28, 3: 16, 4: 14, 5: 14, 6: 12, 7: 12, 8: 10, 9: 10, 10: 10, 11: 10, 12: 12}
FIRST_DAY = datetime(2026, 6, 1)
LAST_DAY = datetime(2026, 12, 5)
span_days = (LAST_DAY - FIRST_DAY).days

for user, count in plan_counts.items():
    vehicles = [v for v in VEHICLES if v[1] == user]
    for _ in range(count):
        # mostly home city, sometimes travel
        if rng.random() < 0.8:
            pool = HOME_PARKINGS[USER_CITY[user]]
        else:
            pool = [p[0] for p in PARKINGS]
        weights = [POPULARITY[p] for p in pool]
        for _attempt in range(20):
            pid = rng.choices(pool, weights)[0]
            day = FIRST_DAY + timedelta(days=rng.randint(0, span_days))
            hour = rng.choice([7, 8, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19])
            hours = rng.choice([1, 1, 2, 2, 2, 3, 3, 4, 5, 8]) if pid != 20 else rng.choice([4, 8, 24, 48])
            start = day.replace(hour=hour)
            end = start + timedelta(hours=hours)
            vehicle = rng.choice(vehicles) if rng.random() < 0.25 else next(v for v in vehicles if v[6])
            spot = free_spot(pid, vehicle[2], start, end)
            if spot:
                break
        else:
            continue
        RES.append(dict(user=user, pid=pid, spot=spot, vehicle=vehicle[0], start=start, end=end, hours=hours))

RES.sort(key=lambda r: (r["start"], r["user"]))

reservations, audits, payments, refunds = [], [], [], []
promo_used = {p[0]: 0 for p in PROMOS}
aid = pay_id = ref_id = 1
SYSTEM = None
for i, r in enumerate(RES, start=1):
    created = r["start"] - timedelta(days=rng.randint(0, 9), hours=rng.randint(1, 10), minutes=rng.choice([0, 12, 25, 37, 48]))
    if created >= r["start"]:
        created = r["start"] - timedelta(hours=2)
    base, summary = price(r["pid"], r["start"], r["end"])
    sub = subscription_for(r["user"], r["pid"], r["start"])
    sub_disc = D(base * sub["disc"] / 100) if sub else D(0)
    promo = None
    promo_disc = D(0)
    if not sub and rng.random() < 0.12:
        cands = [p for p in PROMOS if p[5] <= created <= p[6] and (p[8] is None or base - sub_disc >= p[8])]
        if cands:
            promo = rng.choice(cands)
            promo_disc = D((base - sub_disc) * promo[4] / 100) if promo[3] == 1 else min(promo[4], base - sub_disc - D(1))
            promo_used[promo[0]] += 1
    total = D(base - sub_disc - promo_disc)
    if total <= 0:
        total = D(1)

    roll = rng.random()
    deadline = created + timedelta(minutes=15)
    if roll < 0.80:
        outcome = "completed"
    elif roll < 0.88:
        outcome = "expired"            # never paid, auto-cancelled
    elif roll < 0.96:
        outcome = "refund_full"        # paid, cancelled >24h before start
    else:
        outcome = "refund_half"        # paid, cancelled 2-24h before start
    status = ST_COMPLETED if outcome == "completed" else ST_CANCELLED
    rid = i
    paid_at = created + timedelta(minutes=rng.randint(1, 9))

    a = lambda frm, to, who, at, reason: audits.append(dict(id=None, res=rid, frm=frm, to=to, who=who, at=at, reason=reason))
    a(None, ST_PENDING, r["user"], created, "Rezervacija kreirana")
    updated = None
    if outcome == "expired":
        if rng.random() < 0.4:
            payments.append(dict(id=pay_id, user=r["user"], purpose=1, res=rid, sub=None, amount=total, received=None,
                                 pi=f"pi_seed_{pay_id:06d}", ch=None, status=3,
                                 fail="Kartica je odbijena (card_declined).", created=created + timedelta(minutes=2), paid=None))
            pay_id += 1
        a(ST_PENDING, ST_CANCELLED, SYSTEM, deadline, "Isteklo vrijeme za plaćanje")
        updated = deadline
    else:
        pstatus = 2
        payments.append(dict(id=pay_id, user=r["user"], purpose=1, res=rid, sub=None, amount=total, received=total,
                             pi=f"pi_seed_{pay_id:06d}", ch=f"ch_seed_{pay_id:06d}", status=pstatus, fail=None,
                             created=created + timedelta(minutes=1), paid=paid_at))
        payment = payments[-1]
        pay_id += 1
        a(ST_PENDING, ST_CONFIRMED, SYSTEM, paid_at, "Plaćanje uspješno (Stripe webhook)")
        if outcome == "completed":
            a(ST_CONFIRMED, ST_COMPLETED, SYSTEM, r["end"], "Automatski završeno nakon isteka termina")
            updated = r["end"]
        else:
            if outcome == "refund_full":
                cancel_at = r["start"] - timedelta(hours=rng.randint(26, 60))
                pct = 100
            else:
                cancel_at = r["start"] - timedelta(hours=rng.randint(3, 20))
                pct = 50
            if cancel_at <= paid_at:
                cancel_at = paid_at + timedelta(minutes=30)
            amount = D(total * pct / 100)
            payment["status"] = 4 if pct == 100 else 5
            refunds.append(dict(id=ref_id, pay=payment["id"], res=rid, amount=amount, pct=pct, re=f"re_seed_{ref_id:06d}",
                                status=2, reason="Otkazano od strane korisnika", who=r["user"],
                                created=cancel_at, processed=cancel_at + timedelta(seconds=40)))
            ref_id += 1
            a(ST_CONFIRMED, ST_CANCELLED, r["user"], cancel_at,
              f"Korisnik otkazao rezervaciju, povrat {pct}%")
            updated = cancel_at
    reservations.append(dict(id=rid, code=new_code(), user=r["user"], spot=r["spot"], vehicle=r["vehicle"], status=status,
                             promo=promo[0] if promo else None, sub=sub["id"] if sub else None, start=r["start"],
                             end=r["end"], deadline=deadline, base=base, subd=sub_disc, promod=promo_disc, total=total,
                             summary=summary, created=created, updated=updated, pid=r["pid"], outcome=outcome))

audits.sort(key=lambda x: (x["at"], x["res"]))
for k, x in enumerate(audits, start=1):
    x["id"] = k

# subscription payments
for s in SUB_ROWS:
    payments.append(dict(id=pay_id, user=s["user"], purpose=2, res=None, sub=s["id"], amount=s["price"], received=s["price"],
                         pi=f"pi_seed_{pay_id:06d}", ch=f"ch_seed_{pay_id:06d}", status=2, fail=None,
                         created=s["created"], paid=s["start"]))
    pay_id += 1

# ---------------------------------------------------------------- reviews / favorites
COMMENTS = {
    5: ["Odlično, lako se nađe mjesto i sve je čisto.", "Sve preporuke, brzo i jednostavno.", "Najbolji parking u gradu.",
        "Super lokacija, osoblje ljubazno.", None],
    4: ["Dobra lokacija, malo uska mjesta.", "Sve u redu, cijena prihvatljiva.", "Solidno, rado ću ponovo.",
        "Dobro osvijetljeno i sigurno.", None],
    3: ["Prosječno, u špici gužva.", "Ok za kraći boravak.", "Moglo bi biti bolje obilježeno.", None],
    2: ["Teško se snaći, oznake izblijedjele.", "Preskupo za ono što nudi."],
    1: ["Rezervisano mjesto je bilo zauzeto."],
}
reviews = []
seen_pairs = set()
for r in reservations:
    if r["outcome"] != "completed" or (r["user"], r["pid"]) in seen_pairs:
        continue
    seen_pairs.add((r["user"], r["pid"]))
    if rng.random() > 0.65:
        continue
    q = QUALITY[r["pid"]] + rng.gauss(0, 0.7)
    rating = max(1, min(5, int(round(q))))
    created = r["end"] + timedelta(hours=rng.randint(1, 30))
    reviews.append(dict(id=len(reviews) + 1, user=r["user"], pid=r["pid"], res=r["id"], rating=rating,
                        comment=rng.choice(COMMENTS[rating]), created=created))

favorites = []
for u in CUSTOMERS:
    visited = sorted({r["pid"] for r in reservations if r["user"] == u}, key=lambda p: -POPULARITY[p])
    for p in visited[: (3 if u == 2 else rng.randint(1, 2))]:
        favorites.append(dict(id=len(favorites) + 1, user=u, pid=p, created=USER_CREATED[u] + timedelta(days=150 + p)))

# ---------------------------------------------------------------- events / announcements / notifications
EVENTS = [
    (1, "Koncert u Skenderiji", "Veliki zimski koncert u dvorani Skenderija. Dio parkinga rezervisan je za posjetioce koncerta po posebnoj cijeni.",
     datetime(2027, 2, 13, 18, 0), datetime(2027, 2, 13, 23, 30), 1, 10, D(4.00), False),
    (2, "Utakmica na Bijelom Brijegu", "Prvenstvena utakmica na stadionu Bijeli Brijeg. Parkiralište otvoreno tri sata prije početka.",
     datetime(2027, 3, 7, 14, 0), datetime(2027, 3, 7, 19, 0), 10, 15, D(3.00), False),
    (3, "Proljetni sajam Tuzla", "Sajam privrede i obrtništva na Mejdanu. Parking je zatvoren za javnost tokom postavke sajma.",
     datetime(2027, 4, 10, 7, 0), datetime(2027, 4, 11, 20, 0), 15, 20, None, True),
]
ANNOUNCEMENTS = [
    (1, "Dobro došli u PARKNOW BIH", "PARKNOW BIH vam omogućava da pronađete i rezervišete parking mjesto u gradovima širom Bosne i Hercegovine. Rezervacija se plaća karticom, a potvrdu dobijate odmah u aplikaciji i na e-mail.", None, datetime(2026, 11, 1, 9, 0)),
    (2, "Nova garaža u Mostaru", "Garaža Rondo je sada dostupna za rezervaciju. Natkrivena mjesta, video nadzor 0-24 i popust uz godišnju pretplatu.", 2, datetime(2026, 11, 15, 10, 0)),
    (3, "Zimski režim parkiranja", "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", None, datetime(2026, 12, 1, 8, 0)),
    (4, "Mjesečna pretplata u Sarajevu", "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", 1, datetime(2026, 12, 4, 12, 0)),
]

notifications = []


def note(user, title, body, ntype, res, at, read):
    notifications.append(dict(id=len(notifications) + 1, user=user, title=title, body=body, type=ntype, res=res,
                              at=at, read=read, read_at=(at + timedelta(minutes=rng.randint(5, 300))) if read else None))


PNAME = {p[0]: p[1] for p in PARKINGS}
recent = [r for r in reservations if r["start"] >= datetime(2026, 11, 1)]
for r in recent:
    pn = PARKING[r["pid"]][2]
    read = r["start"] < datetime(2026, 12, 1) or rng.random() < 0.4
    if r["outcome"] == "completed":
        note(r["user"], "Rezervacija potvrđena", f"Rezervacija {r['code']} na parkingu {pn} je plaćena i potvrđena.", 2, r["id"],
             r["created"] + timedelta(minutes=8), read)
        note(r["user"], "Rezervacija završena", f"Rezervacija {r['code']} je završena. Ocijenite parking {pn}.", 5, r["id"],
             r["end"], read and rng.random() < 0.7)
    elif r["outcome"] == "expired":
        note(r["user"], "Rezervacija istekla", f"Rezervacija {r['code']} je otkazana jer plaćanje nije završeno na vrijeme.", 4,
             r["id"], r["deadline"], read)
    else:
        ref = next(x for x in refunds if x["res"] == r["id"])
        note(r["user"], "Povrat novca", f"Za rezervaciju {r['code']} vraćeno je {str(ref['amount']).replace('.', ',')} KM ({ref['pct']}%).",
             8, r["id"], ref["processed"], read)
for s in SUB_ROWS:
    if s["status"] == 2:
        note(s["user"], "Pretplata aktivirana", f"Vaša pretplata „{PLAN[s['plan']][1]}” je aktivna do {s['end']:%d.%m.%Y}.", 9,
             None, s["start"] + timedelta(minutes=1), True)
for an in ANNOUNCEMENTS[2:]:
    for u in CUSTOMERS:
        if an[3] is None or USER_CITY[u] == an[3]:
            note(u, an[1], an[2][:180] + ("…" if len(an[2]) > 180 else ""), 10, None, an[4], u != 2 and rng.random() < 0.5)
notifications.sort(key=lambda n: (n["at"], n["user"]))
for k, n in enumerate(notifications, start=1):
    n["id"] = k

# ---------------------------------------------------------------- images
parking_images = []  # id, parking, file, cover
img_id = 1
for p in PARKINGS:
    city = CITY_NAME[p[1]]
    sub = f"{p[3]}, {city}"
    for k, night in enumerate([False, True]):
        r2 = random.Random(p[0] * 10 + k)
        img = im.garage(r2, p[2], sub, night) if p[7] else im.open_lot(r2, p[2], sub, night)
        fname = f"parking-{p[0]:02d}-{k + 1}.jpg"
        im.save(img, os.path.join(IMG_DIR, fname))
        parking_images.append((img_id, p[0], fname, k == 0))
        img_id += 1
EVENT_ART = {1: ((106, 27, 154), (233, 30, 99), "music"), 2: ((27, 94, 32), (102, 187, 106), "stadium"),
             3: ((230, 81, 0), (255, 183, 77), "fair")}
for e in EVENTS:
    pal = EVENT_ART[e[0]]
    img = im.poster(random.Random(100 + e[0]), e[1], f"{e[3]:%d.%m.%Y.} · {PARKING[e[5]][2]}", pal[:2], pal[2])
    im.save(img, os.path.join(IMG_DIR, f"event-{e[0]}.jpg"))
ANN_ART = {1: ((13, 71, 161), (66, 165, 245), "info"), 2: ((74, 20, 140), (149, 117, 205), "map"),
           3: ((38, 50, 56), (120, 144, 156), "snow"), 4: ((0, 96, 100), (77, 182, 172), "card")}
for an in ANNOUNCEMENTS:
    pal = ANN_ART[an[0]]
    img = im.poster(random.Random(200 + an[0]), an[1], f"Obavijest · {an[4]:%d.%m.%Y.}", pal[:2], pal[2])
    im.save(img, os.path.join(IMG_DIR, f"announcement-{an[0]}.jpg"))
AV_COLORS = [(21, 101, 192), (198, 40, 40), (46, 125, 50), (106, 27, 154), (0, 131, 143), (239, 108, 0)]
for u in USERS:
    initials = (u[1][0] + u[2][0]).upper()
    im.save(im.avatar(initials, AV_COLORS[u[0] % len(AV_COLORS)]), os.path.join(IMG_DIR, f"user-{u[0]:02d}.jpg"))

# ---------------------------------------------------------------- emit C#
HEADER = """// <auto-generated>
// Seed data for PARKNOW BIH. Generated by a deterministic script (fixed IDs and dates, anchor 2026-12-07).
// Edit tools/seed-generator/gen.py and re-run it instead of editing this file by hand.
// </auto-generated>
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

public partial class ParkNowDbContext
{
"""
FOOTER = "}\n"
DAY = {1: "DayType.Weekday", 2: "DayType.Weekend", 3: "DayType.Holiday"}
PSTATUS = {1: "PaymentStatus.Pending", 2: "PaymentStatus.Succeeded", 3: "PaymentStatus.Failed",
           4: "PaymentStatus.Refunded", 5: "PaymentStatus.PartiallyRefunded"}
NTYPE = {1: "ReservationCreated", 2: "ReservationConfirmed", 3: "ReservationCancelled", 4: "ReservationExpired",
         5: "ReservationCompleted", 6: "ReservationEndingSoon", 7: "PaymentFailed", 8: "RefundIssued",
         9: "SubscriptionActivated", 10: "Announcement"}
SSTATUS = {1: "SubscriptionStatus.PendingPayment", 2: "SubscriptionStatus.Active", 3: "SubscriptionStatus.Expired"}


def block(entity, rows):
    out = [f"        modelBuilder.Entity<{entity}>().HasData("]
    out.append(",\n".join(rows))
    out.append("        );\n")
    return "\n".join(out)


def obj(entity, fields):
    inner = ", ".join(f"{k} = {v}" for k, v in fields)
    return f"            new {entity} {{ {inner} }}"


# --- file 1: core + reference + users
f1 = [HEADER]
f1.append("""    /// <summary>Password of every seeded account (desktop/test, mobile/test, ...).</summary>
    public const string SeedPassword = "test";

    private static DateTime Utc(int year, int month, int day, int hour, int minute, int second = 0)
        => new(year, month, day, hour, minute, second, DateTimeKind.Utc);

    private static void SeedData(ModelBuilder modelBuilder)
    {
        SeedReferenceData(modelBuilder);
        SeedUsers(modelBuilder);
        SeedParkings(modelBuilder);
        SeedReservations(modelBuilder);
        SeedEngagement(modelBuilder);
    }

    private static void SeedReferenceData(ModelBuilder modelBuilder)
    {
""")
f1.append(block("City", [obj("City", [("Id", c[0]), ("Name", cs_str(c[1])), ("PostalCode", cs_str(c[2])), ("IsActive", "true")]) for c in CITIES]))
f1.append(block("Zone", [obj("Zone", [("Id", z[0]), ("Name", cs_str(z[1])), ("Description", cs_str(z[2])), ("CityId", z[3]), ("ColorHex", cs_str(z[4]))]) for z in ZONES]))
f1.append(block("VehicleType", [obj("VehicleType", [("Id", v[0]), ("Name", cs_str(v[1]))]) for v in VEHICLE_TYPES]))
f1.append(block("ReservationStatus", [obj("ReservationStatus", [("Id", s[0]), ("Code", f"ReservationStatusCode.{s[1]}"), ("Name", cs_str(s[2])), ("ColorHex", cs_str(s[3]))]) for s in STATUSES]))
f1.append(block("SubscriptionPlan", [obj("SubscriptionPlan", [("Id", p[0]), ("Name", cs_str(p[1])), ("DurationDays", p[2]), ("Price", cs_dec(p[3])), ("DiscountPercent", p[4]), ("IsActive", "true")]) for p in PLANS]))
f1.append(block("Role", [obj("Role", [("Id", 1), ("Name", '"Admin"'), ("Description", cs_str("Administrator sistema (desktop aplikacija)"))]),
                         obj("Role", [("Id", 2), ("Name", '"User"'), ("Description", cs_str("Korisnik mobilne aplikacije"))])]))
f1.append("    }\n\n    private static void SeedUsers(ModelBuilder modelBuilder)\n    {\n")
rows = []
for u in USERS:
    h, s = USER_PW[u[0]]
    rows.append(obj("User", [("Id", u[0]), ("FirstName", cs_str(u[1])), ("LastName", cs_str(u[2])), ("Email", cs_str(u[4])),
                             ("Username", cs_str(u[3])), ("PasswordHash", cs_str(h)), ("PasswordSalt", cs_str(s)),
                             ("PhoneNumber", cs_str(u[5])), ("ProfileImageMimeType", '"image/jpeg"'), ("CityId", u[6]),
                             ("IsActive", "true"), ("IsBlocked", "false"), ("CreatedAt", cs_dt(USER_CREATED[u[0]]))]))
f1.append(block("User", rows))
rows = []
urid = 1
for u in USERS:
    for role in u[7]:
        rows.append(obj("UserRole", [("Id", urid), ("UserId", u[0]), ("RoleId", 1 if role == "Admin" else 2), ("DateAssigned", cs_dt(USER_CREATED[u[0]]))]))
        urid += 1
f1.append(block("UserRole", rows))
f1.append(block("Vehicle", [obj("Vehicle", [("Id", v[0]), ("UserId", v[1]), ("VehicleTypeId", v[2]), ("LicensePlate", cs_str(v[3])),
                                            ("Color", cs_str(v[4])), ("Nickname", cs_str(v[5])), ("IsDefault", str(v[6]).lower()),
                                            ("IsActive", "true"), ("CreatedAt", cs_dt(USER_CREATED[v[1]] + timedelta(hours=1)))]) for v in VEHICLES]))
f1.append("    }\n")
f1.append(FOOTER)

# --- file 2: parkings, images, spots, tariffs
f2 = [HEADER]
f2.append("    /// <summary>Number of spots per seeded parking (index = ParkingId - 1).</summary>\n")
f2.append(f"    private static readonly int[] SeedSpotCounts = {{ {', '.join(map(str, SPOT_COUNTS))} }};\n\n")
f2.append("""    /// <summary>Spot label in rows of ten: A01..A10, B01..B10, ...</summary>
    private static string SeedSpotLabel(int index) => $"{(char)('A' + index / 10)}{index % 10 + 1:00}";

    /// <summary>Last two spots of each parking are for motorcycles, the one before them for vans.</summary>
    private static int SeedSpotVehicleType(int index, int count)
        => index >= count - 2 ? 3 : index == count - 3 ? 2 : 1;

    private static void SeedParkings(ModelBuilder modelBuilder)
    {
""")
rows = []
for p in PARKINGS:
    created = datetime(2026, 1, 5, 8, 0) + timedelta(days=p[0])
    of, ot = ((cs_time(6), cs_time(23)) if p[7] else ("null", "null"))
    rows.append(obj("Parking", [("Id", p[0]), ("Name", cs_str(p[2])), ("Address", cs_str(p[3])), ("Description", cs_str(p[9])),
                                ("Latitude", p[4]), ("Longitude", p[5]), ("CityId", p[1]), ("ZoneId", PARKING_ZONE[p[0]]),
                                ("BaseHourlyRate", cs_dec(parking_base_rate(p[0]))), ("DailyMaxPrice", cs_dec(PARKING_DAILY_MAX[p[0]])),
                                ("OpenFrom", of), ("OpenTo", ot), ("IsActive", "true"), ("CreatedAt", cs_dt(created))]))
f2.append(block("Parking", rows))
f2.append("        // Image bytes are loaded from embedded resources on first start (SeedImageLoader), keeping the migration small.\n")
f2.append(block("ParkingImage", [obj("ParkingImage", [("Id", x[0]), ("ParkingId", x[1]), ("MimeType", '"image/jpeg"'), ("IsCover", str(x[3]).lower()),
                                                      ("CreatedAt", cs_dt(datetime(2026, 1, 5, 8, 30) + timedelta(days=x[1])))]) for x in parking_images]))
f2.append("""        var spots = new List<ParkingSpot>();
        var spotId = 1;
        for (var parking = 0; parking < SeedSpotCounts.Length; parking++)
        {
            var count = SeedSpotCounts[parking];
            for (var i = 0; i < count; i++)
            {
                spots.Add(new ParkingSpot
                {
                    Id = spotId++,
                    ParkingId = parking + 1,
                    Label = SeedSpotLabel(i),
                    VehicleTypeId = SeedSpotVehicleType(i, count),
                    IsActive = true
                });
            }
        }
        modelBuilder.Entity<ParkingSpot>().HasData(spots);

""")
rows = []
for t in TARIFFS:
    rows.append(obj("Tariff", [("Id", t[0]), ("Name", cs_str(t[1])), ("ZoneId", t[2] if t[2] else "null"), ("ParkingId", t[3] if t[3] else "null"),
                               ("DayType", DAY[t[4]]), ("TimeFrom", cs_time(t[5])), ("TimeTo", cs_time(t[6])), ("HourlyRate", cs_dec(t[7])),
                               ("ValidFrom", cs_dt(VALID_FROM)), ("IsActive", "true")]))
f2.append("        // TimeFrom == TimeTo means the whole day; TimeFrom > TimeTo crosses midnight.\n")
f2.append(block("Tariff", rows))
f2.append("    }\n")
f2.append(FOOTER)

# --- file 3: reservations, audit, payments, refunds
f3 = [HEADER]
f3.append("    private static void SeedReservations(ModelBuilder modelBuilder)\n    {\n")
f3.append(block("PromoCode", [obj("PromoCode", [("Id", p[0]), ("Code", cs_str(p[1])), ("Description", cs_str(p[2])),
                                                ("DiscountType", "DiscountType.Percentage" if p[3] == 1 else "DiscountType.FixedAmount"),
                                                ("DiscountValue", cs_dec(p[4])), ("ValidFrom", cs_dt(p[5])), ("ValidTo", cs_dt(p[6])),
                                                ("MaxUses", p[7] if p[7] else "null"), ("UsedCount", promo_used[p[0]]),
                                                ("MinReservationAmount", cs_dec(p[8]) if p[8] else "null"), ("IsActive", "true")]) for p in PROMOS]))
f3.append(block("Subscription", [obj("Subscription", [("Id", s["id"]), ("UserId", s["user"]), ("SubscriptionPlanId", s["plan"]),
                                                      ("ParkingId", s["parking"] or "null"), ("ZoneId", s["zone"] or "null"),
                                                      ("StartDate", cs_dt(s["start"])), ("EndDate", cs_dt(s["end"])),
                                                      ("Status", SSTATUS[s["status"]]), ("PricePaid", cs_dec(s["price"])),
                                                      ("DiscountPercent", s["disc"]), ("CreatedAt", cs_dt(s["created"]))]) for s in SUB_ROWS]))
f3.append(block("Event", [obj("Event", [("Id", e[0]), ("Name", cs_str(e[1])), ("Description", cs_str(e[2])), ("ImageMimeType", '"image/jpeg"'),
                                        ("StartTime", cs_dt(e[3])), ("EndTime", cs_dt(e[4])), ("ParkingId", e[5]), ("ReservedSpotsCount", e[6]),
                                        ("SpecialHourlyRate", cs_dec(e[7]) if e[7] else "null"), ("IsClosed", str(e[8]).lower()),
                                        ("CreatedAt", cs_dt(datetime(2026, 11, 20, 10, 0) + timedelta(days=e[0])))]) for e in EVENTS]))
f3.append(block("Reservation", [obj("Reservation", [("Id", r["id"]), ("Code", cs_str(r["code"])), ("UserId", r["user"]), ("ParkingSpotId", r["spot"]),
                                                    ("VehicleId", r["vehicle"]), ("StatusId", r["status"]),
                                                    ("PromoCodeId", r["promo"] or "null"), ("SubscriptionId", r["sub"] or "null"),
                                                    ("StartTime", cs_dt(r["start"])), ("EndTime", cs_dt(r["end"])),
                                                    ("PaymentDeadline", cs_dt(r["deadline"])), ("BasePrice", cs_dec(r["base"])),
                                                    ("SubscriptionDiscount", cs_dec(r["subd"])), ("PromoDiscount", cs_dec(r["promod"])),
                                                    ("TotalPrice", cs_dec(r["total"])), ("AppliedTariffSummary", cs_str(r["summary"])),
                                                    ("CreatedAt", cs_dt(r["created"])), ("UpdatedAt", cs_dt(r["updated"]))]) for r in reservations]))
f3.append(block("ReservationAuditLog", [obj("ReservationAuditLog", [("Id", x["id"]), ("ReservationId", x["res"]), ("FromStatusId", x["frm"] or "null"),
                                                                    ("ToStatusId", x["to"]), ("ChangedByUserId", x["who"] or "null"),
                                                                    ("ChangedAt", cs_dt(x["at"])), ("Reason", cs_str(x["reason"]))]) for x in audits]))
f3.append(block("Payment", [obj("Payment", [("Id", p["id"]), ("UserId", p["user"]),
                                            ("Purpose", "PaymentPurpose.Reservation" if p["purpose"] == 1 else "PaymentPurpose.Subscription"),
                                            ("ReservationId", p["res"] or "null"), ("SubscriptionId", p["sub"] or "null"),
                                            ("Amount", cs_dec(p["amount"])), ("AmountReceived", cs_dec(p["received"]) if p["received"] is not None else "null"),
                                            ("Currency", '"bam"'), ("StripePaymentIntentId", cs_str(p["pi"])), ("StripeChargeId", cs_str(p["ch"])),
                                            ("Status", PSTATUS[p["status"]]), ("FailureMessage", cs_str(p["fail"])),
                                            ("CreatedAt", cs_dt(p["created"])), ("PaidAt", cs_dt(p["paid"]))]) for p in payments]))
f3.append(block("Refund", [obj("Refund", [("Id", x["id"]), ("PaymentId", x["pay"]), ("ReservationId", x["res"]), ("Amount", cs_dec(x["amount"])),
                                          ("Percent", x["pct"]), ("StripeRefundId", cs_str(x["re"])), ("Status", "RefundStatus.Succeeded"),
                                          ("Reason", cs_str(x["reason"])), ("RequestedByUserId", x["who"]),
                                          ("CreatedAt", cs_dt(x["created"])), ("ProcessedAt", cs_dt(x["processed"]))]) for x in refunds]))
f3.append("    }\n")
f3.append(FOOTER)

# --- file 4: reviews, favorites, announcements, notifications
f4 = [HEADER]
f4.append("    private static void SeedEngagement(ModelBuilder modelBuilder)\n    {\n")
f4.append(block("Review", [obj("Review", [("Id", x["id"]), ("UserId", x["user"]), ("ParkingId", x["pid"]), ("ReservationId", x["res"]),
                                          ("Rating", x["rating"]), ("Comment", cs_str(x["comment"])), ("CreatedAt", cs_dt(x["created"]))]) for x in reviews]))
f4.append(block("Favorite", [obj("Favorite", [("Id", x["id"]), ("UserId", x["user"]), ("ParkingId", x["pid"]), ("CreatedAt", cs_dt(x["created"]))]) for x in favorites]))
f4.append(block("Announcement", [obj("Announcement", [("Id", a[0]), ("Title", cs_str(a[1])), ("Content", cs_str(a[2])), ("ImageMimeType", '"image/jpeg"'),
                                                      ("CityId", a[3] or "null"), ("PublishedAt", cs_dt(a[4])), ("CreatedByUserId", 1)]) for a in ANNOUNCEMENTS]))
f4.append(block("Notification", [obj("Notification", [("Id", n["id"]), ("UserId", n["user"]), ("Title", cs_str(n["title"])), ("Body", cs_str(n["body"])),
                                                      ("Type", f"NotificationType.{NTYPE[n['type']]}"), ("IsRead", str(n["read"]).lower()),
                                                      ("ReservationId", n["res"] or "null"), ("CreatedAt", cs_dt(n["at"])), ("ReadAt", cs_dt(n["read_at"]))]) for n in notifications]))
f4.append("    }\n")
f4.append(FOOTER)

for name, content in [("ParkNowSeed.cs", f1), ("ParkNowSeed.Parkings.cs", f2), ("ParkNowSeed.Reservations.cs", f3), ("ParkNowSeed.Engagement.cs", f4)]:
    with open(os.path.join(DB_DIR, name), "w", encoding="utf-8") as fh:
        fh.write("".join(content).replace("\n\n    }\n", "\n    }\n"))

print(f"users={len(USERS)} vehicles={len(VEHICLES)} parkings={len(PARKINGS)} spots={len(SPOTS)} tariffs={len(TARIFFS)}")
print(f"reservations={len(reservations)} audits={len(audits)} payments={len(payments)} refunds={len(refunds)}")
print(f"reviews={len(reviews)} favorites={len(favorites)} notifications={len(notifications)} promoUsed={promo_used}")
from collections import Counter
print(Counter(r["outcome"] for r in reservations), Counter(r["user"] for r in reservations))
