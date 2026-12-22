# -*- coding: utf-8 -*-
"""
test_firmware_mantik.py - kol_pot.ino ve kol_as5600.ino mantiginin Python'a
birebir portu ve testleri. Dis kutuphane gerektirmez (yalnizca standart kutuphane).

Calistirma:  python test_firmware_mantik.py
Cikis kodu 0 = tum testler gecti.

Kapsam:
  1. Ileri kinematik (firmware formulu, AVR icin float32 benzetimi dahil) <-> sartname test vektorleri
  2. AS5600 sarma (wrap): sar180, hamdanAci, 4095->0 gecisi, sifir ofseti, ISARET=-1,
     sarma-duyarli IIR filtre, cok turlu (sarilmamis) aci takibi ve dTeta
  3. Kalibrasyon dairesel ortalamasi (0/4095 siniri)
  4. Buton durum makinesi (debounce, kisa/uzun basis, A->B->yeni A, millis tasmasi)
  5. Seri protokol satir formati
  6. Pot: oversampling toplami, EEPROM kaydi (0xFF koruma, saglama, AVR/ARM struct duzeni)
  7. Pin atamalari (sartname <-> .ino <-> BAGLANTI.md)
"""
import math
import os
import re
import struct
import sys

KOK = os.path.dirname(os.path.abspath(__file__))
PROJE = os.path.dirname(KOK)
POT_INO = os.path.join(KOK, "kol_pot", "kol_pot.ino")
AS_INO = os.path.join(KOK, "kol_as5600", "kol_as5600.ino")
BAGLANTI = os.path.join(KOK, "BAGLANTI.md")
SPEC = os.path.join(PROJE, "docs", "TASARIM_SPEC.md")

GECEN = 0
KALAN = []


def kontrol(ad, kosul, detay=""):
    global GECEN
    if kosul:
        GECEN += 1
    else:
        KALAN.append(ad + (" -> " + detay if detay else ""))
        print("  [HATA] " + ad + (" -> " + detay if detay else ""))


def oku(yol):
    with open(yol, "r", encoding="utf-8") as f:
        return f.read()


# ---------------------------------------------------------------------------
# 1. ILERI KINEMATIK
# ---------------------------------------------------------------------------
def f32(v):
    """float32 yuvarlama (AVR'de double == float)."""
    return struct.unpack("<f", struct.pack("<f", v))[0]


def ik_firmware(t, L=(200.0, 160.0, 140.0, 90.0), tek=False):
    """kol_pot.ino / kol_as5600.ino ileriKinematik() birebir portu.
    tek=True: her islem float32'ye yuvarlanir (ATmega328P)."""
    r_ = f32 if tek else (lambda v: v)
    L1, L2, L3, L4 = [r_(v) for v in L]
    D2R = r_(math.pi / 180.0)
    t1 = r_(r_(t[0]) * D2R)
    s2 = r_(r_(t[1]) * D2R)
    s23 = r_(r_(r_(t[1]) + r_(t[2])) * D2R)
    s234 = r_(r_(r_(r_(t[1]) + r_(t[2])) + r_(t[3])) * D2R)
    r = r_(r_(r_(L2 * r_(math.cos(s2))) + r_(L3 * r_(math.cos(s23)))) + r_(L4 * r_(math.cos(s234))))
    x = r_(r * r_(math.cos(t1)))
    y = r_(r * r_(math.sin(t1)))
    z = r_(r_(r_(L1 + r_(L2 * r_(math.sin(s2)))) + r_(L3 * r_(math.sin(s23)))) + r_(L4 * r_(math.sin(s234))))
    return x, y, z


TEST_VEKTOR = [
    ((0, 0, 0, 0), (390.000, 0.000, 200.000)),
    ((90, 0, 0, 0), (0.000, 390.000, 200.000)),
    ((0, 90, 0, 0), (0.000, 0.000, 590.000)),
    ((0, 45, -90, -45), (212.132, 0.000, 124.142)),
    ((30, 30, -60, -60), (225.000, 129.904, 120.000)),
]


