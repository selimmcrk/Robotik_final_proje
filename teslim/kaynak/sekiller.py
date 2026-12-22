"""Teslim raporunun şekillerini üretir (teslim/kaynak/gorseller/).

Kullanım:  py -3 teslim/kaynak/sekiller.py
Gerekenler: matplotlib, Pillow, PyMuPDF
"""
import math
import os

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from matplotlib.patches import Arc, Circle, FancyArrowPatch, FancyBboxPatch, Rectangle
from PIL import Image

BURADA = os.path.dirname(os.path.abspath(__file__))
KOK = os.path.dirname(os.path.dirname(BURADA))
CIKTI = os.path.join(BURADA, "gorseller")
os.makedirs(CIKTI, exist_ok=True)

SIYAH, KIRMIZI, GRI, MAVI = "#1C1C1C", "#A81414", "#7A7A7A", "#1F4E8C"
plt.rcParams.update({"font.family": "Calibri", "font.size": 12, "mathtext.fontset": "cm"})


def kaydet(fig, ad):
    fig.savefig(os.path.join(CIKTI, ad), dpi=200, bbox_inches="tight", pad_inches=0.05, facecolor="white")
    plt.close(fig)


def yay(ax, m, r, a1, a2, renk, yazi, ry=None, **kw):
    """a1'den a2'ye açı yayı, ucunda ok; yazı yayın ortasında."""
    t = np.radians(np.linspace(a1, a2, 40))
    ax.plot(m[0] + r * np.cos(t), m[1] + r * np.sin(t), color=renk, lw=1.6)
    p, q = t[-4], t[-1]
    ax.annotate("", (m[0] + r * math.cos(q), m[1] + r * math.sin(q)), (m[0] + r * math.cos(p), m[1] + r * math.sin(p)),
                arrowprops=dict(arrowstyle="-|>", color=renk, lw=1.6, shrinkA=0, shrinkB=0))
    o = math.radians((a1 + a2) / 2)
    ry = ry or r + 20
    ax.text(m[0] + ry * math.cos(o), m[1] + ry * math.sin(o), yazi, color=renk, ha="center", va="center", fontsize=14, **kw)


def kinematik():
    fig, (a, b) = plt.subplots(1, 2, figsize=(10.4, 5.2), gridspec_kw={"width_ratios": [1.75, 1]})
    # --- yandan görünüş ---
    L1, L2, L3, L4 = 200, 160, 140, 80
    s2, s23, s234 = 62, -8, -62
    n = [(0, 0), (0, L1)]
    for L, s in ((L2, s2), (L3, s23), (L4, s234)):
        n.append((n[-1][0] + L * math.cos(math.radians(s)), n[-1][1] + L * math.sin(math.radians(s))))
    a.plot([-95, 330], [0, 0], color=SIYAH, lw=1.5)
    for x in range(-95, 330, 17):
        a.plot([x, x - 9], [0, -9], color=GRI, lw=0.8)
    a.plot([0, 0], [0, L1], color=SIYAH, lw=9, solid_capstyle="butt")
    for i in range(1, 4):
        a.plot(*zip(n[i], n[i + 1]), color=KIRMIZI, lw=8, solid_capstyle="round")
    for i in range(1, 4):
        a.add_patch(Circle(n[i], 8, fc="white", ec=SIYAH, lw=2, zorder=5))
    a.add_patch(Circle(n[4], 5, fc=SIYAH, zorder=5))
    # referans çizgileri
    a.plot([0, 130], [L1, L1], color=GRI, ls="--", lw=1)
    a.plot([0, 0], [L1, L1 + 105], color=GRI, ls="--", lw=1)
    d2 = (math.cos(math.radians(s2)), math.sin(math.radians(s2)))
    a.plot([n[2][0], n[2][0] + 95 * d2[0]], [n[2][1], n[2][1] + 95 * d2[1]], color=GRI, ls="--", lw=1)
    d3 = (math.cos(math.radians(s23)), math.sin(math.radians(s23)))
    a.plot([n[3][0], n[3][0] + 80 * d3[0]], [n[3][1], n[3][1] + 80 * d3[1]], color=GRI, ls="--", lw=1)
    yay(a, n[1], 70, 0, s2, MAVI, r"$\theta_2$", 88)
    yay(a, n[1], 88, 90, s2 + 1, KIRMIZI, r"$T_2$", 106)
    yay(a, n[2], 52, s2, s23, MAVI, r"$\theta_3$", 72)
    yay(a, n[3], 48, s23, s234, MAVI, r"$\theta_4$", 67)
    a.text(-17, 100, r"$L_1$", fontsize=15, ha="right")
    for i, ad, k, ox, oy in ((1, r"$L_2$", 0.8, 24, -10), (2, r"$L_3$", 0.45, 0, -24), (3, r"$L_4$", 0.5, -26, -8)):
        a.text(n[i][0] + k * (n[i + 1][0] - n[i][0]) + ox, n[i][1] + k * (n[i + 1][1] - n[i][1]) + oy, ad,
               fontsize=15, ha="center", va="center")
    for (x, y), t, ox, oy, ha in ((n[1], "omuz", -14, -4, "right"), (n[2], "dirsek", -12, 14, "right"),
                                  (n[3], "bilek", 6, 22, "center")):
        a.text(x + ox, y + oy, t, ha=ha, va="center", color=SIYAH)
    a.text(n[4][0] + 10, n[4][1] - 4, "uç $(r,\\ z)$", va="center")
    a.text(-60, 18, "taban", ha="center")
    a.text(330, -26, "masa", ha="right", color=GRI)
    a.set_title("Yandan görünüş (kol düzlemi)", fontsize=13, pad=4)
    a.set_xlim(-100, 345); a.set_ylim(-32, 445); a.set_aspect("equal"); a.axis("off")
    # --- üstten görünüş ---
    b.add_patch(Circle((0, 0), 34, fc=SIYAH))
    b.add_patch(Circle((0, 0), 20, fc=KIRMIZI))
    t1 = 38
    u = (230 * math.cos(math.radians(t1)), 230 * math.sin(math.radians(t1)))
    b.plot([0, u[0]], [0, u[1]], color=KIRMIZI, lw=8, solid_capstyle="round")
    b.add_patch(Circle(u, 5, fc=SIYAH, zorder=5))
    for uc, ad, off in (((270, 0), r"$x$ (ileri)", (0, -20)), ((0, 250), r"$y$", (-16, 0))):
        b.annotate("", uc, (0, 0), arrowprops=dict(arrowstyle="-|>", color=GRI, lw=1.4), zorder=0)
        b.text(uc[0] + off[0], uc[1] + off[1], ad, ha="center", va="center", fontsize=13)
    yay(b, (0, 0), 105, 0, t1, MAVI, r"$\theta_1$", 128)
    b.text(u[0] / 2 - 14, u[1] / 2 + 18, r"$r$", fontsize=15)
    b.text(u[0] + 4, u[1] + 18, "uç $(x,\\ y)$", ha="center")
    b.set_title("Üstten görünüş", fontsize=13, pad=4)
    b.set_xlim(-50, 290); b.set_ylim(-95, 285); b.set_aspect("equal"); b.axis("off")
    kaydet(fig, "sekil_kinematik.png")


