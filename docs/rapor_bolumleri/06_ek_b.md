### Ek B: Revizyon geçmişi, bölüm notları ve doğrulanmamış değerler

**R1 (2026-11-23):** Opus birleştirmede çalışma alanını güncel sınırlarla yeniden hesapladı. Lokma set vidası boyu düzeltildi, flanş deliği açıklaması ve kod yorumları güncellendi, BAGLANTI.md'deki yazım hatası (PGO → GPO) giderildi.

**R2 (2026-11-29):** Piyasa araştırmasına göre güncellendi (bkz. `docs/revizyonlar/REVIZYON_R2.md`).

- **Pot:** WH148 L15, Ø17 flanş.
- **Braket ve kaplin:** pot braketi 1 mm alçaltıldı, tırnak deliği Ø3.2 olarak datasheet konumuna taşındı, kaplin mil yuvası 12 mm.
- **Uç efektör:** buton paneli 2.5 mm.
- **Vida ve pim:** M3×5 lokma set vidası, Ø3 çubuk pim, sunta vidası.
- **Doğrulama:** SolidWorks'te yeniden üretildi; girişim 0, eklem sınırları değişmedi.

**R3 (2026-11-29):** Hazır kaplin ve kablo kanalları eklendi (bkz. `docs/revizyonlar/REVIZYON_R3.md` ve `docs/piyasa/04_kaplin.md`).

- **Kaplin:** Baskı kaplini (07) kaldırıldı. Yerine hazır esnek kaplin K1 geldi: D19×L25, delikler 6.35×8, M3 set vidalı, 4 adet. Piyasa araştırmasını Sonnet alt ajanları yaptı.
- **Mil:** Pitch mafsallarında M8×60 DIN 933 kullanılıyor; cıvata somundan 11.8 mm taşıyor. Tabanda M8 saplama (75 mm), alt somun ve pul var.
- **Taban:** 8 mm yükseltildi. L1 değişmedi, kolon kısaldı.
- **Braketler:** Pot braketinin plakası 39.6'ya, AS5600 braketinin plakası 30.5'e çıktı. Mıknatıs tutucu artık mil ucuna oturuyor (Ø8.2 + M3 set).
- **Vidalar:** V1 → M3×45, V2 → M3×35. V4 kaldırıldı. Nyloc somun sayısı 5 oldu.
- **Kablo kanalları:** Kollarda, uç efektörde, kolonda, tarette ve tabanda kanal var. Ağız 3 mm, iç kesit 6.5×6, kablolar ağızdan bastırılarak yerleştiriliyor.
- **Doğrulama:** SolidWorks'te yeniden üretildi. Girişim 0, uç noktası ileri kinematikle birebir aynı, eklem sınırları değişmedi.
**R4 (2026-11-30):** Elektronik kutusu ve LCD eklendi (§4.6, `docs/KUTU_TASARIM.md`).

- **Kutu:** Uno ya da Nano, 2×18650, mini breadboard ve kol kabloları için 175 × 120 × 60.5 kutu.
- **Ekran:** Kapakta LCD 2004 (I²C) için pencere.
- **Kod yükleme ve bağlantılar:** USB ve DC pencereleri, kablo girişi ve kulağı, KCD1 anahtar, SIFIRLA butonu.
- **Nano:** Nano için adaptör plakası.
- **Doğrulama:** Girişim 0.
- **İş bölümü (model-router):**
  - Ölçü araştırmasını Gemini 4 Neon Medium yaptı.
  - Kutu kodunu Gemini 4 Neon High yazdı.
  - Tasarım, inceleme, SolidWorks üretimi ve doğrulamayı Opus 5.5 yaptı.
  - İnceleme, pil yatağı ile köşe kolonu arasındaki çakışmayı yakaladı; pil yatağı 6 mm kaydırıldı.

**R5 (2026-12-02):** Kapalı kablo tünelleri, menteşeli kutu kapağı ve kutu içi kablo kanalları eklendi (bkz. `docs/revizyonlar/REVIZYON_R5.md`).

