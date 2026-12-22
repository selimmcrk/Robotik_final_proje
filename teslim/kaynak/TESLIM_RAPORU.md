# 4 Eksenli Pasif Robot Kol ile Koordinat Tablasında Mesafe ve Eksen Açısı Ölçümü

<!-- KAPAK
Üniversite: Balıkesir Üniversitesi
Fakülte / Bölüm: Mühendislik Fakültesi, Elektrik-Elektronik Mühendisliği Bölümü
Ders: EEE4165 Robotik, 4. sınıf final projesi
Dönem: 2026–2027 Güz
Öğretim elemanı: Dr. Öğr. Üyesi Davut Akdaş
Hazırlayan: 12 kişilik proje grubu (öğrenci listesi puan tablosundadır)
Teslim tarihi: …… / …… / …………
Proje deposu: github.com/selimmcrk/Robotik_final_proje
-->

## Özet

Bu projede motoru olmayan, elle hareket ettirilen dört eksenli bir ölçüm kolu tasarlandı, 3D yazıcıyla üretildi, monte edildi ve programlandı. Kolun ucu koordinat tablasında A noktasından B noktasına götürülür. Her eksendeki potansiyometre o eksenin açısını ölçer. Arduino Uno bu açılardan uç noktasının konumunu hesaplar ve A ile B arasındaki mesafeyi, Δx, Δy, Δz bileşenlerini ve her eksenin ne kadar döndüğünü LCD ekranda gösterir.

Kol çalışır durumdadır ve dört ekseni kalibre edilmiştir. Kol dimdikken sıfırlanıp gezdirildikten sonra aynı konuma getirildiğinde dört açı da sıfıra yakın değere dönmektedir. Mesafe ölçümü ise henüz hedeflenen doğrulukta değildir: gerçekte 100 mm olan aralık 94,7–95,0 mm, 295 mm olan aralık yaklaşık 285 mm ölçülmüştür. Hedef, 100 mm'de en çok ±3 mm hataydı. Hata her ölçümde aynı yönde, yani kısa çıkmaktadır. Olası nedenleri ve giderilmesi için gereken ölçümler §9 ve §11'de verilmiştir.

{tablo:ozet} Projenin temel özellikleri

| Özellik | Değer |
|---|---|
| Yapı | 4 döner eksen (4R), motorsuz: taban, omuz, dirsek, bilek |
| Uzuv boyları (L1 / L2 / L3 / L4) | 200 / 160 / 140 / 80 mm (uç pimi takılırsa L4 = 90 mm) |
| Sensör | Eksen başına bir adet 10 kΩ döner potansiyometre |
| Kart ve ekran | Arduino Uno R3, 20×4 karakter LCD (I²C) |
| Üretim | 3D baskı (PLA+), 608ZZ rulman, M8 miller, hazır esnek kaplin |
| Ödenen parça bedeli | 2.660,01 TL (kargo dahil; filament ve baskı hariç) |
| Durum | Dört eksen kalibre; mesafe doğrulaması sürüyor |

## 1. Projenin amacı ve dersteki tanımı

Projenin çıkış noktası derste çizilen koldur ({sekil:ders}). Amaç, eklem açılarından uç noktasının konumunu bulmayı, yani ileri kinematiği, çalışan bir düzenek üzerinde göstermektir. Kolda motor bulunmadığı için kol bir konumlandırma aracı değil, bir **ölçüm aracıdır**: hareketi kullanıcı yapar, kol nereye gittiğini hesaplar.

{tablo:istek} Dersteki istekler ve projedeki karşılıkları

| Derste istenen | Projede yapılan |
|---|---|
| Motor yok | Bütün eksenler elle döner; motor ve sürücü yoktur |
| Dört eksen: tabanda dönme, ardından üç uzuv | Taban düşey eksende; omuz, dirsek ve bilek birbirine paralel yatay eksenlerde döner |
| Kolon yüksekliği 20–30 cm | Omuz ekseni masadan 200 mm yukarıdadır |
| Eksenlerde çift rulman | Her eksende iki adet 608ZZ rulman, toplam sekiz |
| Açının potansiyometre ile ölçülmesi | Her eksende bir potansiyometre; dişli yerine esnek kaplinle doğrudan mile bağlı |
| İki nokta arasında Δx, Δy, Δz | Δx, Δy, Δz yanında toplam mesafe ve her eksenin dönüş açısı da gösterilir |

Derste potansiyometreden farklı bir yöntemin kullanılıp kullanılamayacağı da sorulmuştu. Bunun için AS5600 manyetik açı sensörlü ikinci bir seçenek tasarlandı ve programı yazıldı. Bu seçenek **üretilmedi**; yalnızca karşılaştırma olarak §10.2'de yer alır.

![Derste verilen proje çizimi (docs/ders). Baskıda okunması için zemin rengi beyaza çevrilmiştir.](gorseller/ders_cizimi.png){id=ders w=12.5}

## 2. Sistemin çalışma ilkesi

Kullanıcı kolun ucunu A noktasına koyup KAYDET düğmesine basar, sonra ucu B noktasına götürüp yeniden basar. Kart her iki anda dört eksenin açısını ve uç konumunu saklar, farklarını ekrana yazar. {sekil:akis} bu yolu gösterir.

