# 4 Eksenli Pasif Robot Kol — Tasarım Şartnamesi (tek doğru kaynak)

Bu dosya mekanik, kinematik ve elektronik tarafın ortak referansıdır. Firmware, PC yazılımı ve CAD
bu değerleri kullanır. Ölçüler **mm**, açılar **derece** (kodda radyana çevrilir).

## 1. Mekanik yapı (ders çizimine göre)

Motor yok, kol elle hareket ettirilir. 4 döner eksen (4R):

| Eksen | Ad | Dönme ekseni | Açı tanımı |
|---|---|---|---|
| θ1 | Taban (yaw) | Düşey z ekseni (n3¹) | x ekseninden itibaren, yukarıdan bakınca saat yönü tersi (+) |
| θ2 | Omuz (pitch) | Yatay (n1²) | Yataydan itibaren, yukarı kaldırma (+) |
| θ3 | Dirsek (pitch) | Yatay (n1³), çift rulman | Kol-2 doğrultusuna göre bağıl, yukarı (+) |
| θ4 | Bilek (pitch) | Yatay (n1⁴) | Kol-3 doğrultusuna göre bağıl, yukarı (+) |

Tüm pitch eksenleri birbirine paraleldir; θ1 = 0 iken kol düzlemi x–z düzlemidir. Yanal ofset yoktur
(çatal–dil (fork–tongue) mafsallar kolu tek düzlemde tutar).

### Uzuv boyları (nominal, baskıdan sonra kumpasla ölçülüp firmware'e girilmeli)

| Sembol | Değer | Açıklama |
|---|---|---|
| L1 | 200 | Masa yüzeyi → omuz ekseni yüksekliği |
| L2 | 160 | Omuz ekseni → dirsek ekseni |
| L3 | 140 | Dirsek ekseni → bilek ekseni |
| L4 | 90  | Bilek ekseni → uç nokta (A/B ölçüm ucu) |

### Mekanik eklem sınırları (SolidWorks girişim testiyle doğrulandı)

| Eksen | Sınır | Neyle sınırlı | Pot montajında orta konum |
|---|---|---|---|
| θ1 | ±140° | Taban pimi + taret yay kanalı | θ1 = 0 |
| θ2 | −27.7° … +207.7° | Kol-1 gövdesi ↔ kolon üstü | **θ2 = 90°** (kol dik) |
| θ3, θ4 | ±117.7° | Gövde ↔ boyunduruk | θ = 0 (düz) |

Potların mekanik aralığı ~300° (±150°) olduğu için tüm aralıklar potun içinde kalır. Bunun koşulu, pot
yukarıdaki orta konumda takılmış olmasıdır.

## 2. İleri kinematik (koordinat tablası çerçevesi R')

Orijin: taban dönme ekseninin masa yüzeyini kestiği nokta. z yukarı, x kolun θ1=0 yönü, y sağ el kuralı.

```
s2   = θ2
s23  = θ2 + θ3
s234 = θ2 + θ3 + θ4
r = L2·cos(s2) + L3·cos(s23) + L4·cos(s234)
x = r·cos(θ1)
y = r·sin(θ1)
z = L1 + L2·sin(s2) + L3·sin(s23) + L4·sin(s234)
```

A ve B konumları arası:

```
Δx = xB − xA,  Δy = yB − yA,  Δz = zB − zA
|AB| = sqrt(Δx² + Δy² + Δz²)
Δθi = θi(B) − θi(A)        (i = 1..4, eksen başına dönülen açı)
```

Test vektörleri (L1=200, L2=160, L3=140, L4=90):

| θ1 | θ2 | θ3 | θ4 | x | y | z |
|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 390.000 | 0.000 | 200.000 |
| 90 | 0 | 0 | 0 | 0.000 | 390.000 | 200.000 |
| 0 | 90 | 0 | 0 | 0.000 | 0.000 | 590.000 |
| 0 | 45 | -90 | -45 | 113.137+98.995+0 = 212.132 | 0.000 | 200+113.137−98.995−90 = 124.142 |
| 30 | 30 | -60 | -60 | (138.564+121.244+0)·cos30 = 225.000 | 129.904 | 200+80−70−90 = 120.000 |

## 3. Sensörler

