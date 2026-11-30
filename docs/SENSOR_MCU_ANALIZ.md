# Sensör ve Mikrodenetleyici Seçimi — Kanıta Dayalı Analiz

Bu belge, 4 eksenli (θ1 taban yaw + θ2/θ3/θ4 pitch) **motorsuz, elle hareket ettirilen** robot kolda eksen
açılarını ölçmek ve uç noktanın A–B konumları arasındaki mesafeyi hesaplamak için hangi sensörün ve hangi
kartın kullanılacağını tartışır. Tüm geometri, pin ve protokol değerleri `docs/TASARIM_SPEC.md` ile aynıdır
(L1=200, L2=160, L3=140, L4=90 mm; toplam yatay erişim 390 mm).

> Not: Fiyatlar Türkiye piyasası için **yaklaşık** değerlerdir ve hızla değişir. Yalnızca AS5600 modül fiyat
> aralığı arama sonuçlarındaki satıcı sayfalarından görülmüştür; diğerleri tahmindir ("doğrulanmadı").

---

## 1. Potansiyometre yaklaşımı (hocanın önerisi)

Her eksene bir döner pot (WH148 / RV16, B10K lineer) takılır; uçlar 5 V–GND, orta uç (wiper) ADC'ye bağlanır.

### Avantajlar
* **Mutlak** ölçüm: açılışta kol hangi pozdaysa doğrudan o açı okunur, "homing" gerekmez.
* Çok ucuz, her yerde bulunur, ders kapsamında anlatması/doğrulaması kolay (gerilim bölücü).
* **Oran-metrik (ratiometric) ölçüm**: Pot besleme gerilimi ile ADC referansı aynıysa (Arduino Uno/Nano/Uno R4'te
  AVCC = 5 V = pot beslemesi) okunan kod = (wiper / besleme) × 2ᴺ olur; besleme %1 dalgalansa bile sonuç değişmez.
  Bu, pot yaklaşımının en güçlü yanıdır ve **yalnızca ADC referansı = pot beslemesi olduğunda** geçerlidir.
* Kod basit: `analogRead()` + 2 noktalı kalibrasyon (spec §6).

