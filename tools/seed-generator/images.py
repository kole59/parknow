"""Generates illustrated seed images (parkings, events, announcements, avatars)."""
import os
import random
import sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter

FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
W, H = 960, 600


def font(size, bold=True):
    return ImageFont.truetype(FONT_BOLD if bold else FONT, size)


def gradient(img, top, bottom, y0=0, y1=None):
    d = ImageDraw.Draw(img)
    y1 = y1 or img.height
    for y in range(y0, y1):
        t = (y - y0) / max(1, (y1 - y0 - 1))
        c = tuple(int(top[i] + (bottom[i] - top[i]) * t) for i in range(3))
        d.line([(0, y), (img.width, y)], fill=c)


def skyline(d, rng, base_y, color, night):
    x = -20
    while x < W:
        bw = rng.randint(50, 120)
        bh = rng.randint(80, 230)
        d.rectangle([x, base_y - bh, x + bw, base_y], fill=color)
        if rng.random() < 0.3:  # minaret / tower
            tx = x + bw // 2
            d.rectangle([tx - 5, base_y - bh - 70, tx + 5, base_y - bh], fill=color)
            d.polygon([(tx - 8, base_y - bh - 70), (tx + 8, base_y - bh - 70), (tx, base_y - bh - 95)], fill=color)
        win = (255, 214, 102) if night else tuple(min(255, c + 35) for c in color)
        for wy in range(base_y - bh + 12, base_y - 15, 22):
            for wx in range(x + 8, x + bw - 12, 18):
                if rng.random() < (0.45 if night else 0.7):
                    d.rectangle([wx, wy, wx + 8, wy + 11], fill=win)
        x += bw + rng.randint(-10, 15)


def car(d, x, y, w, h, color, night):
    d.rounded_rectangle([x, y + h * 0.35, x + w, y + h], radius=int(h * 0.2), fill=color)
    d.rounded_rectangle([x + w * 0.18, y, x + w * 0.82, y + h * 0.55], radius=int(h * 0.2), fill=color)
    glass = (40, 60, 85) if night else (170, 210, 235)
    d.rounded_rectangle([x + w * 0.24, y + h * 0.08, x + w * 0.48, y + h * 0.42], radius=4, fill=glass)
    d.rounded_rectangle([x + w * 0.52, y + h * 0.08, x + w * 0.76, y + h * 0.42], radius=4, fill=glass)
    r = h * 0.2
    for cx in (x + w * 0.22, x + w * 0.78):
        d.ellipse([cx - r, y + h - r, cx + r, y + h + r], fill=(30, 30, 30))
        d.ellipse([cx - r * 0.45, y + h - r * 0.45, cx + r * 0.45, y + h + r * 0.45], fill=(150, 150, 150))
    if night:
        d.ellipse([x + w - 10, y + h * 0.5, x + w + 2, y + h * 0.65], fill=(255, 240, 180))


CAR_COLORS = [(198, 40, 40), (21, 101, 192), (240, 240, 240), (46, 125, 50), (55, 55, 60),
              (255, 160, 0), (120, 120, 130), (106, 27, 154), (0, 131, 143)]