![Ölçümün potansiyometreden ekrana kadar izlediği yol](gorseller/sekil_veri_akisi.png){id=akis w=16}

Bir eksenin açısı, potansiyometreden okunan ham sayıdan (0–1023) üç kalibrasyon değeriyle bulunur:

$$açı = işaret ⋅ (ham - ham_sıfır) ⋅ kazanç$$

- **Sıfır (ham_sıfır):** Eksen 0° konumundayken okunan sayı.
- **Kazanç:** Ham sayıdaki bir birimin kaç derece olduğu.
- **İşaret:** Potansiyometrenin hangi yöne takıldığını belirten +1 ya da −1.

## 3. Kinematik

### 3.1 Açı tanımları

θ1 tabanın düşey eksen etrafındaki dönüşü, θ2 Kol-1'in yatayla yaptığı açı, θ3 ve θ4 ise dirsek ve bileğin bir önceki uzva göre açısıdır. Uzvu yukarı kaldıran dönüş pozitiftir.

![Uzuv boyları ve eksen açıları. Şekilde θ3, θ4 ve T2 negatiftir (uzuvlar öne ve aşağı eğik).](gorseller/sekil_kinematik.png){id=kinematik w=15.5}

Cihazın ekranında omuz açısı **T2** adıyla ve yataydan değil **dikten** ölçülerek gösterilir. Böylece kol dimdikken dört açı da 0 okunur ve sıfırlama kolaylaşır. İki tanım arasında yalnızca 90° fark vardır; diğer üç açı aynıdır (T1 = θ1, T3 = θ3, T4 = θ4):

$$θ_2 = T_2 + 90°$$

Bu raporda kinematik ve tasarım değerleri θ ile, cihazdan okunan değerler T ile yazılmıştır.

{tablo:poz} Aynı konumun iki gösterimi (L4 = 80 mm)

| Kolun konumu | θ2 | T2 (ekranda) | T3, T4 | Uç noktası (x; y; z) |
|---|---|---|---|---|
| Dimdik yukarı (sıfırlama konumu) | 90° | 0° | 0° | (0; 0; 580) mm |
| Tamamen öne yatay | 0° | −90° | 0° | (380; 0; 200) mm |

### 3.2 İleri kinematik

Omuz, dirsek ve bilek eksenleri paralel olduğundan kol her zaman tek bir düşey düzlemde kalır. Önce bu düzlemde taban eksenine olan yatay uzaklık r ve yükseklik z bulunur, sonra r taban açısıyla x ve y bileşenlerine ayrılır:

$$r = L_2 cos⁡(θ_2) + L_3 cos⁡(θ_2+θ_3) + L_4 cos⁡(θ_2+θ_3+θ_4)$$

$$z = L_1 + L_2 sin⁡(θ_2) + L_3 sin⁡(θ_2+θ_3) + L_4 sin⁡(θ_2+θ_3+θ_4)$$

$$x = r cos⁡(θ_1),   y = r sin⁡(θ_1)$$

A ve B kaydedildikten sonra mesafe ve eksen dönüşleri şöyle hesaplanır:

$$|AB| = √(Δx^2 + Δy^2 + Δz^2),   Δθ_i = θ_i (B) - θ_i (A)$$

**Örnek.** Tasarım ölçüleriyle (L4 = 90 mm) θ = (30°, 60°, −100°, −40°) için r = 202,87 mm bulunur; uç noktası (175,69; 101,44; 159,94) mm'dir. SolidWorks montajı aynı açılara getirildiğinde ölçülen uç konumu bu sonuçla aynıdır.

### 3.3 Eksen sınırları ve çalışma alanı

Eksenlerin ne kadar dönebileceği, SolidWorks'te parçaların birbirine çarpmaya başladığı açılar bulunarak belirlendi.

{tablo:sinir} Tasarımdaki eksen sınırları

| Eksen | Sınır (θ) | Ekrandaki karşılığı (T) | Sınırlayan |
|---|---|---|---|
| Taban | ±140° | ±140° | Taban üstündeki durdurucu pim |
| Omuz | −27,7° … 207,7° | −117,7° … 117,7° | Kol-1'in kolona değmesi |
| Dirsek, bilek | ±117,7° | ±117,7° | Uzvun çatala değmesi |

Tasarımda kolun ucu masa üzerinde taban ekseninden en çok yaklaşık 335 mm uzağa ulaşır (L4 = 90 mm ile hesaplandı). Üretilen kolda tabanın kullanılabilir aralığı daha dardır: potansiyometre ortalanmadan bağlandığı için taban sola yaklaşık 95°'den fazla çevrilince potansiyometre kendi sonuna dayanır. Sağa 140° serbesttir.

## 4. Mekanik tasarım ve 3D baskı

### 4.1 Kolun yapısı

![Kolun SolidWorks montajı: solda genel, sağda önden görünüş. Taban siyah, dönen parçalar kırmızıdır.](gorseller/kesit_Pot_izometrik.png|gorseller/kesit_Pot_on.png){id=montaj h=7.6}