def test_kinematik():
    print("1) Ileri kinematik")
    for t, bek in TEST_VEKTOR:
        for tek, etiket in ((False, "double/ESP32"), (True, "float32/AVR")):
            x, y, z = ik_firmware(t, tek=tek)
            for ad, v, b in (("x", x, bek[0]), ("y", y, bek[1]), ("z", z, bek[2])):
                kontrol("IK %s %s %s" % (etiket, t, ad), abs(v - b) <= 0.01,
                        "%.4f != %.3f" % (v, b))
    # Kaynak koddaki formulun sartnameyle ayni oldugunu metin uzerinden de dogrula
    for yol in (POT_INO, AS_INO):
        s = oku(yol)
        govde = s[s.index("void ileriKinematik"):]
        govde = govde[:govde.index("}") + 1]
        t2 = "o2" if yol == POT_INO else "p.t[1]"      # pot kolunda T2 dikte 0, hesapta +90
        kontrol(os.path.basename(yol) + " s23=t2+t3", "(%s + p.t[2]) * D2R" % t2 in govde)
        kontrol(os.path.basename(yol) + " s234=t2+t3+t4", "(%s + p.t[2] + p.t[3]) * D2R" % t2 in govde)
        kontrol(os.path.basename(yol) + " x=r*cos(t1)", "p.x = r * cos(t1)" in govde)
        kontrol(os.path.basename(yol) + " y=r*sin(t1)", "p.y = r * sin(t1)" in govde)
        kontrol(os.path.basename(yol) + " z formulu",
                "p.z = L1 + L2 * sin(s2) + L3 * sin(s23) + L4 * sin(s234)" in govde)
        kontrol(os.path.basename(yol) + " r formulu",
                "r = L2 * cos(s2) + L3 * cos(s23) + L4 * cos(s234)" in govde)
    # BAGLANTI.md ornek ciktisi tutarli mi? (A/B acilari -> xyz, R satiri)
    b = oku(BAGLANTI)
    satir = {m.group(1): [float(v) for v in m.group(2).split(",")]
             for m in re.finditer(r"^([JABR]),([-0-9.,]+)$", b, re.M)}
    for tip in ("A", "B"):
        v = satir[tip]
        x, y, z = ik_firmware(v[:4])
        kontrol("BAGLANTI ornek %s xyz" % tip,
                abs(x - v[4]) < 0.02 and abs(y - v[5]) < 0.02 and abs(z - v[6]) < 0.02,
                "IK=(%.2f,%.2f,%.2f) ornek=(%.2f,%.2f,%.2f)" % (x, y, z, v[4], v[5], v[6]))
    A, B, R = satir["A"], satir["B"], satir["R"]
    dx, dy, dz = B[4] - A[4], B[5] - A[5], B[6] - A[6]
    d = math.sqrt(dx * dx + dy * dy + dz * dz)
    bek = [dx, dy, dz, d] + [B[i] - A[i] for i in range(4)]
    kontrol("BAGLANTI ornek R satiri", all(abs(a - c) < 0.015 for a, c in zip(R, bek)),
            "%s != %s" % (R, ["%.2f" % v for v in bek]))


# ---------------------------------------------------------------------------
# 2. AS5600 SARMA / FILTRE / DTETA
# ---------------------------------------------------------------------------
KAZANC_AS = 360.0 / 4096.0


def sar180(a):
    a = math.fmod(a + 180.0, 360.0)      # C fmod ile ayni isaret davranisi
    if a < 0:
        a += 360.0
    return a - 180.0


def hamdan_aci(ham, ham_sifir, isaret=1):
    return sar180(isaret * (ham - ham_sifir) * KAZANC_AS)


class EksenFiltre:
    """kol_as5600.ino sensorleriGuncelle() tek eksen portu (duzeltilmis surum):
    aciSurekli: sarilmamis, filtrelenmis aci; aciFiltre = sar180(aciSurekli)."""
    ALFA = 0.5

    def __init__(self, ham_sifir, isaret=1):
        self.hs, self.isr = ham_sifir, isaret
        self.ilk = True
        self.surekli = 0.0
        self.filtre = 0.0

    def guncelle(self, ham):
        yeni = hamdan_aci(ham, self.hs, self.isr)
        if self.ilk:
            self.surekli = yeni
            self.ilk = False
        else:
            self.surekli += self.ALFA * sar180(yeni - self.surekli)
        self.filtre = sar180(self.surekli)


def eski_dteta(a, b):
    """Duzeltme oncesi: dt = sar180(B.t - A.t) (yalniz kisa yol)."""
    return sar180(b - a)


def aci_to_ham(aci, ham_sifir, isaret=1):
    return int(round(ham_sifir + isaret * aci / KAZANC_AS)) % 4096


def hareket(f, bas, son, adim=1.0):
    """Ekseni bas -> son arasinda (yol boyunca, 'son' sarilmamis) adim adim gotur."""
    n = int(abs(son - bas) / adim)
    for k in range(n + 1):
        f.guncelle(aci_to_ham(bas + (son - bas) * k / max(n, 1), f.hs, f.isr))
    for _ in range(40):                      # filtre otursun
        f.guncelle(aci_to_ham(son, f.hs, f.isr))


