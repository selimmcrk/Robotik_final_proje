# -*- coding: utf-8 -*-
"""
Kalibrasyon yardımcısı (Varyant P, kol_pot.ino).

Karta seri porttan 'r' gönderir, '# HAM' satırlarını toplar; ham ADC değerlerini
ortalar, canlı gösterir, eksen taraması yapar ve kayıtlardan kazanç/işaret hesaplar.
Adım adım kullanım: docs/KALIBRASYON_REHBERI.md

Modlar:
  python pc\\kalib_oku.py                                   # portları listeler
  python pc\\kalib_oku.py --port COM10 --canli              # ham değerler canlı (pot ortalama)
  python pc\\kalib_oku.py --port COM10 --tara 20            # 20 s min/max (doyma kontrolü)
  python pc\\kalib_oku.py --port COM10 --etiket "t2=0"     # ortalama al, kayda ekle
  python pc\\kalib_oku.py --hesapla                         # kayıtlardan KAZANC / ISARET hesapla
  python pc\\kalib_oku.py --port COM10 --komut z            # tek komut gönder (z = sıfır pozu)

Etiket biçimi: "t<eksen>=<açı>"; örnek "t2=0", "t3=-45". Açı, LCD'deki eklem
açısıdır (derece); kol dimdikken dördü de 0, Kol-1 öne yatayken t2=-90. Bir etikette birden çok eksen olabilir: "t2=0 t3=0 t4=0".
Kayıt dosyası varsayılan olarak pc/kalib_kayit.csv (git'e girmez); --kayit ile değişir.
"""
from __future__ import annotations

import argparse
import csv
import os
import re
import statistics
import sys
import time
from datetime import datetime

BURADA = os.path.dirname(os.path.abspath(__file__))
VARSAYILAN_KAYIT = os.path.join(BURADA, "kalib_kayit.csv")
ADLAR = ["t1 taban", "t2 omuz", "t3 dirsek", "t4 bilek"]
ADC_MAKS = 1023.0
VARSAYILAN_KAZANC = 300.0 / ADC_MAKS
# Eklem sınırları (derece), docs/TASARIM_SPEC.md; omuz dikten ölçülür
SINIRLAR = [(-140.0, 140.0), (-117.7, 117.7), (-117.7, 117.7), (-117.7, 117.7)]


# ---------------------------------------------------------------------------
# Seri port
# ---------------------------------------------------------------------------
def ac(port: str, baud: int):
    import serial
    try:
        s = serial.Serial(port, baud, timeout=0.2)
    except serial.SerialException as e:
        print(f"HATA: {port} açılamadı ({e}).")
        print("Arduino IDE Seri Monitörü ya da başka bir kalib_oku/izleyici penceresi portu tutuyor olabilir; kapatın.")
        sys.exit(2)
    time.sleep(2.2)          # Uno USB açılınca reset atar; açılış mesajlarını bekle
    s.reset_input_buffer()
    return s


def satirlar(s, sure: float):
    bitis = time.time() + sure
    while time.time() < bitis:
        b = s.readline()
        if b:
            yield b.decode("utf-8", "replace").strip()


def ham_satiri(ln: str):
    """'# HAM (ADC 10 bit),a,b,c,d' satırını listeye çevirir; başka satırsa None."""
    if ln.startswith("# HAM") and not ln.startswith("# HAM_SIFIR"):
        return [float(v) for v in ln.split(",")[1:5]]
    return None


# ---------------------------------------------------------------------------
# Kazanç hesabı (çevrim dışı, port gerekmez)
# ---------------------------------------------------------------------------
ETIKET_RE = re.compile(r"t([1-4])\s*=\s*([-+]?\d+(?:\.\d+)?)")


