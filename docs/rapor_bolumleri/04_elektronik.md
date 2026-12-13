## 4. Elektronik Donanım

Bu bölüm, motorsuz 4 eksenli robot kolun (θ1 taban yaw, θ2 omuz, θ3 dirsek, θ4 bilek; θ2..θ4 pitch) eksen açılarını okuyan elektronik donanımı, bağlantı şemalarını, firmware özetini ve sensör doğruluğunu anlatır. Mekanik değerler `cad/uretec/RobotKolUretec.cs` kodundan, elektriksel değerler `docs/SENSOR_MCU_ANALIZ.md`, `firmware/BAGLANTI.md` ve `docs/TASARIM_SPEC.md` belgelerinden alınmıştır. Datasheet'ten ya da kaynak belgelerden doğrulanamayan değerler "(doğrulanmadı)", fiyat ve uzunluk gibi öngörüler "(tahmini)" ile işaretlenmiştir.

### 4.1 İki varyantın özeti ve seçim ölçütü

| | **Varyant P** (potansiyometre) | **Varyant M** (manyetik enkoder) |
|---|---|---|
| Sensör | 4 × 10 kΩ lineer pot (B10K, WH148/RV16) | 4 × AS5600 + 4 × Ø6×2.5 diametrik NdFeB mıknatıs |
| Ek elektronik | 4 × 100 nF (wiper–GND) | 1 × TCA9548A I²C çoklayıcı (0x70) |
| Mikrodenetleyici | Arduino Uno R4 Minima (önerilen) veya Arduino Nano (ATmega328P) | ESP32 DevKit (ESP32-WROOM-32) |
| Firmware | `firmware/kol_pot/kol_pot.ino` | `firmware/kol_as5600/kol_as5600.ino` |
| Ölçüm tipi | Analog, oran-metrik (ADC referansı = pot beslemesi = 5 V) | Dijital I²C, 12 bit RAW ANGLE |
| Açı aralığı | Elektriksel ~270–300° (ölü bölge var) | 360° mutlak, temassız |
| Mekanik parçalar | Hazır kaplin K1 (D19×L25, ×4) + `08_Pot_Braket` (×4); baskı kaplin (`07_Pot_Kaplin`) R3'te kaldırıldı | `09_Miknatis_Tutucu`, `10_AS5600_Braket` (×4) |
| Eksen başı çözünürlük | 0.293° (Nano, 10 bit, 300°) / 0.0183° nominal (Uno R4, 14 bit) | 0.088° (360/4096) |

**Seçim ölçütü.**
* **P seçilir:** ders önerisine (pot) uyum isteniyorsa, bütçe en düşük olmalıysa, lehim/I²C karmaşasından kaçınılacaksa. Pot tabanlı kolda baskın hata ADC değil potun lineerliği ve kaplin boşluğudur; bu yüzden çok noktalı kalibrasyon gerekir (bkz. 4.5). Pot ile ESP32 kullanımı önerilmez (ADC oran-metrik değil, doğrusal değil).
* **M seçilir:** daha yüksek doğruluk, aşınmasız ölçüm, θ1 için tam tur ve açılışta homing gerektirmeyen mutlak okuma isteniyorsa. Mıknatıs merkezlemesi ve hava boşluğu montajda dikkat ister.
* **Proje önerisi** (`SENSOR_MCU_ANALIZ.md` §4): önce pot varyantı kurulur, karşılaştırma için AS5600 varyantı eklenir; iki yöntemin uç hatası ızgaralı bir koordinat tablasında ölçülerek kıyaslanır.
* Her iki varyantta kart kolun tabanında durur; sensörler eklemlerde, KAYDET butonu uç efektördedir. Her iki varyantın seri protokolü ve PC aracı aynıdır, yalnız kart ve sensör farklıdır.

### 4.2 Elektronik malzeme listesi

Fiyatlar Türkiye piyasası için **yaklaşık** aralıklardır ve hızla değişir; hepsi "(tahmini)" kabul edilmelidir. Yalnızca AS5600 modül aralığı (~90–300 TL) `SENSOR_MCU_ANALIZ.md` içinde arama sonuçlarından alınmıştır, diğerleri doğrulanmamış tahmindir.

#### 4.2.1 Varyant P malzemeleri