def test_sarma():
    print("2) AS5600 sarma / filtre / dTeta")
    # sar180 temel
    for a, b in ((0, 0), (180, -180), (-180, -180), (179.99, 179.99), (360, 0), (-360, 0),
                 (540, -180), (-190, 170), (190, -170), (725, 5)):
        kontrol("sar180(%s)" % a, abs(sar180(a) - b) < 1e-9, "%.6f != %s" % (sar180(a), b))
    kontrol("sar180 araligi [-180,180)", all(-180 <= sar180(x / 7.0) < 180 for x in range(-5000, 5000)))
    # 4095 -> 0 gecisi, sifir ofseti 0 civarinda
    kontrol("ham 4095, sifir 0 -> -0.088", abs(hamdan_aci(4095, 0) + KAZANC_AS) < 1e-9)
    kontrol("ham 0, sifir 4095 -> +0.088", abs(hamdan_aci(0, 4095) - KAZANC_AS) < 1e-9)
    kontrol("ham 5, sifir 4090 -> +0.879", abs(hamdan_aci(5, 4090) - 11 * KAZANC_AS) < 1e-9)
    kontrol("ham 4090, sifir 5 -> -0.879", abs(hamdan_aci(4090, 5) + 11 * KAZANC_AS) < 1e-9)
    kontrol("ISARET=-1 ham 5, sifir 4090", abs(hamdan_aci(5, 4090, -1) + 11 * KAZANC_AS) < 1e-9)
    kontrol("ham=sifir+2048 -> -180", abs(hamdan_aci(2048 + 100, 100) + 180) < 1e-9)
    kontrol("ham=sifir+1024 -> +90", abs(hamdan_aci(1024 + 3000 - 4096, 3000) - 90) < 1e-9)
    # Filtre: 4095->0 gecisinde sicrama yapmamali
    f = EksenFiltre(ham_sifir=4000)
    seri = [3990, 4010, 4050, 4090, 4095, 0, 3, 40, 90]
    onceki = None
    maks_sicrama = 0.0
    for h in seri:
        f.guncelle(h)
        if onceki is not None:
            maks_sicrama = max(maks_sicrama, abs(sar180(f.filtre - onceki)))
        onceki = f.filtre
    kontrol("filtre 4095->0 gecisinde sicramasiz", maks_sicrama < 5.0, "maks=%.3f" % maks_sicrama)
    for _ in range(60):
        f.guncelle(90)
    kontrol("filtre hedefe oturur (ham 90, sifir 4000)",
            abs(f.filtre - hamdan_aci(90, 4000)) < 0.01, "%.4f" % f.filtre)
    # Filtre: +-180 sinirinda (180 -> -180 gecisi)
    f = EksenFiltre(ham_sifir=0)
    hareket(f, 170.0, 190.0, 0.5)
    kontrol("filtre +-180 gecisi: sarili aci -170", abs(f.filtre + 170) < 0.1, "%.3f" % f.filtre)
    kontrol("filtre +-180 gecisi: surekli aci 190", abs(f.surekli - 190) < 0.1, "%.3f" % f.surekli)

    # dTeta: taban -100 -> +120 (on taraftan, 0 uzerinden) = gercek donus +220
    for hs, isr in ((0, 1), (4090, 1), (2047, -1), (7, -1)):
        f = EksenFiltre(ham_sifir=hs, isaret=isr)
        hareket(f, -100.0, -100.0)
        A_t, A_u = f.filtre, f.surekli
        hareket(f, -100.0, 120.0)
        B_t, B_u = f.filtre, f.surekli
        kontrol("dTeta -100->+120 (0 uzerinden) yeni=+220 [hs=%d,isr=%d]" % (hs, isr),
                abs((B_u - A_u) - 220.0) < 0.1, "%.3f" % (B_u - A_u))
        kontrol("eski yontem bu durumda yanlis (-140) [hs=%d]" % hs,
                abs(eski_dteta(A_t, B_t) - (-140.0)) < 0.1, "%.3f" % eski_dteta(A_t, B_t))
        # -100 -> +120 arkadan (180 uzerinden) = gercek donus -140
        f2 = EksenFiltre(ham_sifir=hs, isaret=isr)
        hareket(f2, -100.0, -100.0)
        A_u = f2.surekli
        hareket(f2, -100.0, -240.0)          # -240 == +120 (sarili)
        kontrol("dTeta -100->+120 (180 uzerinden) yeni=-140 [hs=%d]" % hs,
                abs((f2.surekli - A_u) + 140.0) < 0.1 and abs(f2.filtre - 120) < 0.1,
                "%.3f / %.3f" % (f2.surekli - A_u, f2.filtre))
        # kucuk hareket sifir ofseti civarinda: -2 -> +3
        f3 = EksenFiltre(ham_sifir=hs, isaret=isr)
        hareket(f3, -2.0, -2.0)
        A_u = f3.surekli
        hareket(f3, -2.0, 3.0, 0.2)
        kontrol("dTeta -2->+3 = +5 [hs=%d]" % hs, abs((f3.surekli - A_u) - 5.0) < 0.1,
                "%.3f" % (f3.surekli - A_u))
    # Kaynak kod gercekten duzeltilmis surumu kullaniyor mu?
    s = oku(AS_INO)
    kontrol("as5600: dt sarilmamis acidan", "dt[i] = pozB.u[i] - pozA.u[i]" in s)
    kontrol("as5600: aciSurekli IIR", "aciSurekli[i] += IIR_ALFA * sar180(yeni - aciSurekli[i])" in s)


# ---------------------------------------------------------------------------
# 3. KALIBRASYON DAIRESEL ORTALAMA
# ---------------------------------------------------------------------------
def ortalama_ham(ornekler):
    sx = sum(math.cos(h * 2 * math.pi / 4096) for h in ornekler)
    sy = sum(math.sin(h * 2 * math.pi / 4096) for h in ornekler)
    a = math.atan2(sy, sx)
    if a < 0:
        a += 2 * math.pi
    v = int(math.floor(a * 4096 / (2 * math.pi) + 0.5)) % 4096   # lround (a>=0)
    return v


def test_ortalama():
    print("3) Kalibrasyon dairesel ortalamasi")
    kontrol("ort [4094,4095,0,1] -> 0", ortalama_ham([4094, 4095, 0, 1]) in (0, 4095),
            str(ortalama_ham([4094, 4095, 0, 1])))
    kontrol("ort [4090..4095] -> 4093", ortalama_ham(range(4090, 4096)) in (4092, 4093))
    kontrol("ort [2000,2002] -> 2001", ortalama_ham([2000, 2002]) == 2001)
    kontrol("ort sonucu 0..4095", all(0 <= ortalama_ham([h, h]) <= 4095 for h in range(4096)))