def p_sign(d, x, y, s=90):
    d.rectangle([x + s // 2 - 5, y + s, x + s // 2 + 5, y + s + 120], fill=(90, 90, 90))
    d.rounded_rectangle([x, y, x + s, y + s], radius=14, fill=(21, 101, 192), outline=(255, 255, 255), width=5)
    f = font(int(s * 0.7))
    tw = d.textlength("P", font=f)
    d.text((x + (s - tw) / 2, y + s * 0.08), "P", font=f, fill=(255, 255, 255))


def caption(img, title, subtitle):
    overlay = Image.new("RGBA", img.size, (0, 0, 0, 0))
    od = ImageDraw.Draw(overlay)
    od.rectangle([0, H - 110, W, H], fill=(10, 25, 45, 190))
    img.paste(Image.alpha_composite(img.convert("RGBA"), overlay).convert("RGB"))
    d = ImageDraw.Draw(img)
    d.text((32, H - 98), title, font=font(40), fill=(255, 255, 255))
    d.text((34, H - 46), subtitle, font=font(24, False), fill=(200, 220, 240))
    brand = "PARKNOW BIH"
    f = font(20)
    d.text((W - d.textlength(brand, font=f) - 28, H - 40), brand, font=f, fill=(255, 193, 7))


def open_lot(rng, title, subtitle, night):
    img = Image.new("RGB", (W, H))
    if night:
        gradient(img, (12, 20, 48), (52, 48, 92), 0, 330)
    else:
        gradient(img, (100, 170, 230), (205, 230, 250), 0, 330)
    d = ImageDraw.Draw(img)
    if night:
        d.ellipse([780, 50, 840, 110], fill=(245, 245, 220))
        for _ in range(40):
            sx, sy = rng.randint(0, W), rng.randint(0, 220)
            d.point((sx, sy), fill=(255, 255, 255))
    else:
        d.ellipse([790, 40, 870, 120], fill=(255, 220, 90))
    d.polygon([(0, 330), (200, 230), (420, 310), (640, 220), (W, 320), (W, 330)],
              fill=(60, 90, 80) if night else (110, 150, 120))
    skyline(d, rng, 330, (35, 40, 65) if night else (120, 135, 160), night)
    gradient(img, (70, 72, 78) if not night else (40, 42, 48), (95, 98, 104) if not night else (55, 57, 63), 330, H)
    d = ImageDraw.Draw(img)
    # parking bays
    for row, (y, ch) in enumerate([(360, 70), (470, 85)]):
        d.line([(0, y + ch + 8), (W, y + ch + 8)], fill=(240, 240, 240), width=3)
        bay = 120 if row == 0 else 140
        for i, bx in enumerate(range(10, W, bay)):
            d.line([(bx, y - 4), (bx, y + ch + 8)], fill=(240, 240, 240), width=4)
            if rng.random() < 0.7:
                cw = bay - 26
                car(d, bx + 13, y, cw, ch - 5, rng.choice(CAR_COLORS), night)
    # lamp posts
    for lx in (220, 700):
        d.rectangle([lx, 200, lx + 6, 360], fill=(70, 70, 70))
        d.rectangle([lx - 25, 195, lx + 31, 205], fill=(70, 70, 70))
        if night:
            glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
            gd = ImageDraw.Draw(glow)
            gd.ellipse([lx - 70, 160, lx + 76, 300], fill=(255, 230, 150, 60))
            glow = glow.filter(ImageFilter.GaussianBlur(18))
            img.paste(Image.alpha_composite(img.convert("RGBA"), glow).convert("RGB"))
            d = ImageDraw.Draw(img)
    p_sign(d, 40, 190)
    caption(img, title, subtitle)
    return img


def garage(rng, title, subtitle, night):
    img = Image.new("RGB", (W, H))
    gradient(img, (20, 28, 60) if night else (120, 180, 235), (70, 80, 120) if night else (215, 235, 250))
    d = ImageDraw.Draw(img)
    skyline(d, rng, 420, (35, 40, 65) if night else (140, 150, 170), night)
    # garage facade
    gx0, gx1, top = 150, 830, 90
    d.rectangle([gx0, top, gx1, 470], fill=(180, 184, 190) if not night else (90, 94, 104))
    levels = 4
    lh = (470 - top - 20) // levels
    for lv in range(levels):
        y = top + 15 + lv * lh
        d.rectangle([gx0 + 15, y, gx1 - 15, y + lh - 22], fill=(60, 64, 72) if not night else (35, 38, 46))
        if night:
            d.rectangle([gx0 + 15, y, gx1 - 15, y + 6], fill=(255, 236, 170))
        x = gx0 + 30
        while x < gx1 - 120:
            if rng.random() < 0.75:
                car(d, x, y + lh - 70, 100, 44, rng.choice(CAR_COLORS), night)
            x += 120
        d.rectangle([gx0, y + lh - 22, gx1, y + lh - 8], fill=(200, 204, 210) if not night else (110, 114, 124))
    d.rectangle([0, 470, W, H], fill=(70, 72, 78))
    d.rectangle([420, 400, 560, 470], fill=(25, 25, 30))
    d.rectangle([410, 390, 570, 405], fill=(255, 193, 7))
    p_sign(d, 860, 230, 70)
    label = "GARAŽA"
    f = font(36)
    d.rounded_rectangle([gx0 + 20, top - 50, gx0 + 40 + d.textlength(label, font=f), top - 4], radius=8, fill=(21, 101, 192))
    d.text((gx0 + 30, top - 48), label, font=f, fill=(255, 255, 255))
    caption(img, title, subtitle)
    return img


def poster(rng, title, subtitle, palette, motif):
    img = Image.new("RGB", (W, H))
    gradient(img, palette[0], palette[1])
    d = ImageDraw.Draw(img)
    for _ in range(14):
        r = rng.randint(30, 140)
        x, y = rng.randint(-50, W), rng.randint(-50, H - 150)
        col = tuple(min(255, c + rng.randint(20, 60)) for c in palette[0])
        d.ellipse([x, y, x + r, y + r], outline=col, width=4)
    if motif == "music":
        for i in range(5):
            x = 560 + i * 70
            d.ellipse([x, 300 - i * 25, x + 40, 330 - i * 25], fill=(255, 255, 255))
            d.rectangle([x + 34, 160 - i * 25, x + 40, 315 - i * 25], fill=(255, 255, 255))
    elif motif == "stadium":
        d.ellipse([480, 160, 900, 400], outline=(255, 255, 255), width=8)
        d.rectangle([520, 240, 860, 320], outline=(255, 255, 255), width=4)
        d.line([(690, 240), (690, 320)], fill=(255, 255, 255), width=4)
        d.ellipse([665, 255, 715, 305], outline=(255, 255, 255), width=4)
    elif motif == "fair":
        for i in range(4):
            x = 470 + i * 110
            d.polygon([(x, 330), (x + 50, 230), (x + 100, 330)], fill=(255, 255, 255))
            d.rectangle([x + 10, 330, x + 90, 400], fill=(255, 236, 179))
    elif motif == "info":
        d.ellipse([620, 130, 860, 370], fill=(255, 255, 255))
        f = font(170)
        d.text((705, 150), "i", font=f, fill=palette[0])
    elif motif == "card":
        d.rounded_rectangle([560, 150, 880, 350], radius=20, fill=(255, 255, 255))
        d.rectangle([560, 195, 880, 235], fill=(40, 40, 40))
        d.rounded_rectangle([590, 270, 700, 310], radius=6, fill=(255, 193, 7))
    elif motif == "map":
        d.rounded_rectangle([560, 130, 880, 380], radius=16, fill=(236, 239, 241))
        for i in range(5):
            d.line([(560, 160 + i * 50), (880, 140 + i * 55)], fill=(176, 190, 197), width=6)
        d.ellipse([690, 190, 750, 250], fill=(211, 47, 47))
        d.polygon([(695, 235), (745, 235), (720, 290)], fill=(211, 47, 47))
        d.ellipse([708, 208, 732, 232], fill=(255, 255, 255))
    elif motif == "snow":
        for _ in range(60):
            x, y = rng.randint(0, W), rng.randint(0, H - 120)
            s = rng.randint(3, 9)
            d.ellipse([x, y, x + s, y + s], fill=(255, 255, 255))
        car(d, 560, 280, 280, 110, (198, 40, 40), False)
        d.rounded_rectangle([590, 262, 810, 285], radius=10, fill=(255, 255, 255))
    p_sign(d, 50, 60, 80)
    caption(img, title, subtitle)
    return img


def avatar(initials, color):
    s = 256
    img = Image.new("RGB", (s, s), color)
    d = ImageDraw.Draw(img)
    f = font(110)
    tw = d.textlength(initials, font=f)
    d.text(((s - tw) / 2, 58), initials, font=f, fill=(255, 255, 255))
    return img


def save(img, path, quality=82):
    img.save(path, "JPEG", quality=quality, optimize=True, progressive=True)


if __name__ == "__main__":
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