| Parça | Tip / model | Temel elektriksel değerler | Fiziksel ölçüler | Adet | Mekanikte yeri | Fiyat (tahmini) |
|---|---|---|---|---|---|---|
| Potansiyometre | WH148 B10K L15 (Türkiye'de en yaygın; L20 de uyar), 10 kΩ lineer | 10 kΩ, tolerans ±%20 (tipik, direnç değeri için); besleme 5 V ile ~0.5 mA/pot; mekanik dönme 300° ±5, elektriksel ~270–300° (doğrulanmadı) | Ø17 flanş, gövde derinliği 9.2; M7×0.75 burç, burç boyu 6.2–6.5 mm; mil Ø6, 18T tırtıklı; mil boyu L15 (gövde ön yüzünden, burç dahil) | 4 | Her eksende `08_Pot_Braket` plakasına (burç Ø7.4 deliğinden geçer, anti-rotasyon tırnağı için Ø3.2 delik, merkezden 7.8 mm), mil hazır kaplin K1'in Ø6.35 deliğine (L15'te 7.5 mm, L20'de 12.5 mm girer); bacaklar uzvun arka tarafına (kolonda aşağıya) bakar. Kaplinin set vidası teslimde uçtan 4.5 mm'den daha içeride ölçülürse L20 alınmalıdır | 4 adet için ~100–250 TL (tahmini) |
| Mikrodenetleyici kartı (önerilen) | Arduino Uno R4 Minima (Renesas RA4M1) | 5 V lojik ve ADC referansı, 14 bit ADC (`analogReadResolution(14)`), 6 analog giriş | 68.6 × 53.4 mm | 1 | Taban kutusu / masa (kol üzerinde değil) | ~700–1200 TL (tahmini) |
| Mikrodenetleyici kartı (ekonomik alternatif) | Arduino Nano (ATmega328P) | 5 V lojik, AVCC = 5 V, 10 bit ADC, 8 analog giriş | 18.5 × 43.2 mm (klon kart; kumpasla doğrulanmalı) | 1 (Uno R4 yerine) | Taban kutusu / masa | ~150–350 TL (tahmini) |
| Filtre kondansatörü | 100 nF seramik | Wiper–GND, gürültü süzme (isteğe bağlı ama önerilir) | Küçük SMD/diskli (ölçü doğrulanmadı) | 4 | Her potun wiper ve GND ucu arası (kart tarafında) | ~5–15 TL (tahmini) |
| Hazır esnek kaplin (K1) | Motorobit "Esnek Kaplin 6.35x8mm", helisel alüminyum, M3 set vidalı (yedek: Direnc.net 6.3×8) | Elektriksel değer yok; esnek yapı eksen kaçıklığını tolere eder | D19 × L25; delikler 6.35 ve 8 (Ø8 taraf M8 mile, Ø6.35 taraf pot miline) | 4 (yalnız P) | Her eksende M8 mil ucu ile pot mili arasında; alt yüzü yüzeyden 10.1, üst yüzü 35.1 mm | ≈58.80 TL + KDV/adet (arama özeti, tahmini) |

#### 4.2.2 Varyant M malzemeleri

| Parça | Tip / model | Temel elektriksel değerler | Fiziksel ölçüler | Adet | Mekanikte yeri | Fiyat (tahmini) |
|---|---|---|---|---|---|---|
| Manyetik enkoder modülü | AS5600 modül (yaygın mavi kart, 7 pin: VCC, OUT, GND, DIR, SCL, SDA, GPO) | 3.3 / 5 V (kart üzerindeki lehim köprüsüyle seçilir), 12 bit (4096 adım/tur), I²C adresi 0x36 sabit | Kart 23 × 23 × 1.6 mm; montaj delikleri merkezden merkeze 17 mm (satıcı verisi) | 4 | Her eksende `10_AS5600_Braket` plakasının altına yapıştırılır, çip yüzü mıknatısa bakar | 4 adet ~360–1200 TL (modül başı ~90–300 TL, arama sonuçları) |
| Diametrik mıknatıs | Ø6 × 2.5 NdFeB, çapsal (diametrik) mıknatıslı | Hava boşluğu tasarımda 1.8 mm (datasheet 0.5–3 mm), alan ~30–90 mT | Ø6 × 2.5 | 4 | `09_Miknatis_Tutucu` mıknatıs cebine (Ø6.15, 2.5 mm derin) yapıştırılır | ~40–120 TL (tahmini) |
| I²C çoklayıcı | TCA9548A kartı (8 kanal) | Adres 0x70 (A0=A1=A2=GND), VCC 1.65–5.5 V, tüm I/O 5 V toleranslı | Kart ~21 × 18 mm (doğrulanmadı, üreticiye göre değişir) | 1 | Taban kutusu | ~100–250 TL (tahmini) |
| Mikrodenetleyici kartı | ESP32 DevKit (ESP32-WROOM-32) | 3.3 V lojik, I²C GPIO21/22, USB seri | ~28 × 52 mm (doğrulanmadı, kart üreticisine göre değişir) | 1 | Taban kutusu | ~250–450 TL (tahmini) |
| Pull-up direnci (gerekirse) | 4.7 kΩ | Yalnız AS5600 modülünde pull-up yoksa, SDx/SCx hatlarında 3.3 V'a | Standart 1/4 W (ölçü doğrulanmadı) | 0–8 | Kart tarafı | ~5 TL (tahmini) |

#### 4.2.3 Ortak malzemeler (her iki varyant)

| Parça | Tip / model | Temel elektriksel değerler | Fiziksel ölçüler | Adet | Mekanikte yeri | Fiyat (tahmini) |
|---|---|---|---|---|---|---|
| KAYDET butonu | PBS-110 mini push buton | Anlık (momentary), INPUT_PULLUP ile GND'ye (D2 veya GPIO27) | Montaj deliği Ø7 (kodda Ø7.2 delik, altında Ø12 cep; üst panel 2.5 mm, PBS-110 panel kalınlığı en fazla 3.0 mm) | 1 | `05_Uc_Efektor`: üstten Ø7.2 `Buton_Deligi`, alttan Ø12 `Buton_Cebi`, X = 40 mm (bilek ekseninden) | ~5–15 TL (tahmini) |
| SIFIRLA butonu | Mini push buton (tip belirtilmedi) | INPUT_PULLUP ile GND'ye (D3 veya GPIO26) | Doğrulanmadı | 1 | Taban kutusu / kart yanı (kodda deliği yok) | ~5–15 TL (tahmini) |
| Kablo | 26–28 AWG silikon esnek kablo (Ø1–1.2 mm) veya jumper/zil teli | Düşük akım (mA), voltaj düşümü ihmal edilebilir | 26 AWG ~0.13 mm², 28 AWG ~0.08 mm² (genel standart değerler); Dupont başlık 2.5 × 2.5 × 14 | Toplam damar uzunluğu ~5 m (P) / ~7 m (M) (tahmini, bkz. 4.3.3) | Parçalardaki kapalı kablo tünellerinden (gövde 9 × 9, yanak 9 × 7; montajdan önce) itilerek geçirilir; eklemlerde 8–10 cm, yaw'da ~20 cm servis halkası dışarıda bırakılır | ~50–150 TL (tahmini) |
| Kablo bağı | Küçük, 2.5 × 100 | Servis halkalarını toplar | 2.5 × 100 mm | ~10 | Mafsallardaki ve yaw'daki servis halkaları | ~10–30 TL (tahmini) |
| Bağlantı malzemesi | Header, jumper kablo, kablo bağı, delikli pertinaks veya breadboard | — | — | Gerektiği kadar | Taban kutusu | ~50–150 TL (tahmini) |
| USB kablo | Kartın konnektörüne uygun (Uno R4: USB-C; Nano klon: Mini-USB veya Micro-USB; ESP32 DevKit: genelde Micro-USB; konnektör tipi kart üreticisine göre değişir, doğrulanmadı) | Veri + güç, PC'ye seri bağlantı | — | 1 | PC–kart arası | ~30–100 TL (tahmini) |

#### 4.2.4 Sensörlerle ilgili baskı parçaları (mekanik özet)

Ayrıntılar 2. bölümdedir; burada elektronik parçaların oturduğu yerler için kodla uyumlu ölçüler verilir.

| Parça (kod adı) | Adet | Ana ölçüler (kod) | Elektronik ile ilişkisi |
|---|---|---|---|
| Hazır kaplin K1 (`STD_Kaplin_D19L25_6x8`) | 4 (yalnız P) | D19 × L25; Ø8 delik 12.5 mm derin, Ø6.35 delik 12.5 mm derin; M3 set vidaları uçlardan 3.5 mm içeride (teslimde ölçülecek). R3'te baskı `07_Pot_Kaplin`'in (Ø21 × 24, altıgen lokma) yerini aldı | M8 mil ucunu (11.3 mm girer) ve pot milini (L15: 7.5 mm, L20: 12.5 mm) tutar |
| `08_Pot_Braket` | 4 | 42 × 42.6 × 24; plaka altı 39.6, plaka kalınlığı 3; 2 ayak Ø7; M3 delikleri ±16 mm (32 mm aralık), Ø3.4 delik, Ø6 havşa 3.2 mm; 5.0 cm³ | Ø7.4 `Pot_Burc_Deligi`, Ø3.2 yuvarlak `Pot_Tirnak_Deligi` (merkezden 7.8 mm, +X tarafında, ayak doğrultusunda; bacaklar uzvun arka tarafına bakar) |
| `09_Miknatis_Tutucu` | 4 | Ø18 × 15.5; alttan Ø8.2 × 12 mil deliği; alttan 6 mm'de radyal M3 set vidası (mil dişine basar); üstte Ø6.15 × 2.5 mıknatıs cebi; 3.2 cm³ | Mıknatıs döner eksenle birlikte döner; altıgen lokma yok, mil ucuna doğrudan geçer |
| `10_AS5600_Braket` | 4 | 42 × 33.5 × 24; plaka altı 30.5, plaka kalınlığı 3; M3 delikleri ±16 mm; 4.4 cm³ | 21 × 3.5 mm `Pin_Yarigi` (7 pin başlığı için), Ø5 `Hizalama_Deligi` (çip görünsün); mıknatıs–çip hava boşluğu 1.8 mm (değişmedi) |

Montaj vidaları (R3): pot braketi M3×45 (8 adet; vidanın kılavuz deliğinde 5.6 mm tuttuğu boy), AS5600 braketi M3×35 (8 adet; 4.7 mm tutma), mıknatıs tutucu mil set vidası M3×5 (4 adet, yalnız M). Pot varyantında ayrı set vidası gerekmez; hazır kaplin kendi set vidalarıyla gelir (V4 kaldırıldı).

**Pot milinin kaplin kavraması.** Kaplinin Ø6.35 deliği Ø6 pot miline göre 0.35 mm boşluklu olur. M3 set vidası mili delik duvarına yaslayarak bu boşluğu kapatır; bu durumda eksen kaçıklığı en çok 0.175 mm kalır. Esnek kaplin bu kaçıklığı tolere eder ve açı ölçümüne etkisi ihmal edilebilir düzeydedir (istenirse mile tek kat bakır folyo veya bant sarılabilir). Set vidası uçtan 3.5 mm içeride olduğundan M3 vidanın tuttuğu bölge milin 2–5 mm aralığıdır: L15 pot milinde (7.5 mm girer) mil tutulur, L20'de (12.5 mm girer) tutma daha güvenlidir. Vida uçtan 4.5 mm'den daha içerideyse L15 mil vidaya yetişmez ve L20 pot alınmalıdır. Ø8 taraf M8 dişine dar gelirse diş ucu zımparayla hafifçe düzeltilir.

**AS5600 mıknatıs tutucusu.** Tutucu artık altıgen lokma yerine mil ucuna Ø8.2 delikle oturur ve M3 set vidasıyla sıkılır; mıknatıs cebi (Ø6.15 × 2.5) ve 1.8 mm hava boşluğu aynıdır.

### 4.3 Bağlantı şemaları

#### 4.3.1 Varyant P: pot + Arduino Uno R4 Minima / Nano

**Pin tablosu**

| Sinyal | Pin | Not |
|---|---|---|
| Pot θ1 (taban) wiper | A0 | Pot dış uçları 5V ve GND |
| Pot θ2 (omuz) wiper | A1 | |
| Pot θ3 (dirsek) wiper | A2 | |
| Pot θ4 (bilek) wiper | A3 | |
| KAYDET butonu | D2 – GND | INPUT_PULLUP, dış direnç yok |
| SIFIRLA butonu | D3 – GND | INPUT_PULLUP |
| LCD 2004 + I²C modülü (PCF8574) | A4 (SDA), A5 (SCL), 5V, GND | Firmware'de destekli; adres 0x27 / 0x3F otomatik bulunur |
| Besleme | Kartın 5V pini | Potlar harici kaynaktan **beslenmemeli** |

**Blok şema**

```
                          Arduino Uno R4 Minima / Nano
                          +---------------------------+
   5V ------------------->| 5V                        |
   GND ------------------>| GND                       |
                          |                       A0  |<---- wiper POT1 (taban, θ1)
   Her pot:               |                       A1  |<---- wiper POT2 (omuz,  θ2)
     5V ---[ 10k ]--- GND |                       A2  |<---- wiper POT3 (dirsek, θ3)
            ^wiper        |                       A3  |<---- wiper POT4 (bilek,  θ4)
            |             |                           |
         100 nF           |                       D2  |<---- KAYDET  --- GND  (uç efektör, PBS-110)
            |             |                       D3  |<---- SIFIRLA --- GND
           GND            |                       USB |<---> PC (115200 baud, J/A/B/R satırları)
                          +---------------------------+
```

**Önemli noktalar**
* **Oran-metrik ölçüm:** pot beslemesi = ADC referansı (5 V, AVCC). Okunan kod = (wiper / besleme) × 2ᴺ olduğundan besleme dalgalanması sonucu değiştirmez. Bu yalnızca potlar kartın kendi 5V pininden beslendiğinde geçerlidir.
* **100 nF:** her wiper ile GND arasına (isteğe bağlı, önerilir); karbon pistin gürültüsünü süzer. Yazılımda ayrıca 16× aşırı örnekleme ve IIR filtre (α = 0.25) vardır.
* **INPUT_PULLUP:** iç pull-up açıktır, buton diğer ucu GND'ye gider; basılı = LOW. Yazılımsal debounce 30 ms.
* Dört potun 5V ve GND uçları ortak hatta toplanır; her pota ayrı ve kısa kablo çekmek gürültüyü azaltır.
* Bir eksende açı ters artıyorsa pot 5V/GND uçları yer değiştirilir **veya** `ISARET[]` o eksen için −1 yapılır (yalnız biri uygulanır).
* Montajda pot, eksen çalışma aralığının ortasına hizalanır: θ1, θ3 ve θ4'te sıfır pozunda, omuzda (θ2: −27.7…207.7°) kol dikken (θ2 = 90°) mil orta konumdadır (bkz. 3.4 adım 7–8). Mekanik sona dayanma okumayı doyurur ve potu kırabilir.
* Besleme gerilimi: kart USB'den 5 V alır; Uno R4 ve Nano'nun lojiği 5 V'tur, ek regülatör gerekmez.

#### 4.3.2 Varyant M: AS5600 + TCA9548A + ESP32

**Pin tablosu: ESP32 ↔ TCA9548A**

| ESP32 DevKit | TCA9548A | Not |
|---|---|---|
| 3V3 | VIN (VCC) | Aralık 1.65–5.5 V |
| GND | GND | |
| GPIO21 | SDA | I²C ana hat, `Wire.begin(21, 22)`, 400 kHz |
| GPIO22 | SCL | |
| GND | A0, A1, A2 | Adres 0x70 |
| 3V3 (veya boş, modülde pull-up varsa) | RST | |
| GPIO27 | KAYDET butonu – GND | INPUT_PULLUP |
| GPIO26 | SIFIRLA butonu – GND | INPUT_PULLUP |

**TCA9548A kanal eşlemesi ve AS5600 bağlantıları**

| Eksen | TCA kanalı | AS5600 SDA | AS5600 SCL | VCC | GND | DIR |
|---|---|---|---|---|---|---|
| θ1 taban | 0 | SD0 | SC0 | 3V3 | GND | GND |
| θ2 omuz | 1 | SD1 | SC1 | 3V3 | GND | GND |
| θ3 dirsek | 2 | SD2 | SC2 | 3V3 | GND | GND |
| θ4 bilek | 3 | SD3 | SC3 | 3V3 | GND | GND |

OUT ve GPO pinleri boş kalır. Firmware kanal seçimi için TCA9548A'ya (0x70) `1 << kanal` baytını yazar, sonra 0x36 adresindeki AS5600'ün RAW ANGLE (0x0C/0x0D, 12 bit) ve STATUS (0x0B) kayıtlarını okur.

**Blok şema**

```
                 +------------+   I2C (SDA=GPIO21, SCL=GPIO22, 400 kHz)   +-----------------+
   PC <--USB---> |   ESP32    |<----------------------------------------->|    TCA9548A     |
 (115200 baud)   |  DevKit    |                                           |  adres 0x70     |
                 |            |<--- GPIO27 --- KAYDET --- GND             |  A0=A1=A2=GND   |
                 |            |<--- GPIO26 --- SIFIRLA -- GND             |                 |
                 | 3V3 -------+---------------------------------------->VIN|                 |
                 | GND -------+---------------------------------------->GND|                 |
                 +------------+                                           | SD0/SC0 -> AS5600 #1 (θ1 taban)
                                                                          | SD1/SC1 -> AS5600 #2 (θ2 omuz)
                                                                          | SD2/SC2 -> AS5600 #3 (θ3 dirsek)
                                                                          | SD3/SC3 -> AS5600 #4 (θ4 bilek)
                                                                          +-----------------+
   Her AS5600 (hepsi adres 0x36, ayrı TCA kanalında):
      VCC <- 3V3,  GND <- GND,  DIR -> GND (BOŞTA BIRAKMA),  SDA <- SDx,  SCL <- SCx,  OUT/GPO boş
      Çip yüzü mıknatısa bakar; mıknatıs-çip boşluğu 0.5–3 mm (tasarım 1.8 mm)
```

**Önemli noktalar**
* **DIR pini** mutlaka GND'ye (veya VCC'ye) bağlanmalıdır; boşta kalırsa yön rastgele değişir. DIR = GND: mıknatısa çipin üstünden bakınca saat yönünde değer artar. Satıcılar arasında yön tanımı çelişkili olabilir; yazılımda `ISARET[]` ile düzeltilir.
* **Besleme:** AS5600 modülleri 3.3 V ile beslenir (ESP32 lojiği 3.3 V). Bazı modüllerde 3V3/5V lehim köprüsü vardır, 3.3 V konumunda olmalıdır. AS5600 çipi 3.3/5 V ile çalışır; ESP32 kartın regülatörü modüllerin toplam akımını karşılar (akım değeri datasheet'ten doğrulanmadı).
* **Pull-up:** AS5600 modüllerinin çoğunda 4.7–10 kΩ pull-up vardır; yoksa her SDx/SCx hattına 3.3 V'a 4.7 kΩ eklenir.
* **100 nF:** M varyantında zorunlu değildir; modüllerde besleme kondansatörü bulunması beklenir (doğrulanmadı). İstenirse her modülün VCC–GND arasına 100 nF eklenebilir.
* **INPUT_PULLUP:** KAYDET ve SIFIRLA butonları ESP32 iç pull-up ile GND'ye bağlanır.
* **Mıknatıs durumu:** `r` komutu STATUS verir: 0x20 (yalnız MD) idealdir; 0x30 zayıf (uzak), 0x28 güçlü (yakın). Mıknatıs yoksa `# UYARI` satırı basılır.
* **Uzun I²C hattı:** eklemler boyunca > 50 cm ise bükümlü çift (SDA+GND, SCL+GND) kullanılır; sorun olursa `Wire.setClock(100000)` yapılır.
* Alternatif: tek kartla iki varyantı da denemek için Uno R4 Minima kullanılabilir (Uno R4 + TCA9548A + AS5600 mümkündür; modülün 5 V uyumluluğu kontrol edilmelidir). Bu bölümün firmware'i yalnız ESP32 için derlenmiştir.

#### 4.3.3 Kablo kesiti ve uzunluk tahmini

Sinyaller düşük akımlıdır (pot ~0.5 mA/adet; I²C ve AS5600 yalnız birkaç mA mertebesi, AS5600 akımı datasheet'ten doğrulanmadı), bu yüzden kesit mekanik esneklik ve eklemlerdeki bükülme için seçilir, akım için değil.

Kablolar 26–28 AWG silikon kablo (Ø1–1.2 mm), jumper kablo ya da zil teli olarak çekilir ve R5'te parçalara eklenen **kapalı kablo tünellerinden** geçirilir (R3'teki 3 mm ağızlı açık oyuklar kaldırıldı). Gövde tünelleri 9 × 9, yanak tünelleri 9 × 7, geçiş bacaları 9 × 10 kesitlidir; bu sayede jumper kablonun Dupont başlığı (2.5 × 2.5 × 14) ve zil teli tünelden itilerek geçer ve 14 mm'lik başlık 90° köşeyi dönebilir (köşeyi dönebilecek en uzun parça yaklaşık 27 mm). Kollar −Z yüzü tablaya gelecek şekilde basılır; tünel tavanları 9 mm köprü ile basılır ve destek gerekmez. Kablolar parçalar birleştirilmeden önce tünellerden geçirilir.

**Kapalı kablo tünelleri.**

| Parça | Tünel / port | Konum |
|---|---|---|
| 03/04 Kol | Pot portu | Yanak dış yüzünde, x = L−22…L−13.5, 8.5 × 9 |
| 03/04 Kol | Yanak tüneli | x = L−35…L−13.5, z = 10…17 (kesit 9 × 7) |
| 03/04 Kol | Geçiş bacası | x = L−35…L−25, z = −4.5…17; yanak tünelini gövde tüneline bağlar |
| 03/04 Kol | Gövde tüneli | x = 24…L−25, kesit ±4.5 (9 × 9) |
| 03/04 Kol | Gövde yan portu | +Z yüzü, x = 24…34; servis halkasıyla üst uzva çıkış |
| 05 Uç efektör | Gövde tüneli ve yan port | Buton cebinden x = 24'e kadar tünel; x = 24…32'de yan port |
| 02 Kolon | Omuz potu portu | +Z yüzünde, Y = 178…187 |
| 02 Kolon | Dikey tünel | Kolon içinde, Y = 106…187, z = 10…17 |
| 02 Taret | Radyal tünel | Taret içinde, Y = 106…113, z = 10…41; taretin yan yüzüne açılır |
| 01 Taban | Arka port | Arka (−X) duvarda 9 × 12, Y = 44…56; alt boşluğa açılır |

**Kablo yolu.** Kablolar parçaları birleştirmeden önce tünellerden geçirilir. (1) 03/04 kollarda kablo pot portundan (x = L−22…L−13.5) yanak tüneline girer, geçiş bacasından gövde tüneline iner ve gövde yan portundan (x = 24…34, +Z yüzü) çıkar. (2) Uç efektörde (05) buton cebinden x = 24'e kadar tünelden geçip x = 24…32 yan portundan çıkar. (3) Mafsalları 8–10 cm servis halkasıyla geçip üst uzvun portuna girer. (4) Kolonda (02) omuz potu portundan (Y = 178…187) dikey tünele (Y = 106…187) iner, taret içindeki radyal tünelden (z = 10…41) taret yan yüzüne çıkar. (5) Taret kenarından ~20 cm yaw servis halkasıyla tabanın arka (−X) duvarındaki 9 × 12 portundan (Y = 44…56) alt boşluğa girer ve içeriden kablo çıkış yarığına iner. Taban potunun kabloları boşluğun içinden doğrudan bu yarığa gider. Döner mafsallarda slip-ring olmadığı için servis halkaları dışarıda kalır ve kablo bağıyla toplanır.

**Kablo sayısı (en kalabalık kesit, kolon):**
* Varyant P: 3 wiper (omuz, dirsek, bilek) + 5V + GND + KAYDET butonu = **6 kablo**.
* Varyant M: 3 AS5600 × (SDA, SCL) + VCC + GND + KAYDET butonu = **9 kablo**. Her AS5600 kendi TCA9548A kanalına gittiği için SDA/SCL hatları ortak kullanılamaz.
* Her iki sayı da 9 × 9 / 9 × 7 kapalı tünellere rahatça sığar.

**Uzunluk tahmini.** Yol uzunlukları parça ölçülerinden toplanmış, kalan kısımlar yuvarlanmıştır; mafsal ve eksen içi dolaşım payı (tahmini) dahil değildir. R5 tünel boyları: kolon dikey tüneli 81 mm (Y 106…187), taret radyal tüneli 31 mm (z 10…41), Kol-1 gövde tüneli 111 mm (L = 160, x = 24…135), Kol-2 gövde tüneli 91 mm (L = 140, x = 24…115), mafsal servis halkası 80–100 mm, yaw servis halkası ~200 mm. Aşağıdaki yuvarlanmış tablo değerleri R3'ten korunan yaklaşıklardır.

| Bölüm | Önerilen kablo | Tahmini uzunluk (taban çıkış yarığından) |
|---|---|---|
| Taban (θ1) sensörü | 26–28 AWG silikon | ~0.1–0.2 m (tahmini; boşluk içinden doğrudan yarığa) |
| Omuz (θ2) sensörü | 26–28 AWG silikon | ~0.4 m (tahmini; taban alt boşluğu + yaw halkası ~200 mm + taret ve kolon tünelleri) |
| Dirsek (θ3) sensörü | 26–28 AWG silikon | ~0.6 m (tahmini; omuz hattı + mafsal halkası ~90 mm + Kol-1 tünelleri) |
| Bilek (θ4) sensörü | 26–28 AWG silikon | ~0.85 m (tahmini; dirsek hattı + halka ~90 mm + Kol-2 tünelleri) |
| Uç efektör KAYDET butonu | 26–28 AWG silikon | ~1 m (tahmini; bilek hattı + halka + uç efektör tüneli) |
| P: sensör demeti | 3 wiper + ortak 5V/GND + buton | kolonda 6 kablo; toplam damar uzunluğu ~5 m (tahmini, 5V ve GND'nin ortak hatla bilek/butona kadar gittiği varsayımıyla) |
| M: sensör demeti | 3 × (SDA, SCL) + VCC + GND + buton; DIR lehim ile GND'ye | kolonda 9 kablo; toplam damar uzunluğu ~7 m (tahmini); >50 cm hatlarda bükümlü çift |

Eklemlerde (rulmanlı mafsallar) 8–10 cm servis halkası, yaw'da ~20 cm servis halkası dışarıda bırakılır; kablolar parçalar birleştirilmeden önce eksen dönüşünde kıstırılmayacak şekilde tünellerden geçirilir. Mafsallardaki halkalar için küçük kablo bağı (2.5 × 100, ~10 adet) kullanılır.

### 4.4 Yazılım özeti

#### 4.4.1 Firmware akışı (iki varyantta ortak)

1. **Başlangıç:** seri port 115200 baud, butonlar INPUT_PULLUP, kayıtlı kalibrasyon yüklenir (P: EEPROM, M: Preferences/NVS). Kayıt yoksa uyarı basılır.
2. **Okuma döngüsü:** P: ~100 Hz (10 ms), her potta 16× aşırı örnekleme + basit IIR filtre (α = 0.25); M: ~200 Hz (5 ms), sarma-duyarlı IIR (α = 0.5); STATUS kontrolü saniyede bir.
3. **Açı:** P: açı = İŞARET × (ham − ham_sıfır) × KAZANÇ (varsayılan kazanç 300/ADC_MAKS); M: açı = sar180(İŞARET × (ham − ham_sıfır) × 360/4096).
4. **İleri kinematik:** r = L2·cos θ2 + L3·cos(θ2+θ3) + L4·cos(θ2+θ3+θ4); x = r·cos θ1, y = r·sin θ1, z = L1 + L2·sin θ2 + L3·sin(θ2+θ3) + L4·sin(θ2+θ3+θ4) (L1=200, L2=160, L3=140, L4=90 mm).
5. **Canlı yayın:** ~20 Hz `J` satırı.
6. **A/B kaydı:** KAYDET'e 1. basış A, 2. basış B + sonuç (`R` satırı, |AB| ve Δθ1..4), 3. basış yeni A. SIFIRLA kısa basış ölçümü iptal eder, 3 s basılı tutma sıfır pozu kalibrasyonudur.
7. **Seri komutlar:** `r` ham değerler (M'de ayrıca STATUS ve I²C hata sayacı), `z` sıfır pozu kalibrasyonu, `a`/`b` butonsuz kayıt, `h` yardım.

**Seri protokol** (115200 baud, satır tabanlı, nokta ondalık, virgül ayraç, 2 ondalık; `#` ile başlayan satırlar insan içindir):

```
J,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>                 canlı, ~20 Hz
A,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>                 A kaydedildi
B,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>                 B kaydedildi
R,<dx>,<dy>,<dz>,<dist>,<dt1>,<dt2>,<dt3>,<dt4>   sonuç
```

**Kalıcı kalibrasyon saklama**
* **P:** `KalibKayit` yapısı (sihirli sayı 0x5242, sürüm 1, ADC bit sayısı, 4 × ham_sıfır, XOR sağlama) EEPROM adres 0'a `put()` ile yazılır. ADC çözünürlüğü (10/14 bit) kayıtla uyuşmazsa kayıt geçersiz sayılır. Sağlama yalnız `saglama` alanından önceki baytları kapsar (Uno R4'ün ARM yapısı hizalama nedeniyle sizeof = 24 olduğundan).
* **M:** ESP32 `Preferences` (NVS), ad alanı `robokol`, anahtarlar `h0..h3` (ham_sıfır, 16 bit). Sıfır pozu kalibrasyonunda ham değerler 16 örneğin **dairesel ortalaması** ile alınır (0/4095 sınırında doğru çalışır).
* **M'ye özgü:** açılar J/A/B satırlarında [−180, 180) aralığına sarılır; Δθ ise sarılmamış (çok turlu) açıdan hesaplanır, yani eksenin A'dan B'ye gerçekte döndüğü açıdır (ör. taban −100°'den 0° üzerinden +120°'ye giderse Δθ1 = +220°).

#### 4.4.2 Derleme sonuçları

| Hedef | Kart | Flash | RAM | Durum |
|---|---|---|---|---|
| `kol_pot.ino` | Arduino Nano (ATmega328P) | 8996 B (%29) | 373 B | Derlendi |
| `kol_as5600.ino` | ESP32 Dev Module | 330636 B (%25) | 23948 B (%7) | Derlendi |
| `kol_pot.ino` | Arduino Uno R4 Minima | — | — | **Derlenmedi** (Uno R4 çekirdeği kurulu değildi) |

Uno R4 için kodda `ARDUINO_UNOR4_MINIMA/WIFI` koşullu derlemesi (14 bit ADC, `analogReadResolution(14)`, USB seri bekleme) bulunur; gerçek kartta doğrulanması gerekir.

#### 4.4.3 PC izleyici (`pc/izleyici.py`)

* Seri porttan J/A/B/R satırlarını okuyan konsol aracıdır; `J` satırlarını tek satırda canlı gösterir, A/B/R olaylarını tablo halinde yazar.
* PC, A ve B koordinatlarından |AB| mesafesini kendisi de hesaplar; firmware'in `R` değeriyle 0.05 mm'den fazla fark varsa uyarı verir.
* Her `R` olayında `olcumler.csv`'ye bir satır eklenir (A/B açıları ve koordinatları, Δ değerleri, |AB|, PC kontrol mesafesi, fark). `--ayirici ";"` Türkçe Excel içindir.
* Kullanım: `python izleyici.py --port COM5 --baud 115200 --csv olcumler.csv`; cihazsız test için `--simule --sure 10` (çıktı `olcumler_simule.csv`).
* Gereksinim: Python 3.11, `numpy`, `pyserial`. Aynı klasörde `kinematik.py` (ileri/ters kinematik, Jacobian, ADC hata analizi) ve 22 birim testi (`test_kinematik.py`) bulunur.

### 4.5 Sensör seçimi ve doğruluk

#### 4.5.1 Yöntem karşılaştırması

| Yöntem | Eksen başı çözünürlük | Mutlak / artımsal | Temas / aşınma | Maliyet (4 eksen, tahmini) | Bu proje için |
|---|---|---|---|---|---|
| Pot B10K + 10 bit ADC (Nano) | 0.29° | Mutlak (270–300°) | Var | ~100–250 TL (doğrulanmadı) | Uygun, lineerlik kalibrasyonu şart |
| Pot + 14 bit ADC (Uno R4) | 0.018° (nominal) | Mutlak | Var | pot + kart | Uygun; hata potun lineerliğinde |
| **AS5600 + TCA9548A** | 0.088° (INL ±1°) | Mutlak 360° | Yok | modül 4×~90–300 TL + çoklayıcı ~100–250 TL | Önerilen |
| AS5600L (adres değiştirilebilir) | 0.088° | Mutlak 360° | Yok | modül bulmak zor | Çoklayıcısız alternatif |
| MT6701 | 0.022° (14 bit) | Mutlak 360° | Yok | AS5600'e yakın (doğrulanmadı) | İyi, kaynak az |
| AS5048A (SPI) | 0.022° | Mutlak 360° | Yok | yüksek | Bütçe izin verirse en iyisi |
| KY-040 mekanik enkoder | 18° (20 adım/tur) | Artımsal | Var | çok düşük | Uygun değil |
| Optik artımsal enkoder | 0.15–0.6° | Artımsal (homing gerekli) | Yok | orta–yüksek | Pasif kolda önerilmez |
| IMU (MPU6050) | pitch ~0.1–1° (durağan) | Pitch mutlak, yaw drift | Yok | düşük | θ1 için uygun değil |
| Kamera + ArUco | mm–cm (kalibrasyona bağlı) | Mutlak (uç konumu) | Yok | webcam + PC | Açıları vermez; doğrulama için |

Pot yaklaşımının güçlü yanları mutlak ölçüm, düşük maliyet ve oran-metrik okumadır. Zayıf yanları lineerlik toleransı, aşınma (karbon 16 mm potlarda dönme ömrü 10 000–15 000 çevrim mertebesi), ölü bölge (θ1 tam tur dönemez) ve kaplin boşluğudur.

**Mikrodenetleyici uygunluğu:** Nano/Uno R3 ve Uno R4 oran-metrik pot ölçümü için uygundur; ESP32 dahili referansı nedeniyle oran-metrik değildir ve ADC'si doğrusal değildir (ADC2 Wi-Fi açıkken kullanılamaz), pot ile önerilmez; ESP32 + TCA9548A + AS5600 önerilen M kombinasyonudur.

#### 4.5.2 Hata modeli ve çözünürlük bütçesi

Küçük açı hataları için uç konum hatası |δp| ≤ Σ dᵢ·|δθᵢ| ile sınırlanır. Kol tam uzanmışken d₁ = 390, d₂ = 390, d₃ = 230, d₄ = 90 mm, yani Σdᵢ = 1100 mm: **her eksende 1°'lik hata uçta en fazla 19.2 mm** yapar. Rastgele 4000 konfigürasyonda sayısal Jacobian ile en kötü vektörel hata 14.1 mm, lineer toplam üst sınır 19.1 mm bulunmuştur (analiz belgesi).

| ADC / sensör | 1 LSB açı | Uç, 1 LSB tüm eksenlerde (lineer, mm) | Uç, RSS (mm) |
|---|---|---|---|
| ATmega328P 10 bit, pot 300° | 0.293° | 5.63 | 3.09 |
| ATmega328P 10 bit, pot 270° | 0.264° | 5.06 | 2.78 |
| Uno R4 14 bit (nominal) | 0.0183° | 0.35 | 0.19 |
| Uno R4 ~12 bit etkin (gerçekçi) | 0.073° | 1.41 | 0.77 |
| ESP32 12 bit (nominal) | 0.073° | 1.41 | 0.77 |
| AS5600 12 bit | 0.088° | 1.69 | 0.93 |
| AS5048A / MT6701 14 bit | 0.022° | 0.42 | 0.23 |
| KY-040 (20 adım/tur) | 18° | 345.6 | 189.9 |

**Pot lineerliğinin uçtaki etkisi** (300° tam ölçek):

| Pot lineerlik | Eksen başı hata | Uç, lineer toplam | Uç, RSS |
|---|---|---|---|
| ±%2 | ±6.0° | 115.2 mm | 63.3 mm |
| ±%1 | ±3.0° | 57.6 mm | 31.6 mm |
| ±%0.5 | ±1.5° | 28.8 mm | 15.8 mm |
| ±%0.2 (çok noktalı kalibrasyon sonrası hedef) | ±0.6° | 11.5 mm | 6.3 mm |

**Diğer hata kaynakları:**
* AS5600 INL ±1° (kalibrasyonsuz): uçta 19.2 mm (lineer) / 10.5 mm (RSS). Mıknatıs iyi merkezlenir ve çok noktalı düzeltme yapılırsa ±0.25° varsayımıyla ~4.8 mm.
* Mafsal/kaplin boşluğu 0.5°/eksen: ~9.6 mm. 3D baskı mafsallarda çoğu zaman gerçek sınırlayıcı budur. R3'te hazır esnek kaplinde (6.35 deliğe 6 mm mil) 0.35 mm radyal boşluk set vidasıyla kapatılır, kalan eksen kaçıklığı 0.175 mm'dir ve açı ölçümüne etkisi ihmal edilebilir düzeydedir; baskın boşluk kaynağı mafsallarda kalır.
* Uzuv boyu hatası 0.5 mm/uzuv: en fazla ~1.5 mm (kumpasla ölçüp firmware'e girin).
* |AB| mesafesinde A ve B'nin sistematik hataları yakın pozlarda kısmen birbirini götürür, en kötü durumda iki katına çıkabilir.

**Sonuç:** pot kullanıldığında baskın hata ADC değil potun lineerliği ve kaplin boşluğudur; 10 bit ile 14 bit arasındaki fark (~5.6 mm → ~0.4–1.4 mm) lineerlik hatasının (onlarca mm) yanında küçüktür. AS5600'de kuantalama ~1.7 mm'dir, asıl hata INL ve mıknatıs merkezlemesidir; ikisi de kalibrasyonla düşürülebilir.

#### 4.5.3 Kalibrasyon yöntemi

1. **Uzuv boyları:** baskı sonrası kumpasla L1..L4 ölçülür, her iki firmware'in ve `pc/kinematik.py`'nin başındaki sabitler güncellenir.
2. **İşaret kontrolü:** `J` satırında her eksen pozitif yönde (θ1 yukarıdan bakınca saat yönü tersi; θ2..θ4 uzvu yukarı kaldırma) artmalıdır, aksi hâlde `ISARET[]` o eksen için −1 yapılır.
3. **Kazanç (yalnız P, iki nokta):** eksen 0°'ye getirilip `r` ile ham0, +90°'ye getirilip ham90 alınır; KAZANÇ = 90 / (ham90 − ham0) [°/adım], `KAZANC[]` dizisine yazılıp kart tekrar yüklenir. Varsayılan kazanç 300/1023 ≈ 0.293 °/adım (Uno R4'te 300/16383). AS5600'de kazanç sabittir (360/4096).
4. **Sıfır pozu (ikisi de):** kol tamamen yatay ve ileri (θ1 = θ2 = θ3 = θ4 = 0) getirilir, SIFIRLA 3 s basılı tutulur (veya `z`). ham_sıfır değerleri EEPROM/NVS'ye yazılır. Kontrol: `J` satırı yaklaşık `J,0,0,0,0,390,0,200` vermelidir.
5. **Doğrulama:** omuz dik (θ2 = 90°) iken x ≈ 0, z ≈ 590 beklenir; ayrıca 100 mm aralıklı iki işaret arasında A/B ölçümü yapılıp |AB| cetvelle karşılaştırılır.
6. **Önerilen iyileştirme (analiz belgesi):** pot için iki nokta kalibrasyonu yetmez; her ~15°'de bir ölçümle çok noktalı kalibrasyon tablosu önerilir. Mevcut firmware yalnız iki nokta (kazanç + sıfır) destekler; çok noktalı tablo bir yazılım geliştirmesidir.

### 4.6 Elektronik kutusu ve LCD ekran (R4)

Kart, piller, breadboard ve koldan gelen kablolar kolun yanında masada duran 3D baskı bir kutuya toplanır. 20×4 LCD ekran kutunun kapağına gömülüdür. Ayrıntılı şartname `docs/KUTU_TASARIM.md` dosyasında (R5 değişiklikleri §8 ve `docs/revizyonlar/REVIZYON_R5.md` §B), geometri `cad/uretec/RobotKolUretec.cs` içindeki `KutuOlcu` sınıfında. Kutu `RobotKolUretec.exe <cad> kutu` komutuyla üretilir.

![Kutu, kapak kapalı](cad/montaj/gorsel_Kutu_Uno_izometrik.png)

![Kutunun içi, üstten (kapak ve LCD gizli)](cad/montaj/gorsel_Kutu_Uno_ust.png)

![Kutu, kapak açık (110°)](cad/montaj/gorsel_Kutu_kapak_acik.png)

**Ekran nereye konmalı?** Kutunun kapağına. Ayrı bir ekran kutusu ikinci bir muhafaza, ikinci bir kablo demeti ve uzun bir I²C hattı demektir. Kapakta ise LCD karta 4 kısa kabloyla (5V, GND, SDA, SCL) bağlanır ve kutu kolun yanında masada durduğu için ekran rahat okunur.

**Ekran tipi:** 2004 (20×4) + PCF8574 I²C modülü öneriliyor. 1604 (16×4) Türkiye'de I²C modüllü olarak az bulunuyor. 2004 aynı 4 satırı verir, satır başına 20 karakterle de `AB=123.4mm` gibi satırlara yer kalır.

#### Bileşen ölçüleri (araştırma: Gemini 4 Neon Medium)

| Parça | Ölçü | Güvenilirlik |
|---|---|---|
| Arduino Uno R3 | Kart 68.6 × 53.4 × 1.6. Ø3.2 delikler (13.97, 2.54), (15.24, 50.80), (66.04, 7.62), (66.04, 35.56). USB-B ≈ 12 × 11, DC jack ≈ 9 × 11 | Yüksek (arduino.cc). USB taşması doğrulanmadı |
| Arduino Nano V3 | 18 × 43.2 × 1.6. Mini-USB ≈ 7.8 × 4. Pin sıraları arası 15.24 | Yüksek. USB-C klon doğrulanmadı |
| 18650 hücre | Korumasız Ø18–18.3 × 65; korumalı 67–70 boy | Yüksek. **Korumasız (65 mm) alın** |
| 2'li 18650 yatak (seri, açık) | 74–78 × 40–46 × 15–21 (kalıba göre) | Orta. Kutudaki çerçeve iç ölçüsü 82 × 47 |
| Mini breadboard 170 | 47 × 35 × 8.5 | Yüksek |
| LCD 2004 + I²C | Kart 98 × 60, delikler 93 × 55, görüntü alanı 76 × 25.2, kalınlık ~13–14.5 | Yüksek. Bezel ve konum doğrulanmadı |
| IC125B-S mini anahtar (dikdörtgen, KCD11-101) | Panel kesimi 13.8 × 9.2, çerçeve 15 × 10.5, gövde 13.2 × 9, boy 19 | Yüksek (Robotistan ürün çizimi) |

#### Kutu (13_Kutu_Govde) ve kapak (14_Kutu_Kapak)

- **Ölçüler ve hacimler:** Dış 175 × 120 × 57.5. Kapakla 60.5. İç 170 × 115 × 55. Duvar 2.5. 220 × 220 tablaya sığar. R5 SolidWorks hacimleri: `13_Kutu_Govde` 147.1 cm³, `14_Kutu_Kapak` 56.6 cm³, `16_Kutu_Kanal_Kapagi_Sag` 2.8 cm³, `17_Kutu_Kanal_Kapagi_Arka` 2.6 cm³. Arka iki köşe kolonu, iç kablo kanallarının köşede birleşmesi ve menteşe için kaldırılmıştır.
- **Yerleşim (üstten bakınca):** Arduino sol arkada, pil yatağı sol önde, breadboard sağ ortada, kablo girişi sağ duvarda arkada. Uno 4 ayak üstünde durur (Ø6 × 6, M3×6).
- **Pil yatağı:** 8 mm yüksek çerçevede durur; tabandaki 4 yarıktan geçen kablo bağıyla bağlanır. Breadboard 1.5 mm'lik çerçeveli cebe çift taraflı bantla yapışır.
- **Kod yükleme:** Sol duvarda **USB penceresi** 19 × 18.5 ve **DC jack penceresi** 12 × 13 var. Kart kutudan çıkarılmadan kod atılır. Pencere hem Uno'nun USB-B fişine hem plakadaki Nano'nun mini-USB fişine uyar.
- **Koldan gelen kablolar ve iç kablo kanalları (R5):** Eski Ø12 kablo girişi ve kablo bağı kulağı kaldırıldı. Yerine sağ duvarda doğrudan **K1** kanalına açılan **11 × 8 dikdörtgen pencere** (sy 92…103, Y 1…9) açıldı. Tabanda U kesitli, 1.5 mm duvarlı ve 9 mm yüksekliğinde iki iç kablo kanalı bulunur: **K1** (sağ duvar boyunca, iç genişlik 8.5 mm, ön ucu sy 10'da anahtar ve pile açık) ve **K2** (arka duvar boyunca, iç genişlik 8 mm, sol ucu sx 78'de Uno dijital header'ına açık). K1 ve K2 sağ arka köşede L şeklinde birleşir; duvarlarında breadboard'a ve öne bakan 6 mm'lik **tarak çıkışları** vardır (K1'de sy 30…36 ve 75…81; K2'de sx 100…106 ve 125…131). Kanalların üstüne ayrı basılan ve yerine oturan iki kapak kapanır: `16_Kutu_Kanal_Kapagi_Sag` ve `17_Kutu_Kanal_Kapagi_Arka` (kalınlık 1.6 mm, altında 1.5 mm yön veren dil).
- **Güç ve buton:** Kapağın üstünde **on-off anahtar** var (R6). Anahtar dikdörtgen bir IC125B-S. Kapaktaki kesim 14.0 × 9.4; tırnaklar tutsun diye kesim çevresindeki 22 × 16'lık alanda kapak alttan 1.5 mm'ye inceltildi. Kapakta ayrıca Ø7.2 **SIFIRLA** butonu (PBS-110) var.
- **Menteşeli kapak ve mıknatıslı kilit (R5):** Eski 4 adet M3×10 kapak vidası (ve kapaktaki vida delikleri/havşaları) kaldırıldı. Kapak arka kenarda **2 menteşe** (Menteşe A ve B, eksen sy = 122, Y = 54) ile gövdeye bağlanır; her menteşede gövde–kapak–gövde sırasıyla 3 parmak (aralarında 0.5 mm boşluk), Ø8 silindir ve Ø3.3 delik vardır. Pim olarak **2× M3×30 imbus vida** ve **2× M3 fiberli somun** kullanılır. Kapak arka kenarından açılır ve SolidWorks'te LCD bağlıyken **110°'ye kadar** (0°, 30°, 60°, 90°, 110°) girişim 0 olarak test edilmiştir. Kapağı kapalı tutmak için ön iki köşe kolonunda ve kapağın altında (merkezler (4, 4) ve (166, 4), Ø6.2 cepler) toplam **4× Ø6×2 neodimyum mıknatıs** (çekecek kutup yönünde yapıştırılır) bulunur. Ön duvarın üst kenarında kapağı kaldırmak için **20 × 5 parmak tutamağı** (sx 75…95, Y 50…55) vardır. LCD, kapağın altındaki 4 ayağa (9.5 yüksek) M2.5×6 vidayla tutturulur; ekran 82 × 32 pencereden görünür. Kapak üst yüzü tablaya gelecek şekilde ters basılır.
- **Nano kullanılırsa:** 15_Nano_Plakasi Uno ayaklarına M3×8 ile vidalanır. Mini breadboard plakadaki cebe, Nano da breadboard'a takılır; mini-USB soketi aynı pencereye bakar.
- **Doğrulama:** SolidWorks'te iki montaj üretildi (`00_Kutu_Montaj_Uno`, `00_Kutu_Montaj_Nano`). İkisinde de girişim 0; menteşe testi 110°'ye kadar girişim 0 verdi. Doğrulanmayanlar: mıknatıs tutma kuvveti (kapak, LCD ile birlikte tahmini ~80 g) ve menteşe parmaklarının baskı toleransı (sıkı gelirse Ø3.3 delikler 3.4'e büyütülür).

#### Besleme

2×18650 seri bağlanır (dolu 8.4 V, nominal 7.4 V). Hat şöyle: pil → kapaktaki on-off anahtar → Arduino **VIN** (ya da DC jack). VIN girişi 7–12 V ister.

- Pil 7 V'un altına inince 5 V hattı kararsızlaşır. Bu durumda hücreler şarj edilmeli.
- LCD arka ışığıyla birlikte daha uzun ve kararlı çalışma için 5 V'luk bir step-down çevirici ile **5V** pini beslenebilir (opsiyonel).
- Şarj için 2S Li-ion (8.4 V CC/CV) şarj cihazı kullanılır ya da hücreler çıkarılıp tek tek şarj edilir. 2S BMS kartı (HX-2S, ~46 × 20 × 3.5) koruma için opsiyoneldir.
- Bilgisayara USB ile bağlıyken anahtar kapatılabilir; kart USB'den beslenir.

#### LCD bağlantısı

**Bağlantı:** I²C modülünün VCC'si 5V'a, GND'si GND'ye, SDA'sı A4'e, SCL'si A5'e bağlanır (Uno ve Nano'da aynı).

**Firmware (`firmware/kol_pot/kol_pot.ino`):**
- **Adres:** Açılışta önce 0x27, sonra 0x3F denenir. Ekran bulunamazsa ölçüm seri port üzerinden sürer.
- **Kütüphane:** "LiquidCrystal I2C" (Frank de Brabander).
- **Neden parça parça yazılıyor:** I²C ile bir karakter yaklaşık 1.3 ms sürer. Pot okuması ve butonlar aksamasın diye her 30 ms'de yalnızca 10 karakterlik bir yarım satır yazılır, o da yalnızca değiştiyse. Tam ekran yaklaşık 4 Hz'de yenilenir ve `lcd.clear()` kullanılmadığı için titreme olmaz.
- **Bellek:** Uno'da program %47 (15.4 KB), RAM %55.

**Ekranlar:**

```
Canlı                   B kaydından sonra (4 s)  Ardından (4 s)
T1  -30.0 T2   60.0     |AB| =   123.45 mm       Eksen donusleri dT
T3 -100.0 T4  -40.0     dx  -12.3 dy   45.6      d1   30.0 d2  -10.0
X  175.7  Y  101.4      dz  -20.1 (mm)           d3    5.0 d4    0.0
Z  159.9 AB  123.4mm    KAYDET: yeni A           KAYDET: yeni A
```

- **Canlı ekranın son satırı** duruma göre değişir: "KAYDET: A", "B bekliyor" ya da son |AB|.
- **Kısa mesajlar** 1.5 s gösterilir: A kaydı, sıfır pozu kalibrasyonu ve ölçüm sıfırlama.
### Notlar / tutarsızlıklar

1. **Pot lineerlik ve tolerans değerleri.** Plan "tolerans ±%20 tipik" der; bu direnç değeri toleransıdır. Açı doğruluğunu belirleyen lineerlik hatası farklı bir büyüklüktür (analiz belgesi ±%2, ±%1, ±%0.5 senaryoları kullanır; gerçek potun lineerliği datasheet'te çoğu zaman verilmez, doğrulanmadı).
2. **ADC adımı uç hatası: iki farklı değer.** `pc/README.md` 10 bit için en kötü durum uç hatasını 4.15 mm (Jacobian'a dayalı, 1 adım) verir; `SENSOR_MCU_ANALIZ.md` 1 LSB tüm eksenlerde lineer toplamı 5.63 mm, RSS 3.09 mm verir. Modeller farklıdır, çelişki değildir; bu bölümde analiz belgesindeki lineer toplam ve RSS sayıları kullanılmıştır.
3. **"Önerilen" varyant.** `BAGLANTI.md` P'yi "hocanın önerisi", M'yi "önerilen alternatif" olarak adlandırır; `SENSOR_MCU_ANALIZ.md` AS5600 + TCA9548A + ESP32'yi "önerilen" ve pot için Uno R4'ü önerir. Bu bölüm her ikisini koşullu önerir (4.1).
4. **Uno R4 derlenmedi.** Pot firmware'i yalnız Nano (ATmega328P) için derlenmiştir; Uno R4 yolu (14 bit ADC, USB bekleme, EEPROM yapısı hizalaması) kodda vardır ama gerçek kartta/çekirdekle doğrulanmamıştır.
5. **Pin adlandırma.** `BAGLANTI.md` bir yerde AS5600 GPO pinini "PGO" olarak yazar; modül serigrafisinde GPO'dur. Her iki durumda pin boş kalır. Ayrıca modül pin sırası ve yön tanımı satıcıya göre değişebilir (serigrafi kontrol edilmeli).
6. **Doğrulanmayan fiziksel ölçüler.** TCA9548A kart boyutu (~21 × 18 mm) ve ESP32 DevKit boyutu (~28 × 52 mm) üreticiye göre değişir (doğrulanmadı). Uno R4 Minima 68.6 × 53.4 mm görev tanımından alınmıştır, bu belgelerde doğrulanmamıştır. Nano klon kart ölçüsü R2'de 18.5 × 43.2 mm olarak düzeltilmiştir (eski değer 18 × 45); parça gelince kumpasla doğrulanmalıdır. Pot burç boyu datasheet'te 6.2–6.5 mm'dir (kodda burç 6.5 mm modellenmiştir).
7. **Pot braketinde gövde yuvası yok.** `Pot_Burc_Deligi` Ø7.4 ve Ø3.2 yuvarlak `Pot_Tirnak_Deligi` (merkezden 7.8 mm) vardır; Ø17 flanşlı pot gövdesi için ayrı bir yuva kodda bulunmaz, gövde plakanın dışında oturur (`PotModel`: Ø17 flanş × 9.2, burç 6.5 mm, mil Ø6 toplam 15 mm, L15). Analiz belgesindeki "yuva Ø16.5–16.8" önerisi uygulanmamıştır. Plaka kalınlığı 3 mm olduğu için analizdeki "≤ ~4 mm" koşuluyla uyumludur.
8. **Buton cebi.** Kodda `Buton_Deligi` Ø7.2 (PBS-110 Ø7 montaj deliği için), `Buton_Cebi` Ø12 (R = 6) alttan, üst yüzde 2.5 mm et (buton paneli) bırakacak şekilde kesilir (R2: 3 → 2.5 mm, PBS-110 panel kalınlığı en fazla 3.0 mm); bu et kalınlığı kodun `g − 2.5` ifadesinden çıkarılmıştır, SolidWorks modelinde ölçülerek doğrulanmalıdır. Buton pozisyonu bilek ekseninden X = 40 mm'dir. SIFIRLA butonu için CAD'de delik yoktur.
9. **Ekran.** Eski plandaki opsiyonel OLED SSD1306 yerine LCD 2004 + I²C kullanılıyor (A4/A5). Firmware desteği eklendi (§4.6 "LCD bağlantısı").
10. **Fiyat ve kablo uzunlukları** tamamen tahminidir; AS5600 modül aralığı (~90–300 TL) dışındaki fiyatlar `SENSOR_MCU_ANALIZ.md` içinde bile "doğrulanmadı" olarak işaretlidir. Kablo uzunlukları R3'te kablo yoluna göre tahmin edilmiştir (taban çıkış yarığı → bilek ~0.85 m, butona ~1 m); R5'te kapalı kablo tünellerine geçilmiş, yuvarlanmış yaklaşık uzunluklar korunmuştur. Tünel içi ve eksen çevresi dolaşım payları dahil değildir.
11. **Vida adetleri (R3).** Pot braketi için M3×45 × 8 ve AS5600 braketi için M3×35 × 8 (4 braket × 2 vida). Baskı kaplin kalktığı için V4 (M3×8 mil set vidası) kaldırılmıştır; hazır kaplin kendi vidalarıyla gelir (satıcılar "her tarafta 2× M3" der, doğrulanmadı). V3 (M3×5 set vidası, 4 adet) yalnız AS5600 varyantında mıknatıs tutucunun mil set vidasıdır.
12. **Kablo bağlantı noktası.** BAGLANTI.md'de DIR = GND "saat yönü artan" olarak tanımlanır; analiz belgesi yön tanımının satıcıya göre çeliştiğini belirtir. Montajdan sonra `J` satırıyla işaret kontrolü (4.5.3, adım 2) zorunludur.
13. **R2 revizyonu (2026-11-29):** piyasa araştırmasına göre güncellendi, bkz. docs/revizyonlar/REVIZYON_R2.md. Pot WH148 B10K L15 (L20 de uyar), Ø17 flanş, braket/kaplin ölçüleri, M3×5 lokma set vidası, buton paneli 2.5 mm ve Nano klon ölçüsü güncellendi. Doğrulanamayanlar: pot lineerliği/elektriksel açı ve somun ölçüsü, bacakların gövde yüksekliği, AS5600 kart ölçüleri (parçalar gelince kumpasla ölçülmeli).

14. **R3 revizyonu (2026-11-29):** `docs/revizyonlar/REVIZYON_R3.md` ve `docs/piyasa/04_kaplin.md` uygulanmıştır: hazır kaplin (D19×L25, 6.35×8, M3 set), braket ölçüleri, mıknatıs tutucu ve açık kablo kanalları güncellendi (R3 açık oyukları **R5'te kaldırılıp kapalı tünellerle değiştirilmiştir**, bkz. madde 15). Teslimde ölçülecekler: kaplinin set vidası konumu/ölçüsü ve delik derinliği, Ø8 deliğin M8 dişe oturması; R2'den kalan ölçümler (pot bacak yüksekliği, M7 somunu, PBS-110 boyu, AS5600 çip konumu) hâlâ geçerlidir.

15. **R5 revizyonu (2026-12-02):** `docs/revizyonlar/REVIZYON_R5.md` ve `docs/KUTU_TASARIM.md` §8 uygulanmıştır. Robot kolda R3 açık oyukları yerine kapalı kablo tünelleri (9 × 9 gövde, 9 × 7 yanak, tabanda 9 × 12 arka port) getirildi. Elektronik kutusunda menteşeli kapak (2 menteşe, M3×30 + M3 fiberli somun, 110° test edildi), 4× Ø6×2 mıknatıslı kilit, 20 × 5 parmak tutamağı, L birleşimli K1/K2 iç kanalları + 16/17 kapakları ve 11 × 8 sağ duvar giriş penceresi eklendi; 4× M3×10 kapak vidası, Ø12 delik ve kablo bağı kulağı kaldırıldı. Doğrulanmayanlar: mıknatıs tutma kuvveti (~80 g kapak+LCD) ve menteşe parmaklarının baskı toleransı.
