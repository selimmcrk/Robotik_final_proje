# 03 – Elektronik Parçalar: Piyasa ve Ölçü Araştırması

Tarih: Kasım 2026 (araştırma 29.11.2026). Fiyatlar sayfa görüntüsü anındaki listelerdir (TL, ayrı belirtilmedikçe KDV dahil değil "+KDV" yazıldı); değişebilir. Satın alma yapılmadı.
Güven düzeyi: **Y** = yüksek (satıcı/üretici sayfası, birden çok kaynak), **O** = orta (tek satıcı sayfası), **D** = düşük (dolaylı/benzer ürün).
Önemli: Satıcı sitelerinin (Motorobit, direnc.net) ürün sayfaları araçla okunamadı (sayfa şablonu yüklenmedi); onlardan gelen veriler arama özetlerinden. Kendi parçanız gelince **kumpasla ölçün**; özellikle PBS-110 ve AS5600 modülü.

---

## 1. KAYDET butonu – PBS-110 "7 mm mini push buton"

### Ölçüler
| Ölçü | Değer | Kaynak | Güven |
|---|---|---|---|
| Montaj deliği | Ø7 mm (diş M7x0.75, "recommended mounting ø7") | [Tinytronics](https://www.tinytronics.nl/en/switches/manual-switches/push-buttons-and-switches/black-button-7mm), [MiniScience PBS110D](https://shop.miniscience.com/PBS110D), [OpenELab](https://openelab.io/products/pushbutton-switch-pbs-110) | Y |
| Maks. panel kalınlığı | 3.0 mm | Tinytronics, MiniScience | O (2 satıcı, resmi datasheet yok) |
| Diş boyu | 5.5 mm | Tinytronics | O |
| Toplam uzunluk | 27 mm (MiniScience) / Z=21 mm (Tinytronics) – **çelişkili** | yukarıdakiler | D |
| Derinlik | 16 mm (MiniScience) | MiniScience | D |
| Gövde dış ölçü | 10 × 10 × 21 mm (X×Y×Z, hangisi ne belirtilmemiş) | Tinytronics | D |
| Altıgen somun ölçüsü | **bulunamadı** (kutuda 1 somun + 1 yıldız/kilit rondela) | – | – |
| Bacak boyu | **bulunamadı** | – | – |
| Buton başı çapı/yüksekliği | **bulunamadı** (Tinytronics 10 mm olabilir, doğrulanmadı) | – | – |
| Tip | Momentary (anlık), SPST, 1NO; 250 VAC 1 A | [Sigmanortec](https://sigmanortec.ro/en/non-latching-push-button-pbs-110-7mm-no-white), [Robotistan](https://www.robotistan.com/anlik-basmali-buton-pbs-110-mavi) | Y |

Notlar: OpenELab başlığında "6/7MM hole" geçiyor (bazı varyantlar 6 mm delik); satıcıdan Ø7 teyit edin. Robotistan'da ayrıca **NC** varyantı (PBS-110 NC) var; **NO** olanı alın. Üretici kodu Robotistan'da "PBS-105 / PBS-110" (aynı aile).

### TR satıcı / fiyat / stok
- Robotistan PBS-110 (mavi, ürün kodu 24920): 7.72 TL +KDV / 9.26 TL KDV dahil; **stokta yok** görünüyordu (sarı/yeşil/siyah sayfaları var, siyah stok dışı). [Link](https://www.robotistan.com/anlik-basmali-buton-pbs-110-mavi)
- Robotistan PBS-110 NC siyah: 11.01 TL KDV dahil (NC – istenmeyen tip). 
- Robo90 PBS-110 (sarı/beyaz, NO): ~11.76 TL KDV dahil. [Link](https://www.robo90.com/pbs-110-on-off-yuvarlak-anahtar-sari-nonormalde-acik)
- Fiyat aralığı: ~9–12 TL. Motorobit/direnc.net/Samm/Hepsiburada/Trendyol bu parça için doğrulanamadı.

### Karşılaştırma (tasarım: Ø7.2 delik, Ø12 cep, cep ~21 mm, üstte 3 mm panel)
| Ölçü | Tasarım | Gerçek | Uyumlu mu | Öneri |
|---|---|---|---|---|
| Delik çapı | Ø7.2 | Ø7 (M7x0.75) | Evet (0.2 mm boşluk) | 3D baskıda delik küçülürse Ø7.3 düşünün |
| Panel kalınlığı | 3 mm | maks. 3.0 mm | **Sınırda** | Diş boyu 5.5 mm: somun + rondela + 3 mm panel sığmalı. Paneli 2.5–3 mm tutun veya denemelik baskı yapın |
| Cep derinliği | ~21 mm | gövde ~21 mm (Tinytronics) veya 27 mm (MiniScience, çelişkili) | **Belirsiz** | Parça gelince panel altı derinliği ölç; 27 mm ise cep ≥ 24–25 mm gerekir. Bacak payı +5 mm bırak |
| Cep çapı | Ø12 | somun ölçüsü bilinmiyor; gövde ~10 mm | Muhtemelen (somun köşegeni ≤12 ise) | Parçayı ölç; somun ≥ 11 mm ise Ø13 yap |
| Momentary | gerekli | Evet (NO) | Evet | NO ürün seç |

### Alternatifler (ölçülerle)
- **R13-507**: "12 mm" **değil**; kaynaklara göre 16 mm panel montajlı (M16/Ø16 delik), maks. panel 6 mm ([TME](https://www.tme.eu/ee/details/ps507a-bb/standardsed-lulitid/sci/r13-507a-05/), [Comet](https://store.comet.bg/en/Catalogue/Product/17664), [Grobotronics](https://grobotronics.com/momentary-button-16mm-panel-mount-red-el.html?sl=en)). Tasarımdaki Ø12 cep/Ø7 delik için **uyumsuz**. TR fiyatı bulunamadı.
- **R13-502 12 mm** (2 pin momentary): [Gorsu Elektronik](https://gorsuelektronik.com/en-product-blue-r13-502-12mm-2-pin-momentary-self-reset-round) 12 mm olduğu söyleniyor; delik ölçüsü ve fiyat doğrulanmadı.
- **Lumberg PBS-001B** 12 mm kesim: ithal/pahalı, TR stok doğrulanmadı.
- **PBS-33B**: bu araştırmada kaynak bulunamadı.
- **6×6 tact** panelde tek başına kullanılamaz (alt parça 2. bölüm).

---

## 2. SIFIRLA butonu – 6×6 tact switch

Gövde 6×6 mm; yükseklik seçenekleri (TR'de bulunan): 4.3, 5, 6, 7, 8, 9, 10, 11, 12, 13 mm (4 pin ve 2 pin versiyonlar). **9.5 mm bulunamadı.** Kaynaklar: [Robotistan 200'lü set](https://www.robotistan.com/6x6-tact-switch-4-pin-button-set-200-pieces-10-different-sizes-en), [direnc.net 6×6](https://www.direnc.net/6x6-tact-switch), [Motorobit 6x6x9](https://motorobit.com/6x6x9mm-4-pin-push-button-tact-switch). Güven: O (yükseklikler ürün adlarından; "yükseklik" bazı satıcılarda başlıksız gövde+kafa toplamı, tek tek ölç).

Fiyat (arama özeti, KDV durumu belirsiz): direnc.net 4 pin: 4.3/5 mm 1.38 TL, 8 mm 1.48 TL, 9 mm 1.48 TL, 13 mm 1.59 TL, 7 mm 3.28 TL; 2 pin 1.59–2.12 TL. Motorobit 5 mm 1.30 TL, 8 mm 1.40 TL (KDV dahil). Robotistan 200'lü 10 boy set: 141.48 TL +KDV / 169.77 TL KDV dahil (deneme için en pratik).
Öneri: tasarımdaki yüksekliğin ±2 mm'sini kapsayan set (Robotistan 200'lü) veya 3 farklı boydan 2'şer adet al. Tasarım değerini bu dosyaya bilgi verilmediği için karşılaştırma tablosu yapılamadı (tasarım yüksekliği kullanıcı tarafından verilmedi).

---

## 3. Arduino Uno R4 Minima ve Arduino Nano

### Uno R4 Minima
- Robotistan (kod 23652, SKU ABX00080): 1.149,68 TL +KDV / **1.379,62 TL KDV dahil**; **stokta yok** (haber ver seçeneği). Sayfa "orjinal-arduino" yolu ve Arduino markası gösteriyor; açık "orijinal" beyanı yok → satıcıdan teyit. [Link](https://www.robotistan.com/arduino-unor4minima-en)
- Samm Market: 802–901 TL +KDV (962–1.082 TL KDV dahil); bir listede stok yok. [Link](https://market.samm.com/arduino-uno-r4-minima-en)
- Fiyat aralığı: ~960–1.380 TL. Motorobit için sonuç çıkmadı.
- Ölçü: Robotistan 68.85 × 53.34 mm (resmi Arduino 68.6 × 53.4 mm; fark ölçü yuvarlama). Güven Y.
- 5 V mantık/devre; VIN 6–24 V; **14 bit ADC** (Robotistan sayfası). Not (genel bilgi, bu oturumda sayfadan doğrulanmadı): varsayılan okuma 10 bit, 14 bit için `analogReadResolution(14)` çağrılır.

| Ölçü | Tasarım | Gerçek | Uyumlu mu | Öneri |
|---|---|---|---|---|
| Kart ölçüsü | 68.6×53.4 | 68.85×53.34 (satıcı) | Evet | Boşluğu ≥0.5 mm bırak |
| ADC | 14 bit | 14 bit | Evet | Kodda çözünürlüğü ayarla |
| Gerilim | 5 V | 5 V | Evet | – |

### Arduino Nano
- **Orijinal Nano** TR'de fiyatı bu araştırmada bulunamadı.
- Klon CH340 (Robotistan, kod 13958): 185.76 TL +KDV / 222.91 TL KDV dahil; stokta yok görünüyordu. Ölçü **18.5 × 43.2 mm** (Robotistan sayfası; resmi 18×45 mm'ye göre biraz farklı – bu yaygın klon için doğru). [Link](https://www.robotistan.com/nano-development-board-compatible-with-arduino-usb-cable-gift-usb-chip-ch340)
- Diğerleri: Robo90 ~220 TL, Samm 265 TL, Trendyol (Robotistan) 407–427 TL.
- ATmega328P, 5 V, 10 bit ADC (14 bit değil), 8 analog pin (A0–A7). Windows 7/macOS'ta CH340 sürücüsü gerekebilir.

| Ölçü | Tasarım | Gerçek | Uyumlu mu | Öneri |
|---|---|---|---|---|
| Nano ölçüsü | 18×45 | 18.5×43.2 (klon) | Uzunlukta evet, genişlikte 0.5 mm fazla | Cep genişliği ≥19.5 mm |

---

## 4. ESP32 DevKit V1 (WROOM-32)

- **30 pin DOIT DevKit V1**: yaklaşık 28.2 × 51.8 mm ([Mischianti](https://mischianti.org/doit-esp32-devkit-v1-high-resolution-pinout-and-specs/)); Tokopedia satıcıları 28.5 × 52 mm. Güven: O.
- **38 pin DevKitC V4 tarzı**: bir TR satıcısı 27 × 52 mm yazıyor ([Idefix](https://www.idefix.com/esp32-d-wifi-bluetooth-gelistirme-karti-devkitc-v4-38-pin-yesil-pcb-usb-kablo-dahil-p-27656792)); resmi DevKitC V4 ≈ 54.4 × 27.9 mm (genel bilgi, doğrulanmadı). Güven: D. Klonlar arasında pin sıra/mm farkı çok; **kart gelince ölç**.
- Montaj delikleri: genelde yok/var değişken; bulunamadı.
- Fiyat: Motorobit "ESP32 DEV KIT V1" 375.95 TL +KDV / 451.14 TL KDV dahil; Robotistan ESP32-S 359.68 TL +KDV / 431.61 TL KDV dahil (sayfada 30 pin/38 pin tutarsız, bir anlık 405 TL); Idefix 38 pin 1.051 TL (pahalı). Aralık ~430–460 TL (düz kart). Güven: O. Pin sayısı satıcıda net değil; sipariş öncesi sor.

| Ölçü | Tasarım | Gerçek | Uyumlu mu | Öneri |
|---|---|---|---|---|
| Kart (30 pin) | – | 28.2–28.5 × 51.8–52 | – | Cebi 30×54 yap |
| Kart (38 pin) | – | 27–28 × 52–54.4 | – | Her ikisini kapsayan 30×55 cep |
(Tasarım ESP32 ölçüsü kullanıcı tarafından verilmedi.)

---

## 5. AS5600 manyetik enkoder modülü

### TR satış ve fiyat
- Motorobit: 137,70 TL +KDV (hepsiburada'da da Motorobit satıcısı) ([Link](https://www.motorobit.com/as5600-magnetic-induction-angle-measurement-sensor)); Trendyol (genel marka): ~305 TL; Hepsiburada Roboyol/Alkatronik: fiyat değişken. Çiçeksepeti/Robiz de var. Robotistan'da sonuç çıkmadı. Paket: modül + 7 pin header + 1 mıknatıs (Roboyol açıklaması). Fiyat aralığı ~165–305 TL. Güven O.

### Ölçüler
| Ölçü | Değer | Kaynak | Güven |
|---|---|---|---|
| Kart | **23 × 23 mm** | [Tinytronics](https://www.tinytronics.nl/en/sensors/magnetic-field/as5600-magnetic-angle-sensor-encoder-module), Motorobit/Robiz/Çiçeksepeti özetleri | Y (yaygın mavi/siyah kart) |
| Montaj delik çapı | 3.7 mm | Tinytronics | O |
| Delik aralığı | **bulunamadı** (tasarımdaki 25 mm doğrulanamadı) | – | – |
| Pin aralığı | 2.54 mm; 7 pin başlık (I2C + PWM + analog) | Tinytronics, Roboyol | O |
| Pin sırası | **doğrulanamadı** (tipik: VCC, GND, SCL, SDA, DIR, PGO/PWM, OUT) – kartın serigrafisinden kontrol edin | – | – |
| Çip konumu | **bulunamadı**; tipik olarak kart merkezinde/alt yüzeyin merkezinde olması beklenir, doğrulanmadı | – | – |
| Mıknatıs | 1 adet diametral mıknatıs; çap/kalınlık yazılmamış (6×2.5 tipik, **doğrulanmadı**) | Tinytronics, Roboyol | D |
| Mıknatıs–çip mesafesi | ≤ ~2 mm (Tinytronics), Adafruit ≤3 mm | Tinytronics, [Adafruit](https://learn.adafruit.com/adafruit-as5600-magnetic-angle-sensor.md?view=all) | O |
| Gerilim | 3.3 V varsayılan; 5 V için R1 sökülür | Tinytronics | O |

Diğer kartlar (karıştırmayın): Soldered 22×22, 2×M3; RaccoonLab 17.2×18; Elecrow AS5601 20×13.5, 15 mm delik aralığı; Seeed Grove modül başka boyut.

### Karşılaştırma (tasarım: braket altına yapıştırılan kart, 23×23 alan, iki ayak arası 25 mm)
| Ölçü | Tasarım | Gerçek | Uyumlu mu | Öneri |
|---|---|---|---|---|
| Kart ölçüsü | 23×23 | 23×23 | Evet, ama fiziksel boşluk yok | Alanı 24×24 yap; yapıştırılacaksa kart tolerans ±0.5 |
| Montaj deliği aralığı | 25 mm ayak | bilinmiyor (kart 23 mm olduğundan delikler ≤23 mm) | **Belirsiz** | 25 mm ayaklar delik yerine kart dışında kalıyorsa ayak aralığı kart kenarlarına çarpmaz mı kontrol et; delik aralığını ölçüp gerekirse esnet |
| Çip merkezde | varsayım | doğrulanamadı | Belirsiz | Gelen kartta çip merkezini ölç; mıknatıs mili çipe hizalanmalı |
| Mıknatıs | ?Ø6×2.5 | satıcı vermiyor | Belirsiz | Gelen mıknatısı ölç; hava aralığı 1–2 mm tasarla |

---

## 6. TCA9548A modül
- Kart: 31 × 22 mm (Trendyol Alkatronik); Adafruit sürümü 30.6 × 17.6 × 2.7 mm; AZ-Delivery 20 × 30 mm; Pi Hut 54×38 mm. Güven: O. Modüle göre değişir → **alınacak modeli ölç**. Çalışma 2.3–5.5 V.
- Fiyat: direnc.net (DirencNet markası, DSTK7032) 48.43 TL +KDV / 58.12 TL KDV dahil ([Link](https://www.direnc.net/tca9548a-i2c-multiplexer-genisleme-karti)); Robo90 72.45 TL +KDV; Trendyol Alkatronik 115.50 TL; Adafruit orijinal direnc.net 498 TL +KDV (tükendi olabilir), Samm 535 TL (stok yok). Aralık 58–115 TL (klon), ~600 TL (Adafruit).

---

## 7. Küçük malzemeler
| Parça | TR fiyat (Kasım 2026, bulduğum gibi) | Kaynak |
|---|---|---|
| 100 nF seramik kondansatör | Robotistan 10'lu 0.98 TL +KDV (1.17 KDV dahil); direnc.net tek adet 0.87 TL +KDV; Motorobit 10'lu 50 V 2.55 TL +KDV; Robo90 10'lu 63 V 9.92 TL +KDV | [Robotistan](https://www.robotistan.com/100nf-ceramic-capacitor-package-10-units) |
| 26/28 AWG kablo | Motorobit 28 AWG silikon siyah 100 m: 918 TL +KDV (~9.2 TL/m); Robo90 26 AWG 10 m ×5 rulo 540 TL, 28 AWG 480 TL (silikon belirtilmemiş) | [Motorobit](https://www.motorobit.com/28-awg-silikon-kablo-siyah-100-metre), [Robo90](https://www.robo90.com/montaj-kablosu) |
| 6–8 damarlı ince kablo | **bulunamadı** (spesifik arama yapılamadı) | – |
| Dupont jumper 40'lı 20 cm | Robo90 33.81 TL +KDV (~40.6 TL KDV dahil); direnc.net E-E 42.85 TL +KDV (51.42); Robotistan E-E 47.94 TL +KDV (57.53) | [direnc.net](https://www.direnc.net/40-adet-erkek-erkek-jumper-20cm-en) |
| Delikli pertinaks | Robo90 5×10 cm 19.32 TL +KDV; 10×10 cm 33.81 TL +KDV; 12×12 cm 46.37 TL | [Robo90](https://www.robo90.com/10x10-cm-delikli-pertinaks-prototip-pcb) |
| Breadboard | **bulunamadı** (bu aramada) | – |

---

## Bulunamayanlar / yapılması gerekenler
- PBS-110: somun altıgen ölçüsü, bacak boyu, buton başı çapı/yüksekliği, net gövde boyu (21 mm mi 27 mm mi?) → parça gelince ölç.
- AS5600: delik aralığı, çip konumu, pin sırası, mıknatıs ölçüsü → ölç; TR satıcısına sorulabilir.
- Orijinal Arduino Nano TR fiyatı; Motorobit/direnc.net/Hepsiburada/Trendyol için bazı fiyatlar; 6–8 damarlı kablo; breadboard; PBS-33B.
- Motorobit ve direnc.net ürün sayfaları doğrudan okunamadı (şablon yüklenmedi); veriler arama özetinden.