def dogru_uydur(xs, ys):
    """En küçük kareler: y = a + b*x. (a, b, en büyük artık) döndürür."""
    n = len(xs)
    mx, my = sum(xs) / n, sum(ys) / n
    sxx = sum((x - mx) ** 2 for x in xs)
    b = sum((x - mx) * (y - my) for x, y in zip(xs, ys)) / sxx
    a = my - b * mx
    artik = max(abs(y - (a + b * x)) for x, y in zip(xs, ys))
    return a, b, artik


def hesapla(kayit: str) -> int:
    if not os.path.exists(kayit):
        print(f"HATA: {kayit} yok. Önce --etiket ile ölçüm alın.")
        return 1
    noktalar = {i: [] for i in range(4)}          # eksen -> [(açı, ham)]
    with open(kayit, encoding="utf-8") as f:
        for satir in csv.DictReader(f):
            for m in ETIKET_RE.finditer(satir["etiket"]):
                i = int(m.group(1)) - 1
                noktalar[i].append((float(m.group(2)), float(satir[f"h{i + 1}"])))

    kazanc, isaret, kesisim = [None] * 4, [None] * 4, [None] * 4
    for i in range(4):
        p = noktalar[i]
        acilar = sorted({a for a, _ in p})
        print(f"\n{ADLAR[i]}: {len(p)} ölçüm, {len(acilar)} farklı açı {acilar}")
        if len(acilar) < 2:
            print("  -> en az 2 farklı açı gerekli; bu eksen atlandı (varsayılan kazanç kalır).")
            continue
        xs, ys = [a for a, _ in p], [h for _, h in p]
        a, b, artik = dogru_uydur(xs, ys)
        if abs(b) < 1e-6:
            print("  -> ham değer açıyla değişmiyor; pot/kaplin/kablo kontrol edilmeli.")
            continue
        kazanc[i], isaret[i], kesisim[i] = 1.0 / abs(b), (1 if b > 0 else -1), a
        print(f"  ham = {a:.1f} {'+' if b >= 0 else '-'} {abs(b):.4f} x açı")
        print(f"  KAZANÇ = {kazanc[i]:.5f} °/adım   (varsayılan {VARSAYILAN_KAZANC:.5f}; "
              f"potun elektriksel açısı ≈ {kazanc[i] * ADC_MAKS:.0f}°)")
        print(f"  İŞARET = {isaret[i]:+d}")
        print(f"  açı 0'daki ham (ham_sıfır tahmini) = {a:.1f}")
        print(f"  en büyük sapma = {artik:.1f} adım ≈ {artik * kazanc[i]:.2f}°  "
              f"({'iyi' if artik * kazanc[i] < 1.0 else 'YÜKSEK: o noktayı tekrar ölçün'})")
        uc_ham = [a + b * x for x in SINIRLAR[i]]
        if min(uc_ham) < 5 or max(uc_ham) > ADC_MAKS - 5:
            print(f"  UYARI: çalışma aralığının uçlarında ham ≈ {min(uc_ham):.0f} / {max(uc_ham):.0f}; "
                  "pot uca dayanıyor. Rehberdeki 'potu ortalama' adımını yapın.")

    def dizi(v, varsayilan, bicim):
        return ", ".join(bicim(x if x is not None else varsayilan) for x in v)

    print("\n--- firmware/kol_pot/kol_pot.ino içine yazılacak satırlar ---")
    print("const float KAZANC[4] = {" + dizi(kazanc, VARSAYILAN_KAZANC, lambda x: f"{x:.5f}f") + "};")
    print("const int8_t ISARET[4] = {" + dizi(isaret, 1, lambda x: f"{x:+d}") + "};")
    eksik = [ADLAR[i] for i in range(4) if kazanc[i] is None]
    if eksik:
        print("(Hesaplanamayan eksenlerde varsayılan değer bırakıldı: " + ", ".join(eksik) + ")")
    print("Kartı yeniden yükledikten sonra sıfır pozu kalibrasyonunu ('z') MUTLAKA tekrarlayın.")
    komutlar = []
    for i in range(4):
        if kazanc[i] is not None:
            komutlar += [f"k{i + 1}={kazanc[i]:.5f}", f"i{i + 1}={isaret[i]:+d}"]
    if komutlar:
        print("\n--- Firmware v1.6.0+: kodu yüklemeden seri komutla yazmak için (önerilen) ---")
        print(f'py -3 pc\\kalib_oku.py --port COM10 --komut "{" ".join(komutlar)}"')
        print("Ardından kol dikken: --komut \"s1=0 s2=0 s3=0 s4=0\"")
    return 0