- **Kol:** Açık oyuklar (3 mm ağız) kaldırıldı. Yerine 9 × 9 kapalı tüneller geldi; jumper ve zil teli içinden itilerek geçer.
- **Tünel yolu:** pot portu → yanak tüneli → geçiş bacası → gövde tüneli → yan port. Kolonda ve tarette de tünel var; tabanda alt boşluğa açılan bir port var.
- **Kutu kapağı:** 2 menteşeyle açılıyor, pim M3×30. Ön köşelerde 4 mıknatısla kapanıyor.
- **Kutu içi:** L şeklinde iç kablo kanalları (K1, K2) ve onlara oturan kapaklar (16, 17).
- **Doğrulama:** Bütün montajlarda girişim 0. Menteşe 0–110° aralığında girişimsiz. Kinematik ve eklem sınırları değişmedi.
- **İş bölümü:**
  - Kutu kodunu Gemini 4 Neon High yazdı.
  - Rapor metinlerini Gemini 4 Neon Medium güncelledi.
  - Kol tünelleri, tasarım, inceleme ve SolidWorks doğrulamasını Opus 5.5 yaptı.

**R6 (2026-12-02):** Güç anahtarı ön duvardan kapağın üstüne taşındı.
- **R6.1 düzeltmesi:** IC125B-S dikdörtgen bir anahtar (KCD11-101). Ölçüsü Robotistan ürün çiziminden alındı: panel kesimi 13.8 × 9.2. Kapaktaki kesim 14.0 × 9.4 dikdörtgen yapıldı; R6'daki yuvarlak Ø15.2 deliğin yerini aldı. Kesim çevresinde kapak alttan 1.5 mm'ye inceltildi. Ön duvardaki KCD1 kesimi kaldırıldı. Girişim 0; menteşe 0–110° aralığında temiz.

Aşağıda bölüm yazarlarının notları yer alır. R2 öncesi notlardaki eski değerler (M8×50, 07 kaplin, lokma set vidası, 31.6 vb.) R3 ile geçersizdir.

#### Bölüm 1
1. `pc/calisma_alani_sonuc.txt`, Opus tarafından güncel eklem sınırlarıyla yeniden üretildi (`pc/kinematik.py` EKLEM_SINIRLARI güncellendi, 22/22 test geçti); §1.6 bu sonuçları kullanır.
2. Hata değerleri iki modelde farklıdır (Jacobian 4.15 / 1.24 mm ve Σdᵢ modeli 5.63 / 1.69 mm); ikisi de kaynak belgelerde var, çelişki değil model farkıdır.
3. θ4 için ayrı bir girişim testi sonucu bulunmadı; ±117.7° değeri TASARIM_SPEC.md'ye göre θ3 ile aynı alınmıştır. θ2 = 207°/212° ve ±27.7°/117.7° ara değerlerinin türetildiği ham test çıktısı verilen kaynaklarda yoktur; girişim hacimleri görevde verilen değerlerdir.
4. Ders çizimindeki n vektörleri doğrudan görülmedi; eşleme TASARIM_SPEC.md'ye dayanır.
5. Plan dosyasında "Kol-1 196 × 40 × 37" sınır kutusu X −16…180'dir; bu, L2 = 160 + yanak diski R20 ile uyumludur (kod ile çelişki yok).
6. TASARIM_SPEC'te uç noktası "A/B ölçüm ucu" olarak L4 = 90'dadır; ancak Uç efektör STL sınır kutusu X'te yalnız 80.5'e uzanır, çünkü Ø3 pim ayrı parçadır (pim ucu X = 90). Bu bir çelişki değil, açıklama notudur.

#### Bölüm 2
Plan/istek ile kod arasındaki farklar ve kod içindeki dikkat çeken noktalar (kodu esas alınmıştır, değerler sessizce değiştirilmemiştir):

