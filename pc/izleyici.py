# -*- coding: utf-8 -*-
"""
Robot kol seri port izleyicisi (konsol aracı).

Şartname Bölüm 5 protokolünü okur (115200 baud, satır tabanlı, virgülle ayrılmış):
  J,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               canlı (~20 Hz)  -> tek satırda güncellenir (\\r)
  A,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               A kaydedildi    -> tabloya yazılır
  B,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               B kaydedildi    -> tabloya yazılır
  R,<dx>,<dy>,<dz>,<dist>,<dt1>,<dt2>,<dt3>,<dt4>  sonuç           -> tabloya + CSV'ye yazılır
  # ...                                            açıklama/log    -> olduğu gibi gösterilir

Kullanım örnekleri:
  python izleyici.py                      # port verilmezse mevcut portları listeler ve çıkar
  python izleyici.py --port COM5
  python izleyici.py --port COM5 --baud 115200 --csv olcumler.csv
  python izleyici.py --simule --sure 10   # seri port olmadan sahte veriyle 10 s test

Çıkmak için Ctrl+C.
"""

from __future__ import annotations

import argparse
import csv
import math
import os
import random
import sys
import time
from datetime import datetime
from typing import Iterator, Optional

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kinematik as k  # noqa: E402

BURADA = os.path.dirname(os.path.abspath(__file__))
CANLI_GENISLIK = 100
DOGRULAMA_TOL = 0.05  # mm: firmware'in R mesafesi ile A/B koordinatlarından hesaplanan arasındaki izin

CSV_BASLIK = [
    "zaman", "olcum_no", "kaynak",
    "A_t1", "A_t2", "A_t3", "A_t4", "A_x", "A_y", "A_z",
    "B_t1", "B_t2", "B_t3", "B_t4", "B_x", "B_y", "B_z",
    "dx", "dy", "dz", "mesafe", "dt1", "dt2", "dt3", "dt4",
    "pc_mesafe", "fark_mm",
]


# ---------------------------------------------------------------------------
# Satır kaynakları
# ---------------------------------------------------------------------------
def portlari_listele() -> list:
    try:
        from serial.tools import list_ports
    except ImportError:
        print("HATA: pyserial yüklü değil.")
        return []
    portlar = sorted(list_ports.comports(), key=lambda p: p.device)
    if not portlar:
        print("Hiç seri port bulunamadı. Arduino/ESP32 USB kablosunu ve sürücüsünü (CH340/CP210x) kontrol edin.")
    else:
        print("Mevcut seri portlar:")
        for p in portlar:
            print(f"  {p.device:<8} {p.description}")
        print("Örnek: python izleyici.py --port " + portlar[0].device)
    return portlar


def seri_satirlar(port: str, baud: int) -> Iterator[Optional[str]]:
    """Seri porttan satır üretir. Zaman aşımında None verir (döngü durma koşulunu kontrol edebilsin)."""
    import serial
    with serial.Serial(port, baud, timeout=0.2) as s:
        time.sleep(0.1)
        s.reset_input_buffer()
        while True:
            ham = s.readline()
            if not ham:
                yield None
                continue
            yield ham.decode("ascii", errors="replace").strip()


def simule_satirlar(tohum: int = 1) -> Iterator[Optional[str]]:
    """
    Sahte cihaz: kolu rastgele A pozundan B pozuna yumuşakça götürür, ~20 Hz J satırı,
    A ve B anında kayıt satırları, ardından R satırı üretir. Arada bir '#' log satırı
    ve test amaçlı bozuk bir satır gönderir.
    """
    rnd = random.Random(tohum)
    sinir = k.EKLEM_SINIRLARI

    def rastgele_poz():
        # makul, masa üstüne yakın pozlar
        return [rnd.uniform(-90, 90), rnd.uniform(0, 60), rnd.uniform(-90, 0), rnd.uniform(-60, 0)]

    def satir(etiket, t):
        x, y, z = k.ileri_kinematik(*t)
        return f"{etiket}," + ",".join(f"{v:.2f}" for v in t) + "," + ",".join(f"{v:.2f}" for v in (x, y, z))

    yield "# SIMULE cihaz basladi. 115200 baud, varyant=SIM"
    yield "# Uzuv boylari L1=200 L2=160 L3=140 L4=90"
    yield "BOZUK,SATIR"  # ayrıştırıcı testi
    mevcut = rastgele_poz()
    periyot = 0.05
    while True:
        # A'ya git
        for hedef_etiket in ("A", "B"):
            hedef = rastgele_poz()
            adimlar = 20 if hedef_etiket == "A" else 30
            for i in range(1, adimlar + 1):
                a = 0.5 - 0.5 * math.cos(math.pi * i / adimlar)
                t = [m + (h - m) * a + rnd.gauss(0, 0.05) for m, h in zip(mevcut, hedef)]
                t = [max(lo, min(hi, v)) for v, (lo, hi) in zip(t, sinir)]
                yield satir("J", t)
                time.sleep(periyot)
            t = [round(v, 2) for v in hedef]
            mevcut = t
            yield satir(hedef_etiket, t)
            if hedef_etiket == "A":
                kayit_a = t
                yield "# A kaydedildi, kolu B'ye gotur"
            else:
                yield k.aci_ile_olcum(kayit_a, t).satir()
                yield "# Olcum tamam. Yeni olcum icin butona basin."


