## 5. Ana Malzeme Listesi (BOM)

Bu liste projedeki **bütün** parçaları tek tabloda toplar. Ayrıntılı ölçüler ilgili bölümlerdedir:

- 3D baskı parçaları: §2
- Standart mekanik parçalar: §3.1
- Elektronik: §4.2

**Varyant** sütunu şöyle okunur: Ortak = her iki kurulumda; P = potansiyometre; M = AS5600.

### 5.1 3D baskı parçaları

| No | Parça | Ana ölçüler (mm) | Malzeme / dolgu | Adet | Varyant |
|---|---|---|---|---|---|
| 01 | Taban | Flanş Ø140×6, gövde Ø66, yükseklik 96 (+6 durdurucu pim), arka dış yüzde kablo kanalı | PLA, 4 duvar, %20–25 | 1 | Ortak |
| 02 | Gövde / Kolon (taret + kolon + omuz çatalı) | Taret Ø80, kolon 40×37, Y 97…220; kolon +Z yüzünde ve taret üstünde kablo kanalı | PLA, 4 duvar, %20–25 | 1 | Ortak |
| 03 | Kol-1 (omuz → dirsek) | Eksenler arası 160, kutu 196×40×37, yanak + gövde kablo kanalı | PLA, 5 duvar, %35–40 gyroid | 1 | Ortak |
| 04 | Kol-2 (dirsek → bilek) | Eksenler arası 140, kutu 176×40×37, yanak + gövde kablo kanalı | PLA, 5 duvar, %35–40 gyroid | 1 | Ortak |
| 05 | Uç efektör | Bilek → pim ucu 90, kutu 96.5×32×16, buton kablo kanalı | PLA, 5 duvar, %35–40 | 1 | Ortak |
| 06 | Mil burcu | Ø11.5 / Ø8.4 × 22 | PLA veya PETG, %100 | 1 | Ortak |
| 11 | Ara pul | Ø11.5 / Ø8.4 × 3.5 | PETG, %100 | 6 | Ortak |
| 12 | Taret pulu | Ø11.5 / Ø8.4 × 1.0 | PETG %100 veya metal pul | 1 | Ortak |
| ~~07~~ | Pot kaplini | **R3'te kaldırıldı**: yerine hazır kaplin K1 (§5.2) | — | 0 | — |
| 08 | Pot braketi | Plaka 42×24×3, yükseklik 42.6 (plaka altı 39.6), Ø7.4 burç deliği, Ø3.2 tırnak deliği (merkezden 7.8) | PLA, %100 | 4 | P |
| 09 | Mıknatıs tutucu | Ø18 × 15.5, alttan Ø8.2×12 mil deliği + M3 set vidası, Ø6.15×2.5 mıknatıs cebi | PLA, %100 | 4 | M |
| 10 | AS5600 braketi | Plaka 42×24×3, yükseklik 33.5 (plaka altı 30.5), pin yarığı | PLA, %100 | 4 | M |
| 13 | Elektronik kutusu gövdesi (R4/R5) | Dış 175 × 120 × 57.5 (+ arka menteşe parmakları), duvar 2.5; Uno ayakları, pil çerçevesi, breadboard cebi, USB/DC pencereleri, anahtar kesimi, iç kablo kanalları K1/K2 ve 11 × 8 kablo giriş penceresi, 2 menteşe, mıknatıs cepleri, parmak tutamağı | PLA, 3 duvar, %20 | 1 | Ortak |
| 14 | Kutu kapağı (R4/R5) | 175 × 120 × 3, **menteşeli**; LCD penceresi 82 × 32, 4 LCD ayağı (9.5), SIFIRLA Ø7.2, 2 mıknatıs cebi | PLA, %20 | 1 | Ortak |
| 16 | Kutu kanal kapağı, sağ (R5) | 11.1 × 94 × 1.6, altında yön veren dil | PLA | 1 | Ortak |
| 17 | Kutu kanal kapağı, arka (R5) | 91.8 × 10.8 × 1.6, altında yön veren dil | PLA | 1 | Ortak |
| 15 | Nano plakası (R4, yalnız Nano) | 69 × 63 × 3, Uno ayaklarına vidalanır, 170'lik breadboard cebi | PLA, %40 | 1 | Nano kullanılırsa |

Toplam filament (tahmini, §2.4):

| Varyant | Filament | Baskı süresi |
|---|---|---|
| P | ~448–475 g (R3) | ~29–31 saat |
| M | ~461–488 g (R3) | ~30–32 saat |

Bir adet 1 kg PLA makarası yeter.

### 5.2 Standart mekanik parçalar ve bağlantı elemanları