1. **Yaw yay kanalı yarıçapları.** İstekte "r 25.5–33.5", kodda iç r = 29.5 − 3 − 0.5 = **26.0**, dış r = 29.5 + 3 + 0.5 = **33.0**. Açı ±(140 + asin(3/29.5)) = ±145.836° ("±(140 + 5.8)°" ile uyumlu). Y aralığı 88–95 ile uyumlu. Rapor kod değerini (26.0–33.0) kullanır.
2. **Uç efektör pim deliği.** Plan "X 58…81.3", kod `Ek(L − 32, kesik + 1)` = X **58…81.469** (kesik = 80.469). Koni ucu X = 80.469 (planın sınır kutusunda 80.5, STL 80.47). Kodun yorum satırındaki "~80.3" değeri hesapla (80.469) uyuşmaz.
3. **Masa delikleri açısı.** Plan "R58'de 45° aralıklarla". Kod 4 deliği (±41.01, ±41.01) konumlarına yerleştirir: R58 çemberi üzerinde **45°, 135°, 225°, 315°** açılarında, yani 90° aralıkla (45° ofsetli). "45° aralık" ifadesi 8 delik çağrıştırır, 4 delik vardır.
4. **Sensör M3 delikleri (Taban).** Kodda Y 51–61 (`BoslukH − 1 … BoslukH + 9`), ancak Y52 altı sensör boşluğudur. Etkin derinlik **Y52–61 = 9 mm** (plandaki "9 mm derinlik" ile uyumlu).
5. **Delik çapı 8.4 / 8.3 / 8.5 karışımı.** `Olcu.MilDelik = 8.3` yalnızca Kol1, Kol2, Uç efektör dil göbeği deliğinde kullanılır. Burç ve pullarda (06, 11, 12) 8.4, kolon cıvata deliğinde ve kaplin cıvata ucu boşluğunda 8.5 sabit yazılıdır. Plan 06 için "delik Ø8.4" yazar (uyumlu).
6. **Havşa derinliği.** Braketlerde `M3_Bas_Havsasi` Ø6.0, derinlik 3.2 (yTop − 3.2), plaka kalınlığı 3.0: havşa 0.2 mm ayağa girer (ayak Ø7, havşa Ø6 → 0.5 mm yan duvar). İstenen "havşa 3.2" ile uyumlu, ancak ayak üst yüzünü hafifçe oyar.
7. **Tırnak deliği konumu (R2).** Eski 2.8 × 2.6 dikdörtgen (merkez ~7.9, −Z tarafı) kaldırıldı. Kodda `PotTirnakR = 7.8`, `PotTirnakD = 3.2`: Ø3.2 yuvarlak delik, merkezden 7.8 mm, **+X tarafında** (braket ayağı doğrultusu); böylece pot bacakları ±Z yönüne bakar. AS5600 braketindeki pin yarığı −Z tarafında kalır (Z −10.5…−7.0).
8. **Baskı yönü ve destek (plan ile kod yorumu).** Plan baskı yönü/destek belirtmez. `Dil()` içindeki kod yorumu "kollar yan yatırılarak desteksiz basılabilir" der. Geometri çözümlemesi (bu raporun önerisi) Z yukarı basımda Kol1/Kol2 için iki destek ihtiyacı gösterir: (a) dil göbeği ve gövde plakasının alt yüzü (Z = −8), alttaki yanağın dış yüzünden (Z = −18.5) 10.5 mm yukarıda kalır; (b) üst yanağın alt yüzü (Z = +8.5) çatal aralığı üzerinde, X = L − 24…L + 20 aralığında asılıdır. Y yukarı alternatifinde de gövde alt yüzü (Y = −12) destek ister. Dolayısıyla "desteksiz" iddiası bu geometri için doğrulanmadı. Taban için Ø52 boşluk tavanı (Y52) en fazla ≈47 mm köprü gerektirir. Önerilen yönler ve destekler bu raporun önerisidir, dilimleyicide doğrulanmalıdır.
9. **Katman kalınlığı.** Planda 0.12–0.16 mm yalnızca "kolon omuz yuvaları" için anılır. Kol1 ve Kol2'nin çatal yuvaları (Ø22.2, aynı 608ZZ) de aynı hassasiyeti gerektirir. Rapor planı izleyerek uzuvlar için 0.2 mm bırakmıştır. Yuvalar yatay ise Z yukarı basımda dairesel çıkar, bu nedenle 0.2 mm yeterli olabilir. Kolonda ise Y yukarı basımda yuvalar yataydır (0.12–0.16 mm gerekçesi).
10. **Braket dolgu oranı.** Plan, kaplin/tutucu/burç/pullar için %100, uzuvlar için %35–40 yazar. 08 ve 10 braketleri için değer vermez. Rapor %100 önermiştir (öneri).
11. **Hacim farkı.** SolidWorks hacmi STL hacminden %0.1–0.3 yüksektir (tesselasyon). Plan değerleri korunmuştur. Taban X sınırı planda −69.6…70, STL −69.65…69.90 (tesselasyon).
12. **Çatal gövde taşması.** `Kol_Govde` uzunluğu L − 24 + 1 olduğundan boyunduruk ön yüzünden (X = L − 24) 1 mm çatal aralığına taşar (Z ±8, Y ±12). Boyunduruk genişliği 17.02 (iç aralığın 17 mm'sine 0.01 mm bindirme için), bu da boyunduruğun yanaklarla birleşmesini sağlar.
13. **Kaplin/tutucu altıgen yönü.** Köşeler ±X'te, düz yüzler ±Z'dedir. `Lokma_Set_Vidasi` bu nedenle +Z yönündeki düz yüze basar (Z = +6.55). Plan "somun/cıvata başının düz yüzüne basar" der: uyumlu. Plan, set vida yönünü belirtmez.
14. **Kilit dosyaları.** `cad\parcalar` içinde `~$01_Taban.SLDPRT` ... `~$09_Miknatis_Tutucu.SLDPRT` SolidWorks kilit dosyaları vardır (parçalar SolidWorks'te açık veya düzgün kapatılmamış). Dosya listesi (2.5) bunları dışlar.
15. **Tahmini değerler.** Kütle, filament uzunluğu ve süre değerleri bir hesap modelinden gelir (2.1 ve 2.4), dilimleyici çıktısı değildir. Baskı sıcaklıkları genel PLA değerleridir. Kupon ölçüleri öneridir. Plan belgesinde bunların karşılığı yoktur.
16. **R2 revizyonu (2026-11-29):** piyasa araştırmasına göre güncellendi, bkz. docs/revizyonlar/REVIZYON_R2.md. Pot braketi hacmi (~4.5 cm³), A ve A_yatay değerleri ve `cad/stl/08_Pot_Braket.STL` içeriği R2 sonrası yeniden hesaplanmamıştır (eski değerler "R2 öncesi" işaretlidir). Filament/süre toplamlarındaki fark 1 g'dan azdır, değiştirilmemiştir.

#### Bölüm 3
1. **Kaplin–plaka aralığı (R2):** Formül (`PulKal + PotKaplinH + 6` = 31.6, braket orijini z = 18.5) 50.1 − 44.1 = **6.0 mm** aralık verir (eskiden 7.0). Burç ucu–kaplin aralığı 2.5 mm'dir (eski yorumdaki "≥ 3 mm" artık sağlanmaz; 2.5 mm yeterli kabul edildi). Kodda `Olcu.PotBraketPlakaAlt` üstündeki eski yorum satırı ("... arasi 7 mm ... >= 3 mm", kod satır 65) güncel yorumla (satır 66–67) çelişir; silinmeli.
2. **Flanş delik aralığı:** Plan "R58'de 45° aralıklarla" der; kodda delikler (±a, ±a), a = R/√2 konumundadır, yani 45°, 135°, 225°, 315° (**birbirleri arasında 90°** aralık). Delik sayısı (4) ve Ø4.5 aynıdır.
3. **Taban cıvatası boyu:** Plan M8×60'ı belirtir (uç 110.4). Geometri gereği asgari M8×55 yeterlidir (uç 105.4, taşma 3.4 mm); 60 standart ve kodla (Ø8.5 delik Y = 116.5) uyumlu olduğundan değiştirilmemiştir. Cıvata somundan 8.4 mm taşar.
4. **V4 (M3×8 mil set vidası) sınırda:** Kaplin yarıçapı 10.5, mil deliği Ø6.1; vidanın geçeceği et 7.45 mm. M3×8 vidanın mil üzerine yalnız ~0.55 mm çıkıntısı kalır (doğrulanmadı; tırtıklı milde kavrama zayıf olabilir). Daha uzun set vidası (örn. M3×10) veya delik içine çıkıntı yapan bir yapı düşünülebilir.
5. **AS5600 vida payı:** V2 (M3×30) ucu z = 9.8'de biter, kılavuz delik tabanı 9.5 (pay 0.3 mm). M3×30'dan uzun vida kullanılmamalı.
6. **Pul ve nyloc dışındaki parçaların CAD'de eksikliği:** CAD montajında pullar, set vidaları, M3 braket vidaları, M4 masa vidaları ve pot somunu modellenmemiştir; bu parçaların konumları kod sabitlerinden hesaplanmıştır (3.2). Montajda yalnız cıvata, nyloc somun, rulman, ara pul ve baskı parçaları vardır.
7. **608ZZ dinamik yük:** `docs/SENSOR_MCU_ANALIZ.md` §5 yalnız d/D/B ve iç/dış bilezik omuz ölçülerini verir (doğrulandı); ~3.3 kN değeri genel bilgidir (doğrulanmadı).
8. **DIN 931 diş boyu b = 22:** Genel bilgiye dayanır (M8, l ≤ 125); satıcı kataloğuyla doğrulanmalıdır. Kısmi dişli cıvata yerine tam dişli (DIN 933) kullanılırsa diş boyu tüm gövde olur ve kenetlemede diş bölgesi pulları/iç bilezikleri de kapsar (tolerans etkisi doğrulanmadı).
9. **Pot gövdesi yüksekliği (9.2) ve ölçüleri:** `STD_Pot_WH148_L15` modelindeki datasheet ölçüsüdür (Ø17 flanş × 9.2, burç 6.5, mil 15, tırnak, radyal bacaklar); gerçek pot gövdesi, somun ölçüsü ve bacakların gövde ön yüzünden yüksekliği (2–4 mm) kumpasla doğrulanmalıdır (doğrulanmadı).
10. **Tork değerleri:** Planda M8 için 1–1.5 N·m verilmiştir; M3 vidalar (0.3–0.5 N·m) ve M4 masa vidası için değer plan veya kaynaklarda yoktur, "tahmini" olarak yazılmıştır.
11. **Lokma set vidası erişimi:** Kaplin lokma deliği ekseni, braket ayağının merkez çizgisiyle aynı doğrultudadır (Bölüm 3.4); bu çıkarım koddaki dönüşümlerden yapılmıştır, doğrulanmadı.
12. **R2 revizyonu (2026-11-29):** piyasa araştırmasına göre güncellendi, bkz. docs/revizyonlar/REVIZYON_R2.md. Pot L15 (L20 de uyar), M3×5 lokma set vidası (M3×4 stokta zor), Ø3 çubuktan kesilen uç pimi, sunta vidalı masa bağlantısı, DIN 125-A pul ve sıkma yığını konumları güncellendi. Doğrulanamayanlar: pot somun ölçüsü, bacakların gövde yüksekliği (parçalar gelince kumpasla ölçülmeli).

#### Bölüm 4
1. **Pot lineerlik ve tolerans değerleri.** Plan "tolerans ±%20 tipik" der; bu direnç değeri toleransıdır. Açı doğruluğunu belirleyen lineerlik hatası farklı bir büyüklüktür (analiz belgesi ±%2, ±%1, ±%0.5 senaryoları kullanır; gerçek potun lineerliği datasheet'te çoğu zaman verilmez, doğrulanmadı).
2. **ADC adımı uç hatası: iki farklı değer.** `pc/README.md` 10 bit için en kötü durum uç hatasını 4.15 mm (Jacobian'a dayalı, 1 adım) verir; `SENSOR_MCU_ANALIZ.md` 1 LSB tüm eksenlerde lineer toplamı 5.63 mm, RSS 3.09 mm verir. Modeller farklıdır, çelişki değildir; bu bölümde analiz belgesindeki lineer toplam ve RSS sayıları kullanılmıştır.
3. **"Önerilen" varyant.** `BAGLANTI.md` P'yi "hocanın önerisi", M'yi "önerilen alternatif" olarak adlandırır; `SENSOR_MCU_ANALIZ.md` AS5600 + TCA9548A + ESP32'yi "önerilen" ve pot için Uno R4'ü önerir. Bu bölüm her ikisini koşullu önerir (4.1).
4. **Uno R4 derlenmedi.** Pot firmware'i yalnız Nano (ATmega328P) için derlenmiştir; Uno R4 yolu (14 bit ADC, USB bekleme, EEPROM yapısı hizalaması) kodda vardır ama gerçek kartta/çekirdekle doğrulanmamıştır.
5. **Pin adlandırma.** `BAGLANTI.md` içindeki "PGO" yazım hatası "GPO" olarak düzeltildi; bu pin boş kalır. Ayrıca modül pin sırası ve yön tanımı satıcıya göre değişebilir (serigrafi kontrol edilmeli).
6. **Doğrulanmayan fiziksel ölçüler.** TCA9548A kart boyutu (~21 × 18 mm) ve ESP32 DevKit boyutu (~28 × 52 mm) üreticiye göre değişir (doğrulanmadı). Uno R4 Minima 68.6 × 53.4 mm görev tanımından alınmıştır, bu belgelerde doğrulanmamıştır. Nano klon kart ölçüsü R2'de 18.5 × 43.2 mm olarak düzeltilmiştir (eski değer 18 × 45); parça gelince kumpasla doğrulanmalıdır. Pot burç boyu datasheet'te 6.2–6.5 mm'dir (kodda burç 6.5 mm modellenmiştir).
7. **Pot braketinde gövde yuvası yok.** `Pot_Burc_Deligi` Ø7.4 ve Ø3.2 yuvarlak `Pot_Tirnak_Deligi` (merkezden 7.8 mm) vardır; Ø17 flanşlı pot gövdesi için ayrı bir yuva kodda bulunmaz, gövde plakanın dışında oturur (`PotModel`: Ø17 flanş × 9.2, burç 6.5 mm, mil Ø6 toplam 15 mm, L15). Analiz belgesindeki "yuva Ø16.5–16.8" önerisi uygulanmamıştır. Plaka kalınlığı 3 mm olduğu için analizdeki "≤ ~4 mm" koşuluyla uyumludur.
8. **Buton cebi.** Kodda `Buton_Deligi` Ø7.2 (PBS-110 Ø7 montaj deliği için), `Buton_Cebi` Ø12 (R = 6) alttan, üst yüzde 2.5 mm et (buton paneli) bırakacak şekilde kesilir (R2: 3 → 2.5 mm, PBS-110 panel kalınlığı en fazla 3.0 mm); bu et kalınlığı kodun `g − 2.5` ifadesinden çıkarılmıştır, SolidWorks modelinde ölçülerek doğrulanmalıdır. Buton pozisyonu bilek ekseninden X = 40 mm'dir. SIFIRLA butonu için CAD'de delik yoktur.
9. **Ekran.** Eski plandaki opsiyonel OLED SSD1306 yerine LCD 2004 + I²C kullanılıyor (A4/A5). Firmware desteği eklendi (§4.6 "LCD bağlantısı").
10. **Fiyat ve kablo uzunlukları** tamamen tahminidir; AS5600 modül aralığı (~90–300 TL) dışındaki fiyatlar `SENSOR_MCU_ANALIZ.md` içinde bile "doğrulanmadı" olarak işaretlidir. Kablo uzunlukları (taban → bilek ~0.6 m) geometriden tahmin edilmiştir (L1+L2+L3 = 500 mm + yönlendirme payı).
11. **Vida adetleri.** Pot braketi için plan M3×40 × 8 ve AS5600 braketi için M3×30 × 8 der (4 braket × 2 vida). Mil set vidası V4 (M3×8) kaplin başına 1 adet, lokma set vidası V3 (M3×5) kaplin veya tutucu başına 1 adet olarak sayılmıştır; kodda kaplinde iki set vidası deliği (`Mil_Set_Vidasi`, `Lokma_Set_Vidasi`) bulunur, mıknatıs tutucuda yalnız lokma set vidası vardır.
12. **Kablo bağlantı noktası.** BAGLANTI.md'de DIR = GND "saat yönü artan" olarak tanımlanır; analiz belgesi yön tanımının satıcıya göre çeliştiğini belirtir. Montajdan sonra `J` satırıyla işaret kontrolü (4.5.3, adım 2) zorunludur.
13. **R2 revizyonu (2026-11-29):** piyasa araştırmasına göre güncellendi, bkz. docs/revizyonlar/REVIZYON_R2.md. Pot WH148 B10K L15 (L20 de uyar), Ø17 flanş, braket/kaplin ölçüleri, M3×5 lokma set vidası, buton paneli 2.5 mm ve Nano klon ölçüsü güncellendi. Doğrulanamayanlar: pot lineerliği/elektriksel açı ve somun ölçüsü, bacakların gövde yüksekliği, AS5600 kart ölçüleri (parçalar gelince kumpasla ölçülmeli).

