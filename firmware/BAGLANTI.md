# Kablo Bağlantıları ve Kalibrasyon

Bu belge iki firmware varyantının bağlantılarını ve kalibrasyon adımlarını anlatır. Tüm değerler
`docs/TASARIM_SPEC.md` şartnamesinden alınmıştır.

| Varyant | Firmware | Kart | Sensör |
|---|---|---|---|
| **P** (hocanın önerisi) | `firmware/kol_pot/kol_pot.ino` | Arduino Nano / Uno (ATmega328P) veya Uno R4 Minima/WiFi | 4 × B10K döner pot |
| **M** (önerilen alternatif) | `firmware/kol_as5600/kol_as5600.ino` | ESP32 DevKit (ESP32-WROOM-32) | 4 × AS5600 + TCA9548A |

Eksen numaraları: **θ1 taban (yaw)**, **θ2 omuz**, **θ3 dirsek**, **θ4 bilek** (θ2..θ4 pitch).

---

## 1. Varyant P — Potansiyometre + Arduino Nano/Uno

### 1.1 Pot bağlantıları

Her potun 3 ucu vardır: iki dış uç (direncin uçları) ve orta uç (wiper, sürgü).

| Eksen | Pot sol dış ucu | Pot orta ucu (wiper) | Pot sağ dış ucu |
|---|---|---|---|
| θ1 taban  | GND | **A0** | 5V |
| θ2 omuz   | GND | **A1** | 5V |
| θ3 dirsek | GND | **A2** | 5V |
| θ4 bilek  | GND | **A3** | 5V |

* Ölçüm **oran-metriktir**: pot beslemesi = ADC referansı (5V). Bu yüzden potları Arduino'nun kendi 5V
  pininden besleyin (harici bir kaynaktan değil). Uno R4'te de 5V pininden beslenir.
* Dört potun GND ve 5V uçlarını ortak bir hatta toplayın; her pota ayrı ve kısa kablo çekmek gürültüyü azaltır.
* Gürültü için (isteğe bağlı) her wiper ile GND arasına **100 nF** kondansatör koyun.
* Bir eksende açı ters yönde artıyorsa ya o potun 5V/GND uçlarını yer değiştirin ya da firmware'deki
  `ISARET[]` dizisinde o ekseni `-1` yapın (ikisinden yalnızca birini yapın).
* **Montaj:** Pot, eksenin **çalışma aralığının ortasına** hizalanmalıdır (pot ~300°, yani orta konumdan
  ±150° döner). Pot milini orta konuma getirip kaplini aşağıdaki pozda sıkın:

  | Eksen | Çalışma aralığı | Pot orta konumdayken kol |
  |---|---|---|
  | θ1 taban | ±140° | θ1 = 0 (ileri) |
  | θ2 omuz | −27.7° … +207.7° | **θ2 = 90° (Kol-1 dik)** |
  | θ3 dirsek, θ4 bilek | ±117.7° | θ = 0 (uzuv düz devam ediyor) |

  Omuz yatay pozda ortalanırsa θ2 ~150°'yi geçince pot mekanik sonuna dayanır. Pot mekanik sonuna
  dayanırsa okuma doyar ve pot kırılabilir. Kontrol: kol sıfır pozundayken `r` ile ham değerlere bakın.
  θ1, θ3 ve θ4 ADC ortasına yakın (10 bitte ~512) olmalı. θ2 ise ortadan ~90° kadar uzakta olmalı
  (10 bitte ~205 veya ~819, pot yönüne göre). Sıfır pozu kalibrasyonu bu farkı kendiliğinden karşılar,
  firmware değişikliği gerekmez.

### 1.2 Butonlar

| Buton | Bir ucu | Diğer ucu | Pin modu |
|---|---|---|---|
| KAYDET (A, sonra B) | **D2** | GND | INPUT_PULLUP (dış direnç gerekmez) |
| SIFIRLA / kalibrasyon | **D3** | GND | INPUT_PULLUP |