| Kod | Parça | Metrik / ölçü | Standart | Adet | Kullanım |
|---|---|---|---|---|---|
| R1 | Bilyalı rulman 608ZZ | d8 × D22 × B7 | DIN 625 | 8 | Her eksende 2 |
| C1 | Altıgen başlı cıvata, **tam dişli**, 8.8 | **M8×60**, hatve 1.25, anahtar 13 | DIN 933 / ISO 4017 | 3 | Omuz, dirsek ve bilek mili (ucu somundan 11.8 mm taşar, kapline girer) |
| C2 | Saplama (tij) | **M8, 75 mm** (1 m tijden kesilir; hazır M8×75 saplama da olur) | DIN 975 | 1 | Taban (yaw) mili |
| S1 | Nyloc (fiberli) somun | **M8**, anahtar 13, h = 8 | DIN 985 | 5 | 3 pitch mafsalı + taret yan yuvası + taban alt somunu |
| P1 | Pul | **M8**: 8.4 × 16 × 1.6 | DIN 125-A | 7 | Pitch mafsallarında 2'şer, taban alt somunu altında 1 |
| V1 | İmbus (silindir başlı) vida | **M3×45** | DIN 912 | 8 | Pot braketi → yanak / taban (P) |
| V2 | İmbus vida | **M3×35** | DIN 912 | 8 | AS5600 braketi (M) |
| K1 | **Hazır esnek kaplin** (helisel, alüminyum) | **D19 × L25, delikler 6.35 × 8**, M3 set vidalı (her yarıda 2) | — | 4 | Pot mili ↔ M8 mil ucu (P). Motorobit "Esnek Kaplin 6.35x8mm", ≈58.80 TL + KDV/adet; yedek Direnc.net 6.3×8 |
| V3 | Set vidası, çukur uçlu, alyen 1.5 | **M3×5** | DIN 916 | 4 | Mıknatıs tutucuda mil set vidası (M) |
| V5 | Masa bağlantı vidası + M4 pul | **4×20 sunta vidası** (kendinden kılavuzlu) + DIN 125 M4 pul. Metal masa için M4×20 cıvata + somun | — | 4 | Taban flanşı (zorunlu) |
| D1 | Çelik pim | **Ø3 × 30**: Ø3 paslanmaz veya gümüş çelik çubuktan kesilir (ya da Ø3 matkap sapı) | — | 1 | Ölçüm ucu |
| Y1 | Diş kilitleyici, orta mukavemet | — | — | az | Taban saplamasının iki somunu |
| B1 | Kablo bağı | 2.5 × 100 | — | ~10 | Mafsal servis halkaları |
| Y2 | Epoksi veya CA yapıştırıcı | — | — | az | Pim, mıknatıs, AS5600 kartı |
| O1 | M3 ısıl gömme somun (opsiyonel) | M3 × 5.7 pirinç; delik Ø4.0 | — | 8 | Yanaktaki Ø2.6 delik dişi bozulursa Ø4.0'a büyütülüp basılır |

Kaplin ve vida boylarıyla ilgili notlar (R3):

- **K1 hazır kaplin:** Ø8 tarafı M8 mil ucuna 11.3 mm, Ø6.35 tarafı pot miline 7.5 mm (L15) veya 12.5 mm (L20) girer. Ø19 kaplin ile braket ayakları arasında 3 mm radyal boşluk kalır.
  - Teslimde set vidasının uca uzaklığını ölçün. Uca uzaklık 4.5 mm'yi geçiyorsa **WH148 L20** pot alın.
- **V1 ve V2:** Braketler 8–9 mm uzadı. Bu yüzden vidalar M3×45 (pot) ve M3×35 (AS5600) oldu. Vida kılavuz deliğinde pot braketinde 5.6 mm, AS5600 braketinde 4.7 mm tutar; delik derinliği 9 mm.
- **V3:** Mıknatıs tutucunun duvarı 4.9 mm. M3×5 set vidası mile bastığında dış yüzle aynı hizada kalır.
### 5.3 Elektronik

