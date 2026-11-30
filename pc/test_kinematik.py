# -*- coding: utf-8 -*-
"""
kinematik.py birim testleri.

Çalıştırma:  python -m unittest -v test_kinematik     (pc klasörü içinden)
         veya python test_kinematik.py
"""

import math
import os
import random
import sys
import unittest

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import kinematik as k  # noqa: E402

TOL = 0.01  # mm

# Şartname Bölüm 2 test vektörleri: (θ1, θ2, θ3, θ4) -> (x, y, z)
SPEC_VEKTORLERI = [
    ((0, 0, 0, 0), (390.000, 0.000, 200.000)),
    ((90, 0, 0, 0), (0.000, 390.000, 200.000)),
    ((0, 90, 0, 0), (0.000, 0.000, 590.000)),
    ((0, 45, -90, -45), (212.132, 0.000, 124.142)),
    ((30, 30, -60, -60), (225.000, 129.904, 120.000)),
]


class TestIleriKinematik(unittest.TestCase):
    def test_sartname_vektorleri(self):
        for t, beklenen in SPEC_VEKTORLERI:
            with self.subTest(theta=t):
                xyz = k.ileri_kinematik(*t)
                for eksen, (h, b) in zip("xyz", zip(xyz, beklenen)):
                    self.assertAlmostEqual(h, b, delta=TOL, msg=f"{eksen} ekseni, theta={t}")

    def test_numpy_surumu_ayni(self):
        for t, beklenen in SPEC_VEKTORLERI:
            with self.subTest(theta=t):
                xyz = k.ileri_kinematik_np(*t)
                for h, b in zip(xyz, beklenen):
                    self.assertAlmostEqual(float(h), b, delta=TOL)

    def test_uzuv_boylari_parametre(self):
        boy = k.UzuvBoylari(L1=100, L2=50, L3=40, L4=30)
        x, y, z = k.ileri_kinematik(0, 0, 0, 0, boy)
        self.assertAlmostEqual(x, 120.0, delta=TOL)
        self.assertAlmostEqual(z, 100.0, delta=TOL)


