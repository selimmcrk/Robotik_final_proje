# -*- coding: utf-8 -*-
"""
4 eksenli pasif (motorsuz) robot kol - kinematik kütüphanesi.

Tek doğru kaynak: ../docs/TASARIM_SPEC.md (Bölüm 2)

  s2   = θ2
  s23  = θ2 + θ3
  s234 = θ2 + θ3 + θ4
  r = L2·cos(s2) + L3·cos(s23) + L4·cos(s234)
  x = r·cos(θ1),  y = r·sin(θ1)
  z = L1 + L2·sin(s2) + L3·sin(s23) + L4·sin(s234)

Ölçüler mm, açılar DERECE (fonksiyon arayüzünde). İçeride radyana çevrilir.

İçerik:
  * ileri_kinematik()      : θ1..θ4 -> (x, y, z)
  * olcum_sonucu()         : A ve B pozları -> Δx, Δy, Δz, |AB|, Δθ1..4
  * jacobian()             : 3x4 konum Jacobian'ı (mm / rad)
  * adc_hatasi()           : açı nicemleme hatasının uçta yarattığı en kötü konum hatası
  * ters_kinematik()       : (x, y, z, φ) -> eklem açıları (kapalı form, 2 çözüm)
  * ulasilabilir_mi()      : bir noktaya eklem sınırları içinde ulaşılabiliyor mu? (ters kontrol)
  * calisma_alani_ornekle(): eklem uzayını ızgara ile örnekleyip uç noktalarını üretir
"""

from __future__ import annotations

import math
from dataclasses import dataclass, field
from typing import Iterator, Optional, Sequence

import numpy as np

# ---------------------------------------------------------------------------
# Nominal uzuv boyları (mm) - şartname Bölüm 1. Baskıdan sonra kumpasla ölçüp güncelleyin.
# ---------------------------------------------------------------------------
L1 = 200.0  # masa yüzeyi -> omuz ekseni yüksekliği
L2 = 160.0  # omuz -> dirsek
L3 = 140.0  # dirsek -> bilek
L4 = 90.0   # bilek -> uç nokta

# Eklem sınırları (derece) - SolidWorks girişim testiyle doğrulanan mekanik sınırlar
# (RobotKolUretec.exe ... sinir). θ1: taban pimi + taret yay kanalı.
EKLEM_SINIRLARI = (
    (-140.0, 140.0),  # θ1 taban (yaw)
    (-27.7, 207.7),   # θ2 omuz (pitch)
    (-117.7, 117.7),  # θ3 dirsek (pitch, bağıl)
    (-117.7, 117.7),  # θ4 bilek (pitch, bağıl)
)

# 10-bit ADC, potun ~300° elektriksel açısı -> 1 ADC adımı
POT_ELEKTRIKSEL_ACI = 300.0
ADC_ADIM_SAYISI = 1023
ADC_ADIM_DERECE = POT_ELEKTRIKSEL_ACI / ADC_ADIM_SAYISI  # ≈ 0.2933°

# AS5600: 12-bit, 360° -> 1 adım
AS5600_ADIM_DERECE = 360.0 / 4096.0  # ≈ 0.0879°


@dataclass(frozen=True)
class UzuvBoylari:
    """Uzuv boyları (mm). Varsayılanlar şartnamedeki nominal değerlerdir."""
    L1: float = L1
    L2: float = L2
    L3: float = L3
    L4: float = L4

    @property
    def erisim(self) -> float:
        """Omuz ekseninden ölçülen kuramsal maksimum erişim (L2+L3+L4)."""
        return self.L2 + self.L3 + self.L4


NOMINAL = UzuvBoylari()


