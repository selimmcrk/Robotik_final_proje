# Rapor Planı ve Ana Ölçü/Adet Tablosu (TEK DOĞRU KAYNAK)

Bu dosya Opus tarafından hazırlanan rapor planıdır. Bölümleri yazan alt ajanlar **buradaki adet, ölçü ve standartları
aynen kullanır**. Bir değer kodla çelişirse kodu (cad/uretec/RobotKolUretec.cs) esas alın ve çelişkiyi bölümün sonundaki
"Notlar / tutarsızlıklar" başlığına yazın. Değeri sessizce değiştirmeyin.

## Rapor iskeleti (son dosya: RAPOR.md)

| # | Bölüm | Yazan | Dosya |
|---|---|---|---|
| 0 | Kapak, özet, proje tanımı | Opus | birleştirmede |
| 1 | Robot kolun genel ölçüleri, kinematik, eklem sınırları, çalışma alanı | Alt ajan A | `01_olculer_kinematik.md` |
| 2 | 3D baskı parçaları kataloğu (her parçanın tüm ölçüleri ve unsurları, baskı ayarları, filament) | Alt ajan B | `02_baski_parcalari.md` |
| 3 | Standart mekanik parçalar, bağlantı elemanları (cıvata metrikleri), montaj sırası ve sıkma | Alt ajan C | `03_baglanti_montaj.md` |
| 4 | Elektronik malzemeler, ölçüleri, bağlantı şeması, sensör ve kart seçimi, doğruluk | Alt ajan D | `04_elektronik.md` |
| 5 | Ana malzeme listesi (BOM), sonuç ve ekler | Opus | birleştirmede |

### Yazım kuralları
* Türkçe, teknik rapor dili, Markdown. Ölçüler **mm**, açılar **derece**. Ondalık ayırıcı nokta.
* Başlık seviyesi: bölüm `##`, alt başlık `###`. Bölüm numarasını başlığa yazın (ör. `## 2. 3D Baskı Parçaları`).
* Tablolarda her satır tek bir parça veya ölçü olsun. Uydurma veri yok; kaynak kod, şartname veya analiz belgesine
  dayanmayan bir değer yazacaksanız "(tahmini)" veya "(doğrulanmadı)" ile işaretleyin.
* Koordinatlar: CAD'de Y yukarı. Kinematikte z yukarı. Kinematik y = −Z_SolidWorks.

## Kaynak dosyalar
* `cad/uretec/RobotKolUretec.cs`: tüm geometri (Olcu sınıfı + her parça fonksiyonu; `Ek(z0,z1,kes)` = sketch normali boyunca [z0,z1] aralığında extrude/cut).
* `docs/TASARIM_SPEC.md`: kinematik, eklem sınırları, pinler. `docs/SENSOR_MCU_ANALIZ.md`: sensör/MCU/hata bütçesi.
* `firmware/BAGLANTI.md`, `firmware/kol_pot/kol_pot.ino`, `firmware/kol_as5600/kol_as5600.ino`.
* `pc/calisma_alani_sonuc.txt`: çalışma alanı. `RAPOR.md`: önceki kısa rapor.
* `cad/stl/*.STL`, `cad/step/*.STEP`, `cad/parcalar/*.SLDPRT`, `cad/montaj/*.SLDASM`, görseller `cad/montaj/gorsel_*.png`.

## Ana değerler

### Kol boyutları
L1 = 200 (masa → omuz ekseni), L2 = 160, L3 = 140, L4 = 90 (bilek ekseni → Ø3 pim ucu). Erişim omuzdan 390.
Eklem sınırları (SolidWorks girişim testiyle): θ1 ±140° (pim + yay kanalı), θ2 −27.7°…+207.7°, θ3 ve θ4 ±117.7°.

### Üretec çıktısı: parçaların katı hacmi ve sınır kutusu (SolidWorks, mm)
| Parça | Adet | Sınır kutusu X×Y×Z | Katı hacim (cm³) |
|---|---|---|---|
| 01_Taban | 1 | 139.6 × 102.0 × 140.0 (X −69.6…70, Y 0…102) | 256.8 |
| 02_Govde_Kolon | 1 | 80 × 123 × 80 (Y 97…220) | 195.5 |
| 03_Kol1_Omuz_Dirsek | 1 | 196 × 40 × 37 (X −16…180) | 92.9 |
| 04_Kol2_Dirsek_Bilek | 1 | 176 × 40 × 37 (X −16…160) | 85.9 |
| 05_Uc_Efektor | 1 | 96.5 × 32 × 16 (X −16…80.5) | 29.9 |
| 06_Mil_Burcu | 1 | Ø11.5 × 22 (delik Ø8.4) | 1.1 |
| ~~07_Pot_Kaplin~~ | 0 | R3'te kaldırıldı → hazır kaplin K1 | — |
| 08_Pot_Braket (pot varyantı) | 4 | 42 × 42.6 × 24 | 5.0 |
| 09_Miknatis_Tutucu (AS5600 varyantı) | 4 | Ø18 × 15.5 | 3.2 |
| 10_AS5600_Braket (AS5600 varyantı) | 4 | 42 × 33.5 × 24 | 4.4 |
| 11_Ara_Pul | 6 | Ø11.5 × 3.5 (delik Ø8.4) | 0.2 |
| 12_Taret_Pulu | 1 | Ø11.5 × 1.0 (delik Ø8.4) | ~0.04 |

