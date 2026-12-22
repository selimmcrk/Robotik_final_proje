# 4 Eksenli Pasif Robot Kol — Proje Raporu

Robotik dersi final projesi. Kol motorsuzdur ve elle hareket ettirilir. Her eksendeki açı sensörü okunur. Uç noktanın
**A → B** arasındaki mesafesi ile **her eksende dönülen açı** mikrodenetleyicide hesaplanır.

![Montaj (pot varyantı)](../../cad/montaj/gorsel_Pot_izometrik.png)

## 1. Ders çizimine göre yapı

Ders çizimi `RobotikDersteYazılanlar.pdf` dosyasındadır. Tasarım bu çizimi birebir izler:

| Çizimdeki öğe | Tasarımdaki karşılığı |
|---|---|
| R' tabanı, n3¹ etrafında dönüş, "rulman" kutusu | `01_Taban` içinde iki adet 608ZZ rulman düşey eksende. Dönen `02_Govde_Kolon` (taret + kolon) |
| l1 ≈ 20–30 cm kolon | L1 = 200 mm (masa → omuz ekseni) |
| n1² omuz, n1³ dirsek ("çift rulman"), n1⁴ bilek | Üç paralel yatay pitch ekseni. Her biri çatal–dil mafsallı ve **çift 608ZZ rulmanlı** |
| Her eksende "Pot" | Her eksende ortak bir sensör braketi. Pot veya AS5600 aynı deliklere takılır |
| Uç nokta A, Δx Δy Δz | `05_Uc_Efektor` konik uç ve Ø3.2 pim/kalem yuvası. Üzerinde KAYDET butonu var |
| "Motor yok" | Tüm mafsallar serbest (rulmanlı). Kol elle götürülür, butonla A ve B kaydedilir |

Uzuv boyları: **L1 = 200, L2 = 160, L3 = 140, L4 = 90 mm**. Baskıdan sonra bunları kumpasla ölçüp firmware'e girin.

## 2. Kinematik ve hesap

Koordinat tablası çerçevesinin orijini, taban ekseninin masayı kestiği noktadır (z yukarı). θ1 tabanın dönüşüdür.
θ2, θ3 ve θ4 birbirine göre bağıl pitch açılarıdır.

```
r = L2·cos θ2 + L3·cos(θ2+θ3) + L4·cos(θ2+θ3+θ4)
x = r·cos θ1      y = r·sin θ1
z = L1 + L2·sin θ2 + L3·sin(θ2+θ3) + L4·sin(θ2+θ3+θ4)

|AB| = √(Δx² + Δy² + Δz²)        Δθi = θi(B) − θi(A)
```

Doğrulama:

- SolidWorks montajı örnek pozda (θ = 30°, 60°, −100°, −40°) uç noktası olarak (175.695, 101.437, 159.941) mm verdi. Formül de aynı değeri veriyor.
- Python testleri: 22/22 geçti.
- Firmware mantık testleri: 167/167 geçti.

Çalışma alanı: uç noktanın erişimi omuzdan 390 mm'dir. Masa yüzeyinde ön tarafta r = 0…330 mm aralığına, θ1 ile ±135°'lik bir yay boyunca ulaşılır.

## 3. "Pot yerine farklı bir yöntem olabilir mi?"

Evet. Ayrıntılar ve kaynaklar `docs/SENSOR_MCU_ANALIZ.md` dosyasında:

| Yöntem | Çözünürlük | Mutlak mı? | Aşınma | Değerlendirme |
|---|---|---|---|---|
| Potansiyometre (hocanın önerisi) | 10 bit ile 0.29° | Evet (~270–300°) | Var | Basit ve ucuz. **Asıl hata lineerlikten gelir**: ±%2 lineerlik uçta onlarca mm hata yapar, çok noktalı kalibrasyon şarttır |
| **AS5600 manyetik enkoder** | 0.088° (12 bit) | Evet, 360° | **Yok (temassız)** | **Önerilen alternatif.** Milin ucuna Ø6×2.5 mıknatıs, karşısına çip konur. Dördü de 0x36 adresinde olduğu için TCA9548A çoklayıcı gerekir |
| Artımsal enkoder (KY-040 vb.) | 18° (20 adım) | Hayır, sıfırlama gerekir | Var | Uygun değil |
| Her uzuvda IMU (MPU6050) | Pitch için iyi | Pitch evet, yaw kayar | Yok | Taban (yaw) için uygun değil |
| Kamera + ArUco işaretçi | Kameraya bağlı | Ucu doğrudan ölçer | Yok | Eksen açılarını vermez. Doğrulama aracı olarak iyi |

