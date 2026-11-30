# -*- coding: utf-8 -*-
"""
Çalışma alanı (workspace) ve sensör çözünürlüğü analizi.

Eklem sınırları (CAD çarpışma sınırları, yaklaşık):
  θ1 ∈ [-140, 140], θ2 ∈ [-27.7, 207.7], θ3 ∈ [-117.7, 117.7], θ4 ∈ [-117.7, 117.7]

Hesaplananlar:
  1) Maksimum erişim (yatay yarıçap, omuzdan uzaklık, z aralığı)
  2) Masa yüzeyinde (z = 0 ± 2 mm) ulaşılabilen yatay yarıçap aralığı [r_min, r_max]
  3) 1 ADC adımı (10-bit, 300°/1023 ≈ 0.293°) açı hatasının uçta yarattığı en kötü konum hatası
     (Jacobian ile; her eksende ±1 adım, en kötü işaret kombinasyonu). Karşılaştırma için AS5600.

Sonuçlar ekrana ve calisma_alani_sonuc.txt dosyasına yazılır.
Kullanım:  python calisma_alani.py [--adim 1.0]
"""

from __future__ import annotations

import argparse
import math
import os
import sys
import time

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kinematik as k  # noqa: E402

MASA_TOL = 2.0  # mm, "masa yüzeyinde" bandı: |z| <= 2 mm
BOS_ARALIK_ESIGI = 1.0  # mm, yarıçap histogramında boşluk sayılacak genişlik


def _araliklar(degerler: np.ndarray, kova: float = 1.0) -> list[tuple[float, float]]:
    """Yarıçap değerlerinden kova genişliğinde kesintisiz aralıklar çıkarır (boşluk tespiti)."""
    if degerler.size == 0:
        return []
    idx = np.unique(np.floor(degerler / kova).astype(np.int64))
    araliklar = []
    bas = onceki = idx[0]
    for i in idx[1:]:
        if i != onceki + 1:
            araliklar.append((bas * kova, (onceki + 1) * kova))
            bas = i
        onceki = i
    araliklar.append((bas * kova, (onceki + 1) * kova))
    return araliklar