# ---------------------------------------------------------------------------
# 4. BUTON DURUM MAKINESI
# ---------------------------------------------------------------------------
U32 = 0xFFFFFFFF
DEBOUNCE, UZUN = 30, 3000


class Buton:
    def __init__(self):
        self.kararli = False
        self.sonHam = False
        self.sonDegisim = 0
        self.basmaAni = 0
        self.uzunTetik = False


def buton_guncelle(b, ham, simdi):
    """butonGuncelle() portu; olay: 0 yok, 1 basildi, 2 birakildi."""
    if ham != b.sonHam:
        b.sonHam = ham
        b.sonDegisim = simdi
    if ((simdi - b.sonDegisim) & U32) >= DEBOUNCE and ham != b.kararli:
        b.kararli = ham
        if ham:
            b.basmaAni = simdi
            b.uzunTetik = False
            return 1
        return 2
    return 0


class Sistem:
    def __init__(self):
        self.k = Buton()
        self.s = Buton()
        self.aKayitli = False
        self.log = []

    def adim(self, simdi, k_ham, s_ham):
        if buton_guncelle(self.k, k_ham, simdi) == 1:
            if not self.aKayitli:
                self.aKayitli = True
                self.log.append("A")
            else:
                self.aKayitli = False
                self.log.append("B")
        olay = buton_guncelle(self.s, s_ham, simdi)
        if self.s.kararli and not self.s.uzunTetik and ((simdi - self.s.basmaAni) & U32) >= UZUN:
            self.s.uzunTetik = True
            self.aKayitli = False
            self.log.append("KALIB")
        if olay == 2 and not self.s.uzunTetik:
            self.aKayitli = False
            self.log.append("SIFIR")


def senaryo(baslangic, olaylar, son):
    """olaylar: [(t_ms, 'k'/'s', ham)], 1 ms adimli simulasyon."""
    s = Sistem()
    durum = {"k": False, "s": False}
    olay_i = 0
    olaylar = sorted(olaylar)
    for t in range(son):
        while olay_i < len(olaylar) and olaylar[olay_i][0] <= t:
            durum[olaylar[olay_i][1]] = olaylar[olay_i][2]
            olay_i += 1
        s.adim((baslangic + t) & U32, durum["k"], durum["s"])
    return s.log


def basis(t, tus, sure, sicrama=True):
    e = []
    if sicrama:   # 5 ms sicrama
        e += [(t, tus, True), (t + 2, tus, False), (t + 4, tus, True)]
    else:
        e += [(t, tus, True)]
    e += [(t + sure, tus, False)]
    if sicrama:
        e += [(t + sure + 2, tus, True), (t + sure + 4, tus, False)]
    return e


def test_buton():
    print("4) Buton durum makinesi")
    for bas, etiket in ((1000, "normal"), (U32 - 5000, "millis tasmasi")):
        log = senaryo(bas, basis(100, "k", 150) + basis(1000, "k", 150) + basis(2000, "k", 150), 3000)
        kontrol("KAYDET A->B->yeni A (%s)" % etiket, log == ["A", "B", "A"], str(log))
        log = senaryo(bas, basis(100, "s", 200), 1000)
        kontrol("SIFIRLA kisa basis (%s)" % etiket, log == ["SIFIR"], str(log))
        log = senaryo(bas, basis(100, "s", 3500), 5000)
        kontrol("SIFIRLA uzun basis tek KALIB, SIFIR yok (%s)" % etiket, log == ["KALIB"], str(log))
        log = senaryo(bas, basis(100, "s", 2900), 4000)
        kontrol("SIFIRLA 2.9 s -> yalniz SIFIR (%s)" % etiket, log == ["SIFIR"], str(log))
        log = senaryo(bas, basis(100, "s", 9000) + basis(10000, "s", 100), 11000)
        kontrol("uzun basis sonrasi kisa basis calisir (%s)" % etiket, log == ["KALIB", "SIFIR"], str(log))
        log = senaryo(bas, [(100, "k", True), (115, "k", False)], 500)
        kontrol("15 ms gurultu darbesi yok sayilir (%s)" % etiket, log == [], str(log))
        log = senaryo(bas, basis(100, "k", 150) + basis(400, "s", 100) + basis(800, "k", 150), 1200)
        kontrol("A, SIFIRLA, KAYDET -> yeni A (%s)" % etiket, log == ["A", "SIFIR", "A"], str(log))


# ---------------------------------------------------------------------------
# 5. SERI PROTOKOL
# ---------------------------------------------------------------------------
def arduino_print_float(v, basamak=2):
    """AVR Print::printFloat portu (yarim yuvarlama: + 0.5/10^n)."""
    out = ""
    if v < 0.0:
        out += "-"
        v = -v
    v += 0.5 / (10 ** basamak)
    tam = int(v)
    out += str(tam)
    kalan = v - tam
    if basamak > 0:
        out += "."
    for _ in range(basamak):
        kalan *= 10.0
        d = int(kalan)
        out += str(d)
        kalan -= d
    return out