Tasarım iki sensörü de destekler. Braket ve kaplin değiştirilerek aynı kol iki yöntemle kurulabilir. Raporda iki yöntemi
koordinat tablası üzerinde karşılaştırmak, hocanın sorusuna deneysel bir cevap olur.

## 4. Mikrodenetleyici seçimi

| Varyant | Önerilen kart | Neden |
|---|---|---|
| Pot | **Arduino Uno R4 Minima** (14 bit ADC, 5 V). Bütçe kısıtlıysa **Arduino Nano** | Pot 5 V'tan beslenip aynı referansla okunur; bu oran-metrik ölçüm besleme dalgalanmasını yok eder. Nano'nun 10 bit ADC'si de yeter, çünkü baskın hata potun kendisindedir |
| AS5600 | **ESP32 DevKit + TCA9548A** | 3.3 V I²C, hızlı. Wi-Fi/Bluetooth ile PC'ye kablosuz veri gönderme seçeneği var |
| ✗ | ESP32 ile doğrudan pot okumak | ESP32 ADC'si lineer değil ve dahili referans kullanır (oran-metrik değil). ADC2 Wi-Fi ile çakışır |

## 5. Dosyalar

| Klasör | İçerik |
|---|---|
| `cad/parcalar/*.SLDPRT` | SolidWorks 2026 parçaları. Her özelliğin Türkçe adı var, düzenlenebilir |
| `cad/montaj/*.SLDASM` | İki montaj (Pot, AS5600). Eklemler **hareketli eşleşmelerle** bağlı; kolu SolidWorks'te fareyle sürükleyebilirsiniz |
| `cad/stl/`, `cad/step/` | Baskı dosyaları (mm). Bambu/Prusa dilimleyiciler STEP dosyasını da açar |
| `cad/uretec/RobotKolUretec.cs` | Tüm CAD'i üreten parametrik program. `Olcu` sınıfındaki değeri değiştirip `build.ps1` ve ardından `bin\RobotKolUretec.exe <cad klasörü> hepsi` komutunu çalıştırın. `sinir` modu eklem sınırlarını test eder |
| `firmware/kol_pot/`, `firmware/kol_as5600/` | Arduino Nano/Uno R4 ve ESP32 kodları (derlenip doğrulandı). Bağlantılar `firmware/BAGLANTI.md` dosyasında |
| `pc/` | `izleyici.py` (seri port izleme + CSV), `kinematik.py`, testler, çalışma alanı analizi |
| `docs/` | Şartname, sensör/MCU analizi, hata bütçesi betiği |

## 6. Tasarım doğrulaması

| Kontrol | Sonuç |
|---|---|
| SolidWorks girişim kontrolü (her iki montaj, tüm donanım dahil) | **0 girişim** |
| Montajdan okunan uç noktası ile FK formülü | Birebir aynı (0.001 mm) |
| Eklem sınırları (girişim testi) | θ1 ±140° (durdurucu), θ2 −27.7°…207.7°, θ3/θ4 ±117.7° |
| Bağımsız mekanik gözden geçirme (montaj/tolerans + baskı/dayanım) | 3 kritik ve birçok önemli bulgu çıktı, aşağıdakiler düzeltildi |

Gözden geçirmede düzeltilen sorunlar:

- **Dil çatala takılamıyordu.** Dildeki Ø11.5 çıkıntılarla genişlik 23 mm'ydi, yanaklar arası ise 17 mm. Çıkıntılar ayrı
  `11_Ara_Pul` parçası yapıldı. Sonuç olarak kollar desteksiz basılabiliyor.
- **Kaplin duvarı yoktu.** Ø14 kaplin, altıgen lokmanın 15.2 mm'lik köşe çapından küçüktü. Kaplin Ø21'e büyütüldü.
- **Altıgen lokma boşluğu ±1.6° histerezis yapıyordu.** Bu, uçta yaklaşık 20 mm hata demek. Somunun düz yüzüne bastıran
  **radyal M3 set vidası** eklendi; bu vida mıknatıs tutucunun eksenel kaymasını da önler.