def analiz(adim: float = 1.0, boy: k.UzuvBoylari = k.NOMINAL) -> dict:
    s = k.EKLEM_SINIRLARI
    sonuc: dict = {"adim": adim}

    # Genel istatistikler
    r_max_mutlak = -np.inf
    r_max_poz = None
    omuz_max = -np.inf
    z_max, z_min = -np.inf, np.inf
    z_max_poz = z_min_poz = None
    nokta_sayisi = 0

    # Masa bandı (|z| <= 2 mm) - iki senaryo: (a) yalnız uç, (b) bilek ekseni de masa üstünde (z_bilek >= 0)
    masa = {"a": {"on": [], "arka": []}, "b": {"on": [], "arka": []}}
    masa_poz = {"a": {}, "b": {}}

    # ADC hatası
    hata_max = -np.inf
    hata_max_poz = None
    hata_masa_max = -np.inf
    hata_masa_poz = None
    rms_toplam = 0.0
    hata_masa_vals = []
    as_max = -np.inf

    for t2, T3, T4, r, z in k.calisma_alani_ornekle(s, adim, boy):
        nokta_sayisi += r.size
        ar = np.abs(r)
        i = int(np.argmax(ar))
        if ar.flat[i] > r_max_mutlak:
            r_max_mutlak = float(ar.flat[i])
            r_max_poz = (t2, float(T3.flat[i]), float(T4.flat[i]), float(z.flat[i]))
        omuz_max = max(omuz_max, float(np.max(np.hypot(r, z - boy.L1))))
        i = int(np.argmax(z))
        if z.flat[i] > z_max:
            z_max = float(z.flat[i]); z_max_poz = (t2, float(T3.flat[i]), float(T4.flat[i]))
        i = int(np.argmin(z))
        if z.flat[i] < z_min:
            z_min = float(z.flat[i]); z_min_poz = (t2, float(T3.flat[i]), float(T4.flat[i]))

        # bilek ekseni yüksekliği
        z_bilek = boy.L1 + boy.L2 * math.sin(math.radians(t2)) + boy.L3 * np.sin(np.radians(t2 + T3))

        en_kotu, rms = k.adc_hatasi_np(t2, T3, T4, k.ADC_ADIM_DERECE, boy)
        as_kotu, _ = k.adc_hatasi_np(t2, T3, T4, k.AS5600_ADIM_DERECE, boy)
        as_max = max(as_max, float(np.max(as_kotu)))
        rms_toplam += float(np.sum(rms ** 2))
        i = int(np.argmax(en_kotu))
        if en_kotu.flat[i] > hata_max:
            hata_max = float(en_kotu.flat[i])
            hata_max_poz = (t2, float(T3.flat[i]), float(T4.flat[i]))

        bant = np.abs(z) <= MASA_TOL
        if np.any(bant):
            for anahtar, maske in (("a", bant), ("b", bant & (z_bilek >= 0.0))):
                if not np.any(maske):
                    continue
                rr = r[maske]
                masa[anahtar]["on"].append(rr[rr >= 0])
                masa[anahtar]["arka"].append(-rr[rr < 0])
                # uç pozları sakla (r_min, r_max için)
                t3m, t4m = T3[maske], T4[maske]
                for ad, sec in (("rmax_on", np.argmax(rr)), ("rmin_on", np.argmin(np.where(rr >= 0, rr, np.inf)))):
                    deger = float(rr[sec])
                    onceki = masa_poz[anahtar].get(ad)
                    daha_iyi = onceki is None or (deger > onceki[0] if ad == "rmax_on" else (deger >= 0 and deger < onceki[0]))
                    if daha_iyi and (ad == "rmax_on" or deger >= 0):
                        masa_poz[anahtar][ad] = (deger, (t2, float(t3m[sec]), float(t4m[sec])))
            hm = en_kotu[bant]
            hata_masa_vals.append(hm)
            j = int(np.argmax(hm))
            if hm[j] > hata_masa_max:
                hata_masa_max = float(hm[j])
                hata_masa_poz = (t2, float(T3[bant][j]), float(T4[bant][j]), float(r[bant][j]))

    sonuc.update(
        nokta_sayisi=nokta_sayisi,
        r_max_mutlak=r_max_mutlak, r_max_poz=r_max_poz,
        omuz_max=omuz_max, z_max=z_max, z_max_poz=z_max_poz, z_min=z_min, z_min_poz=z_min_poz,
        hata_max=hata_max, hata_max_poz=hata_max_poz,
        hata_rms=math.sqrt(rms_toplam / nokta_sayisi),
        hata_masa_max=hata_masa_max, hata_masa_poz=hata_masa_poz,
        as_max=as_max,
    )
    hmv = np.concatenate(hata_masa_vals) if hata_masa_vals else np.array([])
    sonuc["hata_masa_ort"] = float(np.mean(hmv)) if hmv.size else float("nan")
    sonuc["hata_masa_p95"] = float(np.percentile(hmv, 95)) if hmv.size else float("nan")

    for anahtar in ("a", "b"):
        on = np.concatenate(masa[anahtar]["on"]) if masa[anahtar]["on"] else np.array([])
        arka = np.concatenate(masa[anahtar]["arka"]) if masa[anahtar]["arka"] else np.array([])
        sonuc[f"masa_{anahtar}"] = {
            "on_min": float(on.min()) if on.size else float("nan"),
            "on_max": float(on.max()) if on.size else float("nan"),
            "on_araliklar": _araliklar(on, BOS_ARALIK_ESIGI),
            "arka_min": float(arka.min()) if arka.size else float("nan"),
            "arka_max": float(arka.max()) if arka.size else float("nan"),
            "arka_araliklar": _araliklar(arka, BOS_ARALIK_ESIGI),
            "nokta": int(on.size + arka.size),
            "poz": masa_poz[anahtar],
        }
    return sonuc