def test_protokol():
    print("5) Seri protokol")
    sayi = r"-?\d+\.\d{2}"
    J_RE = re.compile(r"^[JAB](," + sayi + r"){7}$")
    R_RE = re.compile(r"^R(," + sayi + r"){8}$")
    # AS5600: printf
    p = (12.345, -0.004, -90.2, 179.999, 212.4, 0.44, 124.31)
    satir = "J," + ",".join("%.2f" % v for v in p)
    kontrol("ESP32 J satiri formati", J_RE.match(satir) is not None, satir)
    satir = "R," + ",".join("%.2f" % v for v in (1, 2, 3, 4, 5, 6, 7, 8))
    kontrol("ESP32 R satiri formati", R_RE.match(satir) is not None, satir)
    # AVR: Print(float,2)
    satir = "J" + "".join("," + arduino_print_float(v) for v in p)
    kontrol("AVR J satiri formati", J_RE.match(satir) is not None, satir)
    satir = "R" + "".join("," + arduino_print_float(v) for v in (1.005, -2, 3, 4, 5, 6, 7, -8.125))
    kontrol("AVR R satiri formati", R_RE.match(satir) is not None, satir)
    # Kaynak kod: alan sirasi
    pot = oku(POT_INO)
    kontrol("pot J/A/B alan sirasi t1..t4,x,y,z",
            re.search(r"for \(uint8_t i = 0; i < 4; i\+\+\) sayiYaz\(p\.t\[i\]\);\s*sayiYaz\(p\.x\);\s*"
                      r"sayiYaz\(p\.y\);\s*sayiYaz\(p\.z\);", pot) is not None)
    kontrol("pot R alan sirasi dx,dy,dz,d,dt1..4",
            re.search(r"Serial\.print\('R'\);\s*sayiYaz\(dx\); sayiYaz\(dy\); sayiYaz\(dz\); sayiYaz\(d\);\s*"
                      r"for \(uint8_t i = 0; i < 4; i\+\+\) sayiYaz\(dt\[i\]\);", pot) is not None)
    kontrol("pot 115200 baud", "Serial.begin(115200)" in pot)
    asx = oku(AS_INO)
    kontrol("as5600 J/A/B printf",
            '"%c,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f\\n",\n                tip, p.t[0], p.t[1], p.t[2], p.t[3], p.x, p.y, p.z' in asx)
    kontrol("as5600 R printf",
            '"R,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f\\n",\n                dx, dy, dz, d, dt[0], dt[1], dt[2], dt[3]' in asx)
    kontrol("as5600 115200 baud", "Serial.begin(115200)" in asx)
    # ASCII disi karakter seri ciktiya gidiyor mu? (yalnizca string sabitleri, yorumlar haric)
    for yol in (POT_INO, AS_INO):
        kod = re.sub(r"/\*.*?\*/", "", oku(yol), flags=re.S)
        kod = re.sub(r"//[^\n]*", "", kod)
        dizgiler = re.findall(r'"((?:[^"\\]|\\.)*)"', kod)
        asci_disi = [d for d in dizgiler if any(ord(c) > 127 for c in d)]
        kontrol(os.path.basename(yol) + " seri dizgiler ASCII", not asci_disi, str(asci_disi[:3]))


# ---------------------------------------------------------------------------
# 6. POT: OVERSAMPLING, EEPROM
# ---------------------------------------------------------------------------
def saglama_eski(bayt):
    s = 0xA5
    for b in bayt[:len(bayt) - 1]:          # sizeof(KalibKayit) - 1
        s ^= b
    return s


def saglama_yeni(bayt, ofs_saglama=20):
    s = 0xA5
    for b in bayt[:ofs_saglama]:            # offsetof(KalibKayit, saglama)
        s ^= b
    return s


def kayit_bayt(hs, saglama, avr, dolgu=b"\x00\x00\x00"):
    gov = struct.pack("<HBB4f", 0x5242, 1, 10 if avr else 14, *hs) + bytes([saglama])
    return gov if avr else gov + dolgu      # ARM: 4 bayt hizalama -> sizeof 24


