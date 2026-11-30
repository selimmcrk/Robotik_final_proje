import numpy as np
L1, L2, L3, L4 = 200.0, 160.0, 140.0, 90.0
D = np.array([L2 + L3 + L4, L2 + L3 + L4, L3 + L4, L4])  # eksen->uc max mesafe (mm)
SUM = D.sum()

def fk(t):
    t1, t2, t3, t4 = np.radians(t)
    s2, s23, s234 = t2, t2 + t3, t2 + t3 + t4
    r = L2*np.cos(s2) + L3*np.cos(s23) + L4*np.cos(s234)
    return np.array([r*np.cos(t1), r*np.sin(t1), L1 + L2*np.sin(s2) + L3*np.sin(s23) + L4*np.sin(s234)])

# test vektorleri
for t, exp in [((0,0,0,0),(390,0,200)),((90,0,0,0),(0,390,200)),((0,90,0,0),(0,0,590)),
               ((0,45,-90,-45),(212.132,0,124.142)),((30,30,-60,-60),(225.0,129.904,120.0))]:
    assert np.allclose(fk(t), exp, atol=1e-3), (t, fk(t))
print("FK test vektorleri OK")

# Sayisal Jacobian ile en kotu durum dogrulamasi
rng = np.random.default_rng(1)
signs = np.array(np.meshgrid(*[[-1,1]]*4)).reshape(4,-1).T
def worst_tip(dth_deg, n=20000):
    best = 0; best_lin = 0
    for _ in range(n):
        t = rng.uniform([-180,-30,-150,-120],[180,150,150,120])
        p0 = fk(t)
        J = np.zeros((3,4))
        for i in range(4):
            dt = np.zeros(4); dt[i] = 1e-4
            J[:,i] = (fk(t+dt)-p0)/np.radians(1e-4)
        dr = np.radians(dth_deg)
        e = max(np.linalg.norm(J @ (s*dr)) for s in signs)
        best = max(best, e)
        best_lin = max(best_lin, sum(np.linalg.norm(J[:,i])*dr[i] for i in range(4)))
    return best, best_lin

d1 = np.ones(4)
w, wl = worst_tip(d1, 4000)
print(f"1 derece tum eksenlerde: sayisal en kotu |e|={w:.2f} mm, lineer toplam={wl:.2f} mm, analitik ust sinir={SUM*np.pi/180:.2f} mm")

E = 300.0  # elektriksel aci (kotu durum; 270 icin oran 0.9)
cases = [
  ("Nano/Uno R3 10-bit, pot 300 deg", E/1024),
  ("Nano/Uno R3 10-bit, pot 270 deg", 270/1024),
  ("Uno R4 14-bit, pot 300 deg", E/16384),
  ("Uno R4 ~12-bit etkin, pot 300 deg", E/4096),
  ("ESP32 12-bit nominal, pot 300 deg", E/4096),
  ("ESP32 ~9-bit etkin + %70 kullanilabilir aralik", E/(512*0.70)),
  ("ADS1115 16-bit (FSR 4.096V, pot 3.3V -> 26400 kod)", E/(3.3/125e-6)),
  ("ADS1115 16-bit (FSR 6.144V, pot 5V -> 26667 kod)", E/(5.0/187.5e-6)),
  ("AS5600 12-bit (360/4096)", 360/4096),
  ("AS5048A / MT6701 14-bit (360/16384)", 360/16384),
  ("KY-040 20 adim/tur", 18.0),
]
print("\n| Yontem | 1 LSB (deg) | Uc, lineer toplam 1 LSB (mm) | Uc, RSS (mm) | +-1/2 LSB lineer (mm) |")
for name, lsb in cases:
    r = np.radians(lsb)
    lin = SUM*r
    rss = np.sqrt(((D*r)**2).sum())
    print(f"| {name} | {lsb:.4f} | {lin:.3f} | {rss:.3f} | {lin/2:.3f} |")

print("\nPot lineerlik hatasi (tam olcek 300 deg uzerinden):")
for pct in [2.0, 1.0, 0.5, 0.2]:
    dd = E*pct/100
    r = np.radians(dd)
    print(f"  +-{pct}% -> +-{dd:.2f} deg/eksen -> uc lineer {SUM*r:.1f} mm, RSS {np.sqrt(((D*r)**2).sum()):.1f} mm")
print("AS5600 INL +-1 deg -> uc lineer %.1f mm, RSS %.1f mm" % (SUM*np.radians(1), np.sqrt(((D*np.radians(1))**2).sum())))
print("AS5600 INL +-0.25 deg (cok noktali kalibrasyon sonrasi varsayim) -> %.1f mm" % (SUM*np.radians(0.25)))
print("Bosluk (backlash) 0.5 deg/eksen -> %.1f mm" % (SUM*np.radians(0.5)))
print("Uzuv boyu hatasi 0.5 mm/uzuv (L2..L4) -> en fazla %.1f mm" % (1.5))
print("D =", D, "toplam", SUM)