class TestABMesafe(unittest.TestCase):
    def test_ayni_nokta_sifir(self):
        s = k.aci_ile_olcum((10, 20, 30, 40), (10, 20, 30, 40))
        self.assertAlmostEqual(s.mesafe, 0.0, delta=TOL)
        self.assertEqual(s.dt, (0.0, 0.0, 0.0, 0.0))

    def test_taban_90_derece(self):
        # (390,0,200) -> (0,390,200): |AB| = 390·√2 = 551.543 mm
        s = k.aci_ile_olcum((0, 0, 0, 0), (90, 0, 0, 0))
        self.assertAlmostEqual(s.dx, -390.0, delta=TOL)
        self.assertAlmostEqual(s.dy, 390.0, delta=TOL)
        self.assertAlmostEqual(s.dz, 0.0, delta=TOL)
        self.assertAlmostEqual(s.mesafe, 551.543, delta=TOL)
        self.assertEqual(s.dt, (90.0, 0.0, 0.0, 0.0))

    def test_omuz_dik(self):
        # (390,0,200) -> (0,0,590): |AB| = 390·√2
        s = k.aci_ile_olcum((0, 0, 0, 0), (0, 90, 0, 0))
        self.assertAlmostEqual(s.mesafe, 390 * math.sqrt(2), delta=TOL)
        self.assertEqual(s.dt, (0.0, 90.0, 0.0, 0.0))

    def test_vektor4_vektor5(self):
        # (212.132, 0, 124.142) -> (225, 129.904, 120)
        s = k.aci_ile_olcum((0, 45, -90, -45), (30, 30, -60, -60))
        self.assertAlmostEqual(s.dx, 12.868, delta=TOL)
        self.assertAlmostEqual(s.dy, 129.904, delta=TOL)
        self.assertAlmostEqual(s.dz, -4.142, delta=TOL)
        beklenen = math.sqrt(12.868 ** 2 + 129.904 ** 2 + 4.142 ** 2)
        self.assertAlmostEqual(s.mesafe, beklenen, delta=TOL)  # ≈ 130.605
        self.assertEqual(s.dt, (30.0, -15.0, 30.0, -15.0))

    def test_masa_uzerinde_iki_nokta(self):
        # Ters kinematikle masada (z=0) iki nokta seç: (250,0,0) ve (250,100,0) -> mesafe 100
        pa = k.ulasilabilir_mi(250, 0, 0)
        pb = k.ulasilabilir_mi(250, 100, 0)
        self.assertIsNotNone(pa)
        self.assertIsNotNone(pb)
        s = k.aci_ile_olcum(pa, pb)
        self.assertAlmostEqual(s.mesafe, 100.0, delta=TOL)
        self.assertAlmostEqual(s.dz, 0.0, delta=TOL)

    def test_simetrik_ve_ters_yon(self):
        ta, tb = (12, 34, -56, 20), (-40, 70, -30, -50)
        s1 = k.aci_ile_olcum(ta, tb)
        s2 = k.aci_ile_olcum(tb, ta)
        self.assertAlmostEqual(s1.mesafe, s2.mesafe, delta=1e-9)
        self.assertAlmostEqual(s1.dx, -s2.dx, delta=1e-9)
        self.assertEqual(tuple(-v for v in s1.dt), s2.dt)

    def test_ucgen_esitsizligi(self):
        rnd = random.Random(1)
        for _ in range(200):
            p = [tuple(rnd.uniform(lo, hi) for lo, hi in k.EKLEM_SINIRLARI) for _ in range(3)]
            ab = k.aci_ile_olcum(p[0], p[1]).mesafe
            bc = k.aci_ile_olcum(p[1], p[2]).mesafe
            ac = k.aci_ile_olcum(p[0], p[2]).mesafe
            self.assertLessEqual(ac, ab + bc + 1e-9)

    def test_r_satiri_bicimi(self):
        s = k.aci_ile_olcum((0, 0, 0, 0), (90, 0, 0, 0))
        alanlar = s.satir().split(",")
        self.assertEqual(alanlar[0], "R")
        self.assertEqual(len(alanlar), 9)
        self.assertAlmostEqual(float(alanlar[4]), 551.543, delta=TOL)

    def test_sarma_normalize(self):
        self.assertAlmostEqual(k.aci_farki(-170, 170, sarma=True), 20.0)
        self.assertAlmostEqual(k.aci_farki(170, -170, sarma=True), -20.0)
        self.assertAlmostEqual(k.aci_farki(-170, 170, sarma=False), -340.0)


class TestSimetri(unittest.TestCase):
    def setUp(self):
        self.rnd = random.Random(42)

    def _rastgele(self):
        return tuple(self.rnd.uniform(-180, 180) for _ in range(4))

    def test_taban_aynalama_y(self):
        # θ1 -> -θ1  =>  (x, y, z) -> (x, -y, z)
        for _ in range(100):
            t = self._rastgele()
            x, y, z = k.ileri_kinematik(*t)
            xm, ym, zm = k.ileri_kinematik(-t[0], *t[1:])
            self.assertAlmostEqual(x, xm, delta=1e-9)
            self.assertAlmostEqual(y, -ym, delta=1e-9)
            self.assertAlmostEqual(z, zm, delta=1e-9)

    def test_pitch_aynalama_z(self):
        # θ2,θ3,θ4 -> -θ2,-θ3,-θ4  =>  r aynı, (z − L1) işaret değiştirir
        for _ in range(100):
            t = self._rastgele()
            x, y, z = k.ileri_kinematik(*t)
            xm, ym, zm = k.ileri_kinematik(t[0], -t[1], -t[2], -t[3])
            self.assertAlmostEqual(x, xm, delta=1e-9)
            self.assertAlmostEqual(y, ym, delta=1e-9)
            self.assertAlmostEqual(z - k.L1, -(zm - k.L1), delta=1e-9)

    def test_taban_donmesi_yaricap_ve_z_korur(self):
        # θ1 değişince yatay yarıçap ve z sabit kalır
        for _ in range(100):
            t = self._rastgele()
            x, y, z = k.ileri_kinematik(*t)
            t1b = self.rnd.uniform(-180, 180)
            xb, yb, zb = k.ileri_kinematik(t1b, *t[1:])
            self.assertAlmostEqual(math.hypot(x, y), math.hypot(xb, yb), delta=1e-9)
            self.assertAlmostEqual(z, zb, delta=1e-9)

    def test_geri_katlama_esdegerligi(self):
        # (θ1+180, 180−θ2, −θ3, −θ4) aynı noktayı verir (kol arkaya katlanmış)
        for _ in range(100):
            t = self._rastgele()
            p1 = k.ileri_kinematik(*t)
            p2 = k.ileri_kinematik(t[0] + 180, 180 - t[1], -t[2], -t[3])
            for a, b in zip(p1, p2):
                self.assertAlmostEqual(a, b, delta=1e-9)

    def test_erisim_kuresi(self):
        # Omuz ekseninden uzaklık asla L2+L3+L4'ü geçemez
        for _ in range(500):
            t = self._rastgele()
            x, y, z = k.ileri_kinematik(*t)
            self.assertLessEqual(math.sqrt(x * x + y * y + (z - k.L1) ** 2), k.NOMINAL.erisim + 1e-9)