def test_pot():
    print("6) Pot: oversampling ve EEPROM")
    kontrol("16x1023 uint32'ye sigar", 16 * 1023 < 2 ** 32)
    kontrol("16x16383 (R4 14 bit) uint32'ye sigar", 16 * 16383 < 2 ** 32)
    kontrol("16x16383 int16'ya SIGMAZDI (uint32 secimi dogru)", 16 * 16383 > 32767)
    # EEPROM ilk acilis 0xFF
    ff = bytes([0xFF] * 21)
    sihir = struct.unpack("<H", ff[:2])[0]
    kontrol("0xFF EEPROM -> sihir uyusmaz (gecersiz)", sihir != 0x5242)
    hs = (512.0, 498.25, 530.5, 511.0)
    # AVR (dolgu yok, sizeof 21): eski ve yeni ayni sonucu verir
    for avr, etiket in ((True, "AVR sizeof21"), (False, "ARM/R4 sizeof24")):
        for cop in (0x00, 0x37, 0xC4):       # kaydetmeden once yigindaki rastgele bayt
            # ESKI: kalibrasyonKaydet() k.saglama atanmadan saglama hesaplar; dolgu baytlari cop
            tmp = kayit_bayt(hs, cop, avr, bytes([cop, cop ^ 0x5A, 0x11]))
            sg = saglama_eski(tmp)
            yazilan = kayit_bayt(hs, sg, avr, bytes([cop, cop ^ 0x5A, 0x11]))
            eski_gecerli = saglama_eski(yazilan) == sg
            # YENI: memset 0 + offsetof(saglama)
            tmp = kayit_bayt(hs, 0, avr)
            sg = saglama_yeni(tmp)
            yazilan = kayit_bayt(hs, sg, avr)
            yeni_gecerli = saglama_yeni(yazilan) == yazilan[20]
            kontrol("EEPROM yeni saglama gecerli (%s, cop=0x%02X)" % (etiket, cop), yeni_gecerli)
            if avr:
                kontrol("EEPROM eski saglama AVR'de zaten gecerliydi (cop=0x%02X)" % cop, eski_gecerli)
            else:
                print("    bilgi: eski saglama %s cop=0x%02X -> %s" % (etiket, cop,
                      "gecerli" if eski_gecerli else "GECERSIZ (R4'te kalibrasyon hic yuklenmezdi)"))
    # Bozuk tek bayt yakalanir mi?
    tmp = bytearray(kayit_bayt(hs, 0, True))
    tmp[20] = saglama_yeni(tmp)
    tmp[7] ^= 0x01
    kontrol("EEPROM bozulma yakalanir", saglama_yeni(tmp) != tmp[20])
    pot = oku(POT_INO)
    kontrol("pot saglama offsetof kullanir", "offsetof(KalibKayit, saglama)" in pot)
    kontrol("pot kayit memset ile sifirlanir", "memset(&k, 0, sizeof(k))" in pot)
    kontrol("pot toplam uint32_t", "uint32_t toplam = 0;" in pot)
    kontrol("pot ilk okuma atilir", "(void)analogRead(pin);" in pot)
    kontrol("pot R4 #if dali (MINIMA/WIFI)",
            "defined(ARDUINO_UNOR4_MINIMA) || defined(ARDUINO_UNOR4_WIFI)" in pot
            and "analogReadResolution(14)" in pot)
    kontrol("pot adcBit kontrolu", "(k.adcBit == ADC_BIT)" in pot)
    asx = oku(AS_INO)
    kontrol("as5600 TCA 0x70", "TCA_ADRES      = 0x70" in asx)
    kontrol("as5600 AS5600 0x36", "AS5600_ADRES   = 0x36" in asx)
    kontrol("as5600 kanal 1<<ch", "(uint8_t)(1 << TCA_KANAL[eksen])" in asx)
    kontrol("as5600 kanal 0..3", "TCA_KANAL[4]   = {0, 1, 2, 3}" in asx)
    kontrol("as5600 RAW ANGLE 0x0C", "REG_RAW_ANGLE  = 0x0C" in asx)
    kontrol("as5600 STATUS 0x0B", "REG_STATUS     = 0x0B" in asx)
    kontrol("as5600 MD/ML/MH bitleri", "STATUS_MD      = 0x20" in asx and "STATUS_ML      = 0x10" in asx
            and "STATUS_MH      = 0x08" in asx)
    kontrol("as5600 12 bit birlestirme (b0&0x0F)<<8|b1", "((uint16_t)(b[0] & 0x0F) << 8) | b[1]" in asx)
    kontrol("as5600 tekrarli START", "Wire.endTransmission(false)" in asx)
    kontrol("as5600 Preferences robokol", asx.count('tercih.begin("robokol"') == 2)


# ---------------------------------------------------------------------------
# 7. PINLER
# ---------------------------------------------------------------------------
def test_pinler():
    print("7) Pin atamalari")
    spec = oku(SPEC)
    pot = oku(POT_INO)
    asx = oku(AS_INO)
    bag = oku(BAGLANTI)
    kontrol("spec pot A0..A3", "| A0, A1, A2, A3 |" in spec)
    kontrol("pot POT_PIN A0..A3", "POT_PIN[4]   = {A0, A1, A2, A3}" in pot)
    kontrol("spec KAYDET D2 / SIFIRLA D3", "| D2 (INPUT_PULLUP" in spec and "| D3 (INPUT_PULLUP) |" in spec)
    kontrol("pot KAYDET=2", re.search(r"PIN_KAYDET\s*=\s*2;", pot) is not None)
    kontrol("pot SIFIRLA=3", re.search(r"PIN_SIFIRLA\s*=\s*3;", pot) is not None)
    kontrol("spec ESP32 21/22/27/26", "GPIO21 / GPIO22" in spec and "GPIO27 (INPUT_PULLUP)" in spec
            and "GPIO26 (INPUT_PULLUP)" in spec)
    kontrol("as5600 SDA=21 SCL=22", re.search(r"PIN_SDA\s*=\s*21;", asx) and re.search(r"PIN_SCL\s*=\s*22;", asx))
    kontrol("as5600 KAYDET=27 SIFIRLA=26", re.search(r"PIN_KAYDET\s*=\s*27;", asx)
            and re.search(r"PIN_SIFIRLA\s*=\s*26;", asx))
    kontrol("as5600 Wire.begin(PIN_SDA, PIN_SCL)", "Wire.begin(PIN_SDA, PIN_SCL)" in asx)
    for eks, pin in (("taban", "A0"), ("omuz", "A1"), ("dirsek", "A2"), ("bilek", "A3")):
        kontrol("BAGLANTI %s -> %s" % (eks, pin), re.search(r"\| θ\d %s\s*\| GND \| \*\*%s\*\* \| 5V \|" % (eks, pin), bag))
    kontrol("BAGLANTI D2/D3", "| KAYDET (A, sonra B) | **D2** | GND" in bag and "| SIFIRLA / kalibrasyon | **D3** | GND" in bag)
    kontrol("BAGLANTI GPIO21/22", "| GPIO21 | SDA |" in bag and "| GPIO22 | SCL |" in bag)
    kontrol("BAGLANTI GPIO27/26", "| KAYDET | **GPIO27** | GND" in bag and "| SIFIRLA | **GPIO26** | GND" in bag)
    for k in range(4):
        kontrol("BAGLANTI TCA kanal %d -> SD%d/SC%d" % (k, k, k),
                re.search(r"\| %d \| SD%d \| SC%d \|" % (k, k, k), bag) is not None)
    for yol in (POT_INO, AS_INO):
        s = oku(yol)
        # Pot kolu uç pimi olmadan monte edildi: L4 = 80 (ölçülen). Tasarım değeri 90 (pimli).
        l4 = "80" if yol == POT_INO else "90"
        kontrol(os.path.basename(yol) + " L1..L4 = 200/160/140/" + l4,
                all(re.search(r"L%d = %s\.0f?;" % (i + 1, v), s) for i, v in enumerate(("200", "160", "140", l4))))