- **Mafsallar:** Her mafsalda bir uzvun iki yanaklı çatalı, diğer uzvun dilini iki yandan tutar. Yük iki rulmana bölünür ve kol yana kaçmaz.
- **Miller:** Omuz, dirsek ve bilekte M8×60 tam dişli cıvata, tabanda 75 mm M8 saplama mil görevi görür. Fiberli somunlar rulmanların iç bileziklerini sıkar.
- **Potansiyometre bağlantısı:** Milin ucu ile potansiyometre mili arasında hazır bir esnek kaplin (6,35×8 mm) vardır. Kaplin küçük eksen kaçıklıklarını karşılar.
- **Kablolar:** Uzuvların içinde kablolar için kapalı tüneller vardır. Mafsallarda dönmeye izin veren kısa halkalar bırakılır.

Model elle çizilmedi. Bütün ölçüleri içeren bir C# programı SolidWorks'ü çalıştırıp parçaları, montajı ve baskı dosyalarını üretir. Bir ölçü değiştiğinde bütün model yeniden üretilir ve çarpışma testi tekrarlanır. Tasarım bu yolla yedi revizyondan geçti ({ek:revizyon}).

### 4.2 Elektronik kutusu

Kart, pil yuvası ve ekran için ayrı bir kutu tasarlandı (175 × 120 × 60,5 mm). Ekran, açma-kapama anahtarı ve düğmeler kapaktadır. USB girişi yan duvarda olduğu için program, kutu açılmadan yüklenebilir.

![Elektronik kutusu: kapalı, kapak açık ve üstten iç yerleşim (SolidWorks modeli)](gorseller/kesit_Kutu_Uno_izometrik.png|gorseller/kesit_Kutu_kapak_acik.png|gorseller/kesit_Kutu_Uno_ust.png){id=kutu h=4.15}

### 4.3 Baskı

Malzeme olarak PLA+ seçildi. Ölçüm kolunda en önemli özellik rijitliktir, çünkü esneyen bir uzvun ucu hesaplanan yerde olmaz. PLA+, PETG'den daha rijittir.

{tablo:baski} Baskıya gönderilen parçalar

| Parça | Adet | Renk | Görevi |
|---|---|---|---|
| Taban | 1 | Siyah | Masaya oturan gövde, taban rulmanları ve potansiyometresi |
| Gövde / kolon | 1 | Kırmızı | Dönen tabla, kolon ve omuz çatalı |
| Kol-1 | 1 | Kırmızı | Omuz–dirsek arası, 160 mm |
| Kol-2 | 1 | Kırmızı | Dirsek–bilek arası, 140 mm |
| Uç efektör | 1 | Kırmızı | Kolun ucu, ölçüm noktası |
| Mil burcu | 1 | Siyah | Taban rulmanları arasındaki ara parça |
| Potansiyometre braketi | 5 | Siyah | Eksen başına 1, artı 1 yedek |
| Ara pul | 8 | Siyah | Mafsal başına 2, artı 2 yedek |
| Tabla pulu | 2 | Siyah | Taban ile dönen tabla arası; 1 yedek |
| Kutu gövdesi ve kapağı | 1 + 1 | Siyah | Elektronik kutusu (kapak tasarımda kırmızıydı) |
| Kablo kanalı kapakları | 2 | Siyah | Kutu içi kablo düzeni |

Kol parçaları için tahmini filament miktarı 450–475 g, baskı süresi yaklaşık 30 saattir. Bu değerler hesapla bulunmuştur; gerçek tüketim kaydedilmemiştir.

## 5. Malzeme, hırdavat ve maliyet

Parçalar önce piyasa araştırmasıyla listelendi, sonra 6 Aralık 2026'da dört mağazadan sipariş edildi.

{tablo:malzeme} Satın alınan başlıca parçalar (kargo hariç)

| Parça | Kullanım yeri | Adet | Tutar (TL) |
|---|---|---|---|
| Esnek kaplin 6,35×8 mm | Mil – potansiyometre bağlantısı | 4 | 448,92 |
| Arduino Uno R3 (CH340) | Kontrol kartı | 1 | 218,23 |
| 608ZZ rulman 8×22×7 mm | Eksen başına 2 (8 gerekli) | 20 | 210,00 |
| 20×4 LCD ekran, I²C modüllü | Ölçüm ekranı | 1 | 206,00 |
| 18650 Li-ion pil ve yuvası | Pilli çalışma | 2 + 1 | 165,65 |
| Jumper kablo (3 paket) | Kablolama | 3 | 168,02 |
| M3×45 imbus vida | Potansiyometre braketleri | 8 | 135,04 |
| M8×60 cıvata, tam dişli, DIN 933 | Omuz, dirsek ve bilek milleri | 3 | 108,78 |
| 10 kΩ potansiyometre | Açı sensörü (1 yedek) | 5 | 57,50 |
| M8 fiberli somun ve pul | Millerin sıkılması | 6 + 8 | 66,27 |
| M3 ve M2,5 bağlantı elemanları | Kutu, kart ve ekran montajı | 14 | 93,78 |
| Diğer (breadboard, kablo bağı, düğme, anahtar, kondansatör, makaron) | Elektronik montaj | – | 182,84 |
| **Ürün toplamı** | | | **2.061,03** |

{tablo:maliyet} Mağazalara göre ödenen tutar