# ---------------------------------------------------------------------------
# İleri kinematik
# ---------------------------------------------------------------------------
def ileri_kinematik(t1: float, t2: float, t3: float, t4: float,
                    boy: UzuvBoylari = NOMINAL) -> tuple[float, float, float]:
    """Eklem açılarından (derece) uç nokta koordinatını (mm) hesaplar."""
    a1 = math.radians(t1)
    s2 = math.radians(t2)
    s23 = math.radians(t2 + t3)
    s234 = math.radians(t2 + t3 + t4)
    r = boy.L2 * math.cos(s2) + boy.L3 * math.cos(s23) + boy.L4 * math.cos(s234)
    x = r * math.cos(a1)
    y = r * math.sin(a1)
    z = boy.L1 + boy.L2 * math.sin(s2) + boy.L3 * math.sin(s23) + boy.L4 * math.sin(s234)
    return x, y, z


def ileri_kinematik_np(t1, t2, t3, t4, boy: UzuvBoylari = NOMINAL):
    """ileri_kinematik()'in numpy (vektörel) sürümü. Diziler yayınlanabilir (broadcast)."""
    a1 = np.radians(t1)
    s2 = np.radians(t2)
    s23 = np.radians(np.add(t2, t3))
    s234 = np.radians(np.add(np.add(t2, t3), t4))
    r = boy.L2 * np.cos(s2) + boy.L3 * np.cos(s23) + boy.L4 * np.cos(s234)
    z = boy.L1 + boy.L2 * np.sin(s2) + boy.L3 * np.sin(s23) + boy.L4 * np.sin(s234)
    return r * np.cos(a1), r * np.sin(a1), z


def duzlemsel(t2, t3, t4, boy: UzuvBoylari = NOMINAL):
    """Kol düzlemindeki (r, z) koordinatları. θ1'den bağımsızdır. numpy dizileri kabul eder."""
    s2 = np.radians(t2)
    s23 = np.radians(np.add(t2, t3))
    s234 = np.radians(np.add(np.add(t2, t3), t4))
    r = boy.L2 * np.cos(s2) + boy.L3 * np.cos(s23) + boy.L4 * np.cos(s234)
    z = boy.L1 + boy.L2 * np.sin(s2) + boy.L3 * np.sin(s23) + boy.L4 * np.sin(s234)
    return r, z


# ---------------------------------------------------------------------------
# A -> B ölçümü
# ---------------------------------------------------------------------------
@dataclass
class Poz:
    """Bir kayıt anındaki eklem açıları (derece) ve uç koordinatı (mm)."""
    t: tuple[float, float, float, float]
    xyz: tuple[float, float, float] = field(default=None)  # type: ignore[assignment]

    def __post_init__(self):
        self.t = tuple(float(v) for v in self.t)  # type: ignore[assignment]
        if self.xyz is None:
            self.xyz = ileri_kinematik(*self.t)
        else:
            self.xyz = tuple(float(v) for v in self.xyz)  # type: ignore[assignment]


@dataclass
class OlcumSonucu:
    dx: float
    dy: float
    dz: float
    mesafe: float
    dt: tuple[float, float, float, float]

    def satir(self) -> str:
        """Şartnamedeki R satırı biçiminde döndürür."""
        d = [self.dx, self.dy, self.dz, self.mesafe, *self.dt]
        return "R," + ",".join(f"{v:.3f}" for v in d)


def aci_farki(b: float, a: float, sarma: bool = False) -> float:
    """Δθ = θB − θA. sarma=True ise sonuç (-180, 180] aralığına normalize edilir (AS5600 için)."""
    d = b - a
    if sarma:
        d = (d + 180.0) % 360.0 - 180.0
        if d == -180.0:
            d = 180.0
    return d


def mesafe(p_a: Sequence[float], p_b: Sequence[float]) -> float:
    """İki nokta arası Öklid mesafesi (mm)."""
    return math.sqrt(sum((b - a) ** 2 for a, b in zip(p_a, p_b)))