class TestJacobianVeTersKinematik(unittest.TestCase):
    def test_jacobian_sayisal_turev(self):
        rnd = random.Random(7)
        h = 1e-6  # derece
        for _ in range(50):
            t = [rnd.uniform(-170, 170) for _ in range(4)]
            J = k.jacobian(*t)
            for i in range(4):
                tp = list(t); tp[i] += h
                tm = list(t); tm[i] -= h
                pp = np.array(k.ileri_kinematik(*tp))
                pm = np.array(k.ileri_kinematik(*tm))
                sayisal = (pp - pm) / (2 * math.radians(h))
                np.testing.assert_allclose(J[:, i], sayisal, atol=1e-3)

    def test_adc_hatasi_vektorel_ile_ayni(self):
        rnd = random.Random(3)
        for _ in range(50):
            t = [rnd.uniform(-170, 170) for _ in range(4)]
            tek = k.adc_hatasi(*t)
            vek, _ = k.adc_hatasi_np(t[1], t[2], t[3])
            self.assertAlmostEqual(tek, float(vek), delta=1e-9)

    def test_adc_hatasi_gergin_kol(self):
        # θ=0: taban katkısı 390·δ (düzleme dik), pitch katkısı (390+230+90)·δ (düşey)
        d = math.radians(k.ADC_ADIM_DERECE)
        beklenen = math.hypot(390 * d, 710 * d)
        self.assertAlmostEqual(k.adc_hatasi(0, 0, 0, 0), beklenen, delta=1e-6)

    def test_ters_kinematik_gidis_donus(self):
        rnd = random.Random(11)
        for _ in range(300):
            t = [rnd.uniform(lo, hi) for lo, hi in k.EKLEM_SINIRLARI]
            p = k.ileri_kinematik(*t)
            phi = t[1] + t[2] + t[3]
            cozumler = k.ters_kinematik(*p, phi)
            self.assertTrue(cozumler)
            for c in cozumler:
                q = k.ileri_kinematik(*c)
                for a, b in zip(p, q):
                    self.assertAlmostEqual(a, b, delta=1e-6)

    def test_ulasilabilirlik(self):
        self.assertIsNotNone(k.ulasilabilir_mi(300, 50, 0))       # masada, erişim içinde
        self.assertIsNone(k.ulasilabilir_mi(600, 0, 0))           # çok uzak
        self.assertIsNone(k.ulasilabilir_mi(0, 0, 200 + 400))     # L2+L3+L4=390 < 400
        sonuc = k.ulasilabilir_mi(200, -120, 30)
        self.assertIsNotNone(sonuc)
        self.assertTrue(k.sinirlar_icinde(sonuc))
        for a, b in zip(k.ileri_kinematik(*sonuc), (200, -120, 30)):
            self.assertAlmostEqual(a, b, delta=TOL)


if __name__ == "__main__":
    unittest.main(verbosity=2)