- **Taban dönüşünde mekanik durdurucu yoktu** (pot kırılabilirdi). Taban pimi ve taret yay kanalı eklendi, dönüş ±140° ile sınırlı.
- Taret altındaki çıkıntı dik baskıyı engelliyordu. Yerine ayrı 1 mm'lik `12_Taret_Pulu` kondu.
- Uç pimi koninin içinde tanımsızdı. Kesik koni ve Ø3×30 çelik pim kullanıldı; **pim ucu L4 = 90 mm noktasıdır**.
- Pot burcunun kaplinle arasındaki pay artırıldı. AS5600 hava boşluğu 1.8 mm yapıldı. Braket köşeleri ile vida derinlik
  ve havşaları düzeltildi. Kablo çıkışı yükseltildi.

## 7. Baskı listesi

| Parça | Adet | Boyut (mm) | Baskı yönü |
|---|---|---|---|
| 01_Taban | 1 | 140×140×94 | Flanş tablada. Alt boşluğun tavanı için destek gerekir |
| 02_Govde_Kolon | 1 | 80×80×131 | Taret tablada, dik. Omuz rulman yuvalarına destek verin veya 0.12–0.16 mm katman kullanın |
| 03_Kol1_Omuz_Dirsek | 1 | 196×40×37 | Yan yatık (yanak yüzü tablada) |
| 04_Kol2_Dirsek_Bilek | 1 | 176×40×37 | Yan yatık |
| 05_Uc_Efektor | 1 | 97×32×16 | Yan yatık |
| 06_Mil_Burcu | 1 | Ø11.5×22 | Dik, %100 dolgu |
| 11_Ara_Pul | 6 | Ø11.5×3.5 | %100 dolgu, PETG tercih edilir |
| 12_Taret_Pulu | 1 | Ø11.5×1 | %100 dolgu (yerine metal pul da olur) |
| 07_Pot_Kaplin **veya** 09_Miknatis_Tutucu | 4 | Ø21 | Lokma tablada, %100 dolgu |
| 08_Pot_Braket **veya** 10_AS5600_Braket | 4 | 42×24 | Plaka tablada (ters) |

Önerilen ayarlar:

- PLA (rijitlik için) veya PETG, 0.4 nozul, 0.2 mm katman.
- Uzuvlarda 5 duvar ve %35–40 gyroid dolgu; taban ve kolonda 4 duvar, %20–25 dolgu.
- **Önce test kuponu basın:** Ø22.2 rulman yuvası, Ø8.3 delik ve 13.1 altıgen. Rulman hafif presle girmelidir. Gerekirse
  `Olcu.RulmanD` değerini değiştirip modeli yeniden üretin.

## 8. Malzeme listesi (baskı dışı)

| Malzeme | Adet |
|---|---|
| 608ZZ rulman (8×22×7) | 8 |
| M8×50 cıvata, **DIN 931 (kısmi dişli)** | 3 |
| M8×60 cıvata, DIN 931 | 1 |
| M8 nyloc somun | 4 |
| M8 pul; iç bileziğe basacak küçük pul (8.4×≤15) tercih edilir | 7 |
| M3×6 set vidası (her kaplin/tutucuda 1–2 adet) | 8 |
| M3 DIN 912 vida: pot braketi için M3×40, AS5600 braketi için M3×30 | 8 |
| Ø3×30 çelik pim (uç ölçüm pimi; gümüş çelik ya da matkap sapı olabilir) | 1 |
| Masaya bağlantı için M4 vida ve geniş pul (**zorunlu**, tabla vidasızken kol devrilir) | 4 |
| **Pot varyantı:** 10 kΩ lineer (B10K) WH148/RV16 pot, **L20 mil**, M7 burç | 4 |
| **AS5600 varyantı:** AS5600 modül + Ø6×2.5 diametrik mıknatıs | 4 |
| **AS5600 varyantı:** TCA9548A çoklayıcı | 1 |
| Arduino Uno R4 Minima / Nano veya ESP32 DevKit | 1 |
| Ø7 mini buton (PBS-110, uçtaki KAYDET) | 1 |
| SIFIRLA butonu | 1 |
| 100 nF kondansatör (pot uçlarına) | 4 |
| 6–8 damarlı ince, esnek kablo; kablo bağı | — |

## 9. Montaj

1. **Rulmanlar:** rulmanları yanak yuvalarına **dıştan** presleyin; iç taraftaki Ø14 dudak rulmanı durdurur. Pitch
   mafsallarında ara pulu, rulmanı takmadan önce yuvanın içinden dudak deliğine bırakın.