# ---------------------------------------------------------------------------
def main() -> int:
    ap = argparse.ArgumentParser(description="Robot kol pot kalibrasyon yardımcısı")
    ap.add_argument("--port")
    ap.add_argument("--baud", type=int, default=115200)
    ap.add_argument("--n", type=int, default=15, help="ortalama için kaç kez 'r' gönderilecek")
    ap.add_argument("--etiket", default="", help='ör. "t2=0" ya da "t2=0 t3=0 t4=0"')
    ap.add_argument("--kayit", default=VARSAYILAN_KAYIT, help="ölçüm kayıt dosyası (CSV)")
    ap.add_argument("--komut", help="tek karakter komut gönder (ör. z, h) ve cevabı yaz")
    ap.add_argument("--tara", type=float, metavar="SANIYE",
                    help="bu süre boyunca ham değerlerin min/max'ını izle (eksen uçtan uca gezdirilirken)")
    ap.add_argument("--canli", action="store_true", help="ham değerleri canlı göster (pot ortalama)")
    ap.add_argument("--hesapla", action="store_true", help="kayıtlardan KAZANC/ISARET hesapla (port gerekmez)")
    ap.add_argument("--dinle", metavar="DOSYA",
                    help="portu açık tut, DOSYA'ya eklenen her satırı karta gönder (pN=A iki noktası için)")
    a = ap.parse_args()

    if a.hesapla:
        return hesapla(a.kayit)

    if not a.port:
        from serial.tools import list_ports
        portlar = list(list_ports.comports())
        if not portlar:
            print("Seri port bulunamadı. USB kablosunu ve CH340 sürücüsünü kontrol edin.")
        for p in portlar:
            print(p.device, "-", p.description)
        return 0

    s = ac(a.port, a.baud)
    try:
        if a.dinle:
            # Port tek oturumda açık kalır (Uno her port açılışında resetlenir ve pN=A'nın
            # RAM'deki 1. noktası silinir). Dosyaya eklenen her satır karta gönderilir.
            open(a.dinle, "a", encoding="utf-8").close()
            islenen = len(open(a.dinle, encoding="utf-8").read().splitlines())
            print(f"Dinleniyor: {a.dinle} (her yeni satır karta gönderilir; Ctrl+C ile çık)", flush=True)
            while True:
                satirlar_ = open(a.dinle, encoding="utf-8").read().splitlines()
                for k in satirlar_[islenen:]:
                    if k.strip():
                        print(f">> {k.strip()}", flush=True)
                        s.write((k.strip() + "\n").encode())
                islenen = len(satirlar_)
                for ln in satirlar(s, 0.3):
                    if "4 Eksenli" in ln:
                        print("!!! KART YENIDEN BASLADI: bekleyen pN=A 1. noktalari silindi, yeniden gonderin.",
                              flush=True)
                    if not ln.startswith("J,"):
                        print(ln, flush=True)

        if a.komut:
            s.write((a.komut.strip() + "\n").encode())
            for ln in satirlar(s, 1.5):
                if not ln.startswith("J,"):
                    print(ln)
            s.write(b"r")
            for ln in satirlar(s, 0.6):
                if ln.startswith(("# HAM", "# KAZANC", "# ISARET")):
                    print(ln)
            return 0

        if a.canli:
            print("Canlı ham değerler; parantez içi = pot ortasından (511.5) fark. Çıkmak için Ctrl+C.")
            try:
                while True:
                    s.write(b"r")
                    for ln in satirlar(s, 0.15):
                        h = ham_satiri(ln)
                        if h:
                            print("\r  " + "   ".join(
                                f"{ad} {v:6.1f} ({v - 511.5:+6.1f})"
                                for ad, v in zip(["T1", "T2", "T3", "T4"], h)), end="", flush=True)
            except KeyboardInterrupt:
                print()
            return 0

        if a.tara:
            veri = []
            bitis = time.time() + a.tara
            print(f"{a.tara:.0f} s boyunca izleniyor; ekseni yavaşça bir uçtan diğer uca götürün...")
            while time.time() < bitis:
                s.write(b"r")
                for ln in satirlar(s, 0.08):
                    h = ham_satiri(ln)
                    if h:
                        veri.append(h)
            if not veri:
                print("HATA: '# HAM' satırı gelmedi.")
                return 1
            print(f"Örnek: {len(veri)}   etiket: {a.etiket or '-'}")
            for i in range(4):
                k = [o[i] for o in veri]
                doy = sum(1 for x in k if x <= 3 or x >= ADC_MAKS - 3) / len(k) * 100
                print(f"  {ADLAR[i]:10s} min = {min(k):7.1f}  max = {max(k):7.1f}  "
                      f"aralık = {max(k) - min(k):6.1f} adım (~{(max(k) - min(k)) * VARSAYILAN_KAZANC:5.1f}°)  "
                      f"doymuş örnek = %{doy:.0f}")
            return 0

        ornek, son_j, ham_sifir, kazanc = [], None, None, None
        for _ in range(a.n):
            s.write(b"r")
            for ln in satirlar(s, 0.15):
                if ln.startswith("# HAM_SIFIR"):
                    ham_sifir = [float(v) for v in ln.split(",")[1:5]]
                elif ln.startswith("# KAZANC"):
                    kazanc = [float(v) for v in ln.split(",")[1:5]]
                elif ln.startswith("J,"):
                    son_j = ln
                else:
                    h = ham_satiri(ln)
                    if h:
                        ornek.append(h)
        if not ornek:
            print("HATA: '# HAM' satırı gelmedi. Port/baud ya da firmware'i kontrol edin.")
            return 1

        ort = [statistics.fmean(o[i] for o in ornek) for i in range(4)]
        std = [statistics.pstdev([o[i] for o in ornek]) for i in range(4)]
        print(f"Örnek: {len(ornek)}   etiket: {a.etiket or '-'}")
        for i in range(4):
            uyari = "  <- POT UCA DAYALI" if ort[i] <= 3 or ort[i] >= ADC_MAKS - 3 else ""
            print(f"  {ADLAR[i]:10s} ham = {ort[i]:8.2f}   std = {std[i]:5.2f}{uyari}")
        if ham_sifir:
            print("  ham_sifir :", ", ".join(f"{v:.2f}" for v in ham_sifir))
        if kazanc:
            print("  kazanc    :", ", ".join(f"{v:.5f}" for v in kazanc))
        if son_j:
            print("  son J     :", son_j)
        if max(std) > 1.0:
            print("  UYARI: std > 1 adım; kol ölçüm sırasında oynamış olabilir, bu ölçümü tekrarlayın.")

        yeni = not os.path.exists(a.kayit)
        with open(a.kayit, "a", newline="", encoding="utf-8") as f:
            w = csv.writer(f)
            if yeni:
                w.writerow(["zaman", "etiket", "h1", "h2", "h3", "h4", "s1", "s2", "s3", "s4"])
            w.writerow([datetime.now().isoformat(timespec="seconds"), a.etiket,
                        *[f"{v:.2f}" for v in ort], *[f"{v:.2f}" for v in std]])
        print(f"  -> {os.path.relpath(a.kayit)} dosyasına eklendi")
    finally:
        s.close()
    return 0


if __name__ == "__main__":
    sys.exit(main())