def kutu(ax, x, y, w, h, baslik, alt, renk=SIYAH):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0,rounding_size=1.2", fc="white", ec=renk, lw=1.8))
    ax.text(x + w / 2, y + h - 3.4, baslik, ha="center", va="center", fontsize=13, fontweight="bold", color=renk)
    ax.text(x + w / 2, y + (h - 6) / 2, alt, ha="center", va="center", fontsize=11.5, color=SIYAH, linespacing=1.35)


def ok(ax, p, q, renk=SIYAH):
    ax.add_patch(FancyArrowPatch(p, q, arrowstyle="-|>", mutation_scale=16, lw=1.7, color=renk, shrinkA=0, shrinkB=0))


def akis():
    fig, ax = plt.subplots(figsize=(10.4, 4.3))
    kutu(ax, 0, 24, 21, 18, "4 potansiyometre", "taban, omuz,\ndirsek, bilek\n0–5 V")
    kutu(ax, 27, 24, 21, 18, "ADC okuma", "10 bit (0–1023)\n16 okumanın\nortalaması, süzme")
    kutu(ax, 54, 24, 21, 18, "Açı hesabı", "işaret × (ham − sıfır)\n× kazanç\n→ T1…T4", KIRMIZI)
    kutu(ax, 81, 24, 21, 18, "İleri kinematik", "açılar + L1…L4\n→ uç (x, y, z)", KIRMIZI)
    kutu(ax, 0, 0, 21, 15, "Düğmeler", "KAYDET: A, sonra B\nSIFIRLA: 3 s basılı")
    kutu(ax, 54, 0, 21, 15, "EEPROM", "sıfır, kazanç, işaret\n(kalıcı bellek)")
    kutu(ax, 81, 0, 21, 15, "Sonuç", "LCD ekran ve USB\n|AB|, Δx, Δy, Δz, ΔT", MAVI)
    for x in (21, 48, 75):
        ok(ax, (x + 0.4, 33), (x + 5.6, 33))
    ok(ax, (91.5, 23.6), (91.5, 15.4))
    ok(ax, (64.5, 15.4), (64.5, 23.6))
    ok(ax, (21.4, 9.5), (53.6, 9.5))
    ax.text(37.5, 11.4, "SIFIRLA: yeni sıfır değerleri", ha="center", fontsize=11, color=GRI)
    ax.plot([10.5, 10.5, 91.5], [-0.4, -5, -5], color=SIYAH, lw=1.7)
    ok(ax, (91.5, -5), (91.5, -0.4))
    ax.text(51, -3.2, "KAYDET: A ve B noktaları", ha="center", fontsize=11, color=GRI)
    ax.set_xlim(-1, 103); ax.set_ylim(-7, 43); ax.axis("off")
    kaydet(fig, "sekil_veri_akisi.png")