2. **Taban:**
   - Tabanı masaya bağlamadan önce kurun.
   - Rulmanları ve mil burcunu takın. M8 somunu taretin yan yuvasına sürün.
   - Taret pulunu üst rulmanın iç bileziğine koyun. Tareti, taban pimi taret altındaki yay kanalına girecek şekilde
     oturtun; pimin kanalda ortada olduğu konum θ1 = 0'dır.
   - Alttan pul ile M8×60 cıvatayı takıp somuna sıkın. Somuna orta mukavemetli diş kilitleyici sürün.
3. **Pitch mafsalları:**
   - Dili çatala sürün ve iki ara pulu yerleştirin.
   - Rulmanları presleyin. Sonra şu sırayla takın: pul, M8×50, rulman, ara pul, dil, ara pul, rulman, pul, nyloc somun.
   - **Elle, yaklaşık 1–1.5 N·m sıkın.** Aşırı sıkarsanız PLA ezilir. Eksenel boşluk kalırsa 0.1–0.2 mm şim ekleyin.
   - Kablolar cıvata başı tarafından, eksene yakın ve gevşek bir halka bırakarak geçirilmelidir. Kabloyu çatal
     aralığından geçirmeyin.
4. **Sensör:** kaplini veya mıknatıs tutucuyu somunun/cıvata başının üzerine geçirin ve **lokma set vidasını somunun düz
   yüzüne sıkın**. Ardından braketi 2× M3 ile yanağa vidalayın.
   - Pot: burcu braket deliğinden geçirin, somununu altından takın ve tırnağı yuvasına oturtun.
     - Dirsek ve bilek potlarını uzuv düzken (θ = 0) orta konuma getirin.
     - **Omuz potunu kol dikken (θ2 = 90°) orta konuma getirin.**
     - Ardından mil set vidasını sıkın.
   - AS5600: modülü çip mıknatısa bakacak şekilde plakanın altına yapıştırın. Pinler plakadaki yarıktan çıkar.
     Mıknatıs ile çip arasında yaklaşık 1.8 mm boşluk kalır.
5. **Uç pimi:** pimi, ucu bilek ekseninden tam 90 mm uzakta olacak şekilde yapıştırın. Sonra bu mesafeyi kumpasla ölçüp
   firmware'e girin.
6. **Kalibrasyon:**
   - Kolu sıfır pozuna getirin (tamamen yatay ve ileri). SIFIRLA butonunu 3 sn basılı tutun.
   - Pot varyantında her eksen için 90° noktasıyla iki noktalı kazanç ayarı yapın (`r` komutu ham değerleri gösterir).
   - Daha iyi doğruluk için, baskılı ızgaradaki en az 10 bilinen noktaya dokunup uzuv boylarını ve kazançları
     en küçük kareler yöntemiyle uydurun.

## 10. Kullanım

1. Kartı USB ile bağlayın, ardından `python pc/izleyici.py --port COMx` komutunu çalıştırın.
2. Ucu A noktasına götürüp KAYDET'e basın, B noktasına götürüp tekrar basın.
3. Ekranda Δx, Δy, Δz, |AB| ve Δθ1…Δθ4 görünür; ölçüm `olcumler.csv` dosyasına eklenir.

## 11. Bilinen sınırlar

- **Yer çekimi:** rulmanlı mafsallar serbesttir; kol bırakılınca düşer. Kayıt anında kol elle tutulduğu için ölçüm
  etkilenmez. Yine de KAYDET butonuna basmak pozu biraz itebilir, bu yüzden butona hafifçe basın.
  - Kolun bırakıldığı yerde kalması istenirse dil ile yanak arasındaki 0.5 mm aralığa keçe veya PTFE pul
    (Ø30/Ø15, 0.5–0.8 mm) konabilir.
  - Ya da omuz ve dirseğe dengeleme yayı takılabilir.
  - Sürtünmeyi cıvata başı tarafına koymayın: sensör kenetinin kaymasına yol açar.
- Doğruluk kalibrasyona bağlıdır. Mekanik boşluk ve sensör lineerliği, ADC çözünürlüğünden daha baskındır
  (bkz. `docs/SENSOR_MCU_ANALIZ.md` §3).
- Uno R4 kodu R4 çekirdeği kurulu olmadığı için derlenemedi. Nano ve ESP32 kodları temiz derleniyor.