KAYDET butonu ölçüm ucuna yakın (bilek/uç parçası üzerine) monte edilebilir; kabloyu kolun içinden geçirirken
eklemlerde gergi bırakın.

### 1.3 LCD 2004 ekran (I²C, kutu kapağında)

| LCD I²C modülü (PCF8574) | Arduino Uno / Nano |
|---|---|
| GND | GND |
| VCC | 5V |
| SDA | A4 (Uno'da AREF yanındaki SDA pini de olur) |
| SCL | A5 (Uno'da AREF yanındaki SCL pini de olur) |

* **Kütüphane:** Arduino IDE → Kütüphane Yöneticisi → "LiquidCrystal I2C" (Frank de Brabander, 1.1.x).
* **Adres:** Firmware adresi açılışta kendisi bulur: önce `0x27`, sonra `0x3F`. Bulunan adres Seri Monitör'e yazılır.
  - Bulunamazsa uyarı çıkar, ölçüm seri port üzerinden normal devam eder.
* **Ekran yanıyor ama yazı yoksa:** Modüldeki mavi trimpot ile kontrastı ayarlayın.
* **Arka ışık yanmıyorsa:** Modüldeki jumper takılı olmalı.
* **Kablo:** Kapak menteşeli olduğu için LCD kablosu en az 20 cm dişi–dişi jumper olmalı.
* **Ekran içeriği:**
  - Canlı ekranda θ1..θ4, uç noktası X/Y/Z ve son |AB| görünür.
  - B kaydından sonra önce |AB| ve dx/dy/dz, sonra dθ1..dθ4 sayfası 4'er saniye gösterilir.
  - A kaydı, kalibrasyon ve ölçüm sıfırlama kısa mesajla bildirilir.
  - Satır düzeni `kol_pot.ino` başındaki açıklamada.
* **Kapatmak için:** LCD kullanılmayacaksa `kol_pot.ino` içinde `#define LCD_KULLAN 0` yapın.

### 1.4 Kart seçimi (Arduino IDE)

* Nano: `Araçlar → Kart → Arduino Nano`, `İşlemci → ATmega328P` (klon kartlarda gerekirse "Old Bootloader").
* Uno: `Arduino Uno`.
* Uno R4 Minima/WiFi: "Arduino UNO R4 Boards" çekirdeği kurulmalıdır. Firmware bu kartlarda ADC'yi otomatik
  olarak 14 bite (0..16383) alır; kazanç ve ham değerler buna göre ölçeklenir.

---

## 2. Varyant M — AS5600 + TCA9548A + ESP32

### 2.1 ESP32 ↔ TCA9548A

| ESP32 DevKit | TCA9548A |
|---|---|
| 3V3 | VIN (VCC) |
| GND | GND |
| GPIO21 | SDA |
| GPIO22 | SCL |
| GND | A0, A1, A2 (adres 0x70) |
| 3V3 (veya boş, modülde pull-up varsa) | RST |

### 2.2 TCA9548A ↔ AS5600 (her eksen ayrı kanal)

| Eksen | TCA kanalı | AS5600 SDA | AS5600 SCL | AS5600 VCC | AS5600 GND | AS5600 DIR |
|---|---|---|---|---|---|---|
| θ1 taban  | 0 | SD0 | SC0 | 3V3 | GND | **GND** |
| θ2 omuz   | 1 | SD1 | SC1 | 3V3 | GND | **GND** |
| θ3 dirsek | 2 | SD2 | SC2 | 3V3 | GND | **GND** |
| θ4 bilek  | 3 | SD3 | SC3 | 3V3 | GND | **GND** |

* **DIR pini mutlaka GND'ye (veya VCC'ye) bağlanmalı, boşta bırakılmamalıdır.** Boşta kalırsa yön rastgele
  değişir. DIR = GND: mıknatısa çipin üstünden bakınca saat yönü dönüşte değer artar.
* AS5600 modülünü **3.3 V** ile besleyin (ESP32 lojik seviyesi 3.3 V'tur). Bazı modüllerde 3V3/5V seçimi
  için lehim köprüsü vardır; 3.3 V konumunda olmalı.
* OUT, GPO pinleri boş kalır.
* TCA9548A alt kanallarında pull-up: AS5600 modüllerinin çoğunda 4.7–10 kΩ pull-up bulunur. Yoksa her
  SDx/SCx hattına 3.3 V'a **4.7 kΩ** ekleyin.
* I²C kablosu uzun ise (eklemler boyunca > 50 cm) bükümlü çift (SDA+GND, SCL+GND) kullanın; sorun olursa
  firmware'deki `Wire.setClock(400000)` değerini `100000` yapın.

### 2.3 Mıknatıs montajı

* Ø6 × 2.5 mm **diametrik** (çap yönünde mıknatıslanmış) mıknatıs, eksen miliyle (M8 cıvata başı/somun
  üzerindeki tutucu) birlikte döner; AS5600 sabit uzuvdaki brakette durur.
* Mıknatıs merkezi çipin merkezine hizalı, mıknatıs yüzeyi ile çip yüzeyi arası **0.5–3 mm**.
* Seri porttan `r` gönderip STATUS değerine bakın: `0x20` (yalnız MD) idealdir. `0x30` zayıf (uzak),
  `0x28` güçlü (yakın) demektir. Firmware mıknatıs yoksa `# UYARI` satırı basar.

### 2.4 Butonlar

| Buton | Bir ucu | Diğer ucu | Pin modu |
|---|---|---|---|
| KAYDET | **GPIO27** | GND | INPUT_PULLUP |
| SIFIRLA | **GPIO26** | GND | INPUT_PULLUP |

### 2.5 Kart seçimi

`Araçlar → Kart → ESP32 Arduino → ESP32 Dev Module` (FQBN `esp32:esp32:esp32`). Ek kütüphane gerekmez
(yalnızca çekirdekle gelen `Wire` ve `Preferences`).

---

## 3. Kalibrasyon adımları

> **Varyant P (pot), firmware v1.6.0 ve sonrası: kalibrasyon yazılımla, seri komutlarla yapılır.**
> Ayrıntılı yöntem: [docs/KALIBRASYON_REHBERI.md](../docs/KALIBRASYON_REHBERI.md).
> * Komutlar: `sN=A` tek eksen sıfırı (ör. kol dikken `s1=0 s2=0 s3=0 s4=0`), `pN=A` iki nokta kazanç ve işaret, `kN=G`, `iN=±1`, `v=1`.
> * v1.7.0'dan beri **T2 kol dikken 0**, öne yatayken −90'dır. Kol dimdikken SIFIRLA'ya 3 s basmak dört ekseni sıfırlar. Bu belgedeki θ2 tanımı ve örnek çıktı eski (yataydan) tanımladır: θ2 = T2 + 90.
> * Değerler EEPROM'a yazılır. Kodda `KAZANC[]` ya da `ISARET[]` düzenleyip yeniden yüklemek gerekmez.
> * Potun kaplinde tam ortada olması gerekmez; tek şart, çalışma aralığında uca dayanmaması.
>
> Aşağıdaki kısa özet eski yöntemdir; Varyant M (AS5600) için hâlâ geçerlidir.

Açı formülü (her eksen): **açı = İŞARET × (ham − ham_sıfır) × KAZANÇ**

### 3.1 Uzuv boylarını girin
Baskı ve montajdan sonra kumpasla ölçün, her iki firmware'in başındaki `L1..L4` sabitlerini güncelleyin:
L1 masa → omuz ekseni, L2 omuz → dirsek, L3 dirsek → bilek, L4 bilek → ölçüm ucu (mm).

### 3.2 İşaret (yön) kontrolü
1. Kartı yükleyin, Seri Monitör'ü **115200 baud** ile açın (satır sonu fark etmez).
2. Her ekseni şartnamedeki pozitif yönde hareket ettirin:
   θ1 — yukarıdan bakınca saat yönü tersi; θ2, θ3, θ4 — uzvu yukarı kaldırma.
3. `J` satırında ilgili açı **artmalıdır**. Azalıyorsa firmware'deki `ISARET[]` dizisinde o ekseni `-1` yapın.

### 3.3 Kazanç (yalnızca Varyant P, iki nokta kalibrasyonu)
AS5600'da kazanç sabittir (360/4096 °/adım), bu adım atlanır.
1. Ekseni gönye/açı ölçer veya baskılı kalibrasyon şablonuyla **0°**'ye getirin, `r` gönderin, o eksenin
   `# HAM` değerini not edin → **ham0**.
2. Ekseni **+90°**'ye getirin, tekrar `r` → **ham90**.
3. **KAZANÇ = 90 / (ham90 − ham0)** [derece/adım]. Sonuç negatifse mutlak değerini alın ve o eksenin
   `ISARET` değerini `-1` yapın.
4. `kol_pot.ino` içindeki `KAZANC[]` dizisine yazın (ör. `0.2950f`), kartı tekrar yükleyin.
   Varsayılan kazanç 300/1023 ≈ 0.293 °/adım'dır (Uno R4'te 300/16383).
5. Taban (θ1) için 0° ve 90°'yi masaya çizilmiş/baskılı bir açı şablonuyla belirleyin.

### 3.4 Sıfır pozu (her iki varyant)
1. Kolu **sıfır pozuna** getirin: tamamen yatay ve ileri (θ1 = θ2 = θ3 = θ4 = 0). Tüm uzuvlar tek düz
   çizgide, x ekseni boyunca.
2. **SIFIRLA butonunu 3 saniye basılı tutun** (veya Seri Monitör'den `z` gönderin).
3. `# KALIBRASYON: Sifir pozu kaydedildi` satırı görünür. Değerler Varyant P'de **EEPROM**'a, Varyant M'de
   **Preferences (NVS)** alanına yazılır ve her açılışta otomatik yüklenir.
4. Kontrol: Bu pozda `J` satırı yaklaşık `J,0,0,0,0,390,0,200` (L toplamı = 390 mm, z = L1 = 200 mm) vermelidir.

### 3.5 Doğrulama
* Omuzu dik kaldırın (θ2 = 90°, diğerleri 0): beklenen `x ≈ 0, z ≈ 590`.
* Bilinen iki nokta arası (ör. koordinat tablası üzerinde 100 mm aralıklı iki işaret) A/B ölçümü yapın ve
  `|AB|` değerini cetvelle karşılaştırın.

---

## 4. Kullanım

| İşlem | Nasıl |
|---|---|
| A konumunu kaydet | KAYDET'e 1. basış (veya `a`) |
| B konumunu kaydet + sonuç | KAYDET'e 2. basış (veya `b`) → `B` ve `R` satırı + `#` açıklamalar |
| Yeni ölçüm | KAYDET'e 3. basış (yeni A) |
| Ölçümü iptal et | SIFIRLA kısa basış |
| Sıfır pozu kalibrasyonu | SIFIRLA 3 s basılı tut (veya `z`) |
| Ham değerleri gör | `r` |
| Yardım | `h` |

Not (Varyant M): AS5600 360° döndüğü için açılar J/A/B satırlarında [-180, 180) aralığına sarılır. `R`
satırındaki Δθ ise eksenin A'dan B'ye **gerçekte döndüğü** açıdır (çok turlu izleme); örneğin taban
-100°'den 0° üzerinden +120°'ye getirilirse Δθ1 = +220° olur. Bu durumda Δθ, B.t − A.t farkından
farklı görünebilir; doğru olan `R` satırıdır.

Örnek çıktı:

```
J,0.12,44.87,-90.20,-44.95,211.38,0.44,123.32
A,0.12,44.87,-90.20,-44.95,211.38,0.44,123.32
B,30.05,29.96,-60.10,-59.88,224.76,130.03,119.61
R,13.38,129.59,-3.71,130.33,29.93,-14.91,30.10,-14.93
# ===== OLCUM SONUCU (A -> B) =====
# |AB| = 130.33 mm
...
```