def test_lcd():
    """LCD 2004 (I2C) ekranı: bağlantı, zamanlama ve 20x4 yerleşimi (statik kontrol)."""
    print("8) LCD 2004 I2C ekrani")
    s = oku(POT_INO)
    kontrol("lcd: LiquidCrystal_I2C dahil", "#include <LiquidCrystal_I2C.h>" in s)
    kontrol("lcd: adres 0x27 ve 0x3F denenir", "{0x27, 0x3F}" in s and "Wire.endTransmission() == 0" in s)
    kontrol("lcd: setup icinde lcdBaslat()", re.search(r"void setup\(\)[\s\S]*?lcdBaslat\(\);[\s\S]*?\n}", s) is not None)
    kontrol("lcd: loop icinde lcdGuncelle()", re.search(r"void loop\(\)[\s\S]*?lcdGuncelle\(millis\(\)\);", s) is not None)
    kontrol("lcd: lcd.clear() yalniz baslangicta", s.count("->clear()") == 1)
    kontrol("lcd: yarim satir (10 karakter) yazimi", "memcmp(&lcdTampon[r][c], &lcdHedef[r][c], 10)" in s)
    kontrol("lcd: B sonucu ekrana aktarilir", "ekranMod   = EKRAN_SONUC;" in s and "sonAB = d;" in s)
    kontrol("lcd: Turkce karakter yok (HD44780)",
            not re.search(r'(metinKoy|mesajGoster)\([^)]*[çğıöşüÇĞİÖŞÜ]', s))
    # 20x4 yerleşim: her alan satıra sığmalı ve aynı ekranda alanlar üst üste binmemeli
    govde = s[s.index("void ekranIcerigiKur"):s.index("void lcdBaslat")]
    bloklar = re.split(r"\n\s*(?:case \w+:|default:)", govde)[1:]
    for bi, blok in enumerate(bloklar):
        alan = {}
        for r, c, metin in re.findall(r'metinKoy\((\d), (\d+), "([^"]*)"\)', blok):
            alan.setdefault(int(r), []).append((int(c), int(c) + len(metin), metin))
        for r, c, w in re.findall(r'sayiKoy\((\d), (\d+), [^,]+, (\d+), \d\)', blok):
            alan.setdefault(int(r), []).append((int(c), int(c) + int(w), "sayi"))
        for r, l in alan.items():
            kontrol("lcd ekran %d satir %d 20 karaktere sigar" % (bi, r), all(b <= 20 for _, b, _ in l),
                    str(l))
            l2 = sorted(l)
            ust = [l2[i][1] > l2[i + 1][0] for i in range(len(l2) - 1)]
            # ayni satirda if/else ile alternatif yazilan alanlar (durum satiri) haric
            if r == 3 and bi == 3:
                continue
            kontrol("lcd ekran %d satir %d alanlar cakismaz" % (bi, r), not any(ust), str(l2))
    # mesaj metinleri 20 karakteri gecmemeli
    for m in re.findall(r'mesajGoster\("([^"]*)", "([^"]*)"\)', s):
        kontrol("lcd mesaj <= 20: %s / %s" % m, len(m[0]) <= 20 and len(m[1]) <= 20)
    # sayı biçimi: dtostrf(v,7,1) Python karşılığıyla örnek canlı satır
    d = lambda v, w, p: ("%*.*f" % (w, p, v))
    satir0 = "T1" + d(-30, 7, 1) + " T2" + d(60, 7, 1)
    kontrol("lcd ornek satir 'T1  -30.0 T2   60.0'", satir0 == "T1  -30.0 T2   60.0", repr(satir0))