### Dezavantajlar
* **Lineerlik toleransı**: Ucuz karbon pistli potlarda bağımsız lineerlik çoğu zaman datasheet'te verilmez bile;
  ±%2 tipik olarak iletken plastik (hassas) potlarda görülen bir değerdir. 300° elektriksel açıda ±%2 =
  **±6°/eksen** demektir (bkz. §3 — uçta ~115 mm'ye kadar hata). Bu nedenle 2 noktalı kalibrasyon yetmez,
  **çok noktalı kalibrasyon tablosu** (ör. her 15°'de bir) önerilir.
* **Aşınma ve gürültü**: Silecek (wiper) karbon pist üzerinde sürtünür; karbon 16 mm potlarda dönme ömrü
  10 000–15 000 çevrim mertebesindedir (CUI PTN16: 10 000, Kyohritsu 16T2: 15 000). Aşınan pistte "zıplayan"
  okumalar görülür → yazılımda ortalama/medyan filtre ve donanımda wiper–GND arasına 100 nF önerilir.
* **Ölü bölge**: Elektriksel açı ~270–300°'dir; kalan ~60–90° ölü bölgedir. θ1 (taban) tam tur dönemez,
  pot çalışma aralığının ortasına hizalanmalı ve mekanik dayanak (stop) konmalıdır.
* **Mekanik yük ve boşluk**: Pot mili eksene kaplinle bağlanır; kaplin boşluğu (backlash) ve eksen kaçıklığı
  doğrudan açı hatasıdır (0.5°'lik boşluk bile uçta ~10 mm, bkz. §3). Potun kendi durdurma tırnağı, kol elle
  zorlanırsa kırılabilir.
* Pot gövdesi/mili ekseni taşımamalı — yük 608ZZ rulmanlardaki M8 cıvatada kalmalı (spec §3 ile uyumlu).

---

## 2. Alternatif yöntemler ve karşılaştırma

### (a) Manyetik mutlak enkoderler (AS5600 / AS5600L / MT6701 / AS5048A)
Mile yapıştırılan çapsal (diametrik) mıknatısın alanını Hall sensörleri ile okuyan, **temassız ve 360° mutlak**
sensörler. Aşınma yok, ölü bölge yok, θ1 için sınırsız dönüş mümkün.
* **AS5600**: 12 bit (4096 adım/tur, 0.088°), I²C adresi sabit **0x36**, ayrıca analog/PWM `OUT` çıkışı.
  Sistem INL'si datasheet'te **±1°** (mıknatıs kaçıklığı yokken, 360° en iyi doğruya göre). Hava boşluğu
  0.5–3 mm, alan şiddeti penceresi ~30–90 mT.
* **AS5600L**: Aynı çekirdek, varsayılan I²C adresi **0x40** ve adres kullanıcı tarafından programlanabilir →
  aynı hatta birden fazla sensör, çoklayıcısız. Modül olarak bulmak AS5600'den zordur.
* **MT6701 (MagnTek)**: 14 bit çekirdek (I²C/SSI), analog/PWM çıkışı 12 bit DAC, ayrıca ABZ/UVW. 3.3–5 V.
  SSI arayüzünde CRC var. Ucuz ve AS5600'den daha çözünürlüklü; Türkçe kaynak/kütüphane azdır.
* **AS5048A**: 14 bit (0.022°/LSB), **SPI** (AS5048B: I²C). Daha pahalı; SPI'da her sensöre ayrı CS ile 4 eksen
  sorunsuz bağlanır.

### (b) Artımsal (incremental) optik/mekanik enkoder (KY-040 vb.)
* KY-040: **20 adım/tur (18°/adım)** mekanik enkoder — açı ölçümü için çok kaba (uçta yüzlerce mm, bkz. §3).
* Optik artımsal enkoderler (600–2500 PPR) çözünürlük açısından yeterlidir ama **artımsaldır**: açılışta
  mutlak konum bilinmez, her seferinde **referans/homing** pozuna götürülmesi gerekir; kol elle hızlı
  oynatıldığında kaçırılan darbe kalıcı hata yaratır (kesme/donanım sayacı gerekir: 4 eksen × 2 kanal = 8 kesme
  pini). Elle hareket ettirilen pasif kol için uygun değildir.

### (c) Her uzuvda IMU (MPU6050 / BNO055)
* Pitch eksenleri için ivmeölçerin yerçekimi vektörü kullanılarak **mutlak eğim** bulunur; bağıl eklem açısı
  ardışık uzuvların eğim farkıdır (θ3 = eğim₃ − eğim₂ vb.). Kol hareket ederken ivmeölçer dinamik ivmeyi de
  ölçer → hareket sırasında hata, durunca düzelir (A/B ölçümü kol durağanken alınırsa kabul edilebilir).
* **Yaw (θ1) sorunu**: Yerçekimi düşey eksen etrafındaki dönmeyi göstermez; MPU6050'de manyetometre olmadığından
  yaw yalnızca jiroskop integrasyonuyla bulunur ve **sürüklenir (drift)**. BNO055'te manyetometre füzyonu vardır
  ama masa üstündeki metal/motor/mıknatıslar (ve AS5600 mıknatısları!) kalibrasyonu bozar.
* Ayrıca 4 IMU'nun hepsi aynı I²C adres çiftini paylaşır (MPU6050: 0x68/0x69) → yine çoklayıcı gerekir.
  Taban yaw ekseni için IMU **önerilmez**; pitch eksenleri için mümkündür ama mıknatıslı enkoderden kötüdür.

### (d) Kamera + ArUco/işaretçi ile uç noktayı doğrudan ölçme
* Uca bir ArUco/ChArUco işaretçisi konur; kalibre edilmiş kamera ile uç pozisyonu doğrudan bulunur, A–B mesafesi
  **eklem açılarından bağımsız** hesaplanır (kinematik/uzuv boyu hatası yok).
* Doğruluk kamera kalibrasyonuna, mesafeye ve bakış açısına güçlü bağlıdır; literatürde tek bir "mm" değeri
  yoktur, ChArUco ve çoklu işaretçi doğruluğu artırır. Tek kamerada derinlik (z) hatası büyüktür.
* **Eksen açılarını vermez** (Δθ1..4 görevin şartı) → tek başına yeterli değildir; PC tarafında OpenCV gerekir.
  En iyi kullanımı: enkoder tabanlı sistemin **doğrulama (ground truth)** aracı olmasıdır.

### (e) Hibrit
* Öneri: **eklemlerde AS5600 (mutlak açı) + isteğe bağlı kamera/ArUco veya baskılı ızgaralı koordinat tablası ile
  doğrulama**. Alternatif hibrit: θ1 için AS5600 (360°, tam tur), θ2..θ4 için pot (hocanın önerisi korunur).
  Bu durumda Uno R4 + TCA9548A gerekmez: AS5600'ün analog `OUT` çıkışı da A0'a bağlanabilir (aşağıya bkz.).

### Karşılaştırma tablosu

| Yöntem | Eksen başı çözünürlük | Mutlak / artımsal | Temas / aşınma | Yaklaşık maliyet (4 eksen, TR) | Montaj zorluğu | Bu proje için |
|---|---|---|---|---|---|---|
| Pot B10K (WH148/RV16) + 10-bit ADC | 0.29° | Mutlak (270–300°) | Var | ~100–250 TL (doğrulanmadı) | Kolay (kaplin hizası kritik) | Uygun, lineerlik kalibrasyonu şart |
| Pot + 14-bit ADC (Uno R4) | 0.018° (nominal) | Mutlak | Var | pot + kart | Kolay | Uygun; hata potun lineerliğinde |
| **AS5600 + TCA9548A** | 0.088° (INL ±1°) | **Mutlak 360°** | **Yok** | 4×~90–300 TL modül (arama sonucu) + çoklayıcı ~100–250 TL (doğrulanmadı) | Orta (mıknatıs merkezlemesi ±0.25 mm, boşluk 0.5–3 mm) | **Önerilen** |
| AS5600L (adres değiştirilebilir) | 0.088° | Mutlak 360° | Yok | modül bulmak zor | Orta | Çoklayıcısız alternatif |
| MT6701 | 0.022° (14 bit I²C/SSI) | Mutlak 360° | Yok | AS5600'e yakın (doğrulanmadı) | Orta | İyi, kaynak az |
| AS5048A (SPI) | 0.022° | Mutlak 360° | Yok | yüksek (modül başı yüzlerce TL+, doğrulanmadı) | Orta | Bütçe izin verirse en iyisi |
| KY-040 mekanik enkoder | 18° | Artımsal | Var (detent) | çok düşük | Kolay | **Uygun değil** |
| Optik artımsal enkoder | 0.15–0.6° | Artımsal (homing gerekli) | Yok | orta–yüksek | Zor (boyut) | Pasif kolda önerilmez |
| IMU (MPU6050) uzuv başına | pitch ~0.1–1° (durağan) | Pitch mutlak, **yaw drift** | Yok | düşük | Kolay | θ1 için uygun değil |
| IMU (BNO055) | füzyon | yaw manyetometreye bağlı | Yok | yüksek | Kolay | Mıknatıslı ortamda riskli |
| Kamera + ArUco | mesafe/kalibrasyona bağlı (mm–cm) | Mutlak (uç konumu) | Yok | webcam + PC | Orta (kalibrasyon) | Açıları vermez → doğrulama için |

---

## 3. Hata bütçesi

### Model
Küçük açı hataları için uç konum hatası, eksenin dönme ekseninden uca olan dik mesafe dᵢ ile:

```
|δp| ≤ Σ dᵢ · |δθᵢ|      (δθ radyan)
```

En kötü durumda (kol tamamen uzanmış): d₁ = 390 (θ1, yatay yarıçap), d₂ = L2+L3+L4 = 390, d₃ = L3+L4 = 230,
d₄ = L4 = 90 mm → **Σdᵢ = 1100 mm**. Yani **her eksende 1°'lik hata uçta en fazla 1100·π/180 = 19.2 mm** yapar.

Python (numpy) doğrulaması: Spec'teki 5 test vektörü ileri kinematikle birebir sağlandı. Rastgele 4000
konfigürasyonda sayısal Jacobian ile her eksene ±1° uygulandığında, işaret kombinasyonlarının en kötüsü
**14.1 mm** (vektörel), lineer toplam üst sınır **19.1 mm** çıktı (analitik 19.2 mm ile uyumlu). Yaw katkısı
pitch katkılarına dik olduğundan gerçek en kötü durum lineer toplamdan biraz küçüktür; aşağıdaki tablolar
güvenli taraftaki **lineer toplamı** ve istatistiksel **RSS** (√Σ(dᵢδθ)²) değerini birlikte verir.

### Eksen başı açı çözünürlüğü ve uç çözünürlüğü (kuantalama)

Pot için elektriksel açı kötü durum 300° alınmıştır (270° için değerler ×0.9).

| ADC / sensör | 1 LSB açı | Uç, 1 LSB tüm eksenlerde (lineer, mm) | Uç, RSS (mm) | Uç, ±½ LSB (mm) |
|---|---|---|---|---|
| ATmega328P (Nano/Uno R3) 10 bit, pot 300° | 0.293° | 5.63 | 3.09 | 2.81 |
| ATmega328P 10 bit, pot 270° | 0.264° | 5.06 | 2.78 | 2.53 |
| Uno R4 (RA4M1) 14 bit nominal | 0.0183° | 0.35 | 0.19 | 0.18 |
| Uno R4, gerçekçi ~12 bit etkin | 0.073° | 1.41 | 0.77 | 0.70 |
| ESP32 12 bit nominal | 0.073° | 1.41 | 0.77 | 0.70 |
| ESP32 kötü durum: ~9 bit etkin + aralığın ~%70'i kullanılabilir | 0.837° | 16.07 | 8.83 | 8.04 |
| ADS1115 16 bit (FSR ±4.096 V, pot 3.3 V → ~26 400 kod) | 0.0114° | 0.22 | 0.12 | 0.11 |
| ADS1115 16 bit (FSR ±6.144 V, pot 5 V → ~26 667 kod) | 0.0112° | 0.22 | 0.12 | 0.11 |
| AS5600 12 bit (360/4096) | 0.088° | 1.69 | 0.93 | 0.84 |
| AS5048A / MT6701 14 bit | 0.022° | 0.42 | 0.23 | 0.21 |
| KY-040 (20 adım/tur) | 18° | 345.6 | 189.9 | 172.8 |

Notlar:
* ATmega328P datasheet'i: 10 bit, INL 0.5 LSB, mutlak doğruluk ±2 LSB. Pot gürültüsü doğal "dither" görevi
  gördüğünden 16× aşırı örnekleme + ortalama ile ~11–12 bit etkin çözünürlük elde edilebilir.
* Uno R4: `analogReadResolution(14)` resmi olarak desteklenir (varsayılan 10). 14 bitin tamamı gürültüsüz değildir;
  ~12 bit etkin varsaymak gerçekçidir.
* ESP32: Espressif resmi ENOB vermez; "~9 bit" topluluk ölçümüdür (doğrulanmadı). Resmi belgeler: 11 dB
  zayıflatmada önerilen aralık 150–2450 mV, referans 1000–1200 mV arası çipten çipe değişir (kalibrasyon
  gerekir), gürültü için 100 nF ve çoklu örnekleme önerilir. ADC referansı dahili olduğu için **oran-metrik
  değildir**.
* ADS1115: 16 bit, 4 kanal, en fazla 860 SPS, dahili referans → **oran-metrik değildir**; pot beslemesindeki
  %1'lik değişim, açı ölçeğinde %1'lik hataya (pot ortasında ~1.5°) yol açar. Kararlı LDO/referans veya
  beslemeyi ölçmek için ikinci ADS1115 (ADDR ile 0x49) gerekir.

### Pot lineerlik hatasının uçtaki etkisi

| Pot lineerlik (300° tam ölçek) | Eksen başı hata | Uç, lineer toplam | Uç, RSS |
|---|---|---|---|
| ±%2 | ±6.0° | **115.2 mm** | 63.3 mm |
| ±%1 | ±3.0° | 57.6 mm | 31.6 mm |
| ±%0.5 | ±1.5° | 28.8 mm | 15.8 mm |
| ±%0.2 (çok noktalı kalibrasyon sonrası hedef) | ±0.6° | 11.5 mm | 6.3 mm |

Diğer hata kaynakları (aynı model):
* AS5600 INL ±1° (kalibrasyonsuz): uçta 19.2 mm lineer / 10.5 mm RSS. Mıknatıs iyi merkezlenir ve çok noktalı
  düzeltme yapılırsa ±0.25° varsayımıyla ~4.8 mm.
* Mafsal/kaplin boşluğu 0.5°/eksen: ~9.6 mm. (3D baskı mafsallarda gerçek sınırlayıcı çoğu zaman budur.)
* Uzuv boyu hatası 0.5 mm/uzuv: en fazla ~1.5 mm (baskı sonrası kumpasla ölçüp firmware'e girin — spec §1).
* |AB| mesafesinde A ve B'nin sistematik hataları kısmen birbirini götürür (yakın pozlarda), en kötü durumda
  iki katına çıkabilir.

**Sonuç:** Pot kullanıldığında baskın hata **ADC değil, potun lineerliği ve kaplin boşluğudur**; 10 bit ile
14 bit arasındaki fark (~5.6 mm → ~0.4–1.4 mm) lineerlik hatasının (onlarca mm) yanında küçüktür. AS5600'de
kuantalama ~1.7 mm, asıl hata INL ve mıknatıs merkezlemesidir; ikisi de kalibrasyonla düşürülebilir.

---

## 4. Mikrodenetleyici önerisi

| Kart | ADC | Oran-metrik pot? | I²C / AS5600 | Lojik | Yorum |
|---|---|---|---|---|---|
| Arduino Nano / Uno R3 (ATmega328P) | 10 bit, 6–8 kanal | **Evet** (AVCC=5 V) | Var (A4/A5), TCA9548A ile olur | 5 V | Pot için yeterli + ucuz; 2 KB RAM sınırlı ama bu iş için yeter |
| **Arduino Uno R4 Minima / WiFi** (RA4M1) | **14 bit**, 6 kanal | **Evet** | Var (A4/A5 + Qwiic WiFi'de) | 5 V | **Pot için en iyi tek kart**; spec pinleri (A0–A3, D2, D3) aynen uyar |
| ESP32 DevKit (WROOM-32) | 12 bit, nonlineer, uç bölgeler ölü | **Hayır** (dahili ref.) | Var, hızlı, GPIO21/22 | 3.3 V | Pot için **önerilmez**; ADC2 Wi-Fi açıkken kullanılamaz (yalnız ADC1: GPIO32–39) |
| ESP32 + ADS1115 | 16 bit, 4 kanal = 4 pot | Hayır (besleme kararlı olmalı) | — | 3.3 V | Çalışır ama ekstra parça; 5. kanal yok, besleme ölçülemez |
| **ESP32 + TCA9548A + 4×AS5600** | — | — | **0x70 çoklayıcı, kanal 0–3** | 3.3 V | **AS5600 için önerilen** (spec Varyant M) |

### AS5600 adres sorunu
Dört AS5600'ün hepsi sabit **0x36** adresindedir → aynı I²C hattında ayırt edilemez. Çözümler:
1. **TCA9548A** (TI, varsayılan adres 0x70, 8 kanal, 1.65–5.5 V, gerilim çevirmeli; tüm I/O 5 V toleranslı):
   her eksen ayrı kanala (spec: kanal 0..3 = eksen 1..4). En basit ve en yaygın çözüm.
2. **AS5600L**: varsayılan 0x40, adres programlanabilir → her sensöre farklı adres. Modül bulunabilirliği düşük;
   kalıcı yazma (OTP/burn) sınırlıdır, prosedürü datasheet'ten doğrulayın.
3. **Analog `OUT`**: AS5600'ün `OUT` pini açıyı VDD'ye oranlı analog gerilim olarak verir (12 bit DAC, DAC INL
   ±5 LSB). Uno R4'ün A0–A3 girişine bağlanırsa I²C/çoklayıcı gerekmez ve ölçüm oran-metrik olur. Dezavantaj:
   0°↔360° geçişinde sıçrama (yazılımda sarma düzeltmesi), STATUS/mıknatıs tanılaması I²C'siz yapılamaz.

### Net tavsiye
* **Pot (Varyant P) kullanılacaksa → Arduino Uno R4 Minima** (WiFi şart değil). 14 bit ADC, 5 V oran-metrik
  ölçüm, spec'teki pin haritası birebir. Bütçe kısıtlıysa **Arduino Nano (ATmega328P)** + 16× aşırı örnekleme
  de yeterlidir, çünkü hata potun lineerliğinde. ESP32'yi doğrudan pot ile **kullanmayın**.
* **AS5600 (Varyant M) kullanılacaksa → ESP32 DevKit + TCA9548A** (3.3 V'ta AS5600 modüllerinin besleme
  belirsizliği ortadan kalkar; I²C 400 kHz, Wi-Fi/Bluetooth ile PC'ye kablosuz veri opsiyonu). Uno R4 +
  TCA9548A da aynı şekilde çalışır (modülün 5 V uyumluluğunu kontrol edin) — tek kartla iki varyantı da denemek
  isterseniz **Uno R4 Minima** en esnek seçimdir.
* **Proje önerisi:** Hocanın önerisi olan pot varyantını kurup, karşılaştırma için AS5600 varyantını ekleyin;
  raporda iki yöntemin uç hatasını baskılı ızgaralı koordinat tablası üzerinde ölçerek kıyaslayın. Bu, "farklı
  bir yöntemle hesaplayabilir miyiz?" sorusuna deneysel bir cevap verir.

---

## 5. Mekanik doğrulama (CAD braketleri için ölçüler)

| Parça | CAD varsayımı | Kaynaklardaki değer | Durum |
|---|---|---|---|
| AS5600 modül kartı | ≤ 23×23 mm, plaka altına yapıştırılır | Yaygın mavi/mor modül **23×23 mm**, montaj delikleri merkezden merkeze **17 mm**, yükseklik ~3 mm (headersız). Başka üreticiler: 22×22 (Soldered), 17.2×18 (RaccoonLab) | **Uyumlu** (≤23×23) |
| AS5600 pin sırası | — | Tek kenarda 7 pin: **VCC, OUT, GND, DIR, SCL, SDA, GPO** (satıcı sayfaları; serigrafiden kontrol edin) | Bilgi |
| Mıknatıs | Ø6×2.5 mm diametrik | Modüllerle birlikte gelen mıknatıs; datasheet ölçü dayatmaz ama hizalama toleransını **Ø6 mm mıknatıs** için verir (eksen kaçıklığı ≤ 0.25 mm). Ø6×2.5 diametrik ams'nin referans ölçüsüdür (AS5130 datasheet). **Mutlaka çapsal (diametrik)** mıknatıslı olmalı. | **Uyumlu** |
| Mıknatıs–çip hava boşluğu | 0.5–3 mm | Datasheet: tipik **0.5–3 mm**, mıknatısa bağlı; en iyi nokta AGC değeri aralığın ortasında olacak şekilde ayarlanır; alan ~30–90 mT | **Uyumlu**; tasarımda ~1.5–2 mm nominal + şim ile ayar payı önerilir |
| Pot gövde çapı | Ø16 | WH148/RV16 "16 mm serisi"; bir satıcı ~16.4 mm veriyor | **R2 düzeltmesi:** datasheet çizimleri (KLS4-WH148, Alpha RV16AF) flanşı Ø17 / Ø16.5 verir; CAD buna göre güncellendi (bkz. docs/piyasa/01_pot_kaplin.md) |
| Pot burç dişi | M7 | Alpha RV16 tablosu: **M7×0.75**, burç boyu kodu **6.5 mm**; satıcılar diş çapını 6.7–7 mm veriyor | **Uyumlu** (M7×0.75, burç ≈ 6.5–7 mm) |
| Pot mili | Ø6 | Ø6 mm; KLS kodundaki "**18T**" = **18 dişli tırtıllı, yarıklı mil** (D-mil değil). Alpha RV16A'nın bazı tipleri **Ø6.35 (1/4")** | **Uyumlu** (Ø6 seçerken 6.35 almamaya dikkat). **R3:** hazır kaplinin pot tarafı Ø6.35; set vidası Ø6 mili deliğe yaslar (0.175 mm eksen kaçıklığı, esnek kaplin tolere eder) |
| Pot mil boyu | ≥ 15 mm (gövde yüzünden) | Seçenekler **L15, L20, L25, L30**. Satıcı verisi: L20 ≈ 13–13.5 mm serbest mil + ~7 mm dişli burç → **L, montaj yüzeyinden (gövde ön yüzü) burç dahil ölçülür** | **Uyumlu**, ancak L15'te burç üstündeki serbest mil yalnız **~8 mm**; kaplin kavraması için **L20 önerilir**. **R2:** Türkiye'de L15 yaygın, L20 tırtıklı bulunamadı; braket ve kaplin L15'te 6 mm, L20'de 11 mm kavrayacak şekilde revize edildi. **R3:** hazır 6.35×8 esnek kaplin (D19×L25) ile L15'te 7.5 mm, L20'de 12.5 mm kavrama; set vidası uca 4.5 mm'den uzaksa L20 şart (docs/piyasa/04_kaplin.md) |
| Pot braket plakası | — | Burç ~6.5–7 mm; somun (~2 mm) + pul için yer kalmalı → plaka kalınlığı **≤ ~4 mm**. Gövde ön yüzündeki **dönme önleyici tırnak** için delik/kanal açın veya tırnağı kesin | Uyarı |
| 608ZZ | 8×22×7 | d=8, D=22, B=7 mm (doğrulandı) | **Uyumlu** |
| 608ZZ iç bilezik omuzu | — | NTN: iç bilezik omuz çapı **da min = 10 mm**, dış bilezik **Da max = 20 mm**, köşe radyüsü maks 0.3 mm. Başka üretici: iç omuz 10.5, dış omuz 19.03 mm | Ara burç/omuz dış çapı **10.5–11.5 mm** (yalnız iç bileziğe değsin, kapağa değmesin); gövdedeki tutucu dudak iç çapı **≤ 19 mm** |

Ek montaj notları:
* AS5600 kartı plaka altına yapıştırılırken **çipin olduğu yüz mıknatısa bakmalı**; pin başlığı lehimlenecekse
  arka yüzden düz başlık yerine **açılı başlık veya doğrudan kablo** kullanın (yapıştırma yüzeyini düz tutar).
* `DIR` pini boşta bırakılmamalı (GND = saat yönünde artan; satıcılar arasında yön tanımı çelişkili, yazılımdaki
  işaret katsayısıyla düzeltin — spec §6). `GPO` iç pull-up'lıdır, boş kalabilir (GND'ye çekmek programlama modu).
* Mıknatıs tutucu M8 cıvata başı/somununa eş eksenli olmalı: 0.25 mm'lik kaçıklık INL'yi belirgin artırır;
  FDM baskıda tutucu deliğini Ø6 + 0.1–0.15 mm verip yapıştırın.

---

## Kaynaklar

* ams-OSRAM / Infineon, AS5600 datasheet: https://www.infineon.com/assets/row/public/documents/24/49/infineon-as5600-datasheet-en.pdf
* AS5600 datasheet (ayna, hava boşluğu 0.5–3 mm, Ø6 mıknatıs için 0.25 mm hizalama): https://www.alldatasheet.net/html-pdf/1452014/OSRAM/AS5600/6113/34/AS5600.html
* AS5600 datasheet HTML (INL, alan şiddeti): https://www.digikey.hk/htmldatasheets/production/1647438/0/0/1/as5600-datasheet.html
* ams-OSRAM / Infineon, AS5600L datasheet: https://www.infineon.com/assets/row/public/documents/24/49/infineon-as5600l-datasheet-en.pdf
* AS5600L kullanıcı kılavuzu (adres 0x40): https://www.mouser.com/datasheet/2/588/AS5600L_UG000345_2_00-1877372.pdf
* ESPHome AS5600 bileşeni: https://esphome.io/components/sensor/as5600/
* ams AS5130 datasheet (Ø6×2.5 diametrik mıknatıs referansı): https://www.infineon.com/assets/row/public/documents/24/49/infineon-as5130-datasheet-en.pdf
* ams mıknatıs seçim kılavuzu: https://look.ams-osram.com/m/1f9fec31c21d8f4d/original/Magnet-selection-guide-rotary-magnetic-position-sensors.pdf
* AS5600 modül 23×23 mm, 17 mm delik aralığı: https://zaitronics.com.au/products/as5600-magnetic-angle-encoder
* AS5600 modül pinleri (VCC/OUT/GND/DIR/SCL/SDA/GPO): https://sigmanortec.ro/en/magnetic-encoder-module-as5600-33v-i2c-analog-and-digital , https://www.orwintech.com/TechnologyDetail/as5600-magnetic-encoder-pinout-arduino-code-sensor-module
* Soldered AS5600 donanım (22×22 mm): https://docs.soldered.com/as5600/hardware/
* RaccoonLab AS5600 kartı: https://raccoonlabdev.github.io/docs/guide/as5600
* Tinkered AS5600 rehberi: https://tinkered.ai/components/as5600
* AS5600 TR fiyatları: https://robiz.net/as5600 , https://www.motorobit.com/as5600-magnetic-induction-angle-measurement-sensor , https://gorsuelektronik.com/en-product-as5600-magnetic-induction-angle-measurement-module , https://www.direnc.net/as5600-manyetik-induksiyon-acisi-olcum-modulu
* AS5048A/B datasheet: https://www.infineon.com/row/public/documents/24/49/infineon-as5048a-as5048b-datasheet-en.pdf
* MT6701 datasheet (ayna): https://voltiq.ru/datasheets/MT6701.pdf ; ESPHome MT6701: https://esphome.io/components/sensor/mt6701/
* TI TCA9548A datasheet / ürün sayfası: https://www.ti.com/product/TCA9548A ; Adafruit TCA9548A rehberi: https://learn.adafruit.com/adafruit-tca9548a-1-to-8-i2c-multiplexer-breakout/overview
* TI ADS1115 ürün sayfası/datasheet: https://www.ti.com/product/ADS1115
* Espressif ADC (ADC2–Wi-Fi çakışması, referans 1000–1200 mV): https://docs.espressif.com/projects/esp-idf/en/v4.1/api-reference/peripherals/adc.html ; SSS: https://docs.espressif.com/projects/esp-faq/en/latest/software-framework/peripherals/adc.html
* Espressif ADC 150–2450 mV önerilen aralık: https://docs.espressif.com/projects/esp-idf/en/release-v3.0/api-reference/peripherals/adc.html
* ESP32 ADC nonlineerlik (topluluk): https://forum.arduino.cc/t/fixing-the-non-linear-adc-of-an-esp32/699190
* Arduino Uno R4 Minima: https://docs.arduino.cc/hardware/uno-r4-minima/ ; ADC çözünürlüğü: https://docs.arduino.cc/tutorials/uno-r4-wifi/adc-resolution ; Cheat sheet: https://docs.arduino.cc/tutorials/uno-r4-minima/cheat-sheet
* ATmega328P ADC (10 bit, 0.5 LSB INL, ±2 LSB mutlak): https://cn.elcodis.com/parts/1289539/ATMEGA328P-AU_p251.html
* WH148 seri sipariş kodları (L15/L20/L25/L30, 18T): https://rhtecp.com/upload/202205/23/WH148.pdf , https://www.rcscomponents.kiev.ua/datasheets/20130416150848kls4-wh148.pdf ; Handsontec WH148: https://www.handsontec.com/dataspecs/passive/WH148%20Pot-meter.pdf
* WH148 satıcı ölçüleri (13 mm serbest + diş, 20 mm toplam; gövde ~16.4 mm): https://www.amazon.com/uxcell-Variable-Resistors-Single-Potentiometer/dp/B07JZHYVJX , https://www.mp-scientific.com/single-turn-potentiometer-variable-resistor-500-1k-2k-10k-50k-100k-500k-1m
* Alpha RV16 (M7×0.75, burç 6.5 mm kodu): https://static.rapidonline.com/pdf/571098_v1.pdf ; RV16A Ø6.35 mil: https://www.buerklin.com/en/p/alpha/potentiometers/rv16a-10-6-35mm-1m-lin/75E868/?view=GRID
* 16 mm karbon pot ömrü: CUI PTN16 https://www.mouser.lt/pdfDocs/ptn16.pdf ; Kyohritsu 16T2 https://kyohritsu.com/eclib/OTHER/DATASHEET/VR/16t2.pdf
* 608ZZ NTN veri sayfası (da min 10, Da max 20): https://docs.rs-online.com/77ae/A700000014498677.pdf ; minibearings 608ZZ: https://minibearings.com.au/products/8x22x7-bearings-608zzeco/data?view=data ; SMB 608ZZ: https://www.smbbearings.com/firebrick/ckeditor/plugins/upload/Uploads/Documents/bearingpdfs/608ZZ-miniature-bearing-8x22x7mm.pdf
* KY-040 (20 adım/tur): https://shillehtek.com/blogs/shillehtek-product-manuals/ky-040-rotary-encoder-module-for-arduino-with-demo-code-manual , https://botland.com.pl/en/sensors/16558-rotation-sensor-encoder-20-pulses-okystar-ky-040.html
* MPU6050 yaw drift: https://adm.invensense.tdk.com/mpu-6050-yaw-over-time , https://community.nxp.com/t5/Sensors/Gyro-drifting/m-p/435985
* BNO055 yaw/kalibrasyon: https://community.bosch-sensortec.com/t5/MEMS-sensors-forum/Orientation-Error-in-Yaw-of-BNO055-in-9DOF-Mode/m-p/19538 ; Adafruit BNO055: https://learn.adafruit.com/adafruit-bno055-absolute-orientation-sensor
* ArUco doğruluğu: https://www.mdpi.com/1424-8220/20/17/4825 , https://arxiv.org/pdf/2509.17345

Hesap betiği (numpy, ileri kinematik test vektörleri + sayısal Jacobian doğrulaması):
`C:\Users\cirak\AppData\Local\Temp\claude\c6e49aa2ab235e85\6fb1a62d-ed3b-42d1-b7a4-0edcea663891\scratchpad\hata_butcesi.py`
(geçici dizin; kalıcı istenirse proje içine kopyalanmalı).