def _poz(p) -> str:
    return "(" + ", ".join(f"{v:.0f}" for v in p) + ")"


def rapor(s: dict, sure: float) -> str:
    L = k.NOMINAL
    d_adc = k.ADC_ADIM_DERECE
    teorik_masa = math.sqrt(L.erisim ** 2 - L.L1 ** 2)
    satir = []
    e = satir.append
    e("=" * 72)
    e("4 EKSENLİ PASİF ROBOT KOL - ÇALIŞMA ALANI VE ÇÖZÜNÜRLÜK ANALİZİ")
    e("=" * 72)
    e(f"Uzuv boyları (mm): L1={L.L1:.0f}  L2={L.L2:.0f}  L3={L.L3:.0f}  L4={L.L4:.0f}")
    e("Eklem sınırları (°): " + "  ".join(f"θ{i+1}∈[{lo:.0f},{hi:.0f}]" for i, (lo, hi) in enumerate(k.EKLEM_SINIRLARI)))
    e(f"Örnekleme: θ2,θ3,θ4 için {s['adim']:g}° ızgara, {s['nokta_sayisi']:,} nokta "
      f"(θ1 r ve z'yi değiştirmez; yalnız yönü belirler). Süre: {sure:.1f} s")
    e("")
    e("1) MAKSİMUM ERİŞİM")
    e(f"   Omuz ekseninden en büyük uzaklık     : {s['omuz_max']:.1f} mm (kuramsal L2+L3+L4 = {L.erisim:.0f})")
    e(f"   En büyük yatay yarıçap |r|           : {s['r_max_mutlak']:.1f} mm  poz θ2..θ4={_poz(s['r_max_poz'][:3])}, z={s['r_max_poz'][3]:.1f}")
    e(f"   z aralığı (uç)                       : {s['z_min']:.1f} .. {s['z_max']:.1f} mm")
    e(f"       z_max pozu θ2..θ4={_poz(s['z_max_poz'])}, z_min pozu θ2..θ4={_poz(s['z_min_poz'])}")
    e("   (z < 0 değerleri masanın altını gösterir: fiziksel olarak masa engeller.)")
    e("")
    e(f"2) MASA YÜZEYİNDE ERİŞİLEBİLEN YARIÇAP (|z| ≤ {MASA_TOL:g} mm)")
    e(f"   Kuramsal üst sınır sqrt((L2+L3+L4)² − L1²) = {teorik_masa:.1f} mm; bunun için kol gergin ve")
    e(f"   θ2 = −asin(L1/(L2+L3+L4)) = {-math.degrees(math.asin(L.L1 / L.erisim)):.1f}° gerekir; θ2 ≥ −27.7° sınırı yüzünden kol tam gergin olamaz; |z| ≤ 2 mm toleransıyla r_max yine ~335 mm çıkar.")
    for anahtar, baslik in (("a", "(a) Yalnız uç kısıtı"), ("b", "(b) Uç + bilek ekseni masanın üstünde (z_bilek ≥ 0) - GERÇEKÇİ")):
        m = s[f"masa_{anahtar}"]
        e(f"   {baslik}:")
        e(f"     Önde (r ≥ 0)   : r_min = {m['on_min']:.1f} mm, r_max = {m['on_max']:.1f} mm")
        e(f"       kesintisiz aralıklar (1 mm kova): " + ", ".join(f"[{a:.0f},{b:.0f}]" for a, b in m["on_araliklar"]))
        if not math.isnan(m["arka_min"]):
            e(f"     Arkada (r < 0, kol geriye katlı): {m['arka_min']:.1f} .. {m['arka_max']:.1f} mm")
        else:
            e("     Arkada (r < 0): ulaşılamıyor")
        pz = m["poz"]
        if "rmax_on" in pz:
            e(f"     r_max pozu θ2..θ4 = {_poz(pz['rmax_on'][1])}   r_min pozu θ2..θ4 = {_poz(pz['rmin_on'][1])}")
    if s["masa_a"]["on_min"] == s["masa_b"]["on_min"] and s["masa_a"]["on_max"] == s["masa_b"]["on_max"]:
        e("   (a) ve (b) aynı çıktı: bu boylarda bilek kısıtı masa erişimini sınırlamıyor.")
    mb = s["masa_b"]
    e(f"   ÖZET: masa üzerinde ön bölgede r ∈ [{mb['on_min']:.1f}, {mb['on_max']:.1f}] mm, θ1 ile ±140° (280°) yay.")
    e("   Not: r_min ≈ 0 kuramsaldır; pratikte taban gövdesinin yarıçapı (CAD) alt sınırı belirler.")
    e("        θ1 sınırı dışındaki 90°'lik arka bölgeye kol geriye katlanarak (θ2 > 90°) erişilebilir.")
    e("")
    e("3) SENSÖR ÇÖZÜNÜRLÜĞÜ KAYNAKLI UÇ HATASI (Jacobian, her eksende ±1 adım, en kötü işaret)")
    e(f"   Potansiyometre + 10-bit ADC: 1 adım = 300°/1023 = {d_adc:.4f}° = {math.radians(d_adc)*1000:.3f} mrad")
    e(f"   Tüm çalışma alanında EN KÖTÜ  : {s['hata_max']:.2f} mm   (poz θ2..θ4={_poz(s['hata_max_poz'])}, kol gergin)")
    e(f"   Tüm çalışma alanında RMS      : {s['hata_rms']:.2f} mm   (düzgün nicemleme, σ = δ/√12)")
    e(f"   Masa yüzeyinde EN KÖTÜ        : {s['hata_masa_max']:.2f} mm   (poz θ2..θ4={_poz(s['hata_masa_poz'][:3])}, r={s['hata_masa_poz'][3]:.0f} mm)")
    e(f"   Masa yüzeyinde ortalama / %95 : {s['hata_masa_ort']:.2f} / {s['hata_masa_p95']:.2f} mm")
    gergin = k.adc_hatasi(0, 0, 0, 0)
    e(f"   Kontrol (θ=0, tam gergin)     : {gergin:.2f} mm = δ·sqrt(390² + 710²)")
    e(f"   AS5600 (12-bit, 0.0879°) EN KÖTÜ: {s['as_max']:.2f} mm  -> pot'a göre {s['hata_max']/s['as_max']:.1f}× daha iyi")
    e("   |AB| ölçümünde iki kayıt (A ve B) olduğundan en kötü durumda hata 2 katına çıkabilir;")
    e("   pot doğrusalsızlığı (±%1-2), mekanik boşluk ve uzuv boyu hatası bu değere eklenir.")
    e("=" * 72)
    return "\n".join(satir)


def main():
    try:
        sys.stdout.reconfigure(errors="replace")  # Türkçe karakter desteklemeyen konsolda çökmesin
    except Exception:
        pass
    ap = argparse.ArgumentParser(description="Robot kol çalışma alanı ve ADC çözünürlük analizi")
    ap.add_argument("--adim", type=float, default=1.0, help="Örnekleme adımı (derece), varsayılan 1.0")
    ap.add_argument("--cikti", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), "calisma_alani_sonuc.txt"))
    a = ap.parse_args()
    t0 = time.time()
    s = analiz(a.adim)
    metin = rapor(s, time.time() - t0)
    print(metin)
    with open(a.cikti, "w", encoding="utf-8") as f:
        f.write(metin + "\n")
    print(f"\nSonuçlar yazıldı: {a.cikti}")


if __name__ == "__main__":
    main()