| Mağaza | Alınanlar | Kargo (TL) | Kargo dahil (TL) |
|---|---|---|---|
| Robotistan | Kart, pil, kablo, elektronik | 148,98 | 883,72 |
| Robocombo | Potansiyometre, LCD ekran | 150,00 | 413,50 |
| Metatech | Rulman | 150,00 | 360,00 |
| Robotsepeti | Kaplin, cıvata, somun, vida | 150,00 | 1.002,79 |
| **Toplam** | | **598,98** | **2.660,01** |

- Filament ve baskı bedeli kaydedilmediği için toplama dahil değildir. Sonradan alınması planlanan taban vidası, diş kilitleyici ve mıknatıs için yapılan 156 TL'lik tahmin de toplama katılmamıştır.
- Ödenen tutarın yaklaşık %23'ü kargodur. Siparişi daha az mağazada toplamak maliyeti düşürürdü.

## 6. Elektronik

Potansiyometrelerin iki dış ucu kartın 5 V ve GND uçlarına, orta uçları analog girişlere bağlıdır. Kartın analog-dijital çeviricisi de aynı 5 V'u referans alır. Bu nedenle besleme gerilimindeki küçük değişimler açıyı etkilemez.

{tablo:pin} Kart bağlantıları

| Bağlanan eleman | Arduino Uno ucu | Not |
|---|---|---|
| Taban potansiyometresi | A0 | Dış uçlar 5 V ve GND |
| Omuz potansiyometresi | A1 | Dış uçlar 5 V ve GND |
| Dirsek potansiyometresi | A2 | Dış uçlar 5 V ve GND |
| Bilek potansiyometresi | A3 | Dış uçlar 5 V ve GND |
| KAYDET düğmesi | D2 – GND | Kutunun kapağında; A ve B noktalarını kaydeder |
| SIFIRLA düğmesi | D3 – GND | Kutunun kapağında; 3 saniye basılı tutulunca sıfırlar |
| LCD ekran (I²C) | A4 (SDA), A5 (SCL) | Beslemesi 5 V |

Kart bilgisayardan USB ile beslenebilir. Bilgisayarsız kullanım için tasarımda iki adet 18650 pil öngörülmüştür.

## 7. Yazılım

Arduino programı saniyede yaklaşık 100 kez şu adımları yineler:

1. Dört potansiyometreyi okur. Her okuma 16 ölçümün ortalamasıdır ve ayrıca süzülür.
2. Ham değerleri kalibrasyon değerleriyle açılara çevirir.
3. İleri kinematikle uç noktasını hesaplar.
4. Düğmeleri kontrol eder; A, B ya da sıfırlama işlemini yapar.
5. Ekranı parça parça yeniler. Ekran yazımı yavaş olduğundan her seferinde yalnızca değişen kısım yazılır ve ölçüm gecikmez.

Ekranda sürekli olarak dört açı ve x, y, z görünür. B noktası kaydedilince sonuç iki sayfa halinde gösterilir. Aşağıdaki sayılar ekran düzenini anlatan örneklerdir, ölçüm sonucu değildir:

```
Canlı ekran             B kaydından sonra       4 saniye sonra
T1  -30.0 T2  -30.0     |AB| =   123.45 mm      Eksen donusleri dT
T3 -100.0 T4  -40.0     dx  -12.3 dy   45.6     d1   30.0 d2  -10.0
X  175.7  Y  101.4      dz  -20.1 (mm)          d3    5.0 d4    0.0
Z  159.9 AB  123.4mm    KAYDET: yeni A          KAYDET: yeni A
```

{sekil:ekran} cihazı çalışırken gösterir. Ekrandaki açılar (T1 = 14,5°, T2 = 35,6°, T3 = 117,9°, T4 = −7,0°) §3.2'deki formüllere konduğunda uç noktası (−193,4; −50,0; 138,1) mm bulunur. Ekrandaki x, y ve z değerleri bununla 1 mm içinde aynıdır. Bu, kartın hesabı doğru yaptığını gösterir. Açıların gerçeğe uygunluğu ayrı bir konudur ve §9'da ele alınır.

![Elektronik kutusu çalışırken: ekranda açılar ve uç konumu, sağda düğmeler, altta açma-kapama anahtarı](../../docs/fotograflar/kutu_ekran.jpg){id=ekran w=6.4}

- **Kalibrasyon bellekte tutulur:** Sıfır, kazanç ve işaret değerleri kartın kalıcı belleğine (EEPROM) yazılır. Program yeniden yüklenmeden seri komutla değiştirilebilir.
- **Uyarı:** Bir potansiyometre sonuna dayanırsa ekranda o açının yanında `!` çıkar.
- **Bilgisayar tarafı:** Aynı veriler USB üzerinden de gönderilir. Python betikleri canlı izleme, dosyaya kayıt ve kalibrasyon için kullanılır.
- **Testler:** Program mantığı için 237, kinematik için 22 otomatik kontrol yazıldı; hepsi geçmektedir. Bu testler hesapların doğru olduğunu gösterir, kolun fiziksel doğruluğunu göstermez.

## 8. Montaj

Montaj sırası, tasarım belgesinde aşağıdan yukarıya şöyle belirlendi:

1. Kablolar, parçalar birleştirilmeden önce uzuvların içindeki tünellerden geçirilir.
2. Taban rulmanları, burç ve saplama takılır; dönen kolon bağlanır.
3. Omuz, dirsek ve bilek mafsalları sırayla rulman, ara pul, M8 cıvata ve fiberli somunla kurulur.
4. Kaplinler millere, potansiyometreler braketlere bağlanır.
5. Dört potansiyometre, iki düğme ve LCD ekran karta bağlanır.

Mekanik montaj, kablolama ve lehim 19 Aralık 2026 itibarıyla bitmişti. Taban ahşap bir levhaya vidalandı; elektronik kutusu da aynı levhanın üzerindedir ({sekil:foto}).

![Üretilen kol: solda dimdik (sıfırlama konumu), sağda katlanmış. Arka plandaki ilgisiz ayrıntılar bulanıklaştırılmıştır.](../../docs/fotograflar/kol_dik.jpg|../../docs/fotograflar/kol_katli.jpg){id=foto h=7.8}

Uygulamada tasarımdan dört noktada ayrılındı:

- **Taban erişim deliği:** Taban kaplininin sıkma vidalarına ulaşılamadığı için tabanın yan duvarına elle bir delik açıldı.
- **Uç pimi:** 30 mm'lik çelik uç pimi takılmadı; ölçüm plastik uçla yapılıyor. Bilek ekseninden uca olan uzaklık cetvelle 80 mm ölçüldü ve programa bu değer girildi.
- **KAYDET düğmesi:** Tasarımda uç efektördeydi; uygulamada kutunun kapağına, SIFIRLA düğmesinin yanına kondu. Uç efektördeki düğme deliği boştur.
- **Kutu kapağı:** Tasarımda kırmızı olan kapak siyah basıldı.

## 9. Kalibrasyon ve doğrulama

### 9.1 Yöntem

Potansiyometrelerin fiziksel konumunu elle ayarlamak yerine, takıldıkları yer yazılımda telafi edildi. Her eksende üç adım uygulandı:

1. **İki nokta ölçümü:** Eksen, açısı bilinen iki konuma getirildi ve ham değerler okundu. Omuz, dirsek ve bilekte bu konumlar arasında 90° vardır; konumlar telefonun eğim ölçeriyle ayarlandı.
2. **Hesap:** Kazanç, açı farkının ham değer farkına oranıdır. Farkın yönü işareti verir.
3. **Sıfırlama:** Kol dimdik tutulup SIFIRLA düğmesine 3 saniye basıldı.

Taban için eğim ölçer kullanılamaz, çünkü taban yatay düzlemde döner. İlk denemede uç, kâğıdın kenarına gözle hizalandı ve bu yöntem yaklaşık 14° yanılttı. Bunun yerine **üç işaret yöntemi** uygulandı ({sekil:ucisaret}): yalnızca taban döndürülerek ucun masada değdiği üç nokta işaretlendi ve aralarındaki uzaklıklar cetvelle ölçüldü. Dönüş açısı kosinüs teoreminden bulundu:

$$A = arccos⁡((295^2 + 295^2 - 465^2)/(2⋅295⋅295)) = 104,0°,   dönüş = 180° - A = 76,0°$$

![Taban kalibrasyonunda üç işaret yöntemi (üstten görünüş)](gorseller/sekil_uc_isaret.png){id=ucisaret w=8.6}

Potansiyometre iki yöndeki 76,0°'lik dönüşte 289 ve 287 birim saydı. İki değerin birbirine bu kadar yakın olması, potansiyometrenin bu aralıkta doğrusal çalıştığını gösterir.

### 9.2 Kalibrasyon sonuçları

{tablo:kalib} Kalibrasyon değerleri (22 Aralık 2026)

| Eksen | Kazanç (°/birim) | İşaret | Kullanılan iki nokta (ham değer) |
|---|---|---|---|
| Taban (T1) | 0,26379 | +1 | 76,0°'lik iki dönüş: 289 ve 287 birim |
| Omuz (T2) | 0,26017 | −1 | Dik 492,1; öne yatay 838,0 |
| Dirsek (T3) | 0,26030 | −1 | 0° için 528,2; −90° için 874,0 |
| Bilek (T4) | 0,26623 | −1 | 0° için 525,3; −90° için 863,3 |

- **Kazançlar birbirine yakındır.** Dördü de 0,260–0,266 arasındadır ve potansiyometrenin yaklaşık 266–272°'lik elektriksel açısına karşılık gelir.
- **Tekrarlanabilirlik iyidir.** Potansiyometreler sökülüp takıldıktan sonra omuz, dirsek ve bilek kazançları 20 Aralık'taki değerlerden en çok %1,7 farklı çıktı. Omuz aynı konumlara tekrar getirildiğinde ham değer en çok 3 birim (yaklaşık 0,8°) oynadı.
- **Kol dururken gürültü küçüktür.** Kol 10 saniye hareketsiz bekletildiğinde açılar en çok 0,18° oynadı.
- **Sıfıra dönüş sağlandı.** 23 Aralık'ta kol dimdikken sıfırlandı, gezdirilip geri getirildi ve dört açı da 0'a yakın okundu. Bu, kaplinlerde kalıcı bir kayma olmadığını gösteren bir gözlemdir; okunan değerler ayrıca kaydedilmedi.