# ---------------------------------------------------------------------------
# Ayrıştırma
# ---------------------------------------------------------------------------
def ayristir(satir: str):
    """(tip, değerler) döndürür. tip: 'J','A','B','R','#' veya None (geçersiz)."""
    if not satir:
        return None, None
    if satir.startswith("#"):
        return "#", satir[1:].strip()
    alan = [a.strip() for a in satir.split(",")]
    tip = alan[0].upper()
    beklenen = {"J": 7, "A": 7, "B": 7, "R": 8}.get(tip)
    if beklenen is None or len(alan) - 1 != beklenen:
        return None, None
    try:
        degerler = [float(v) for v in alan[1:]]
    except ValueError:
        return None, None
    if not all(math.isfinite(v) for v in degerler):
        return None, None
    return tip, degerler


# ---------------------------------------------------------------------------
# İzleyici
# ---------------------------------------------------------------------------
class Izleyici:
    def __init__(self, csv_yolu: str, kaynak: str, ayirici: str = ","):
        self.csv_yolu = csv_yolu
        self.kaynak = kaynak
        self.ayirici = ayirici
        self.A: Optional[list] = None
        self.B: Optional[list] = None
        self.olcum_no = 0
        self.sayac = {"J": 0, "A": 0, "B": 0, "R": 0, "#": 0, "hatali": 0}
        self.canli_var = False
        self.son_canli = 0.0

    # --- ekran yardımcıları ---
    def _canli_temizle(self):
        if self.canli_var:
            sys.stdout.write("\r" + " " * CANLI_GENISLIK + "\r")
            self.canli_var = False

    def yaz(self, metin: str = ""):
        self._canli_temizle()
        print(metin, flush=True)

    def tablo_basligi(self):
        self.yaz(f"{'Olay':<5}|{'θ1':>8}{'θ2':>8}{'θ3':>8}{'θ4':>8} |{'x':>9}{'y':>9}{'z':>9}   (derece / mm)")
        self.yaz("-" * 80)

    def canli(self, d):
        simdi = time.time()
        if simdi - self.son_canli < 0.05:  # ekranı 20 Hz'den hızlı yenileme
            return
        self.son_canli = simdi
        t1, t2, t3, t4, x, y, z = d
        durum = "A bekleniyor" if self.A is None or self.B is not None else "B bekleniyor"
        s = (f"CANLI θ=[{t1:7.1f}{t2:7.1f}{t3:7.1f}{t4:7.1f}]  "
             f"x={x:7.1f} y={y:7.1f} z={z:7.1f}  ({durum})")
        sys.stdout.write("\r" + s.ljust(CANLI_GENISLIK)[:CANLI_GENISLIK])
        sys.stdout.flush()
        self.canli_var = True

    def kayit(self, tip, d):
        if tip == "A":
            self.A, self.B = d, None
        else:
            self.B = d
        t1, t2, t3, t4, x, y, z = d
        self.yaz(f"{tip:<5}|{t1:8.2f}{t2:8.2f}{t3:8.2f}{t4:8.2f} |{x:9.2f}{y:9.2f}{z:9.2f}")

    def sonuc(self, d):
        dx, dy, dz, dist, dt1, dt2, dt3, dt4 = d
        self.olcum_no += 1
        pc_mesafe = fark = None
        uyari = ""
        if self.A is not None and self.B is not None:
            pc_mesafe = k.mesafe(self.A[4:7], self.B[4:7])
            fark = dist - pc_mesafe
            if abs(fark) > DOGRULAMA_TOL:
                uyari = f"  UYARI: PC'nin A/B'den hesapladığı {pc_mesafe:.2f} mm ile {fark:+.2f} mm fark!"
        self.yaz(f"{'R':<5}| Δθ =[{dt1:+8.2f}{dt2:+8.2f}{dt3:+8.2f}{dt4:+8.2f}] "
                 f"| Δx={dx:+.2f} Δy={dy:+.2f} Δz={dz:+.2f} mm")
        self.yaz(f"     >>> ÖLÇÜM #{self.olcum_no}: |AB| = {dist:.2f} mm"
                 + (f"  (PC kontrol: {pc_mesafe:.2f} mm)" if pc_mesafe is not None else "  (A/B satırı alınmadı)")
                 + uyari)
        self.yaz("-" * 80)
        self.csv_ekle(d, pc_mesafe, fark)

    def csv_ekle(self, d, pc_mesafe, fark):
        yeni = not os.path.exists(self.csv_yolu) or os.path.getsize(self.csv_yolu) == 0
        bos = [""] * 7

        def bicim(v):
            return "" if v is None or v == "" else f"{v:.3f}"

        satir = [datetime.now().isoformat(timespec="seconds"), self.olcum_no, self.kaynak]
        satir += [bicim(v) for v in (self.A if self.A is not None else bos)]
        satir += [bicim(v) for v in (self.B if self.B is not None else bos)]
        satir += [bicim(v) for v in d]
        satir += [bicim(pc_mesafe), bicim(fark)]
        try:
            with open(self.csv_yolu, "a", newline="", encoding="utf-8") as f:
                w = csv.writer(f, delimiter=self.ayirici)
                if yeni:
                    w.writerow(CSV_BASLIK)
                w.writerow(satir)
        except OSError as e:
            self.yaz(f"HATA: CSV yazılamadı ({e}). Dosya Excel'de açık olabilir.")

    def isle(self, satir: str):
        tip, d = ayristir(satir)
        if tip is None:
            if satir:
                self.sayac["hatali"] += 1
                self.yaz(f"(tanınmayan satır yok sayıldı: {satir[:60]!r})")
            return
        self.sayac[tip] += 1
        if tip == "J":
            self.canli(d)
        elif tip in ("A", "B"):
            self.kayit(tip, d)
        elif tip == "R":
            self.sonuc(d)
        else:
            self.yaz(f"[cihaz] {d}")

    def ozet(self):
        self.yaz()
        s = self.sayac
        self.yaz(f"Özet: J={s['J']}  A={s['A']}  B={s['B']}  R={s['R']}  log={s['#']}  hatalı={s['hatali']}  "
                 f"| CSV: {self.csv_yolu}")