def uc_isaret():
    fig, ax = plt.subplots(figsize=(6.2, 4.5))
    r, a = 240, 76
    P = {"SOL": a, "ÖN": 0, "SAĞ": -a}
    kon = lambda d: (r * math.sin(math.radians(-d)), r * math.cos(math.radians(d)))
    t = np.radians(np.linspace(-95, 95, 100))
    ax.plot(r * np.sin(t), r * np.cos(t), color=GRI, ls="--", lw=1)
    ax.add_patch(Circle((0, 0), 20, fc=SIYAH))
    for ad, d in P.items():
        x, y = kon(d)
        ax.plot([0, x], [0, y], color=KIRMIZI, lw=2)
        ax.add_patch(Circle((x, y), 6, fc=MAVI, zorder=5))
        ax.text(x * 1.13, y * 1.08 + (4 if ad == "ÖN" else 0), ad, ha="center", va="center", fontweight="bold")
    S, O, G = kon(a), kon(0), kon(-a)
    for p, q, yz, off in ((S, O, "295 mm", (18, -22)), (O, G, "295 mm", (-18, -22)), (S, G, "465 mm", (0, 11))):
        ax.plot([p[0], q[0]], [p[1], q[1]], color=MAVI, lw=1.6)
        ax.text((p[0] + q[0]) / 2 + off[0], (p[1] + q[1]) / 2 + off[1], yz, ha="center", va="center", color=MAVI,
                bbox=dict(fc="white", ec="none", pad=1), zorder=6)
    for d1, d2, yz, x in ((90, 90 + a, "76,0°", -36), (90 - a, 90, "76,0°", 36)):
        ax.add_patch(Arc((0, 0), 84, 84, theta1=d1, theta2=d2, color=KIRMIZI, lw=1.6))
        ax.text(x, 98, yz, ha="center", color=KIRMIZI, bbox=dict(fc="white", ec="none", pad=0.8))
    ax.text(0, -36, "taban ekseni", ha="center")
    ax.set_xlim(-290, 290); ax.set_ylim(-48, 275); ax.set_aspect("equal"); ax.axis("off")
    kaydet(fig, "sekil_uc_isaret.png")


def kirp():
    """Montaj görsellerinin boş kenarlarını keser."""
    for ad, k in (("gorsel_Pot_izometrik.png", (570, 180, 1110, 740)), ("gorsel_Pot_on.png", (500, 60, 1190, 850)),
                  ("gorsel_Kutu_Uno_izometrik.png", (340, 70, 1310, 846)), ("gorsel_Kutu_Uno_ust.png", (330, 70, 1350, 830)),
                  ("gorsel_Kutu_kapak_acik.png", (490, 60, 1190, 846))):
        Image.open(os.path.join(KOK, "cad", "montaj", ad)).convert("RGB").crop(k).save(
            os.path.join(CIKTI, ad.replace("gorsel_", "kesit_")))


def ders_cizimi():
    """Ders notundaki çizim; baskıda okunsun diye siyah zemin beyaza çevrilir (renk tonu korunur)."""
    import pymupdf
    s = pymupdf.open(os.path.join(KOK, "docs", "ders", "RobotikDersteYazılanlar.pdf"))[0]
    p = s.get_pixmap(dpi=200)
    im = Image.frombytes("RGB", (p.width, p.height), p.samples)
    w, h = im.size
    im = im.crop((0, int(h * 0.027), w, int(h * 0.475)))
    x = np.asarray(im).astype(float) / 255
    mx, mn = x.max(2, keepdims=True), x.min(2, keepdims=True)
    y = x + (1 - mx - mn)                      # HLS: L -> 1-L, ton ve kroma aynı
    y = np.where((mx < 0.5) & (mx - mn < 0.12), 1.0, y)   # kareli zemin çizgilerini sil
    Image.fromarray((np.clip(y, 0, 1) * 255).astype("uint8")).save(os.path.join(CIKTI, "ders_cizimi.png"))


if __name__ == "__main__":
    for f in (kinematik, akis, uc_isaret, kirp, ders_cizimi):
        f()
        print("tamam:", f.__name__)