def olcum_sonucu(a: Poz, b: Poz, sarma: bool = False) -> OlcumSonucu:
    """A ve B pozlarından Δx, Δy, Δz, |AB| ve eksen başına Δθ hesaplar."""
    dx = b.xyz[0] - a.xyz[0]
    dy = b.xyz[1] - a.xyz[1]
    dz = b.xyz[2] - a.xyz[2]
    dt = tuple(aci_farki(tb, ta, sarma) for ta, tb in zip(a.t, b.t))
    return OlcumSonucu(dx, dy, dz, math.sqrt(dx * dx + dy * dy + dz * dz), dt)  # type: ignore[arg-type]


def aci_ile_olcum(ta: Sequence[float], tb: Sequence[float],
                  boy: UzuvBoylari = NOMINAL) -> OlcumSonucu:
    """Kısayol: iki açı dörtlüsünden doğrudan ölçüm sonucu."""
    return olcum_sonucu(Poz(tuple(ta), ileri_kinematik(*ta, boy=boy)),
                        Poz(tuple(tb), ileri_kinematik(*tb, boy=boy)))


# ---------------------------------------------------------------------------
# Jacobian ve sensör çözünürlüğü kaynaklı hata
# ---------------------------------------------------------------------------
def jacobian(t1: float, t2: float, t3: float, t4: float,
             boy: UzuvBoylari = NOMINAL) -> np.ndarray:
    """3x4 konum Jacobian'ı: J[:, i] = ∂(x,y,z)/∂θi, birim mm/rad."""
    a1 = math.radians(t1)
    s2 = math.radians(t2)
    s23 = math.radians(t2 + t3)
    s234 = math.radians(t2 + t3 + t4)
    c1, sn1 = math.cos(a1), math.sin(a1)
    r = boy.L2 * math.cos(s2) + boy.L3 * math.cos(s23) + boy.L4 * math.cos(s234)
    # düzlemsel kısmi türevler (dr, dz)
    dr4 = -boy.L4 * math.sin(s234)
    dz4 = boy.L4 * math.cos(s234)
    dr3 = -boy.L3 * math.sin(s23) + dr4
    dz3 = boy.L3 * math.cos(s23) + dz4
    dr2 = -boy.L2 * math.sin(s2) + dr3
    dz2 = boy.L2 * math.cos(s2) + dz3
    J = np.array([
        [-r * sn1, dr2 * c1, dr3 * c1, dr4 * c1],
        [r * c1, dr2 * sn1, dr3 * sn1, dr4 * sn1],
        [0.0, dz2, dz3, dz4],
    ])
    return J


def adc_hatasi_np(t2, t3, t4, adim_derece: float = ADC_ADIM_DERECE,
                  boy: UzuvBoylari = NOMINAL):
    """
    Her eksende ±1 adım açı hatası olduğunda uçta oluşan EN KÖTÜ konum hatası (mm).

    Taban ekseninin katkısı (|r|·δ) kol düzlemine diktir; pitch eksenlerinin katkısı düzlem içindedir.
    Bu yüzden: hata² = (r·δ)² + max_{işaretler} |Σ ±J_i^düzlem|²·δ².
    θ1'den bağımsızdır. numpy dizileri kabul eder. (en_kotu, rms) döndürür; rms, adım içinde düzgün
    dağılımlı nicemleme hatası varsayımıyla (σ = δ/√12) istatistiksel değerdir.
    """
    d = math.radians(adim_derece)
    s2 = np.radians(t2)
    s23 = np.radians(np.add(t2, t3))
    s234 = np.radians(np.add(np.add(t2, t3), t4))
    r = boy.L2 * np.cos(s2) + boy.L3 * np.cos(s23) + boy.L4 * np.cos(s234)
    dr4 = -boy.L4 * np.sin(s234)
    dz4 = boy.L4 * np.cos(s234)
    dr3 = -boy.L3 * np.sin(s23) + dr4
    dz3 = boy.L3 * np.cos(s23) + dz4
    dr2 = -boy.L2 * np.sin(s2) + dr3
    dz2 = boy.L2 * np.cos(s2) + dz3
    en_iyi = np.zeros(np.broadcast(s2, s23, s234).shape)
    # Genel işaret simetrik olduğundan θ2 işareti + sabitlenip 4 kombinasyon yeterli
    for e3 in (1.0, -1.0):
        for e4 in (1.0, -1.0):
            pr = dr2 + e3 * dr3 + e4 * dr4
            pz = dz2 + e3 * dz3 + e4 * dz4
            en_iyi = np.maximum(en_iyi, pr * pr + pz * pz)
    en_kotu = np.sqrt(r * r + en_iyi) * d
    rms = np.sqrt(r * r + dr2 ** 2 + dz2 ** 2 + dr3 ** 2 + dz3 ** 2 + dr4 ** 2 + dz4 ** 2) * d / math.sqrt(12.0)
    return en_kotu, rms