def main():
    try:
        sys.stdout.reconfigure(errors="replace")
    except Exception:
        pass
    ap = argparse.ArgumentParser(description="Robot kol seri port izleyicisi (A-B mesafe ölçümü)")
    ap.add_argument("--port", help="Seri port, ör. COM5 (verilmezse portlar listelenir)")
    ap.add_argument("--baud", type=int, default=115200, help="Baud hızı (varsayılan 115200)")
    ap.add_argument("--csv", help="Ölçüm CSV dosyası (varsayılan pc/olcumler.csv, simülasyonda pc/olcumler_simule.csv)")
    ap.add_argument("--ayirici", default=",", help="CSV ayırıcı (Türkçe Excel için ';' kullanılabilir)")
    ap.add_argument("--simule", action="store_true", help="Seri port olmadan sahte J/A/B/R verisi üret")
    ap.add_argument("--sure", type=float, default=0.0, help="Bu kadar saniye sonra otomatik çık (0 = sınırsız)")
    ap.add_argument("--listele", action="store_true", help="Seri portları listele ve çık")
    a = ap.parse_args()

    if a.listele:
        portlari_listele()
        return 0

    if a.simule:
        kaynak_adi = "simule"
        csv_yolu = a.csv or os.path.join(BURADA, "olcumler_simule.csv")
        satirlar = simule_satirlar()
    else:
        if not a.port:
            print("Port belirtilmedi (--port COMx).")
            portlari_listele()
            return 1
        kaynak_adi = a.port
        csv_yolu = a.csv or os.path.join(BURADA, "olcumler.csv")
        try:
            import serial  # noqa: F401
            satirlar = seri_satirlar(a.port, a.baud)
            ilk = next(satirlar)  # portu şimdi aç ki hata burada yakalansın
        except Exception as e:  # serial.SerialException dahil
            print(f"HATA: {a.port} açılamadı: {e}")
            print("Port başka bir programda (Arduino IDE Seri Monitör vb.) açık olabilir.")
            portlari_listele()
            return 2

        def _birlestir(ilk_satir, gen):
            yield ilk_satir
            yield from gen
        satirlar = _birlestir(ilk, satirlar)

    iz = Izleyici(csv_yolu, kaynak_adi, a.ayirici)
    iz.yaz(f"Kaynak: {kaynak_adi}  baud={a.baud}  CSV: {csv_yolu}"
           + (f"  süre={a.sure:g} s" if a.sure > 0 else "") + "   (çıkış: Ctrl+C)")
    iz.tablo_basligi()
    bitis = time.time() + a.sure if a.sure > 0 else None
    try:
        for satir in satirlar:
            if satir is not None:
                iz.isle(satir)
            if bitis is not None and time.time() >= bitis:
                iz.yaz("(süre doldu)")
                break
    except KeyboardInterrupt:
        iz.yaz("(kullanıcı durdurdu)")
    except Exception as e:
        iz.yaz(f"HATA: {e}")
        iz.ozet()
        return 3
    iz.ozet()
    return 0


if __name__ == "__main__":
    sys.exit(main())