| Parça | Tip / ölçü | Adet | Varyant |
|---|---|---|---|
| Döner potansiyometre | 10 kΩ lineer (B10K), WH148, Ø17 flanş, gövde derinliği 9.2, M7×0.75 × 6.5 burç, Ø6 18T tırtıklı mil, **L15** (L20 de uyar), 300° ±5 dönme | 4 | P |
| Mikrodenetleyici | **Arduino Uno** (R3; aynı kart ölçüsündeki Uno R4 Minima 14 bit ADC ile daha iyi) veya **Arduino Nano**. Kutuya (13) ikisi de uyar | 1 | P |
| Kondansatör | 100 nF seramik (wiper–GND) | 4 | P |
| Manyetik enkoder modülü | AS5600, 23×23×1.6 kart, I²C 0x36 | 4 | M |
| Mıknatıs | Ø6 × 2.5 diametrik NdFeB (modülle birlikte gelir) | 4 | M |
| I²C çoklayıcı | TCA9548A (0x70) | 1 | M |
| Mikrodenetleyici | ESP32 DevKit (ESP32-WROOM-32) | 1 | M |
| KAYDET butonu | Ø7 mini push buton (PBS-110), uç efektörde Ø7.2 delik ve Ø12 cep | 1 | Ortak |
| SIFIRLA butonu | Ø7 mini push buton (PBS-110), kutu kapağındaki Ø7.2 delikte (R4) | 1 | Ortak |
| LCD ekran | **2004 (20×4) + PCF8574 I²C modülü**, kart 98 × 60, delik aralığı 93 × 55; kapağa M2.5×6 ile | 1 | Ortak |
| Pil | 18650 Li-ion, **korumasız düz başlı (65 mm)** | 2 | Ortak |
| Pil yatağı | 2'li 18650, seri, kablolu açık tip (≤ 82 × 47) | 1 | Ortak |
| Güç anahtarı | IC125B-S dikdörtgen mini on-off rocker (KCD11-101 tipi): panel kesimi 13.8 × 9.2, çerçeve 15 × 10.5. Kutu kapağının üstünde 14.0 × 9.4 kesim (R6) | 1 | Ortak |
| Mini breadboard | 170 delik, 47 × 35 × 8.5 | 1 | Ortak |
| Opsiyonel | 2S BMS (HX-2S), 5 V step-down, 2S 8.4 V şarj cihazı | — | Ortak |
| Kablo | 26–28 AWG silikon tek damar, renkli; kablo kanallarından geçer. Pot varyantı kolonda 6 damar, AS5600 varyantı 9 damar; uzuv başına + servis halkaları ~0.6–1 m (tahmini) | 1 set | Ortak |
| Montaj malzemesi | Jumper kablolar, 4 adet dişi–dişi Dupont 20 cm (LCD), header'lar, kablo bağları, USB kablosu; kutu menteşe pimi M3×30 ×2 + M3 fiberli somun ×2, Ø6×2 neodimyum mıknatıs ×4, M3×6 ×4 (Uno), M3×8 ×4 (Nano plakası), M2.5×6 ×4 (LCD) | — | Ortak |

### 5.4 Baskı renkleri ve filament (R7)

**Filament: PLA+.** Ölçüm kolunda en önemli özellik rijitliktir; kol ne kadar az esnerse uç noktası hesabı o kadar doğru olur.
- **Neden PETG değil:** PLA+, PETG'den yaklaşık %30–40 daha rijittir (tahmini). Ölçüyü daha iyi tutar, rulman yuvaları ve menteşe gibi oturmalar için daha uygundur. Normal PLA'dan daha az kırılgandır.
- **Aşınan küçük parçalar (06, 11, 12):** İstenirse PETG basılabilir.

**Renk düzeni:** Masaya sabitlenen taban siyah. Taban üstünde dönen kolon ve bütün uzuvlar kırmızı. Kutunun kapağı da kolla eşleşsin diye kırmızı.

| Renk | Parçalar |
|---|---|
| **Siyah** | 01 Taban, 06 Mil burcu, 08 Pot braketleri (10 AS5600 braketleri), 09 Mıknatıs tutucu, 11 Ara pullar, 12 Taret pulu, 13 Kutu gövdesi, 15 Nano plakası, 16 ve 17 Kanal kapakları |
| **Kırmızı** | 02 Gövde/Kolon (taret dahil), 03 Kol-1, 04 Kol-2, 05 Uç efektör, 14 Kutu kapağı |

| Filament | Tahmini kullanım | Alınacak |
|---|---|---|
| PLA+ siyah, 1.75 mm | ≈ 350–400 g | 1 kg makara |
| PLA+ kırmızı, 1.75 mm | ≈ 300–350 g | 1 kg makara |

Renkler SolidWorks parçalarına ve montaj görsellerine atanmıştır (`RobotKolUretec.cs`, `Parca.RenkBul`).

### 5.5 Gerekli araçlar

- FDM 3D yazıcı (tabla en az 220×220×250 mm)
- 13 mm anahtar (2 adet)
- 2.5 mm ve 1.5 mm alyen
- Kumpas
- Havya ve lehim
- Yan keski
- Gerekirse Ø22 rulman yuvası için ince zımpara veya rayba