def adc_hatasi(t1: float, t2: float, t3: float, t4: float,
               adim_derece: float = ADC_ADIM_DERECE, boy: UzuvBoylari = NOMINAL) -> float:
    """Tek poz için en kötü durum uç hatası (mm). 2^4 işaret kombinasyonunu açıkça dener."""
    J = jacobian(t1, t2, t3, t4, boy)
    d = math.radians(adim_derece)
    en = 0.0
    for k in range(16):
        isaret = np.array([1.0 if (k >> i) & 1 else -1.0 for i in range(4)])
        en = max(en, float(np.linalg.norm(J @ (isaret * d))))
    return en


# ---------------------------------------------------------------------------
# Ters kinematik ve ters kontrol (ulaşılabilirlik)
# ---------------------------------------------------------------------------
def sinirlar_icinde(t: Sequence[float], sinirlar=EKLEM_SINIRLARI, pay: float = 1e-9) -> bool:
    return all(lo - pay <= v <= hi + pay for v, (lo, hi) in zip(t, sinirlar))


def _aci_normalize(a: float) -> float:
    """Açıyı (-180, 180] aralığına getirir."""
    a = (a + 180.0) % 360.0 - 180.0
    return 180.0 if a == -180.0 else a


def ters_kinematik(x: float, y: float, z: float, phi: float,
                   boy: UzuvBoylari = NOMINAL) -> list[tuple[float, float, float, float]]:
    """
    Kapalı form ters kinematik. phi: uç uzvun (kol-4) yataya göre mutlak açısı = θ2+θ3+θ4 (derece).

    θ1 için hem atan2(y,x) hem de (kol geriye bükülmüş) atan2(y,x)+180 çözümleri, θ3 için
    dirsek-yukarı / dirsek-aşağı çözümleri üretilir. Eklem sınırı KONTROL EDİLMEZ;
    sonuçlar (-180,180] aralığına normalize edilir. Çözüm yoksa boş liste döner.
    """
    cozumler: list[tuple[float, float, float, float]] = []
    rho = math.hypot(x, y)
    p = math.radians(phi)
    if rho < 1e-9:
        t1_adaylari = [(0.0, 1.0), (180.0, -1.0)]  # taban ekseni üzerinde: θ1 belirsiz
    else:
        t1 = math.degrees(math.atan2(y, x))
        t1_adaylari = [(t1, 1.0), (t1 + 180.0, -1.0)]
    for t1, isaret in t1_adaylari:
        r = isaret * rho
        # bilek merkezi (düzlemde)
        rw = r - boy.L4 * math.cos(p)
        zw = z - boy.L1 - boy.L4 * math.sin(p)
        c3 = (rw * rw + zw * zw - boy.L2 ** 2 - boy.L3 ** 2) / (2.0 * boy.L2 * boy.L3)
        if c3 > 1.0 + 1e-12 or c3 < -1.0 - 1e-12:
            continue
        c3 = max(-1.0, min(1.0, c3))
        for s in (1.0, -1.0):
            t3r = s * math.acos(c3)
            t2r = math.atan2(zw, rw) - math.atan2(boy.L3 * math.sin(t3r), boy.L2 + boy.L3 * math.cos(t3r))
            t2 = math.degrees(t2r)
            t3 = math.degrees(t3r)
            t4 = phi - t2 - t3
            cozum = (_aci_normalize(t1), _aci_normalize(t2), _aci_normalize(t3), _aci_normalize(t4))
            if cozum not in cozumler:
                cozumler.append(cozum)
    return cozumler