### 9.3 Mesafe doğrulaması

Mesafe ölçümü bilinen aralıklarla karşılaştırıldı. **Sonuçlar hedefin dışındadır.**

{tablo:dogrulama} Bilinen uzaklıklarla karşılaştırma (22 Aralık 2026)

| Ölçüm | Gerçek (mm) | Cihaz (mm) | Fark (mm) | Fark (%) |
|---|---|---|---|---|
| Kâğıtta iki işaret, 1. ölçüm | 100 | 94,95 | −5,05 | −5,1 |
| Kâğıtta iki işaret, 2. ölçüm (omuz +1,8° düzeltilince) | 100 | 94,69 | −5,31 | −5,3 |
| Üç işaret yöntemindeki yan aralık | 295 | ≈ 285 | ≈ −10 | ≈ −3,4 |
| Uç ile taban ekseni arası | 240* | 231 | −9 | −3,8 |

\* 240 mm doğrudan ölçülmedi, işaretler arası cetvel ölçülerinden hesaplandı. Hedef: 100 mm'de en çok ±3 mm, 200 mm'de ±5 mm.

Bu tabloyu okurken üç sınır göz önünde tutulmalıdır:

- Ölçüm sayısı azdır; ortalama ve dağılım verecek kadar tekrar yapılmadı.
- İkinci ölçümde uç kâğıda değerken cihaz yüksekliği 0 yerine yaklaşık +16 mm gösterdi. Kâğıdın kaymış ya da ucun tam değmemiş olması mümkündür; bu ölçüm tek başına güvenilir değildir.
- 23 Aralık'taki son sıfırlamadan sonra mesafe yeniden ölçülmedi. Cihazın bugünkü hatası bu yüzden bilinmemektedir.

### 9.4 Hata analizi

Hata bütün ölçümlerde aynı yöndedir: cihaz mesafeyi kısa ölçmektedir. Bu, rastgele gürültüden çok sistematik bir nedene işaret eder.

{tablo:hata} Hata kaynakları ve uçtaki beklenen etkileri (hesapla, kol tam uzanmışken)

| Kaynak | Varsayım | Uçtaki en büyük etki |
|---|---|---|
| ADC çözünürlüğü | Dört eksende birer birim hata (0,293°) | 4,1 mm |
| Mafsal ve kaplin boşluğu | Eksen başına 0,5° | 9,6 mm |
| Uzuv boyu hatası | Uzuv başına 0,5 mm | 1,5 mm |
| Potansiyometrenin doğrusal olmaması | Kalibrasyondan sonra ±%0,2 | 11,5 mm |

Tablodaki değerler en kötü durumdur ve tasarım ölçüsüyle (L4 = 90 mm) hesaplanmıştır; hataların aynı anda en kötü yönde birleşmesi beklenmez. Yine de açıdaki küçük bir hatanın uçta milimetrelere dönüştüğünü gösterir: kol tam uzanmışken omuzdaki 1° hata uçta yaklaşık 6,6 mm eder.

**En güçlü ipucu omuz açısıdır.** Uç masaya dayalıyken telefon Kol-1 için −1°, kart ise −3,6° gösterdi. O konumda kaydedilen iki ham okumayla hesap yinelenip omuz açısı −1° alındığında uzaklık 231–233 mm'den 241–242 mm'ye (gerçek 240), yükseklik yaklaşık −10 mm'den 0–1 mm'ye (gerçek 0) gelmektedir. Yani o testteki hatanın büyük bölümünü tek başına omuz açısı açıklayabilir. Ancak daha sonra uygulanan +1,8°'lik omuz düzeltmesi 100 mm ölçümünü iyileştirmedi. Bu nedenle neden **kesinleşmiş değildir**. Araştırılması gereken olasılıklar şunlardır:

- Uç masaya bastırıldığında mafsal boşluğu ya da uzuvların esnemesi,
- Kolonun omuz altındaki yapıştırılmış çatlağın yük altında esnemesi (aşağıda),
- L1, L2 ve L3'ün baskıdan sonra ölçülmemiş olması (programda tasarım değerleri kullanılıyor),
- Telefonla yapılan açı ölçümünün kendi hatası,
- Ölçüm sırasında kâğıdın kayması ya da ucun işarete tam değmemesi.

**Kolondaki çatlak ne kadar etkiler?** Çatlak kalıcı bir eğiklik bıraktıysa bunun etkisi küçüktür: sıfırlama Kol-1 gerçekten dikken yapıldığı için eğiklik sıfır değerinin içinde kalır. Asıl etki, çatlak yük altında açılıp kapanırsa ortaya çıkar, çünkü potansiyometre çatalın eğildiğini göremez. Kolon burada 40 mm geniştir; 1° eğilme bir kenarda 0,7 mm, 2,6° eğilme 1,8 mm açılma demektir. Bu kadar açılma gözle görülürdü. Bu yüzden çatlak farkın bir bölümünü açıklayabilir, tamamını açıklaması beklenmez. Ölçülerek denenmemiştir.

## 10. Karşılaşılan sorunlar ve çözümleri

### 10.1 Uygulamada yaşananlar