def test_kalib_komut():
    """Yazılımsal kalibrasyon komutları (sn=A, pn=A, kn=G, in=±1, v=1) ve EEPROM sürüm 2."""
    print("9) Yazilimsal kalibrasyon komutlari")
    s = oku(POT_INO)
    # firmware formülleri (Python karşılığı)
    aci = lambda ham, hs, g, isr: isr * (ham - hs) * g
    sifir = lambda ham, a, g, isr: ham - a / (isr * g)               # sifirAyarla
    def iki_nokta(a1, h1, a2, h2):                                    # noktaEkle
        egim = (h2 - h1) / (a2 - a1)
        return 1.0 / abs(egim), (1 if egim > 0 else -1), h2 - a2 * egim
    g0 = 300.0 / 1023.0
    for isr in (1, -1):
        hs = sifir(252.0, 0.0, g0, isr)
        kontrol("s1=0: o anki konum 0 olur (isaret %+d)" % isr, abs(aci(252.0, hs, g0, isr)) < 1e-9)
        hs = sifir(507.0, 90.0, g0, isr)
        kontrol("s2=90: o anki konum 90 olur (isaret %+d)" % isr, abs(aci(507.0, hs, g0, isr) - 90) < 1e-9)
    # gerçek pot: 280°, ters takılmış, sıfırı 600'de
    g_ger, isr_ger, hs_ger = 280.0 / 1023.0, -1, 600.0
    ham_of = lambda a: hs_ger + a / (isr_ger * g_ger)
    g, isr, hs = iki_nokta(0.0, ham_of(0.0), 90.0, ham_of(90.0))
    kontrol("p: kazanc bulunur", abs(g - g_ger) < 1e-9)
    kontrol("p: isaret bulunur", isr == isr_ger)
    kontrol("p: ham_sifir bulunur", abs(hs - hs_ger) < 1e-6)
    kontrol("p: -45 dogru okunur", abs(aci(ham_of(-45.0), hs, g, isr) + 45) < 1e-6)
    # statik kontroller
    kontrol("eeprom surum 3", "EEPROM_SURUM  = 3;" in s)
    # T2 kol dikken 0: hesapta +90, eski kaydın omuz sıfırı taşınır
    kontrol("omuz dikte 0", "#define OMUZ_DIK_ACI 90.0f" in s and "float o2   = p.t[1] + OMUZ_DIK_ACI;" in s
            and "float s2   = o2 * D2R;" in s)
    x, y, z = ik_firmware((0, 0 + 90, 0, 0), L=(200, 160, 140, 80))
    kontrol("dort aci 0 -> kol dik (0, 0, 580)", abs(x) < 1e-6 and abs(y) < 1e-6 and abs(z - 580) < 1e-6)
    for g, isr in ((0.26017, -1), (0.27, 1)):
        eski = 844.75 if isr < 0 else 200.0
        yeni = eski + 90.0 / (isr * g)
        kontrol("omuz sifiri tasima (isaret %+d)" % isr, all(abs((aci(h, eski, g, isr) - 90) - aci(h, yeni, g, isr)) < 1e-9
                                                           for h in (300, 495, 838)))
    kontrol("surum 2 kaydi bir kez tasinir", re.search(r"if \(k\.surum == 2\) \{\s*omuzSifiriniDikeTasi\(\);\s*kalibrasyonKaydet\(\);", s))
    kontrol("kayit kazanc/isaret alanlari", "float    kazanc[4];" in s and "int8_t   isaret[4];" in s)
    kontrol("surum 1 kaydi tasinir", "KalibKayitV1" in s and "(k1.surum == 1)" in s)
    kontrol("poz hesabi EEPROM degerlerini kullanir",
            "(float)isaret[i] * (hamFiltre[i] - hamSifir[i]) * kazanc[i]" in s)
    for k in ("case 's': sifirAyarla", "case 'p': noktaEkle", "case 'k':", "case 'i':"):
        kontrol("komut: " + k, k in s)
    kontrol("komut zaman asimi (satir sonu yoksa)", "KOMUT_ZAMAN_ASIMI_MS" in s)
    kontrol("doyma uyarisi loop icinde", re.search(r"void loop\(\)[\s\S]*?doymaUyarisi\(", s) is not None)
    kontrol("doymada sifir alinmaz", re.search(r"void sifirAyarla[\s\S]*?if \(doyma\[i\]\)", s) is not None)
    kontrol("kazanc makullugu", "kazancMakul(g)" in s)
    # sınırlar: 0.75x..1.20x varsayılan; ölçülen potlar (0.260-0.270) kabul, kayan kaplinin 0.422'si red
    gmin, gmaks = 0.75 * g0, 1.20 * g0
    kontrol("kazanc sinirlari kodda", "KAZANC_MIN (0.75f * VARSAYILAN_KAZANC)" in s
            and "KAZANC_MAKS (1.20f * VARSAYILAN_KAZANC)" in s)
    kontrol("olculen kazanclar kabul (0.26045..0.26942)",
            all(gmin <= g <= gmaks for g in (0.26045, 0.26473, 0.26942)))
    kontrol("kayan kaplin kazanci 0.42208 reddedilir", not (gmin <= 0.42208 <= gmaks))
    # AVR yerleşimi: 2+1+1+16+16+4 = 40 -> saglama ofseti 40
    kontrol("v2 kayit AVR boyutu 41", struct.calcsize("<HBB4f4f4bB") == 41)


if __name__ == "__main__":
    test_kalib_komut()
    test_kinematik()
    test_sarma()
    test_ortalama()
    test_buton()
    test_protokol()
    test_pot()
    test_pinler()
    test_lcd()
    print()
    print("Gecen kontrol: %d, basarisiz: %d" % (GECEN, len(KALAN)))
    if KALAN:
        for k in KALAN:
            print("  - " + k)
        sys.exit(1)
    print("TUM TESTLER GECTI")