### Bağlantı elemanları (R3; ayrıntı docs/piyasa/REVIZYON_R3.md §B)
| Kod | Malzeme | Standart | Adet | Nerede |
|---|---|---|---|---|
| R1 | 608ZZ rulman 8×22×7 | DIN 625 | 8 | Her eksende 2 |
| K1 | Hazır esnek kaplin D19×L25, delik 6.35×8, M3 set | — | 4 | Pot mili ↔ mil ucu (P) |
| C1 | M8×60 altıgen başlı, tam dişli, 8.8 | DIN 933 | 3 | Omuz, dirsek, bilek; baş altı z=−20.1, uç z=+39.9 |
| C2 | M8 saplama 75 mm | DIN 975 | 1 | Taban; Y 38.6…113.6 |
| S1 | M8 nyloc | DIN 985 | 5 | 3 pitch + taret yuvası + taban alt |
| P1 | M8 pul 8.4×16×1.6 | DIN 125-A | 7 | Pitch 2'şer + taban alt somun |
| V1 | M3×45 imbus | DIN 912 | 8 | Pot braketi (P), 5.6 mm kavrama |
| V2 | M3×35 imbus | DIN 912 | 8 | AS5600 braketi (M), 4.7 mm kavrama |
| V3 | M3×5 set | DIN 916 | 4 | Mıknatıs tutucu mil set vidası (M) |
| V5 | 4×20 sunta vidası + M4 pul | — | 4 | Taban flanşı |
| D1 | Ø3×30 çelik pim | — | 1 | Uç |
| Y1/Y2 | Diş kilitleyici / epoksi | — | az | Taban somunları / pim, mıknatıs |
| B1 | Kablo bağı 2.5×100 | — | ~10 | Servis halkaları |

Sıkma: pitch nyloc elle ~1–1.5 N·m; taban saplaması iki somun + diş kilitleyici.
### Elektronik (varyanta göre)
Pot varyantı (P): 4× 10 kΩ lineer B10K pot, WH148 tipi, Ø17 flanş, M7×0.75 × 6.5 burç, Ø6 18T tırtıklı mil, **L15** (L20 de uyar). R2 revizyonu: docs/piyasa/REVIZYON_R2.md.
Pot mekanik açısı ~300°, elektriksel ~270–300°. Kart: Arduino Uno R4 Minima (önerilen) veya Arduino Nano. 4× 100 nF kondansatör (wiper–GND). Kaplin: hazır D19×L25 6.35×8 (L15 milde 7.5 mm, L20'de 12.5 mm kavrama).

AS5600 varyantı (M): 4× AS5600 modülü (yaygın mavi kart 23×23 mm, 7 pin: VCC, OUT, GND, DIR, SCL, SDA, GPO), 4× Ø6×2.5 diametrik NdFeB mıknatıs,
1× TCA9548A I²C çoklayıcı (0x70), ESP32 DevKit (ESP32-WROOM-32). Mıknatıs–çip boşluğu tasarımda 1.8 mm (datasheet 0.5–3).

Ortak: 1× Ø7 mini push buton (PBS-110, KAYDET, uç efektörde: Ø7.2 delik ve altında Ø12 cep), 1× SIFIRLA butonu, USB kablo,
6–8 damarlı ince esnek kablo (26–28 AWG silikon), kablo bağları, header/jumper kablolar, delikli pertinaks veya breadboard.
Pinler: P → pot wiper A0..A3, KAYDET D2, SIFIRLA D3 (INPUT_PULLUP). M → SDA 21, SCL 22, KAYDET GPIO27, SIFIRLA GPIO26, TCA kanal 0..3 = eksen 1..4.

### Malzeme (baskı)
PLA veya PLA+ (rijitlik, E ≈ 3.5 GPa) önerilir. Pullar ve kaplinler için PETG de kullanılabilir (darbe dayanımı). 0.4 nozul, 0.2 mm katman (kolon omuz yuvaları için 0.12–0.16 mm).
Uzuvlar: 5 duvar, %35–40 gyroid dolgu. Taban ve kolon: 4 duvar, %20–25 dolgu. Kaplin, tutucu, burç ve pullar: %100 dolgu.
PLA yoğunluğu 1.24 g/cm³.