{tablo:sorun} Başlıca sorunlar, nedenleri ve çözümleri

| Sorun | Nedeni | Çözüm | Çıkarılan ders |
|---|---|---|---|
| Taban kaplininin vidalarına ulaşılamadı | Kaplin dar bir boşlukta kalıyordu; çizimde erişim deliği yoktu | Yan duvara elle delik açıldı | Tasarımda yalnız parçanın sığdığı değil, aletin girip giremediği de denetlenmeli |
| Kolon, omuz çatalının altında çatladı | Fiberli somun M8 cıvataya zor geçiyordu; sıkılırken parçaya fazla kuvvet bindi | Çatlak yapıştırıldı | Fiberli somun önce parça dışında alıştırılmalı, iki anahtarla sıkılmalı |
| Potansiyometreler sona dayanıyordu | Miller ortalanmadan sıkılmıştı; sapma 39–52° idi | Kalibrasyon yazılıma taşındı | Montajdan önce her sensörün orta konumu işaretlenmeli |
| Fiziksel ortalama tutmadı | Vida sıkılırken mil her seferinde kayıyordu | Sıfır, kazanç ve işaret seri komutla ölçülüp belleğe yazılıyor | Mekanikte zor olan ayar yazılımda kolay olabilir |
| Taban kaplini kaydı (20 Aralık) | Mil kapline tam oturmuyordu; 90° dönüşte potansiyometre yalnız 57° döndü | Potansiyometreler sökülüp yeniden takıldı; program makul olmayan kazancı artık reddediyor | Ölçüm sonucunun fiziksel olarak mümkün olup olmadığı denetlenmeli |
| Taban açısı 14° yanlış ölçüldü | Uç, kâğıt kenarına gözle hizalandı | Üç işaret ve cetvel yöntemi | Doğrudan ölçülemeyen açı, uzunluk ölçülerek bulunabilir |
| Kart sürekli yeniden başladı | Yükleme sırasında 22.106 bayttan biri bozulmuştu ve yükleyici bunu denetlemiyordu | Karttaki program geri okunup karşılaştırıldı; yükleme doğrulama seçeneğiyle yinelendi | Yüklenen program her zaman doğrulanmalı |
| Kart ekranı ararken takıldı | LCD'nin I²C hattı kilitlenmişti | Açılışta hat serbest bırakılıyor; ekran yanıt vermezse ölçüm sürüyor | Yardımcı bir birimin arızası ana işi durdurmamalı |
| Kapaktaki anahtar deliği yanlıştı | Anahtar yuvarlak sanıldı, ürün dikdörtgendi | Üretici çizimindeki ölçüyle yeniden kesildi | Çizimden önce parçanın gerçek ölçüsü alınmalı |

LCD hattı için eklenen çözüm, ekran kablosu çıkarılarak henüz denenmedi.

### 10.2 Farklı sensör kullanılabilir mi?

Evet. İncelenen seçenekler içinde bu kol için en uygun olanı AS5600 manyetik açı sensörüdür. Temassız olduğu için aşınmaz, tam tur ölçer ve sona dayanma sorunu yoktur.

{tablo:sensor} Kullanılan sensör ile AS5600'ün karşılaştırması

| Özellik | Potansiyometre (kullanılan) | AS5600 (tasarlandı, üretilmedi) |
|---|---|---|
| En küçük açı adımı | Ölçülen 0,26° (10 bit ADC) | 0,088° (12 bit) |
| Ölçüm aralığı | Yaklaşık 270° | 360° |
| Aşınma | Var (temaslı) | Yok (temassız) |
| Mile bağlantı | Kaplin gerekir | Milin ucuna mıknatıs takılır |
| Ek donanım | Gerekmez | I²C çoklayıcı ve ESP32 kartı |

Bu karşılaştırma üretici verilerine ve hesaba dayanır; iki sensör aynı kol üzerinde denenmemiştir.

## 11. Daha iyi nasıl yapılabilirdi?

**Önce yapılması gerekenler (mevcut kolla):**

1. **Mesafe doğrulamasını bitirmek:** 100 mm ve 200 mm aralıkları, kol farklı konumlardayken en az beşer kez ölçmek; ortalamayı ve en büyük hatayı kaydetmek.
2. **Uzuv boylarını ölçmek:** L1, L2 ve L3'ü kumpasla ölçüp programa girmek.
3. **Uç pimini takmak:** Sivri çelik uç, noktaya plastik uçtan daha belirgin basar. Takılınca L4 = 90 mm yapılmalıdır.
4. **Levhayı ve ölçüm kâğıdını sabitlemek:** Kol ahşap levhaya vidalıdır, ama levha ile kâğıt birbirine göre kayabilir. İkisi de masaya sabitlenirse bu olasılık ortadan kalkar.

**Yeniden tasarlansaydı:**