Her eksenin mili bir M8 cıvatadır (pitch: M8×60 DIN 933; taban: M8 saplama 75 mm); mil, hareketli uzuvla birlikte
döner ve ucu nyloc somundan ~11.8 mm taşar. Sensör, sabit uzuva vidalanan bir braket üzerindedir ve mil ucuna geçen
**hazır 6.35×8 esnek kaplin** (D19×L25, pot) veya baskı mıknatıs tutucu (Ø8.2 delik + M3 set, AS5600) ile miline
bağlanır (R3; bkz. docs/revizyonlar/REVIZYON_R3.md). Sensör kabloları uzuvlardaki kablo kanallarından geçer. Aynı braket deseni (eksenden ±16 mm'de 2× M3) dört eksende de ortaktır.

### Varyant P — Potansiyometre (hocanın önerisi)
* 4 × 10 kΩ lineer (B10K) döner pot WH148, L15 (L20 de uyar): Ø17 flanş, M7×0.75 × 6.5 burç, Ø6 18T tırtıklı mil,
  tırnak merkezden 7.8 mm (datasheet: KLS4-WH148, Alpha RV16AF; bkz. docs/revizyonlar/REVIZYON_R2.md).
* Uçlar 5V/GND, orta uç (wiper) ADC'ye. Oran-metrik ölçüm (ADC referansı = pot besleme).
* Elektriksel açı ≈ 270–300°. Montajda pot, eksenin çalışma aralığının ortasına hizalanmalı.

### Varyant M — AS5600 manyetik enkoder (önerilen alternatif)
* 4 × AS5600 modül + Ø6×2.5 mm diametrik mıknatıs. 12 bit (4096 adım/tur, 0.088°), temassız, 360°.
* Hepsi aynı I²C adresinde (0x36) → TCA9548A I²C çoklayıcı (0x70), kanal 0..3 = eksen 1..4.
* Okunacak register: RAW ANGLE 0x0C (üst 4 bit) / 0x0D (alt 8 bit). STATUS 0x0B: bit5 MD (mıknatıs var),
  bit4 ML (zayıf), bit3 MH (güçlü).

## 4. Mikrodenetleyici ve pinler

### Varyant P — Arduino Nano / Uno (ATmega328P) veya Uno R4 Minima/WiFi
| Sinyal | Pin |
|---|---|
| Pot θ1..θ4 wiper | A0, A1, A2, A3 |
| Uç butonu "KAYDET" (A, sonra B) | D2 (INPUT_PULLUP, buton GND'ye) |
| "SIFIRLA / kalibrasyon" butonu | D3 (INPUT_PULLUP) |
| LCD 2004 + PCF8574 I²C (kutu kapağında; adres 0x27 / 0x3F otomatik) | A4 (SDA), A5 (SCL) |

### Varyant M — ESP32 DevKit (ESP32-WROOM-32)
| Sinyal | Pin |
|---|---|
| I²C SDA / SCL (TCA9548A) | GPIO21 / GPIO22 |
| Uç butonu "KAYDET" | GPIO27 (INPUT_PULLUP) |
| "SIFIRLA" butonu | GPIO26 (INPUT_PULLUP) |

## 5. Kullanım akışı

1. Açılışta canlı açı ve uç koordinatı seri porttan (115200 baud) yayınlanır.
2. Uç butonuna 1. basış → mevcut konum **A** olarak kaydedilir.
3. Kol elle B'ye götürülür, 2. basış → **B** kaydedilir; Δx, Δy, Δz, |AB| ve Δθ1..4 hesaplanıp yazdırılır.
4. 3. basış yeni bir ölçüm başlatır (yeni A).

Seri protokol (satır tabanlı, ondalık nokta, virgülle ayrılmış):

```
J,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>              # canlı, ~20 Hz
A,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>              # A kaydedildi
B,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>              # B kaydedildi
R,<dx>,<dy>,<dz>,<dist>,<dt1>,<dt2>,<dt3>,<dt4> # sonuç
# ile başlayan satırlar: insan için açıklama/log
```

## 6. Kalibrasyon

Her eksen için açı = işaret × (ham − ham_sıfır) × kazanç.
* Pot: iki bilinen açıda (ör. 0° ve 90°, gönye/açı ölçer veya baskılı kalibrasyon şablonu) ham ADC kaydedilir →
  kazanç = 90° / (ham90 − ham0), ham_sıfır = ham0.
* AS5600: kazanç sabit 360/4096; yalnızca ham_sıfır ve işaret belirlenir; sarma (wrap) ±180°'ye normalize edilir.
* Sıfır pozu: kol tamamen yatay ve ileri (θ1=θ2=θ3=θ4=0).