## 6. Sonuç

**Hocanın sorusu: "Potansiyometreden farklı bir yöntem kullanabilir miyiz?"**

Evet. Önerilen alternatif **AS5600 manyetik enkoderdir**:

- Temassız olduğu için aşınmaz.
- 360° mutlak ölçer, çözünürlüğü 0.088°'dir.

Potansiyometrede uç doğruluğunu belirleyen ADC değil, **potun lineerliği ve mekanik boşluktur**. Bu yüzden iki noktalı
ya da çok noktalı kalibrasyon şarttır.

**Önerilen yol:** dersin istediği P varyantını kurun, M varyantını karşılaştırma için ekleyin. İki varyant aynı kolu
kullanır ve yalnızca braket ile kaplin/mıknatıs tutucu değişir.

- Koordinat tablasındaki bilinen noktalarla iki yöntemin uç hatası ölçülüp raporda kıyaslanabilir.
- Yalnızca bir varyant yapılacak ve doğruluk öncelikliyse AS5600 tercih edilmelidir.

**Mikrodenetleyici:**

| Varyant | Kart |
|---|---|
| Pot | Arduino Uno R4 Minima (oran-metrik 5 V, 14 bit) veya bütçe için Arduino Nano |
| AS5600 | ESP32 + TCA9548A |

ESP32 ile potu doğrudan okumak önerilmez: ADC'si lineer değildir ve oran-metrik ölçüm yapamaz.

**Mekanik tasarım:**

- SolidWorks API ile parametrik olarak üretildi (`cad/uretec/RobotKolUretec.cs`).
- Girişim testi ve kinematik doğrulamadan geçti.
- Bağımsız gözden geçirmede bulunan kritik sorunlar düzeltildi: dilin takılamaması, kaplin duvarı ve lokma boşluğu.
- R3'te baskı kaplini yerine hazır 6.35×8 esnek kaplin kullanıldı ve sensör kabloları için kablo kanalları eklendi (Ek B).

**Fiziksel üretimden önce:**

1. Ø22.2 rulman yuvası, Ø8.3 delik, 13.3 somun yuvası ve kablo kanalı ağzı (3 mm) için **test kuponu basın**.
2. Gerekirse `Olcu` sınıfındaki toleransları değiştirip modeli yeniden üretin.

## Ekler

### Ek A: Dosyalar

| Yol | İçerik |
|---|---|
| `cad/parcalar/*.SLDPRT` | SolidWorks parçaları |
| `cad/montaj/00_Robot_Kol_Montaj_Pot.SLDASM`, `cad/montaj/00_Robot_Kol_Montaj_AS5600.SLDASM` | Hareketli montajlar |
| `cad/stl/`, `cad/step/` | Baskı dosyaları |
| `cad/uretec/` | Parametrik üreteç. `hepsi` modu bütün modeli üretir, `sinir` modu eklem sınırı testini çalıştırır |
| `firmware/kol_pot/kol_pot.ino` | P varyantı firmware'i |
| `firmware/kol_as5600/kol_as5600.ino` | M varyantı firmware'i |
| `firmware/BAGLANTI.md` | Bağlantılar |
| `firmware/test_firmware_mantik.py` | Firmware mantık testleri |
| `pc/izleyici.py` | Seri port izleme, CSV kaydı |
| `pc/kinematik.py`, `pc/test_kinematik.py`, `pc/calisma_alani.py` | Kinematik, testleri ve çalışma alanı |
| `docs/TASARIM_SPEC.md` | Şartname |
| `docs/KUTU_TASARIM.md` | Elektronik kutusu ve LCD şartnamesi (R4) |
| `cad/montaj/00_Kutu_Montaj_Uno.SLDASM`, `00_Kutu_Montaj_Nano.SLDASM` | Kutu montajları (`RobotKolUretec.exe <cad> kutu`) |
| `docs/SENSOR_MCU_ANALIZ.md` | Sensör ve MCU analizi, kaynaklarıyla |
| `pc/hata_butcesi.py` | Hata bütçesi hesabı |
| `docs/rapor_bolumleri/` | Bu raporun bölüm kaynakları ve Word dönüştürücü |
| `docs/revizyonlar/`, `docs/piyasa/` | Revizyon notları ve piyasa araştırmaları |
| `siparis/` | Sipariş takip tablosu (`Siparis_Takip.xlsx`), planlama listeleri, baskıya gönderilen STL'ler |
| `docs/arsiv/`, `cad/arsiv/` | Eski taslaklar ve kullanılmayan parçalar |