- **Omuz çatalının dibi güçlendirilirdi.** Kolonun çatladığı köşe kalınlaştırılır ve kavis verilirdi.
- **Tabana erişim deliği eklenirdi.** Fiziksel parçadaki delik henüz SolidWorks modelinde yoktur.
- **Potansiyometre mili kapline daha derin girerdi.** Bugünkü tasarımda yaklaşık 7,5 mm girmektedir. 20 mm milli potansiyometre bunu 12,5 mm'ye çıkarır ve kaymayı zorlaştırır.
- **Açı ölçümü için dayama yüzeyleri olurdu.** Uzuvlara 0° ve 90° için pim deliği konursa kalibrasyonda telefon gerekmez.
- **Çok noktalı kalibrasyon yapılırdı.** İki nokta, potansiyometrenin aradaki eğriliğini göstermez.
- **Manyetik sensör kullanılırdı.** Sona dayanma sorununu ortadan kaldırır ve daha küçük açı adımı sağlar.
- **Önce tek bir mafsal denenirdi.** Kaplin kayması ve vida erişimi sorunları bütün kol basılmadan görülürdü.
- **Ölçümler ilk günden planlanırdı.** Doğrulama en sona kaldığı için hatanın nedenini araştıracak zaman azaldı.

## 12. Sonuç

Derste tanımlanan motorsuz, dört eksenli kol tasarlandı, üretildi ve çalıştırıldı. Kol, eksen açılarını ölçüp uç noktasının konumunu hesaplıyor; A ve B arasındaki mesafeyi, bileşenlerini ve eksen dönüşlerini bilgisayara gerek kalmadan ekranda gösteriyor.

- **Ulaşılanlar:** Kinematik model, SolidWorks montajı ve otomatik testlerle doğrulandı. Dört eksen kalibre edildi ve sıfır konumuna dönüş gözlendi.
- **Ulaşılamayan:** Mesafe hatası yaklaşık %3–5 düzeyindedir ve ±3 mm hedefini karşılamamaktadır. Cihaz bu haliyle ilkeyi göstermek için uygundur, hassas ölçüm için uygun değildir.
- **En önemli kazanım:** Doğru formül, doğru ölçüm için yeterli değildir. Sonucu belirleyen, sensörün mile nasıl bağlandığı, sıfırın nasıl alındığı ve ölçümün nasıl doğrulandığı oldu.

## Kaynaklar

1. Robotik dersi notları ve proje çizimi: `docs/ders/RobotikDersteYazılanlar.pdf` (proje deposunda).
2. Handson Technology, *WH148 potansiyometre veri sayfası*: https://www.handsontec.com/dataspecs/passive/WH148%20Pot-meter.pdf
3. Microchip, *ATmega328P ürün sayfası ve veri sayfası*: https://www.microchip.com/en-us/product/atmega328p
4. NTN, *608ZZ rulman veri sayfası*: https://docs.rs-online.com/77ae/A700000014498677.pdf
5. ams-OSRAM / Infineon, *AS5600 veri sayfası*: https://www.infineon.com/assets/row/public/documents/24/49/infineon-as5600-datasheet-en.pdf
6. Texas Instruments, *TCA9548A I²C çoklayıcı*: https://www.ti.com/product/TCA9548A
7. F. de Brabander, *LiquidCrystal I2C* Arduino kütüphanesi, sürüm 1.1.x.

CAD üretecinin kodu ve proje belgeleri hazırlanırken yapay zekâ araçlarından yararlanıldı. Hangi aracın hangi işte kullanıldığı proje deposundaki `RAPOR.md` Ek B'de yazılıdır.

## Ek A. Proje deposu

Bütün çizimler, programlar, sipariş kayıtları ve ham ölçümler herkese açık depodadır: https://github.com/selimmcrk/Robotik_final_proje

{tablo:depo} Depoda ne nerede

| Aranan bilgi | Yeri |
|---|---|
| Projenin tarih sırasıyla öyküsü | `docs/PROJE_HIKAYESI.md` |
| Güncel durum ve açık işler | `docs/PROJE_DURUMU.md` |
| Parça ölçüleri ve bütün teknik ayrıntılar | `RAPOR.md` |
| SolidWorks, STL ve STEP dosyaları | `cad/` |
| Arduino programı ve bağlantılar | `firmware/` |
| Python betikleri ve kinematik testleri | `pc/` |
| Kalibrasyon rehberi ve ham kayıtlar | `docs/KALIBRASYON_REHBERI.md`, `docs/kalibrasyon_kayitlari/` |
| Sipariş ve baskı kayıtları | `siparis/` |

## Ek B. Tasarım revizyonları

{tablo:revizyon} Revizyonların özeti

| Revizyon | Tarih | Değişiklik |
|---|---|---|
| R1 | 23 Kasım 2026 | Eksen sınırları ve çalışma alanı yeniden hesaplandı |
| R2 | 29 Kasım 2026 | Piyasadaki parçaların ölçüleri işlendi (potansiyometre, düğme, vida) |
| R3 | 29 Kasım 2026 | Baskı kaplin yerine hazır esnek kaplin; M8×60 miller; taban 8 mm yükseltildi |
| R4 | 30 Kasım 2026 | Elektronik kutusu ve LCD ekran |
| R5 | 2 Aralık 2026 | Kapalı kablo tünelleri ve menteşeli kutu kapağı |
| R6 | 2 Aralık 2026 | Açma-kapama anahtarı kapağa taşındı; kesim dikdörtgen olarak düzeltildi |
| R7 | 6 Aralık 2026 | Baskı renkleri ve SolidWorks 2027 uyumu |