def _sinira_uydur(t: tuple, sinirlar=EKLEM_SINIRLARI) -> Optional[tuple]:
    """Normalize açıyı ±360 kaydırarak sınır içine sokmayı dener (ör. θ2 = -170 ≡ 190 değil, ama 179.x)."""
    sonuc = []
    for v, (lo, hi) in zip(t, sinirlar):
        for k in (0.0, 360.0, -360.0):
            if lo - 1e-9 <= v + k <= hi + 1e-9:
                sonuc.append(v + k)
                break
        else:
            return None
    return tuple(sonuc)


def ulasilabilir_mi(x: float, y: float, z: float, sinirlar=EKLEM_SINIRLARI,
                    phi_adim: float = 1.0, boy: UzuvBoylari = NOMINAL,
                    phi: Optional[float] = None) -> Optional[tuple[float, float, float, float]]:
    """
    Ters kontrol: (x, y, z) noktasına eklem sınırları içinde ulaşan bir poz var mı?

    phi verilirse yalnız o uç yönelimi denenir; verilmezse -180..180 aralığı phi_adim ile taranır
    (pasif kolda uç yönelimi serbesttir). Bulunan ilk geçerli açı dörtlüsünü, yoksa None döndürür.
    """
    phi_listesi = [phi] if phi is not None else list(np.arange(-180.0, 180.0, phi_adim))
    for ph in phi_listesi:
        for c in ters_kinematik(x, y, z, float(ph), boy):
            uygun = _sinira_uydur(c, sinirlar)
            if uygun is not None:
                return uygun  # type: ignore[return-value]
    return None


# ---------------------------------------------------------------------------
# Çalışma alanı örnekleme
# ---------------------------------------------------------------------------
def eklem_izgarasi(sinirlar=EKLEM_SINIRLARI, adim: float = 1.0):
    """Pitch eksenleri (θ2, θ3, θ4) için 1-B ızgaralar döndürür (uç noktalar dahil)."""
    izg = []
    for lo, hi in sinirlar[1:]:
        n = int(round((hi - lo) / adim)) + 1
        izg.append(np.linspace(lo, hi, n))
    return izg


def calisma_alani_ornekle(sinirlar=EKLEM_SINIRLARI, adim: float = 1.0,
                          boy: UzuvBoylari = NOMINAL) -> Iterator[tuple]:
    """
    θ2 dilimleri halinde (bellek dostu) örnekleme yapar. Her dilim için
    (t2, T3, T4, r, z) verir; T3, T4, r, z aynı şekilli 2-B dizilerdir.
    θ1, r ve z'yi etkilemediği için örneklenmez (x = r·cosθ1, y = r·sinθ1).
    """
    g2, g3, g4 = eklem_izgarasi(sinirlar, adim)
    T3, T4 = np.meshgrid(g3, g4, indexing="ij")
    for t2 in g2:
        r, z = duzlemsel(t2, T3, T4, boy)
        yield float(t2), T3, T4, r, z


if __name__ == "__main__":
    # Hızlı kontrol: şartname test vektörleri
    for t in [(0, 0, 0, 0), (90, 0, 0, 0), (0, 90, 0, 0), (0, 45, -90, -45), (30, 30, -60, -60)]:
        x, y, z = ileri_kinematik(*t)
        print(f"theta={t} -> x={x:8.3f}  y={y:8.3f}  z={z:8.3f}")
