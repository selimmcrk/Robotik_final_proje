# 4 Eksenli Pasif Robot Kol ile Koordinat Tablasında A–B Mesafe ve Eksen Açısı Ölçümü

**Ders:** Robotik (Elektrik-Elektronik Mühendisliği, 4. sınıf), final projesi

**Tasarım araçları:** SolidWorks 2026 SP5.2 (API ile parametrik üretim), Arduino IDE 1.8.19, Python 3.11

![Robot kol montajı, potansiyometre varyantı](cad/montaj/gorsel_Pot_izometrik.png)

## Özet

Bu projede **motorsuz**, elle hareket ettirilen 4 eksenli bir robot kol tasarlandı. Kol, ders çizimindeki yapıyı izler:
taban dönmesi (θ1, yaw), omuz (θ2), dirsek (θ3) ve bilek (θ4) eksenleri. Son üç eksen birbirine paralel yatay
pitch eksenleridir. Her eksene bir açı sensörü bağlıdır. Kolun ucu koordinat tablasında **A** noktasından **B**
noktasına götürülür. Mikrodenetleyici bu sırada iki iş yapar:

- Eksen açılarından **ileri kinematik** ile uç noktasının koordinatlarını hesaplar.
- **|AB| mesafesini**, **Δx, Δy, Δz** bileşenlerini ve **her eksende dönülen açıyı (Δθ1…Δθ4)** verir.

Sensör için iki yöntem tasarlandı. Aynı kol, sensör braketi ve kaplin/mıknatıs tutucu değiştirilerek iki yöntemle de kurulabilir:

- **P varyantı:** dersin önerdiği döner potansiyometre + Arduino Uno R4 Minima (veya Nano).
- **M varyantı:** temassız AS5600 manyetik enkoder + TCA9548A + ESP32.

Rapor, projede kullanılan **bütün parçaları** ölçüleriyle birlikte verir:

| Bölüm | İçerik |
|---|---|
| 1 | Robot kolun genel ölçüleri ve kinematiği |
| 2 | 3D baskı parçalarının tüm ölçüleri |
| 3 | Cıvata metrikleri, rulmanlar, sıkma yığınları ve montaj |
| 4 | Elektronik malzemeler ve ölçüleri, elektronik kutusu ve LCD ekran (§4.6) |
| 5 | Ana malzeme listesi (BOM) |

### Temel sayılar

| Büyüklük | Değer |
|---|---|
| Uzuv boyları L1 / L2 / L3 / L4 | 200 / 160 / 140 / 90 mm |
| Omuzdan erişim | 390 mm |
| Masa yüzeyinde erişim | r ≤ 335 mm, ±140° yay |
| Eklem sınırları | θ1 ±140°, θ2 −27.7°…207.7°, θ3 ve θ4 ±117.7° (SolidWorks girişim testiyle) |
| Baskı parçası | 11 çeşit; P varyantında 17, M varyantında 21 adet |
| Filament | yaklaşık 0.5 kg PLA, yaklaşık 32 saat baskı (tahmini) |
| Standart mekanik parça | 8× 608ZZ rulman, 3× M8×60 cıvata (DIN 933) + 1× M8 saplama 75 mm, 5× M8 nyloc somun, 7× M8 pul, 4× hazır 6.35×8 esnek kaplin (D19×L25), M3 braket vidaları, Ø3×30 pim |

### Doğrulama

| Kontrol | Sonuç |
|---|---|
| SolidWorks girişim kontrolü (iki montaj, tüm donanım dahil) | **0 girişim** |
| Montajdan okunan uç noktası ile ileri kinematik formülü | Birebir aynı |
| Python kinematik testleri | 22/22 geçti |
| Firmware mantık testleri | 167/167 geçti |
| Nano ve ESP32 firmware derlemesi | Temiz |
| Bağımsız mekanik gözden geçirme (iki ayrı açıdan) | Bulunan 3 kritik sorun düzeltildi |
| Kablo gizleme | Uzuvlarda, kolonda, tarette ve tabanda kablo kanalları (R3) |

## 1. Robot Kolun Genel Ölçüleri ve Kinematiği

Bu bölümde motorsuz, elle hareket ettirilen 4 eksenli robot kolun genel yapısı, ana boyutları, eksen konumları, ileri kinematiği, eklem sınırları, çalışma alanı ve ölçüm doğruluğu özetlenmektedir. Ölçüler mm, açılar derecedir. Geometri değerleri `cad/uretec/RobotKolUretec.cs` (Olcu sınıfı ve parça fonksiyonları) dosyasından, kinematik ve sınırlar `docs/TASARIM_SPEC.md` dosyasından, çalışma alanı `pc/calisma_alani_sonuc.txt` dosyasından, hata bütçesi `docs/SENSOR_MCU_ANALIZ.md` §3 bölümünden alınmıştır. Taban/taret yükseklikleri, sensör yığın ölçüleri ve kaplin/mil zinciri R3 revizyonuna (`docs/revizyonlar/REVIZYON_R3.md`, `docs/piyasa/04_kaplin.md`) göre güncellenmiştir; R5 revizyonunda (`docs/revizyonlar/REVIZYON_R5.md`) kol üzerindeki açık kablo oyukları kapalı kablo tünelleriyle değiştirilmiştir. Kinematik ve eklem sınırları R3 ve R5'te değişmemiştir. CAD koordinatında Y yukarı, kinematikte z yukarıdır (kinematik y = −Z_SolidWorks).

### 1.1 Genel yapı

Kol, 4 döner eksenli (4R) pasif bir manipülatördür: motor yoktur, her eksenin açısı o eksendeki sensörle (potansiyometre veya AS5600) okunur. Eksenlerden biri düşey (yaw), üçü birbirine paralel yataydır (pitch); θ1 = 0 iken kol düzlemi x–z düzlemidir. Mafsallar çatal–dil (fork–tongue) yapıdadır, bu nedenle yanal ofset yoktur ve kol tek düzlemde kalır.

| Eksen | Ad | Dönme ekseni (ders çizimi vektörü) | Açı tanımı | Mafsal yapısı |
|---|---|---|---|---|
| θ1 | Taban (yaw) | Düşey z ekseni, n3¹ | x ekseninden, yukarıdan bakınca saat yönü tersi (+) | Taban gövdesinde 2× 608ZZ (alt ve üst), M8 saplama mili (DIN 975, 75 mm kesilir); üstte dönen taret |
| θ2 | Omuz (pitch) | Yatay, n1² | Yataydan yukarı kaldırma (+) | Kolon üstündeki çatal (yanaklar) + Kol-1 dili, 2× 608ZZ, M8×60 mil |
| θ3 | Dirsek (pitch) | Yatay, n1³ | Kol-2 doğrultusuna göre bağıl, yukarı (+) | Kol-1 ucundaki çatal + Kol-2 dili, çift 608ZZ, M8×60 mil |
| θ4 | Bilek (pitch) | Yatay, n1⁴ | Kol-3 doğrultusuna göre bağıl, yukarı (+) | Kol-2 ucundaki çatal + uç efektör dili, 2× 608ZZ, M8×60 mil |

Üç pitch mafsalında da yapı aynıdır: sabit (önceki) uzvun ucunda iki yanaklı çatal bulunur, hareketli uzvun başındaki dil (Ø32×16 göbek) bu çatalın içine girer. Her yanakta bir 608ZZ rulman (8×22×7) bulunur (eksen başına 2 adet, toplam 8). Dil ile rulman iç bileziği arasında 3.5 mm ayrı ara pul (11_Ara_Pul) vardır; böylece dil yalnızca iç bileziğe basar. Pitch mafsallarında M8×60 cıvata (DIN 933 tam dişli, 8.8, eksen başına 1 adet) mil görevi görür, nyloc somunla sıkılır; cıvata başının alt yüzü z = −20.1, ucu z = +39.9 konumundadır ve nyloc somunun (z = 20.1…28.1) ötesine 11.8 mm taşar. Tam dişli cıvata seçilmesinin nedeni, kısmi dişli DIN 931 M8×60'ta dişin z = 17.9'da başlaması ve somunun oturması için yalnızca 2.2 mm pay kalmasıdır. Taban ekseninde aynı 608ZZ çifti taban gövdesine yerleştirilmiştir; aralarında 22 mm'lik mil burcu bulunur. Taban miliyse M8 saplamadır (DIN 975, 75 mm kesilir, Y = 38.6…113.6): üst somun taretteki yandan sürülen yuvadadır, alt somun (pul + nyloc) alt rulmanın altındadır ve iki somuna da orta mukavemetli diş kilitleyici sürülür. Saplama kullanılmasının nedeni, hazır kaplinin altıgen cıvata başını tutamaması, yuvarlak bir mil ucu gerektirmesidir.

Her eksende pot, mile baskı parçayla değil hazır esnek kaplinle bağlanır (K1: D19 × L25, delik 6.35 × 8, alüminyum, M3 set vidalı; seçim gerekçesi `docs/piyasa/04_kaplin.md`). Kaplinin Ø8 tarafı M8 mil ucunu (somundan sonra 11.3 mm girer), Ø6.35 tarafı pot milini tutar. Önceki 07_Pot_Kaplin (Ø21 × 24, altıgen lokmalı baskı parça) kaldırılmıştır. Uç efektörün ucunda Ø3×30 çelik ölçüm pimi ve KAYDET butonu bulunur.

Ders çizimindeki n vektörü eşlemesi, TASARIM_SPEC.md'deki gösterime göredir (n3¹: yaw ekseni; n1², n1³, n1⁴: paralel pitch eksenleri). Ders çizimi bu çalışmada ayrıca incelenmemiştir (doğrulanmadı).

### 1.2 Ana boyutlar

| Büyüklük | Değer (mm) | Kaynak / doğrulama |
|---|---|---|
| L1 (masa yüzeyi → omuz ekseni) | 200 | `Olcu.L1` |
| L2 (omuz → dirsek ekseni) | 160 | `Olcu.L2` |
| L3 (dirsek → bilek ekseni) | 140 | `Olcu.L3` |
| L4 (bilek ekseni → Ø3 pim ucu) | 90 | `Olcu.L4`; pim X = 60…90 (delik X 58…81.3, pim ucu koniden yaklaşık 9.7 mm taşar) |
| Omuzdan toplam erişim | 390 | L2 + L3 + L4 |
| Taban flanşı | Ø140 × 6 | `FlansR=70`, `FlansH=6`; 4× Ø4.5 delik, R58 üzerinde 45° aralıklı |
| Taban gövdesi | Ø66 × 96 | `GovdeR=33` → Ø66; Y 0…96 (flanş dahil; R2'de 88, R3'te taban 8 mm yükseltildi). Arka (−X) duvarda Y 44…56 arası alt boşluğa açılan 9 × 12 kablo portu (R5) |
| Yaw durdurucu pimi | Ø6, gövde üstünden +6 | `DurdurucuR=29.5`, `DurdurucuD=6`, `DurdurucuH=6`; Y 95.5…102 (R2'deki 87.5…94 konumundan 8 mm yukarı; türetilmiş) |
| Taret | Ø80 × 19.5 | `TaretR=40`; Y 97…116.5 (96–97 arası ayrı 1 mm taret pulu); içinde Y 106…113, z 10…41 radyal kapalı kablo tüneli (R5) |
| Taban alt sensör boşluğu | Ø52 × 60 | `BoslukR=26`, `BoslukH=60` (R2'de 52). Taban potunun gövde alt yüzü masadan 8.2 mm yukarıda kalır |
| Kolon kesiti | 40 × 37 | `KolonX=40` (X), `DisGenislik=37` (Z); Y 115.5…176 (içinde Y 106…187, z 10…17 dikey kapalı kablo tüneli ve +Z yüzünde Y 178…187 omuz potu portu, R5) |
| Uzuv gövde kesiti | 16 × 24 | `Dil=16` (Z), `GovdeH=24` (Y) |
| Çatal dış genişliği | 37 | `DisGenislik` = 17 + 2×10 |
| Çatal iç aralığı | 17 | `IcAralik` = Dil 16 + 2×0.5 boşluk |
| Yanak kalınlığı | 10 | `Yanak` |
| Yanak disk yarıçapı | R20 | `YanakR` (yanak genişliği 40) |
| Dil gövdesi (göbek) | Ø32 × 16 | `GobekR=16`, `Dil=16` |
| Eksen → boyunduruk ön yüzü / yanak arka ucu | 24 / 36 | `BoyunderinlikYoke`, `YanakBoy` |
| Toplam yükseklik, sıfır poz | 220 | Omuz ekseni 200 + yanak diski R20 (kolon sınır kutusu Y 97…220) |
| Kol dik konumda uç yüksekliği | z = 590 | L1 + L2 + L3 + L4 (θ2 = 90°) |
| Sıfır pozda yatay uzunluk | 390 (eksenden uca) | θ2=θ3=θ4=0; z = 200. Arkada flanş yarıçapı 70 → taban merkezli toplam yaklaşık 460 (türetilmiş) |
| Ayak izi | Ø140 (flanş) | Kablo çıkış yuvası nedeniyle X sınırı −69.6…70 |

Parça sınır kutuları (SolidWorks, plan dosyasından): taban 139.6 × 102.0 × 140.0, kolon 80 × 123 × 80 (Y 97…220; türetilmiş), Kol-1 196 × 40 × 37, Kol-2 176 × 40 × 37, uç efektör 96.5 × 32 × 16.

### 1.3 Eksen konumları (CAD koordinatında)

CAD'de Y yukarı, kol düzlemi XY, pitch eksenleri Z doğrultusundadır. Orijin: taban flanşının alt yüzü (masa) ile taban ekseninin kesişimi.

| Eksen / konum | Koordinat | Not |
|---|---|---|
| Taban (yaw) ekseni | X = 0, Z = 0, Y doğrultusu | `AX_TABAN` |
| Alt rulman | Y 60…67 | `AltRulmanY=60` (R2'de 52), genişlik 7 |
| Mil burcu (rulmanlar arası) | Y 67…89 (boy 22) | 06_Mil_Burcu |
| Üst rulman | Y 89…96 | `UstRulmanUstY=96`, taban üstü |
| Taret pulu / taret | Y 96…97 / 97…116.5 | `TaretAltY`, `TaretUstY` |
| Taret somun yuvası | Y 102…110.3 (yandan sürülen, üst somun) | `SomunY0=102` (R2'de 94…102.3) |
| Taban M8 saplama | Y 38.6…113.6 | DIN 975, 75 mm; R2'deki M8×60 cıvata başı (Y = 50.4) kalktı |
| Taban alt somunu (pul + nyloc) | Y 50.4…58.4 (nyloc), pul 58.4…60 | Alt rulmanın altında |
| Taban pot kaplini (K1) | Y 24.9…49.9 | Saplamanın alt ucu kaplinin Ø8 deliğine 11.3 mm girer |
| Kolon gövdesi | Y 115.5…176 | `TaretUstY − 1` … `L1 − 24` (kolon taret üstünden omuz boyunduruğuna kadar 8 mm kısaldı) |
| Çatal yanaklarının başlangıcı | Y = 164 | `L1 − YanakBoy` |
| Omuz ekseni | Y = 200, X = 0, Z yönünde | `DUZ_OMUZ` |
| Dirsek ekseni (sıfır poz) | X = 160, Y = 200 | omuzdan L2 |
| Bilek ekseni (sıfır poz) | X = 300, Y = 200 | dirsekten L3 |
| Ölçüm ucu (sıfır poz) | X = 390, Y = 200 | bilekten L4 |
| Çatal yanak iç / dış yüzleri | Z = ±8.5 / ±18.5 | `YanakIc`, `YanakDis` |
| Rulman iç yüzü | Z = ±11.5 | `DudakDis` |
| Sensör braket vidaları | eksenden ±16, 2× M3 | `SensorVidaR=16`, kol doğrultusuna dik |

Sensör tarafında mil ve kaplin zinciri her eksende aynıdır. Ölçüler yanak dış yüzünden (taban ekseninde alt rulman yüzünden) itibaren, dışa doğru verilmiştir:

| Sıra | Eleman | Ölçü / konum (mm) |
|---|---|---|
| 1 | Pul | 1.6 |
| 2 | Nyloc somun | 8 |
| 3 | Boşluk | 0.5 |
| 4 | Hazır kaplin K1 (D19 × L25) | alt yüz 10.1, üst yüz 35.1 |
| 5 | Boşluk | 1 |
| 6 | Pot burcu | plakanın altına 3.5 mm taşar |
| 7 | Pot braketi plakasının alt yüzü | **39.6** (R2'de 31.6); plaka 3 mm kalınlıkta, üst yüzü 42.6 |
| 8 | AS5600 braketi plakasının alt yüzü | **30.5** (R2'de 21.5); plaka 3 mm, üst yüzü 33.5 |

Kaplin ölçüleri: M8 mil somundan sonra kaplinin Ø8 deliğine 11.3 mm girer; pot mili L15'te 7.5 mm, L20'de 12.5 mm girer; M3 set vidası kaplin ucundan 3.5 mm içeridedir (set vidası konumu ve delik derinliği teslimde ölçülecektir).

Sensör tarafında kolun genişliği arttı: pot gövdesinin arka yüzü yanak dış yüzünden 39.6 + 3 + 9.2 = 51.8 mm, yani kol orta düzleminden 18.5 + 51.8 = **70.3 mm** uzaktadır (R2'de 31.6 + 3 + 9.2 + 18.5 = 62.3 mm; türetilmiş). AS5600 varyantında braket daha kısadır (plaka üst yüzü 33.5 mm); AS5600 kartının kalınlığı (1.6 mm) hesaba katılmamıştır.

### 1.4 İleri kinematik

Orijin taban ekseninin masayı kestiği noktadır; z yukarı, x kolun θ1 = 0 yönüdür.

```
s2   = θ2
s23  = θ2 + θ3
s234 = θ2 + θ3 + θ4
r = L2·cos(s2) + L3·cos(s23) + L4·cos(s234)
x = r·cos(θ1)
y = r·sin(θ1)
z = L1 + L2·sin(s2) + L3·sin(s23) + L4·sin(s234)
```

A ve B konumları arasındaki farklar:

```
Δx = xB − xA,  Δy = yB − yA,  Δz = zB − zA
|AB| = sqrt(Δx² + Δy² + Δz²)
Δθi = θi(B) − θi(A)      (i = 1..4)
```

Şartnamedeki test vektörleri (L1=200, L2=160, L3=140, L4=90); hepsi bu raporda elle yeniden hesaplanarak doğrulanmıştır:

| # | θ1 | θ2 | θ3 | θ4 | x | y | z |
|---|---|---|---|---|---|---|---|
| 1 | 0 | 0 | 0 | 0 | 390.000 | 0.000 | 200.000 |
| 2 | 90 | 0 | 0 | 0 | 0.000 | 390.000 | 200.000 |
| 3 | 0 | 90 | 0 | 0 | 0.000 | 0.000 | 590.000 |
| 4 | 0 | 45 | −90 | −45 | 212.132 | 0.000 | 124.142 |
| 5 | 30 | 30 | −60 | −60 | 225.000 | 129.904 | 120.000 |

SolidWorks doğrulaması: montaj, θ1 = 30°, θ2 = 60°, θ3 = −100°, θ4 = −40° pozuna getirildiğinde uç noktası (175.695, 101.437, 159.941) mm bulunmuştur. Formülle: s2 = 60°, s23 = −40°, s234 = −80°; r = 80.000 + 107.246 + 15.627 = 202.873; x = 202.873·cos30° = 175.695, y = 202.873·sin30° = 101.437, z = 200 + 138.564 − 89.990 − 88.633 = 159.941. Montajla birebir uyumludur.

### 1.5 Eklem sınırları

Sınırlar SolidWorks girişim (interference) testiyle belirlenmiştir.

| Eksen | Sınır | Sınırlayan | Girişim testi sonuçları | Pot orta konumu |
|---|---|---|---|---|
| θ1 | ±140° | Taban durdurucu pimi + taret yay kanalı | 139.5°'de 0; 141°'de 5.8 mm³ girişim | θ1 = 0 |
| θ2 | −27.7° … +207.7° | Kol-1 gövdesi ↔ kolon üstü | −25°'te 0, −28°'de 0.76 mm³; 207°'de 0, 212°'de girişim (hacmi bu kayıtta yok) | **θ2 = 90°** (kol dik) |
| θ3 | ±117.7° | Gövde ↔ boyunduruk | 115°'de 0; 118°'de 0.76 mm³ | θ3 = 0 (düz) |
| θ4 | ±117.7° | Gövde ↔ boyunduruk | θ3 ile aynı geometri; ayrı test değeri bu kayıtlarda yok (θ3'e eşit alınmıştır) | θ4 = 0 (düz) |

Girişimin başladığı aralık test adımları arasında kaldığı için 117.7° ve ±27.7°/207.7° değerleri adımlar arası ince ayara dayanır; yukarıdaki ham test noktalarından doğrudan görünmez (tahmini yorum: ara değer bulma). Kodda θ1 testi 0, 135, 139.5, 141, 145, −139.5, −141° noktalarında yapılacak şekilde tanımlıdır.

Pot kuralı: potların mekanik aralığı yaklaşık 300° (±150°) olduğundan tüm eklem aralıkları (en geniş olan θ2: 235.4°) potun içinde kalır. Bunun koşulu, potun yukarıdaki orta konumda takılmasıdır; omuz potu kol dikken (θ2 = 90°) ortada olmalıdır, diğerleri kol düzken.

### 1.6 Çalışma alanı

Değerler `pc/calisma_alani_sonuc.txt` dosyasındandır (θ2, θ3, θ4 için 1° ızgara, 10 725 561 nokta).

| Büyüklük | Değer |
|---|---|
| Omuz ekseninden maksimum erişim | 390.0 mm (L2+L3+L4); poz θ2..θ4 = (0, 0, 0) |
| En büyük yatay yarıçap | 390.0 mm, bu pozda z = 200.0 |
| z aralığı (uç) | −104.4 … 590.0 mm (z < 0 masanın altıdır, fiziksel olarak engellenir) |
| z_max pozu | θ2..θ4 = (90, 0, 0) |
| Masa yüzeyinde (|z| ≤ 2 mm) önde r aralığı | 0.0 … 335.4 mm |
| Masa yüzeyinde arkada (kol geriye katlı) | 0.0 … 335.4 mm |
| Kuramsal masa erişimi üst sınırı | sqrt(390² − 200²) = 334.8 mm (θ2 = −30.9°) |
| θ1 ile taranan yay | ±140° (280°) |

r_min ≈ 0 kuramsaldır; pratikte taban gövdesinin yarıçapı (33, taret 40) alt sınırı belirler. Bilek ekseninin masanın üstünde kalması koşulu masa erişimini değiştirmemektedir. Hesap, SolidWorks girişim testiyle doğrulanan güncel sınırlarla yapılmıştır: θ1 ±140°, θ2 −27.7…207.7°, θ3 ve θ4 ±117.7°. θ2 ≥ −27.7° sınırı yüzünden kol masaya tam gergin uzanamaz (bunun için −30.9° gerekirdi). Yine de |z| ≤ 2 mm toleransıyla r_max ≈ 335 mm olur.

### 1.7 Doğruluk özeti

Uç konum hatası, her eksende sensör çözünürlüğünün 1 adımı (en kötü işaret) için Jacobian ile hesaplanmıştır (`pc/calisma_alani_sonuc.txt` §3).

| Sensör | 1 adım | Tüm alanda en kötü uç hatası | RMS | Masa yüzeyinde en kötü |
|---|---|---|---|---|
| Potansiyometre + 10-bit ADC (300°/1023) | 0.2933° (5.118 mrad) | **4.15 mm** (θ2..θ4 = 0, kol gergin) | 0.63 mm | 4.02 mm (r = 335 mm) |
| AS5600 (12-bit, 0.0879°) | 0.0879° | **1.24 mm** | — | — |

Kontrol: tam gergin pozda 4.15 mm = δ·sqrt(390² + 710²) (δ = 5.118 mrad). AS5600 pota göre yaklaşık 3.3 kat daha iyidir. |AB| ölçümünde iki kayıt (A ve B) bulunduğundan en kötü durumda hata iki katına çıkabilir.

SENSOR_MCU_ANALIZ.md §3'teki hata bütçesi farklı (muhafazakâr) bir model kullanır: |δp| ≤ Σdᵢ·|δθᵢ|, Σdᵢ = 1100 mm (her eksende 1° hata uçta en fazla 19.2 mm). Bu modelde 10-bit pot (300°) için 1 LSB her eksende toplam 5.63 mm (RSS 3.09 mm), AS5600 için 1.69 mm (RSS 0.93 mm) çıkar; Jacobian'daki 4.15 / 1.24 mm bunun altında kalır, çünkü yaw katkısı pitch katkılarına diktir. Baskın hata kaynakları kuantalama değil şunlardır:

* Pot lineerliği: ±%1 → uçta 57.6 mm (lineer toplam), ±%2 → 115.2 mm; çok noktalı kalibrasyon sonrası hedef ±%0.2 → 11.5 mm.
* AS5600 INL ±1° (kalibrasyonsuz): uçta 19.2 mm lineer / 10.5 mm RSS; iyi merkezleme ve düzeltmeyle ±0.25° varsayımıyla yaklaşık 4.8 mm.
* Mafsal/kaplin boşluğu 0.5°/eksen: yaklaşık 9.6 mm (3D baskı mafsallarda çoğu zaman gerçek sınırlayıcı).
* Uzuv boyu hatası 0.5 mm/uzuv: en fazla yaklaşık 1.5 mm (baskıdan sonra kumpasla ölçülüp firmware'e girilmelidir).

### Notlar / tutarsızlıklar

0. **R3 revizyonu (2026-11-29):** `docs/revizyonlar/REVIZYON_R3.md` uygulanmıştır. Taban 8 mm yükseltildi (taban 94 → 102 yüksek, alt boşluk 52 → 60, rulmanlar 60–67 ve 89–96, taret 97–116.5); L1 = 200 değişmediği için kolon 8 mm kısaldı, kinematik, eklem sınırları ve çalışma alanı aynıdır (SolidWorks'te `hepsi` + `sinir` testi: girişim 0, örnek poz uç noktası değişmedi). R3'te eklenen açık kablo kanalları (3 mm ağızlı oyuklar) **R5'te kaldırılarak kapalı kablo tünelleriyle değiştirilmiştir** (bkz. madde 7). Sensör kaplini ve M8×60 mil ölçüleri teslimde kumpasla doğrulanacaktır.

1. `pc/calisma_alani_sonuc.txt`, Opus tarafından güncel eklem sınırlarıyla yeniden üretildi (`pc/kinematik.py` EKLEM_SINIRLARI güncellendi, 22/22 test geçti); §1.6 bu sonuçları kullanır.
2. Hata değerleri iki modelde farklıdır (Jacobian 4.15 / 1.24 mm ve Σdᵢ modeli 5.63 / 1.69 mm); ikisi de kaynak belgelerde var, çelişki değil model farkıdır.
3. θ4 için ayrı bir girişim testi sonucu bulunmadı; ±117.7° değeri TASARIM_SPEC.md'ye göre θ3 ile aynı alınmıştır. θ2 = 207°/212° ve ±27.7°/117.7° ara değerlerinin türetildiği ham test çıktısı verilen kaynaklarda yoktur; girişim hacimleri görevde verilen değerlerdir.
4. Ders çizimindeki n vektörleri doğrudan görülmedi; eşleme TASARIM_SPEC.md'ye dayanır.
5. Plan dosyasında "Kol-1 196 × 40 × 37" sınır kutusu X −16…180'dir; bu, L2 = 160 + yanak diski R20 ile uyumludur (kod ile çelişki yok).
6. TASARIM_SPEC'te uç noktası "A/B ölçüm ucu" olarak L4 = 90'dadır; ancak Uç efektör STL sınır kutusu X'te yalnız 80.5'e uzanır, çünkü Ø3 pim ayrı parçadır (pim ucu X = 90). Bu bir çelişki değil, açıklama notudur.
7. **R5 revizyonu (2026-12-02):** `docs/revizyonlar/REVIZYON_R5.md` uygulanmıştır. Robot koldaki R3 açık kablo oyukları kaldırılıp yerlerine kapalı kablo tünelleri (gövde 9 × 9, yanak 9 × 7, tabanda 9 × 12 arka port) getirilmiştir; kinematik, eklem sınırları ve örnek poz (30, 60, −100, −40) uç noktası (175.695, 101.437, 159.941) değişmemiştir (SolidWorks pot ve AS5600 montajlarında girişim 0).

## 2. 3D Baskı Parçaları

Bu bölümde robot kolun 3D yazıcıda basılan 11 parçası (01–06 ve 08–12; 07 R3'te kaldırıldı) tek tek tanıtılır. Tüm geometri `cad/uretec/RobotKolUretec.cs` içindeki `Olcu` sınıfından ve parça fonksiyonlarından (`Taban`, `Kolon`, `Catal`, `Dil`, `Kol`, `UcEfektor`, `MilBurcu`, `Pul`, `Kanal`, `PotBraket`, `Braket`, `MiknatisTutucu`, `AsBraket`) alınmıştır. Katı hacim ve sınır kutusu değerleri SolidWorks çıktısıdır (`00_PLAN.md`), `cad/stl/*.STL` dosyalarından hesaplanan değerlerle çapraz kontrol edilmiştir (bkz. 2.1). Ölçüler mm, açılar derecedir. Bölüm R3 revizyonuna (2026-11-29, `docs/revizyonlar/REVIZYON_R3.md`) ve R5 revizyonuna (2026-12-02, `docs/revizyonlar/REVIZYON_R5.md`) göre güncellenmiştir: R3'te taban 8 mm yükseldi, 07_Pot_Kaplin kaldırıldı (hazır kaplin K1) ve braket/tutucu ölçüleri değişti; R5'te R3'teki açık kablo oyukları kaldırılarak yerlerine kapalı kablo tünelleri eklendi ve 01–05 parça hacimleri güncellendi.

**Koordinat ve okuma kuralları.** Parçalar SolidWorks'te Y yukarı olacak biçimde modellenmiştir. Üretecin `Ek(z0, z1, kes)` işlevi, aktif sketch'i sketch düzleminin normali boyunca [z0, z1] aralığında extrude (`kes=false`) veya cut (`kes=true`) eder. Üst düzlem sketch'i Y yönünde, Ön düzlem sketch'i Z yönünde, Sağ düzlem sketch'i X yönünde işler. Üst düzlem sketch'inde sketch y = model −Z'dir. Tablolardaki "aralık" sütunu, ilgili eksende özelliğin kapsadığı [z0, z1] aralığıdır. Koddaki taşma payları (örn. `Ek(-1, ...)`, `+1`) kesimin yüzeyi temiz açması içindir. Gerçekte malzemeyi etkileyen aralık ayrıca "etkin" olarak yazılmıştır. "Özellik adı" sütunu koddaki `Ek(..., isim)` argümanıdır.

Üst düzlem sketch'lerinde daire merkezleri (x, y) ile verilir. Model koordinatına çevrilince X = x, Z = −y olur.

---

### 2.1 Özet tablo

Parça sayıları iki montaj varyantının toplamıdır. **Ortak** parçalar her varyantta bulunur. **Pot** (P) varyantında yalnızca pot braketi basılır (pot kaplini R3'te hazır alınır, bkz. Bölüm 3 K1), **AS5600** (M) varyantında mıknatıs tutucu ve AS5600 braketi basılır. Her varyantta ilgili parçalardan 4'er adet gerekir (4 eksen).

| No | Parça | Adet | Varyant | Sınır kutusu X×Y×Z (mm) | Katı hacim (cm³) | Tahmini kütle / adet (g) (tahmini) | Baskı yönü (öneri) | Destek (öneri) |
|---|---|---|---|---|---|---|---|---|
| 01 | 01_Taban | 1 | ortak | 139.6 × 102.0 × 140.0 (X −69.6…70, Y 0…102) | 257.9 | 148–158 | Y yukarı, flanş tablada | Kısmi: Ø52 boşluk tavanı (köprü ≈47 mm) için |
| 02 | 02_Govde_Kolon | 1 | ortak | 80 × 123 × 80 (Y 97…220) | 192.0 | 108–117 | Y yukarı, taret tablada | Hayır (koşullu, bkz. 2.2.2) |
| 03 | 03_Kol1_Omuz_Dirsek | 1 | ortak | 196 × 40 × 37 (X −16…180) | 86.2 | 72–76 | Z yukarı (−Z yanak dış yüzü tablada, tünel tavanları 9 mm köprü) | Evet: dil/gövde alt yüzü ve çatal aralığı (tüneller için destek gerekmez) |
| 04 | 04_Kol2_Dirsek_Bilek | 1 | ortak | 176 × 40 × 37 (X −16…160) | 80.2 | 67–70 | Z yukarı (−Z yanak dış yüzü tablada, tünel tavanları 9 mm köprü) | Evet: dil/gövde alt yüzü ve çatal aralığı (tüneller için destek gerekmez) |
| 05 | 05_Uc_Efektor | 1 | ortak | 96.5 × 32 × 16 (X −16…80.5) | 29.2 | 25–26 | Z yukarı (−Z düz yüzü tablada, tünel tavanı 9 mm köprü) | Hayır (koninin alt eğrisi için isteğe bağlı; tünel için gerekmez) |
| 06 | 06_Mil_Burcu | 1 | ortak | Ø11.5 × 22 (delik Ø8.4) | 1.1 | 1.4 | Y yukarı | Hayır |
| 07 | — | — | — | 07 kaldırıldı (R3): pot kaplini hazır alınır, bkz. Bölüm 3 K1 | — | — | — | — |
| 08 | 08_Pot_Braket | 4 | pot | 42 × 42.6 × 24 | 5.0 | 6.2 | Ters: plaka tablada, ayaklar yukarı | Hayır |
| 09 | 09_Miknatis_Tutucu | 4 | AS5600 | Ø18 × 15.5 | 3.2 | 4.0 | Y yukarı, mil deliği yüzü (Y = 0) tablada | Hayır |
| 10 | 10_AS5600_Braket | 4 | AS5600 | 42 × 33.5 × 24 | 4.4 | 5.5 | Ters: plaka tablada, ayaklar yukarı | Hayır |
| 11 | 11_Ara_Pul | 6 | ortak | Ø11.5 × 3.5 (delik Ø8.4) | 0.2 | 0.2 | Y yukarı | Hayır |
| 12 | 12_Taret_Pulu | 1 | ortak | Ø11.5 × 1.0 (delik Ø8.4) | ~0.04 | 0.05 | Y yukarı | Hayır |

01–05 hacimleri R5 SolidWorks değerleridir (`REVIZYON_R5.md` §A; 06–12 R3 değerleridir). Kütle sütunu R3 hacimleriyle hesaplanan yaklaşık değerleri korur (R5 için yeniden hesaplanmadı; yöntem aşağıda; A, A_yatay, V_kabuk R2 STL değerleridir, bu nedenle ± sapma payı geçerlidir). Kollar (03, 04, 05) −Z yüzü tablaya gelecek biçimde basılır: kapalı kablo tünellerinin tavanları 9 mm köprü ile basılır ve destek gerekmez; geçiş bacaları ve portlar dikey ya da yukarı açıktır (`REVIZYON_R5.md` §A). Baskı yönü ve destek sütunları plan belgesinde yoktur. Bunlar parça geometrisinden çıkarılan önerilerdir ve gerekçeleri 2.2'deki ilgili parça başlıklarında verilmiştir (bkz. "Notlar / tutarsızlıklar", madde 8).

**Kütle tahmin yöntemi (tahmini).** PLA yoğunluğu 1.24 g/cm³ alınmıştır. Tam katı kütle = hacim × 1.24 (örn. Taban için 257.9 × 1.24 ≈ 320 g). Gerçek baskı kütlesi dolgu oranına bağlı olduğundan her parça için şu model kullanılmıştır:

* Kabuk hacmi: V_kabuk = (A − A_yatay) × (0.45 × n_duvar) + A_yatay × 1.0. Burada A, STL'den hesaplanan toplam yüzey alanı (mm²), A_yatay baskı yönüne dik yüzlerin alanı (üst/alt/iç tavan yüzleri), n_duvar çevre duvar sayısı, 0.45 mm çizgi genişliği, 1.0 mm ise 5 üst/alt katmanın (0.2 mm) toplam kalınlığıdır. V_kabuk, parça hacmiyle sınırlanır.
* Kütle: m = 1.24 × [V_kabuk + f × (V − V_kabuk)]. Burada f dolgu oranıdır (gyroid etkin yoğunluğu nominal oranına eşit alınmıştır).
* Dolgu oranı aralığı plan belgesinden alınmıştır (taban/kolon %20–25, uzuvlar %35–40, küçük parçalar %100). Aralığın alt ve üst ucu için iki kütle verilir.
* Bu bir hesap modelidir, dilimleyici çıktısı değildir. Sapma ±%15–20 olabilir (tahmini). Kesin değer dilimleyiciden alınmalıdır.

**STL çapraz kontrol.** `cad/stl` içindeki ikili STL dosyalarının üçgenlerinden hesaplanan hacim ve sınır kutusu SolidWorks değerleriyle uyumludur (STL tesselasyonu hacmi %0.1–0.3 düşük verir). R3/R5 sonrası STL'ler yeniden hesaplanmadı: değişen parçalarda (01–05, 08–10) STL sütunları boş bırakıldı, sınır kutusu tasarım değerinden yazıldı. Değişmeyen 06, 11, 12 için R2 STL değerleri geçerlidir.

| No | STL hacmi (cm³) | SolidWorks hacmi (cm³) | STL sınır kutusu X / Y / Z (mm) |
|---|---|---|---|
| 01 | — (R5 STL hesaplanmadı) | 257.9 | −69.65…69.90 / 0…102 / ±70 (tasarım değeri; X, Z STL'si R2'den) |
| 02 | — (R5 STL hesaplanmadı) | 192.0 | ±40 / 97…220 / ±40 (tasarım değeri) |
| 03 | — (R5 STL hesaplanmadı) | 86.2 | −16…180 / ±20 / ±18.5 (tasarım değeri) |
| 04 | — (R5 STL hesaplanmadı) | 80.2 | −16…160 / ±20 / ±18.5 (tasarım değeri) |
| 05 | — (R5 STL hesaplanmadı) | 29.2 | −16…80.47 / ±16 / ±8 (tasarım değeri) |
| 06 | 1.06 | 1.1 | ±5.75 / 0…22 / ±5.75 |
| 07 | — | kaldırıldı (R3) | — |
| 08 | — (R3 STL hesaplanmadı) | 5.0 | ±21 / 0…42.6 / ±12 (tasarım değeri) |
| 09 | — (R3 STL hesaplanmadı) | 3.2 | ±9 / 0…15.5 / ±9 (tasarım değeri) |
| 10 | — (R3 STL hesaplanmadı) | 4.4 | ±21 / 0…33.5 / ±12 (tasarım değeri) |
| 11 | 0.17 | 0.2 | ±5.75 / 0…3.5 / ±5.75 |
| 12 | 0.05 | ~0.04 | ±5.75 / 0…1.0 / ±5.75 |

---

### 2.2 Parça parça unsurlar

Ortak yardımcı tanımlar (`Olcu` sınıfı):

| Sabit | Değer | Anlamı |
|---|---|---|
| RulmanD / RulmanB | 22.2 / 7.0 | 608ZZ yuva çapı (22 + baskı toleransı) / rulman genişliği |
| MilDelik | 8.3 | M8 cıvata deliği |
| DudakDelik | 14 | Rulman yuvası dudak deliği (iç bilezik serbest) |
| Dil / Bosluk / Yanak | 16 / 0.5 / 10 | Dil (tongue) genişliği / dil–yanak boşluğu / yanak kalınlığı |
| IcAralik, DisGenislik | 17, 37 | Yanaklar arası iç aralık (16 + 2×0.5), dış genişlik (17 + 2×10) |
| YanakIc, YanakDis, DudakDis | 8.5, 18.5, 11.5 | Yanağın iç yüzü, dış yüzü (Z), rulman iç yüzü (18.5 − 7) |
| YanakR, GobekR, BossD | 20, 16, 11.5 | Yanak disk yarıçapı, dil göbek yarıçapı, ara pul/burç çapı |
| GovdeH, BoyunderinlikYoke, YanakBoy | 24, 24, 36 | Kol gövde yüksekliği, eksenden boyunduruk ön yüzüne, eksenden yanak arka ucuna uzaklık |
| SensorVidaR, M3Kilavuz | 16, 2.6 | Sensör braketi M3 vida yarıçapı, M3 kılavuz delik çapı |
| BoslukH, AltRulmanY, UstRulmanUstY | 60, 60, 96 | R3: taban alt boşluk yüksekliği, alt rulman alt yüzü, üst rulman üst yüzü (= taban üstü). R2'de 52, 52, 88 |
| TaretAltY, TaretUstY | 97.0, 116.5 | R3: taret Y aralığı (96–97 arası 12_Taret_Pulu). R2'de 89, 108.5 |
| SomunY0, SomunH | 102, 8.3 | R3: taret somun yuvası Y 102–110.3 (R2'de 94–102.3) |
| KaplinAlt | 10.1 | Yüzeyden hazır kaplin (K1) alt yüzüne: pul 1.6 + nyloc 8 + boşluk 0.5 |
| PotBraketPlakaAlt | 39.6 | KaplinAlt + KaplinL (25) + 1 + 3.5 (R2'de 31.6) |
| TutucuD, MiknatisTutH, AsBraketPlakaAlt | 18, 15.5, 30.5 | R3 mıknatıs tutucu çapı/boyu ve AS5600 braket plaka altı (R2'de 21, 15, 21.5) |
| Kapalı kablo tüneli kesiti (R5) | gövde 9 × 9, yanak 9 × 7 | R3'teki açık oyukların (6.5 / 3.0) yerini aldı; geçiş bacası 9 × 10 |

**Kapalı kablo tünelleri (R5, `REVIZYON_R5.md` §A).** R3'teki 3 mm ağızlı açık oyuklar kaldırılmıştır (kablo dışarıdan görünebiliyor ve Dupont konnektörü oyuğa sığmıyordu). Yerlerine parçaların içinden geçen kapalı tüneller gelmiştir: gövdede 9 × 9, yanakta 9 × 7 kesitlidir. 9 mm genişlik sayesinde jumper kablonun Dupont başlığı (2.5 × 2.5 × 14) ve zil teli tünelden itilerek geçer; geçiş bacası kesiti 9 × 10 olduğundan 14 mm'lik başlık 90° köşeyi dönebilir (köşeyi dönebilecek en uzun parça yaklaşık 27 mm). Kollar −Z yüzü tablaya gelecek biçimde basılır: tünel tavanları 9 mm köprü ile basılır ve destek gerekmez; bacalar ve portlar dikey ya da yukarı açıktır. Kablolar parçalar birleştirilmeden önce tünellerden geçirilir.

#### 2.2.1 01_Taban

**İşlev.** Robotun masaya vidalanan, dik eksen (yaw, θ1) mili için iki rulman yuvası taşıyan, altında sensör boşluğu bulunan tabanıdır. Taban üstündeki pim, kolon (taret) altındaki yay kanalıyla birlikte θ1'i ±140° ile sınırlar. Tüm sketch'ler Üst düzlemde olup extrude Y yönündedir. Eksenler: parça ekseni `AX_TABAN` (Ön ∩ Sağ düzlem = Y ekseni).

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık (Y) | Etkin / not |
|---|---|---|---|---|---|---|
| Flans | ekle | daire | Ø140 (R70) | merkez (0, 0) | 0–6 | Masa flanşı, kalınlık 6 |
| Govde | ekle | daire | Ø66 (R33) | merkez | 0–96 | Gövde, üst yüz Y96 (R2'de 88) |
| Sensor_Boslugu | kes | daire | Ø52 (R26) | merkez | 0–60 | Alt sensör boşluğu; tavanı Y60 (R2'de 52), açıklık altta |
| Alt_Rulman_Yuvasi | kes | daire | Ø22.2 | merkez | 60–67 | Alt rulman (7 mm), boşluk tarafından takılır; tabanı Y67 |
| Mil_Gecis | kes | daire | Ø14 (dudak deliği) | merkez | 60–96 | Mil geçişi; Y67–89 arası 22 mm'lik Ø14 kanal kalır (06_Mil_Burcu burada durur) |
| Ust_Rulman_Yuvasi | kes | daire | Ø22.2 | merkez | 89–96 | Üst rulman (7 mm), yukarıdan takılır; tabanı Y89 |
| Sensor_Braket_Vidalari | kes | 2 daire | Ø2.6 (M3 kılavuz) | (±16, 0) → X = ±16, Z = 0 (r = 16) | 59–69 | Etkin Y60–69 (9 mm derinlik; Y60 altı boşluktur) |
| Masa_Baglanti_Delikleri | kes | 4 daire | Ø4.5 | R58 daire üzerinde, merkezler (±41.01, ±41.01) → 45°, 135°, 225°, 315° | −1…7 | Etkin Y0–6 (flanş boyunca geçer); a = 58/√2 = 41.01 |
| Kablo_Cikisi | kes | dikdörtgen | 14 genişlik (Z ±7) | X −72…−24 (sketch x −72…−24, y −7…7) | −1…20 | Etkin Y0–20; flanş kenarından boşluğa kablo kanalı, −X tarafında |
| Yaw_Durdurucu_Pim | ekle | daire | Ø6 (R3) | (29.5, 0) → X = +29.5, Z = 0 (r = 29.5) | 95.5–102 | Gövdeye 0.5 mm gömülür, taban üst yüzünden (Y96) 6 mm taşar |
| Arka kablo portu (R5) | kes | dikdörtgen | 9 × 12 | Arka (−X) duvar, alt boşluğa açılır | 44–56 | R3'teki arka dış yüz oyuğu kaldırıldı; kablolar bu porttan alt boşluğa girer ve içeriden Kablo_Cikisi yarığına iner |
| AX_TABAN | eksen | Ön ∩ Sağ | — | Y ekseni | — | Montaj eşlemesi |

Türetilmiş değerler: gövde duvarı Ø52–Ø66 arası 7 mm. Alt rulman yuvasının çevresi Ø22.2'dir ve tavan halkası r 11.1–26 aralığındadır. Bu halkanın deliğe değmeyen en uzun köprü açıklığı 2·√(26² − 11.1²) ≈ 47 mm'dir. Taban yalnızca Y yönünde 102 mm yüksekliktedir (pim ucu dahil; R2'de 94, taban 8 mm yükseltildi, böylece pot gövdesinin alt yüzü masadan 8.2 mm yukarıda kalır). X sınırı −69.65 (kablo kanalı nedeniyle flanş dairesi Z = ±7'de kesilir, √(70² − 7²) = 69.65).

**Baskı notu (öneri).** Flanş tablada, Y yukarı. 140 mm çaplı 6 mm'lik flanş için kenar kıvrılması (warping) riskine karşı brim önerilir. Ø52 boşluk tavanı (Y60) köprü/destek gerektirir. Arka (−X) duvardaki 9 × 12 kablo portu 9 mm köprü ile basılır, ek destek gerekmez.

#### 2.2.2 02_Govde_Kolon

**İşlev.** Tabanın üstüne oturan dönen gövdedir: taret diski, dikey kolon ve omuz çatalı (fork) tek parçadır. Omuz pitch eksenini (Y = 200) taşır. M8 saplama (DIN 975 tij, 75 mm kesilir; yaw mili) buradan geçer, üst nyloc somun tarette yandan sürülen yuvaya oturur (R3). Taban ile arasında 1 mm'lik boşluk (Y96–97) vardır, bu boşlukta 12_Taret_Pulu bulunur.

Sketch düzlemleri: taret ve kolon Üst düzlemde (Y yönünde), yanaklar ve rulman delikleri Ön düzlemde (Z yönünde), somun yuvası Ön düzlemde (simetrik, Z yönünde). Yardımcı düzlem `DUZ_OMUZ` (Üst düzleme 200 mm ofset). Çatal yanak boyutları `Catal(p, 0, 200, dikey=true, geriUc=164)` çağrısından gelir.

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık | Etkin / not |
|---|---|---|---|---|---|---|
| Taret | ekle | daire | Ø80 (R40) | merkez (0, 0) | Y 97–116.5 | Yükseklik 19.5 (R2'de Y 89–108.5) |
| Kolon | ekle | dikdörtgen | X 40 × Z 37 | X ±20, Z ±18.5 (kesit merkezli) | Y 115.5–176 | Taret üstüne 1 mm bindirilir (kolon Y 115.5–176, yanaklar dahil Y 97–220 toplam); 176 = 200 − 24 (boyunduruk ön yüzü) |
| Yanak_Govde_0 | ekle | dikdörtgen | X 40, Y 164–200 | X ±20 | Z +8.5…+18.5 | Çatal yanağı gövdesi, kalınlık 10 |
| Yanak_Disk_0 | ekle | daire | Ø40 (R20) | merkez (0, 200) → X = 0, Y = 200 | Z +8.5…+18.5 | Yanak diski; üst Y220 |
| Yanak_Govde_1 | ekle | dikdörtgen | X 40, Y 164–200 | X ±20 | Z −18.5…−8.5 | Karşı yanak |
| Yanak_Disk_1 | ekle | daire | Ø40 (R20) | merkez (0, 200) | Z −18.5…−8.5 | Karşı yanak diski |
| Dudak_Deligi | kes | daire | Ø14 | merkez (0, 200) | Z ±30 (orta düzlem, toplam 60) | Her iki yanak boyunca geçer |
| Rulman_Yuvasi_A | kes | daire | Ø22.2 | (0, 200) | Z 11.5…19.5 | Etkin Z 11.5–18.5 (7 mm); iç dudak Z 8.5–11.5 (3 mm) |
| Rulman_Yuvasi_B | kes | daire | Ø22.2 | (0, 200) | Z −19.5…−11.5 | Etkin Z −18.5…−11.5 |
| Sensor_Vidalari_A | kes | 2 daire | Ø2.6 (M3 kılavuz) | (±16, 200) → X = ±16, Y = 200 | Z 9.5…19.5 | Etkin Z 9.5–18.5 (9 mm derinlik, dış yüzden) |
| Sensor_Vidalari_B | kes | 2 daire | Ø2.6 | (±16, 200) | Z −19.5…−9.5 | Etkin Z −18.5…−9.5 |
| Civata_Deligi | kes | daire | Ø8.5 | merkez (0, 0) → Y ekseni | Y 95…124.5 | Etkin Y97–124.5 (taret altından kolon içine, 124.5 = 116.5 + 8; saplama için geçiş deliği) |
| Somun_Yuvasi_Yandan | kes | dikdörtgen | 13.3 (Z) × 8.3 (Y) | X −42…+7.88 (−R_taret−2 … AF/√3 + 0.2), Z ±6.65 | Y 102–110.3; Z ±6.65 (orta düzlem) | M8 nyloc (13 mm AF, h 8) −X yönünden yandan itilir; köşeler ±X'te, düz yüzler ±Z'de; somun ekseni X = 0 |
| Yaw_Durdurucu_Kanali | kes | yay şerit (iki yay + iki doğru) | iç r 26.0, dış r 33.0 (radyal genişlik 7) | Merkez (0, 0); +X ekseni etrafında ±145.836° | Y 96…103 | Etkin Y97–103 (6 mm). Pim 6 mm geniş, kanal 7 mm: yanlarda 0.5 mm boşluk. Uç açı = 140 + asin(3/29.5) = 140 + 5.836 = 145.836° |
| Omuz potu portu (R5) | kes | dikdörtgen | — | +Z yüzünde | Y 178–187 | Omuz sensörü ve kol kablolarının kolona giriş portu |
| Kolon dikey tüneli (R5) | kes | dikdörtgen | 9 × 7 | Kolon içinde, z = 10…17 | Y 106–187 | Omuz potu portundan taret radyal tüneline inen kapalı dikey tünel |
| Taret radyal tüneli (R5) | kes | dikdörtgen | 9 × 7 | Taret içinde, z = 10…41 | Y 106–113 | Kolon dikey tünelinden taretin yan yüzüne açılan kapalı radyal tünel |
| AX_TABAN | eksen | Ön ∩ Sağ | — | Y ekseni | — | Montaj eşlemesi |
| DUZ_OMUZ | düzlem | Üst + 200 | — | Y = 200 | — | Omuz pitch düzlemi |
| AX_ON | eksen | DUZ_OMUZ ∩ Sağ | — | (X 0, Y 200) noktasından Z yönünde | — | Omuz pitch ekseni |

Türetilmiş değerler: çatal iç aralığı 17 (Z ±8.5), dış genişlik 37. Kolon çatalı ile kol dili (16 mm) arasında dil–yanak boşluğu her yanda 0.5 mm. Yaw kanalının kapalı kalan kısmı (arka sektör) 360 − 2×145.836 = 68.33°. Pim ucu Y102, kanal tavanı Y103: 1 mm üst boşluk. Sınır kutusu 80 × 123 × 80 (Y 97…220), hacim 192.0 cm³ (R3'te 195.5, R2'de 210.5; kolon 8 mm kısaldı, L1 = 200 değişmedi). Rulman yuvası taban yüzü Z = ±11.5 olduğundan Ø14 dudak halkasının kalınlığı 3 mm (Z 8.5–11.5).

**Baskı notu (öneri).** Taret tablada, Y yukarı, kolon dikey. Kolon içindeki dikey tünel dikeydir; taret içindeki radyal tünelin tavanı 9 mm köprü ile basılır ve destek gerekmez. Taret altındaki yay kanalı tablaya açıktır (tavanı 7 mm köprü). Somun yuvasının tavanı Z yönünde 13.3 mm köprüdür. Yatay Ø22.2 ve Ø14 delik tavanlarında hafif sarkma beklenir. Planda kolon omuz yuvaları için 0.12–0.16 mm katman önerilir.

#### 2.2.3 03_Kol1_Omuz_Dirsek (L = L2 = 160) ve 04_Kol2_Dirsek_Bilek (L = L3 = 140)

**İşlev.** İkinci ve üçüncü uzuvlar. Dil (tongue) uç arkada eksen orijinindedir (X = 0) ve bir önceki uzvun çatalına girer. Ön uçta (X = L) bir sonraki eklem için çatal (yanaklar + boyunduruk) bulunur. Aynı `Kol(ad, L)` işleviyle üretilir, fark yalnızca L'dir (Kol1 160, Kol2 140). Tüm sketch'ler Ön düzlemde (XY), extrude Z yönündedir. Dudak delikleri ve yuvalar `Catal(p, L, 0, dikey=false, geriUc = L − 36)` ile oluşturulur.

Tablodaki "Kol1 / Kol2" sütunları L = 160 ve L = 140 için hesaplanmış değerleri verir.

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık (Z) | Kol1 / Kol2 değerleri |
|---|---|---|---|---|---|---|
| Dil_Gobek | ekle | daire | Ø32 (R16) | merkez (0, 0) | ±8 (orta düzlem, 16) | Dil göbeği, dil genişliği 16 |
| Kol_Govde | ekle | dikdörtgen | Y 24 (±12) | X 0…(L − 24 + 1) = L − 23 | ±8 | X 0…137 / 0…117; yoke ön yüzünden 1 mm taşar |
| Yanak_Govde_0 | ekle | dikdörtgen | Y ±20 (40) | X (L − 36)…L | +8.5…+18.5 | X 124…160 / 104…140 |
| Yanak_Disk_0 | ekle | daire | Ø40 (R20) | merkez (L, 0) | +8.5…+18.5 | Disk merkezi X 160 / 140; uç X 180 / 160 |
| Yanak_Govde_1 | ekle | dikdörtgen | Y ±20 (40) | X (L − 36)…L | −18.5…−8.5 | Karşı yanak |
| Yanak_Disk_1 | ekle | daire | Ø40 (R20) | merkez (L, 0) | −18.5…−8.5 | Karşı yanak diski |
| Boyunduruk | ekle | dikdörtgen | X 12 × Y 40 | X (L − 36)…(L − 24), Y ±20 | ±8.51 (17.02) | X 124…136 / 104…116; iki yanağı birleştirir, 0.01 bindirme |
| Dudak_Deligi | kes | daire | Ø14 | merkez (L, 0) | ±30 (orta düzlem, 60) | Yanaklar boyunca geçer |
| Rulman_Yuvasi_A | kes | daire | Ø22.2 | (L, 0) | 11.5…19.5 | Etkin Z 11.5–18.5 (7 mm); iç dudak 3 mm |
| Rulman_Yuvasi_B | kes | daire | Ø22.2 | (L, 0) | −19.5…−11.5 | Etkin Z −18.5…−11.5 |
| Sensor_Vidalari_A | kes | 2 daire | Ø2.6 (M3 kılavuz) | (L, ±16) → X = L, Y = ±16 | 9.5…19.5 | Etkin Z 9.5–18.5 (9 mm) |
| Sensor_Vidalari_B | kes | 2 daire | Ø2.6 | (L, ±16) | −19.5…−9.5 | Etkin Z −18.5…−9.5 |
| Mil_Deligi | kes | daire | Ø8.3 | merkez (0, 0) | ±30 (orta düzlem, 60) | Dil göbeğinden M8 cıvata geçer |
| Pot portu (R5) | kes | dikdörtgen | 8.5 × 9 | Yanak dış yüzü, X (L − 22)…(L − 13.5) | +Z yüzü | X 138…146.5 / 118…126.5; kablo buradan yanak tüneline girer |
| Yanak tüneli (R5) | kes | dikdörtgen | 9 × 7 | X (L − 35)…(L − 13.5) | Z 10…17 | X 125…146.5 / 105…126.5; kapalı yanak tüneli |
| Geçiş bacası (R5) | kes | dikdörtgen | 9 × 10 | X (L − 35)…(L − 25) | Z −4.5…17 | X 125…135 / 105…115; yanak tünelinden gövde tüneline iner (14 mm Dupont başlık 90° köşeyi döner) |
| Gövde tüneli (R5) | kes | dikdörtgen | 9 × 9 | X 24…(L − 25) | Z ±4.5 | X 24…135 / 24…115; kapalı gövde tüneli |
| Gövde yan portu (R5) | kes | dikdörtgen | — | X 24…34 | +Z yüzü | Kablo buradan çıkıp servis halkasıyla üst uzva geçer |
| AX_ARKA | eksen | Üst ∩ Sağ | — | Arka eksen (dil, X 0) Z yönünde | — | Montaj eşlemesi |
| DUZ_ON_EKSEN | düzlem | Sağ + L | — | X = L | — | Ön eksen düzlemi |
| AX_ON | eksen | DUZ_ON_EKSEN ∩ Üst | — | Ön eksen (X = L, Y = 0) Z yönünde | — | Montaj eşlemesi |

Kol1 sınır kutusu: X −16…180 (196), Y ±20 (40), Z ±18.5 (37). Kol2: X −16…160 (176), Y ±20, Z ±18.5. R5 hacimleri: Kol1 86.2 cm³ (R3'te 92.9, R2'de 97.5), Kol2 80.2 cm³ (R3'te 85.9, R2'de 89.8); fark kapalı kablo tünellerindendir. Dil ile rulman iç bileziği arasına, dilin her iki yüzünde 11_Ara_Pul (3.5 mm) girer (8 + 3.5 = 11.5 = DudakDis). Dil göbeği Z ±8, yanak iç aralığı ±8.5: 0.5 mm boşluk.

**Baskı notu (öneri).** Z yukarı basımda tüm rulman yuvaları ve Ø8.3 mil deliği dairesel çıkar. Ancak dil göbeği ve gövde plakasının alt yüzü (Z = −8) alttaki yanağın dış yüzünden (Z = −18.5) 10.5 mm yukarıda kalır ve üst yanağın alt yüzü çatal aralığı (17 mm) üzerinde asılıdır. Her ikisi için destek gerekir (bkz. Notlar, madde 8). R5 baskı yönü: kollar −Z yüzü (yanak dış yüzü) tablaya gelecek biçimde basılır. Kapalı kablo tünellerinin tavanları 9 mm köprü ile basılır ve destek gerekmez; geçiş bacası ve portlar dikey ya da yukarı açıktır.

#### 2.2.4 05_Uc_Efektor

**İşlev.** Dördüncü uzuv. Arka ucu dildir (Ø8.3 mil deliği), önünde ölçüm pimini taşıyan kesik koni, üstünde KAYDET butonu bulunur. Ölçüm ucu, Ø3 paslanmaz/gümüş çelik çubuktan 30 mm kesilen pimin ucudur ve bilek ekseninden L4 = 90 mm uzaktadır (pim X 60…90). Sketch düzlemleri aşağıda belirtilmiştir. Hesaplanan sabitler: koniBas = 90 − 25 = 65, koniR = 8, pimR = 1.55, kesik = 90 − 25·(1.55 + 1.5)/8 = 80.469.

| Özellik adı | Tür | Düzlem / yöntem | Şekil | Çap / boyut | Konum | Aralık |
|---|---|---|---|---|---|---|
| Dil_Gobek | ekle | Ön, extrude | daire | Ø32 (R16) | (0, 0) | Z ±8 (16) |
| Uc_Govde | ekle | Ön, extrude | dikdörtgen | X 65 × Y 24 | X 0…65, Y ±12 | Z ±8 |
| Uc_Koni | ekle | Ön, X ekseni etrafında 360° döndür | trapez profil (dört çizgi) | R8 → R3.05; yarıçap 8'den 3.05'e | X 64.5 (R8, taban) … X 80.469 (R3.05, uç) | Eksenel uzunluk 15.97; profil Y 0…8 (R) |
| Mil_Deligi | kes | Ön, extrude | daire | Ø8.3 | (0, 0) | Z ±30 (orta düzlem) |
| Uc_Pim_Deligi | kes | Sağ, extrude (X yönünde) | daire | Ø3.1 (R1.55) | (Y 0, Z 0) ekseni X | X 58…81.469 (etkin: koni ucu X 80.469'da delik açılır) |
| Buton_Deligi | kes | Üst, extrude (Y yönünde) | daire | Ø7.2 | (40, 0) → X = 40, Z = 0 | Y ±13 (orta düzlem), üst yüzden geçer |
| Buton_Cebi | kes | Üst, extrude | daire | Ø12 (R6.0) | (40, 0) | Y −13…9.5 (alt yüzden 21.5 mm derinlik) |
| Gövde tüneli (R5) | kes | Ön, extrude | dikdörtgen | 9 × 9 | Buton cebinden X = 24'e kadar | Z ±4.5 (kapalı tünel) |
| Yan port (R5) | kes | Ön, extrude | dikdörtgen | — | X 24…32 | +Z yüzü (servis halkasıyla bileğe çıkış) |
| AX_ARKA | eksen | Üst ∩ Sağ | — | Bilek ekseni (Z yönünde) | — | — |

Türetilmiş: koni kesik ucunda R3.05 (Ø6.1) ve pim deliği Ø3.1: uçta 1.5 mm duvar (pimR + 1.5). Buton cebi üst yüzden Y9.5'e kadar çıkar: üstte Y9.5…12 arası 2.5 mm'lik tavan (buton paneli; PBS-110 panel kalınlığı en fazla 3.0 mm olduğundan sınırda kalmasın diye 3 mm'den indirildi, R2) kalır ve içinde Ø7.2 buton deliği vardır. Pim deliği derinliği: X 58'den koni ucuna 22.47 mm; Ø3×30 mm'lik pim (çubuktan kesilmiş) X 60…90 arasında durur, 20.47 mm delikte, 9.53 mm dışarıda. Sınır kutusu: X −16…80.47, Y ±16, Z ±8 (plan: 96.5 × 32 × 16). R5 hacmi 29.2 cm³ (R3'te 29.9, R2'de 30.3; kapalı kablo tüneli).

**Baskı notu (öneri).** Z yukarı, Z = −8 düz yüzü tablada (parçanın en alçak yüzü bu düz yüzdür); kapalı kablo tünelinin tavanı 9 mm köprü ile basılır ve yan port yukarı açıktır, tünel için destek gerekmez. Pim deliği ve buton cebi yataydır, hafif sarkma olabilir. Konik uç Z ±8 içinde kalır.

#### 2.2.5 06_Mil_Burcu

**İşlev.** Taban içinde iki rulmanın arasındaki Ø14 mil geçişinde (Y67–89) duran burç. Alt rulmanın üst yüzü Y67, üst rulmanın alt yüzü Y89: boy = 89 − 67 = 22. Rulman iç bileziklerini aralar.

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık (Y) |
|---|---|---|---|---|---|
| Burc | ekle | daire | Ø11.5 (BossD) | (0, 0) | 0–22 |
| Burc_Deligi | kes | daire | Ø8.4 | (0, 0) | −1…23 (etkin 0–22) |
| AX | eksen | Ön ∩ Sağ | — | Y ekseni | — |

#### 2.2.6 07_Pot_Kaplin (R3'te kaldırıldı)

07 kaldırıldı (R3): pot kaplini hazır alınır, bkz. Bölüm 3 K1. Eski dosyalar `cad/arsiv/` klasöründe. Hazır kaplin (D19×L25, delik 6.35×8) CAD'de yalnızca görselleştirme için `STD_Kaplin_D19L25_6x8` olarak modellenir ve basılmaz.

#### 2.2.7 08_Pot_Braket (pot varyantı, 4 adet)

**İşlev.** Potansiyometreyi çatalın yanağına (veya taban tavanına) tutturan braket. İki ayak yanağa oturur, plaka potu taşır. Pot gövdesi plakanın altında (kaplin tarafında), burcu plakadan geçer, anti-rotasyon tırnağı tırnak deliğine girer. Pot, bacakları ±Z yönüne (plakanın kısa kenarından dışarı) bakacak biçimde takılır; tırnak +X tarafında, ayak doğrultusundaki Ø3.2 deliğe oturur. `Braket(p, plakaAlt = 39.6)` çağrılır: plakaAlt = PotBraketPlakaAlt = KaplinAlt + KaplinL + 1 + 3.5 = 10.1 + 25 + 1 + 3.5 = 39.6 (KaplinAlt = pul 1.6 + nyloc 8 + boşluk 0.5; hazır kaplin K1 L25; 1 mm boşluk; pot burcunun plakadan taşan 3.5 mm'si). R2'de plaka altı 31.6 idi. Plaka üstü yTop = 42.6. Braket tüm özellikleri Üst düzlem sketch'idir (Y yönünde).

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık (Y) | Etkin / not |
|---|---|---|---|---|---|---|
| Ayaklar | ekle | 2 daire | Ø7 (R3.5) | (±16, 0) → X = ±16, Z = 0 | 0–40.1 (plakaAlt + 0.5) | İç kenar r = 12.5 (Ø19 hazır kaplinle 3 mm boşluk) |
| Plaka | ekle | dikdörtgen | X 42 × Z 24 (sketch y −12…12) | X ±21, Z ±12 | 39.6–42.6 | Kalınlık 3 (PlakaKal); köşe yarıçapı 24.19 (taban boşluğu R26'ya sığar) |
| M3_Delikler | kes | 2 daire | Ø3.4 | (±16, 0) | −1…43.6 | Ayak ve plaka boyunca geçer |
| M3_Bas_Havsasi | kes | 2 daire | Ø6.0 (R3.0) | (±16, 0) | 39.4–43.6 (yTop − 3.2 … yTop + 1) | Etkin Y39.4–42.6 (3.2 mm); havşa derinliği plaka kalınlığından 0.2 mm fazla (ayağa girer) |
| Pot_Burc_Deligi | kes | daire | Ø7.4 | (0, 0) | 38.6–43.6 | Pot M7×0.75 burcu için (burç 6.2–6.5 mm), plaka boyunca geçer |
| Pot_Tirnak_Deligi | kes | daire | Ø3.2 | (7.8, 0) → X = +7.8, Z = 0 (merkezden 7.8 mm) | 38.6–43.6 | Pot gövdesinin anti-rotasyon tırnağı (datasheet: panel deliği Ø3 + 0.2); +X tarafında, braket ayağı doğrultusunda |
| AX | eksen | Ön ∩ Sağ | — | Y ekseni | — | — |

Sınır kutusu 42 × 42.6 × 24, hacim 5.0 cm³ (R2'de 4.6). M3×45 vida (V1): havşa tabanı Y39.4'ten ayak ucuna 39.4 mm + yanakta 5.6 mm kavrama; kılavuz delik 9 mm derin olduğundan 3.4 mm pay kalır.

**Baskı notu (öneri).** Ters basım: plakanın üst yüzü (havşa tarafı) tablada, ayaklar yukarıda. Destek gerekmez. Plan dolgu oranı belirtmez; küçük parça olduğundan %100 önerilir.

#### 2.2.8 09_Miknatis_Tutucu (AS5600 varyantı, 4 adet)

**İşlev.** Kaplinin AS5600 sürümüdür (R3): alttan Ø8.2×12 mil deliği mil dış ucunu alır, alttan 6 mm'de radyal M3 set vidası mil dişine basarak tutucuyu sabitler (eski altıgen lokma kaldırıldı). Üst ucunda Ø6×2.5 diametrik mıknatıs için cep bulunur. Mıknatıs, AS5600 çipine bakar (hava boşluğu 1.8 mm, `AsBraketPlakaAlt` yorumundan).

| Özellik adı | Tür | Düzlem | Şekil | Çap / boyut | Konum | Aralık |
|---|---|---|---|---|---|---|
| Tutucu | ekle | Üst | daire | Ø18 | (0, 0) | Y 0–15.5 |
| Mil_Deligi | kes | Üst | daire | Ø8.2 | (0, 0) | Y −1…12 (etkin 0–12, derinlik 12) |
| Miknatis_Cebi | kes | Üst | daire | Ø6.15 | (0, 0) | Y 13–16.5 (etkin 13–15.5, derinlik 2.5) |
| Mil_Set_Vidasi | kes | Ön | daire | Ø2.6 (M3 kılavuz) | X = 0, Y = 6; yön +Z (radyal, eksenden dışarı) | Z 0–18 |
| AX | eksen | Ön ∩ Sağ | — | Y ekseni | — | — |

Türetilmiş: mil deliği tepesi (Y12) ile mıknatıs cebi tabanı (Y13) arasında 1 mm perde kalır. Mıknatıs cebinin üst yüzde açık olması gerekir ki mıknatıs yapıştırılabilsin. Set vidası Y6'da, yani 12 mm'lik mil deliğinin ortasında, mil dişine basar. Sınır kutusu Ø18 × 15.5, hacim 3.2 cm³ (R2'de Ø21 × 15, 3.7 cm³).

**Baskı notu (öneri).** Y yukarı, Y = 0 (mil deliği açıklığı) tablada. %100 dolgu.

#### 2.2.9 10_AS5600_Braket (AS5600 varyantı, 4 adet)

**İşlev.** AS5600 modül kartını çatal yanağına tutturur. `Braket(p, plakaAlt = 30.5)` çağrılır: plakaAlt = AsBraketPlakaAlt = KaplinAlt + MiknatisTutH + 1.8 + 1.5 + 1.6 = 10.1 + 15.5 + 1.8 + 1.5 + 1.6 = 30.5 (R2'de 21.5). Kart mıknatısa 1.8 mm uzaklıkta durur (değişmedi). Plaka üstü yTop = 33.5.

| Özellik adı | Tür | Şekil | Çap / boyut | Konum | Aralık (Y) | Etkin / not |
|---|---|---|---|---|---|---|
| Ayaklar | ekle | 2 daire | Ø7 (R3.5) | (±16, 0) | 0–31 (plakaAlt + 0.5) | — |
| Plaka | ekle | dikdörtgen | X 42 × Z 24 | X ±21, Z ±12 | 30.5–33.5 | Kalınlık 3 |
| M3_Delikler | kes | 2 daire | Ø3.4 | (±16, 0) | −1…34.5 | Ayak ve plaka boyunca |
| M3_Bas_Havsasi | kes | 2 daire | Ø6.0 | (±16, 0) | 30.3–34.5 (yTop − 3.2 … yTop + 1) | Etkin Y30.3–33.5 (3.2 mm), ayağa 0.2 mm girer |
| Pin_Yarigi | kes | dikdörtgen | X 21 × Z 3.5 | sketch (−10.5…10.5, 7.0…10.5) → X ±10.5, Z −10.5…−7.0 | 29.5–34.5 | 7 pin header için yarık, −Z tarafında; plaka kenarı Z −12'de, 1.5 mm kenar kalır |
| Hizalama_Deligi | kes | daire | Ø5 (R2.5) | (0, 0) | 29.5–34.5 | Kart merkezleme gözü (çip üstten görünsün diye) |
| AX | eksen | Ön ∩ Sağ | — | Y ekseni | — | — |

Sınır kutusu 42 × 33.5 × 24, hacim 4.4 cm³ (R2'de 3.8). M3×35 vida (V2): havşa tabanı Y30.3'ten ayak ucuna 30.3 mm, yanakta 4.7 mm kavrama; kılavuz delik 9 mm derin olduğundan 4.3 mm pay kalır.

**Baskı notu (öneri).** Ters basım (plaka üst yüzü tablada), destek yok. %100 dolgu (plan belirtmez).

#### 2.2.10 11_Ara_Pul (6 adet) ve 12_Taret_Pulu (1 adet)

**İşlev.** Ara pul: dilin her iki yüzü ile rulman iç bileziği arasına girer (pitch mafsalı başına 2, 3 mafsal = 6). İç bileziğe basar ki dil, yanağa değmeden serbest dönsün. Taret pulu: taban üst rulmanının iç bileziği ile taret altı (Y96–97) arasındaki 1 mm'lik boşluğu doldurur. İkisi de `Pul(ad, kalinlik)` işleviyle üretilir.

| Parça | Özellik adı | Şekil | Çap / boyut | Konum | Aralık (Y) |
|---|---|---|---|---|---|
| 11_Ara_Pul | Pul | daire | Ø11.5 | (0, 0) | 0–3.5 (AraPulT) |
| 11_Ara_Pul | Pul_Deligi | daire | Ø8.4 | (0, 0) | −1…4.5 (etkin 0–3.5) |
| 12_Taret_Pulu | Pul | daire | Ø11.5 | (0, 0) | 0–1.0 (TaretAltY − UstRulmanUstY = 97 − 96) |
| 12_Taret_Pulu | Pul_Deligi | daire | Ø8.4 | (0, 0) | −1…2.0 (etkin 0–1.0) |

Not: iki parçada da `AX` ekseni (Ön ∩ Sağ) vardır. Pul deliği Ø8.4, `Olcu.MilDelik` (8.3) sabitini değil sabit 8.4 değerini kullanır.

**Baskı notu (öneri).** 11_Ara_Pul 6 adet, 12_Taret_Pulu 1 adet düz basılır. İnce (1 mm) olduğundan dolgusuz %100 ve yazıcıdan çıkarken kırılmamasına dikkat. Pullar ve kaplinler için PETG de kullanılabilir (plan).

---

### 2.3 Toleranslar ve uyum tablosu

Tasarım değerleri koddan alınmıştır. "Karşı parça" sütunundaki nominal ölçüler standart parça adından (608ZZ 8×22×7, M8 cıvata/somun, M3 vida, M7 pot burcu, Ø3 pim) gelir. Gerçek uyum, yazıcının yatay boyut telafisine ve filamentin çekmesine bağlıdır ve **kuponla doğrulanmalıdır** (doğrulanmadı).

| Unsur | Parça (özellik) | Tasarım değeri (mm) | Karşı parça nominal (mm) | Fark (mm) | Beklenen uyum | Not |
|---|---|---|---|---|---|---|
| Rulman yuvası | 01, 02, 03, 04 (Ust/Alt_Rulman_Yuvasi, Rulman_Yuvasi_A/B) | Ø22.2 | 608ZZ dış Ø22 | +0.20 | Hafif pres (amaç) | Kod yorumu: "22 + baskı toleransı". PLA'da delikler tipik olarak küçük çıkar, bu yüzden amaç hafif pres geçme. Fazla gevşekse ince katman, fazla sıkıysa yuva çapı artırılır |
| Rulman yuva derinliği | aynı | 7.0 | 608ZZ genişlik 7 | 0 | Boşluksuz oturma | Sabit; rulman, Ø14 dudağa dayanır |
| M8 cıvata deliği (uzuv) | 03, 04, 05 (Mil_Deligi) | Ø8.3 | M8 Ø8 | +0.30 | Boşluklu | Dil göbeği cıvatayla dönmez; bilezik serbest |
| M8 saplama deliği (kolon) | 02 (Civata_Deligi) | Ø8.5 | M8 Ø8 (saplama) | +0.50 | Boşluklu | Taşıyıcı değil, geçiş deliği |
| Dudak deliği | 01, 02, 03, 04 | Ø14 | 608 iç bilezik dış Ø (katalog değeri, doğrulanmadı) | — | Bilezik serbest | Amaç: iç bilezik yanağa sürtmeden dönsün |
| Burç/pul deliği | 06, 11, 12 | Ø8.4 | M8 Ø8 | +0.40 | Boşluklu | Sabit 8.4 (Olcu.MilDelik 8.3 değil) |
| Mıknatıs tutucu mil deliği | 09 (Mil_Deligi) | Ø8.2 × 12 | M8 mil dış ucu Ø8 | +0.20 | Hafif boşluklu, M3 set vidası ile sabitlenir | R3: altıgen lokma kaldırıldı |
| Taret somun yuvası | 02 (Somun_Yuvasi_Yandan) | 13.3 × 8.3 | M8 nyloc AF 13, h 8 | +0.30 / +0.30 | Boşluklu | Somun yandan sürülür; ters dönmez |
| Kapalı kablo tüneli (R5) | 01, 02, 03, 04, 05 | gövde 9 × 9, yanak 9 × 7, geçiş bacası 9 × 10; taban arka portu 9 × 12 | Dupont başlık (2.5 × 2.5 × 14), silikon kablo / zil teli | — | Kablolar parçalar birleştirilmeden önce tünelden itilerek geçirilir | 9 × 10 kesitte 14 mm'lik başlık 90° köşeyi döner (en uzun ~27 mm); tavanlar 9 mm köprü |
| Pot burç deliği | 08 (Pot_Burc_Deligi) | Ø7.4 | M7×0.75 pot burcu (6.2–6.5 mm) | +0.40 | Boşluklu | Pot somunu plaka altında, 3.5 mm'lik aralıkta kalır |
| Pot tırnak deliği | 08 (Pot_Tirnak_Deligi) | Ø3.2, merkezden 7.8 | Pot anti-rotasyon tırnağı (datasheet panel deliği Ø3) | +0.20 | Boşluklu | Tırnak ölçüsü datasheet çiziminden; kumpasla doğrulanmalı |
| M3 kılavuz | 01, 02, 03, 04 (Sensor_*_Vidalari) | Ø2.6 | M3 vida (nominal Ø3, çekirdek ≈ 2.5) | −0.40 (dişli) | Plastiğe diş açar | 9 mm derinlik; V1 M3×45'te 5.6, V2 M3×35'te 4.7 mm kavrama |
| M3 geçiş | 08, 10 (M3_Delikler) | Ø3.4 | M3 Ø3 | +0.40 | Boşluklu | |
| M3 başı havşası | 08, 10 (M3_Bas_Havsasi) | Ø6.0 × 3.2 | M3 imbus başı Ø5.5 (DIN 912, standart değer) | +0.50 | Boşluklu | |
| Pim deliği | 05 (Uc_Pim_Deligi) | Ø3.1 | Ø3 çelik pim | +0.10 | Kaymalı, yapıştırıcıyla (Y2) sabitlenir | Pim ucu X = 90 |
| Mıknatıs cebi | 09 (Miknatis_Cebi) | Ø6.15 × 2.5 | Ø6×2.5 NdFeB | +0.15 | Hafif boşluklu, yapıştırılır | |
| Buton deliği | 05 (Buton_Deligi) | Ø7.2 | Ø7 mini buton | +0.20 | Boşluklu | Altında Ø12 cep, derinlik 21.5 (üst panel 2.5 mm) |
| Set vidası deliği | 09 (Mil_Set_Vidasi) | Ø2.6 | M3 set vidası (V3 M3×5; V4 R3'te kaldırıldı) | −0.40 | Diş açar | Yalnız AS5600 varyantı |
| Dil–yanak boşluğu | 02, 03, 04 | 0.5 (her yan) | — | — | Serbest dönüş | Dil 16, iç aralık 17 |
| Yaw pim–kanal (Y 96–103) | 01 pim Ø6, 02 kanal 7 | 7 − 6 = 1 (yan başına 0.5) | — | — | Serbest | Açısal durdurucu |
| Masa delikleri | 01 | Ø4.5 | M4 vida Ø4 | +0.50 | Boşluklu | |

**Test kuponu önerisi (öneri; değerler kodda yok).** İlk gerçek baskıdan önce, 7 mm yükseklikte kısa bir kupon basılır (yaklaşık 2–3 dakika):

* **Yuva kuponu:** 40 × 14 × 7 plaka içinde dört delik: Ø22.0, Ø22.1, Ø22.2, Ø22.3. 608ZZ rulman elle bastırılır, "hafif pres" geçme sağlayan çap seçilir.
* **Mil/cıvata kuponu:** 40 × 14 × 7 plaka içinde delikler: Ø8.1, Ø8.2 (mıknatıs tutucu mil deliği), Ø8.3, Ø8.5 (M8 cıvata geçişi), Ø3.0, Ø3.1 (pim). Ölçü, yazıcının küçük deliklerdeki büzülmesini gösterir.
* **Kapalı kablo tüneli kuponu (R5):** 20 mm uzunlukta 9 × 9 ve 9 × 7 kesitli kısa köprü kuponu. 9 mm tavan köprüsünün sarkmadan basıldığı ve Dupont başlığın (2.5 × 2.5 × 14) tünelden rahat geçtiği denenir.
* **M3 kılavuz kuponu:** 10 mm kalınlıkta Ø2.5, Ø2.6, Ø2.7 delikler, 9 mm derinliğe M3 vida sürülür.

Kupon sonuçlarına göre gerekirse `Olcu.RulmanD`, `MilDelik` ve ilgili sabitler değiştirilip üreteç yeniden çalıştırılır (`build.ps1`).

---

### 2.4 Baskı ayarları ve filament

**Malzeme.** PLA veya PLA+ önerilir. Gerekçe: yüksek rijitlik (E ≈ 3.5 GPa, plan), kolay baskı, düşük çekme (büyük tabanda warping riski düşük), yoğunluk 1.24 g/cm³. Kollar yük taşımadığı için (motorsuz, pasif kol) ısıl dayanım kritik değildir. Pullar için PETG de kullanılabilir (darbe dayanımı, plan).

**Ayarlar (plan belgesi).** Nozul 0.4 mm. Katman 0.2 mm (kolon omuz yuvaları için 0.12–0.16 mm). Genel PLA sıcaklıkları (tipik, filament üreticisinin değerine uyulmalı): nozul 200–215 °C, tabla 55–60 °C (genel öneri, kodda/planda yok).

| Parça grubu | Parçalar | Nozul / katman | Duvar | Dolgu | Not |
|---|---|---|---|---|---|
| A: Taban ve kolon | 01, 02 | 0.4 / 0.2 (kolon yuvaları 0.12–0.16) | 4 | %20–25 gyroid | Büyük taban için brim (öneri); kolonda 0.16 mm tahmini süre hesabına alındı |
| B: Uzuvlar | 03, 04, 05 | 0.4 / 0.2 | 5 | %35–40 gyroid | Rulman yuvaları dairesel çıksın diye Z yukarı basım, −Z yüzü tablada; tünel tavanları 9 mm köprü ile desteksiz basılır (öneri) |
| C: Tutucu, burç, pullar | 06, 09, 11, 12 | 0.4 / 0.2 | — | %100 | Plan: %100 dolgu. Pullar PETG de olabilir (07 R3'te kaldırıldı) |
| D: Braketler | 08, 10 | 0.4 / 0.2 | 5 (öneri) | %100 (öneri) | Plan dolgu belirtmez; vida bağlantısı taşıdığı için %100 önerildi |

Üst/alt katman sayısı: 5 (0.2 mm × 5 = 1.0 mm, kütle modelinde kullanıldı; öneri).

**Parça başına tahmini kütle, filament ve süre (tahmini).** Hesap yöntemi 2.1'de verilmiştir. Süre modeli: tahmini hacimsel akış 20 × katman kalınlığı (mm³/s) → 0.2 mm için 4 mm³/s, 0.16 mm için 3.2 mm³/s (orta sınıf yazıcıda ortalama hız ve ivme kayıpları dahil), üzerine %10 ek (ısınma, taşıma, geri çekme). Dilimleyici çıktısından sapma beklenir.

| No | Parça | Adet | A (cm²) | A_yatay (cm²) | V_kabuk (cm³) | Dolgu | Kütle / adet (g) | Süre / adet (h) |
|---|---|---|---|---|---|---|---|---|
| 01 | Taban | 1 | 600.8 (R2) | 292.6 (R2) | 84.7 (R2) | %20–25 | ~147.7–158.4 | ~9.1–9.8 |
| 02 | Govde_Kolon | 1 | 383.3 (R2) | 110.0 (R2) | 60.2 (R2) | %20–25 | ~108.2–116.6 | ~8.3–9.0 |
| 03 | Kol1 | 1 | 251.6 (R2) | 135.0 (R2) | 39.7 (R2) | %35–40 | ~72.3–75.6 | ~4.5–4.7 |
| 04 | Kol2 | 1 | 235.6 (R2) | 125.4 (R2) | 37.3 (R2) | %35–40 | ~67.3–70.4 | ~4.2–4.3 |
| 05 | Uc_Efektor | 1 | 90.3 (R2) | 42.3 (R2) | 15.0 (R2) | %35–40 | ~25.1–26.0 | ~1.6 |
| 06 | Mil_Burcu | 1 | 14.7 | 1.0 | 1.1 (tam dolu) | %100 | 1.4 | 0.1 |
| 07 | — | — | — | — | — | — | 07 kaldırıldı (R3): pot kaplini hazır alınır, bkz. Bölüm 3 K1 | — |
| 08 | Pot_Braket | 4 | (R3 sonrası yeniden hesaplanmadı) | (R3 sonrası yeniden hesaplanmadı) | 5.0 (tam dolu varsayımı) | %100 | ~6.2 | ~0.4 |
| 09 | Miknatis_Tutucu | 4 | (R3 sonrası yeniden hesaplanmadı) | (R3 sonrası yeniden hesaplanmadı) | 3.2 (tam dolu varsayımı) | %100 | ~4.0 | ~0.25 |
| 10 | AS5600_Braket | 4 | (R3 sonrası yeniden hesaplanmadı) | (R3 sonrası yeniden hesaplanmadı) | 4.4 (tam dolu varsayımı) | %100 | ~5.5 | ~0.35 |
| 11 | Ara_Pul | 6 | 3.2 | 1.0 | 0.2 (tam dolu) | %100 | 0.2 | 0.02 |
| 12 | Taret_Pulu | 1 | 1.6 | 1.0 | 0.05 (tam dolu) | %100 | 0.06 | 0.01 |

**R3/R5 notu:** 01–05 için A, A_yatay ve V_kabuk R2 STL değerleridir (R3 ve R5 sonrası yeniden hesaplanmadı). Yukarıdaki kütle ve süre tablosu R3 hacimleriyle (256.8, 195.5, 92.9, 85.9, 29.9 cm³) hesaplanan yaklaşık değerleri korur; R5 SolidWorks hacimleri (257.9, 192.0, 86.2, 80.2, 29.2 cm³) 2.1 tablolarına işlenmiştir, kütle/süre R5 için yeniden hesaplanmamıştır (±%15–20 sapma payı geçerlidir). 08–10 braket ve tutucuları tam dolu kabul edilmiştir (kütle = hacim × 1.24; süre = kütle × 0.0616 h/g, bu bölümün süre modeliyle). Aşağıdaki A ve A_yatay açıklaması R2 STL değerleri içindir: A ve A_yatay değerleri `cad/stl/*.STL` dosyalarından hesaplanmıştır. A_yatay, Y (parça 01, 02, 06–12) veya Z (parça 03, 04, 05) ekseni baskı yönü alınarak, normali bu eksenle 0.95'ten fazla hizalanan yüzlerin toplam alanıdır. Küçük parçalarda "tam dolu" kabuğun hacmi aştığı, yani parçanın tamamen duvar ve kabuktan oluştuğu anlamına gelir.

**Toplam filament (tahmini).** 1.75 mm filament kesit alanı π·0.875² = 2.405 mm². 1 m filament = 2.405 × 1000 mm³ = 2.405 cm³ → 2.98 g (PLA 1.24). Dolayısıyla uzunluk (m) = kütle (g) / 2.98.

| Montaj | İçerik | Kütle (g) (tahmini) | Filament uzunluğu (m) (tahmini) | Süre (h) (tahmini) |
|---|---|---|---|---|
| Ortak parçalar | 01–06, 11 (6 adet), 12 | ~423–450 | ~142–151 | ~27.8–29.6 |
| Pot ek parçaları | 4 × 08 (07 kaldırıldı) | ~25 | ~8 | ~1.5 |
| AS5600 ek parçaları | 4 × 09 + 4 × 10 | ~38 | ~13 | ~2.4 |
| **Pot varyantı toplam** | ortak + pot | **~448–475** | **~150–159** | **~29.3–31.1** |
| **AS5600 varyantı toplam** | ortak + AS5600 | **~461–488** | **~155–164** | **~30.2–32.0** |

(R3 sonrası STL'den yeniden hesaplanmadı; hacimlerden, PLA yoğunluğu 1.24 g/cm³ ile yaklaşık değerlerdir.)

Başvuru için: tüm parçalar tam dolu basılsaydı ortak parçalar yaklaşık 823 g olurdu (Σ hacim × 1.24). Gerçek tüketim, destek malzemesi (Taban, Kol1, Kol2), brim ve ilk katman fireleri nedeniyle %5–15 daha yüksek olabilir (tahmini). Süreler yalnızca basım süresidir, destek temizliği hariçtir. Küçük parçalar (pul, burç) tablaya birlikte dizilerek tek seferde basılabilir.

**Tabla sığma kontrolü (220 × 220 × 250).** Baskı yönüne göre ayak izi ve yükseklik:

| Parça | Baskı yönünde ayak izi (mm) | Yükseklik (mm) | Sığar mı |
|---|---|---|---|
| 01 Taban (Y yukarı) | 139.6 × 140.0 | 102.0 | Evet (flanş Ø140 < 220) |
| 02 Govde_Kolon (Y yukarı) | 80 × 80 | 123 | Evet (< 250) |
| 03 Kol1 (Z yukarı) | 196 × 40 | 37 | Evet (196 < 220, 24 mm pay) |
| 04 Kol2 (Z yukarı) | 176 × 40 | 37 | Evet |
| 05 Uc_Efektor (Z yukarı) | 96.5 × 32 | 16 | Evet |
| 06–12 (en büyüğü 08, 42 × 24 × 42.6) | ≤ Ø18 veya 42 × 24 | ≤ 42.6 | Evet |

Ayrıca 03 (196 mm) 220 mm kenarın içinde kalır, ancak brim ve ilk katman taşma kontrolü için 10 mm pay önerilir; tablanın yazıcı bazlı kullanılabilir alanı dilimleyicide doğrulanmalıdır (doğrulanmadı).

---

### 2.5 Dosya adları

Tüm parçaların SolidWorks, STL ve STEP dosyaları proje kökü altındaki aşağıdaki klasörlerdedir (`Kaydet()` işlevi, `cad/uretec/RobotKolUretec.cs`). STL dosyaları SolidWorks'te mm birimi, "Fine" kalite ve "pozitife çevirme kapalı" ayarıyla alınmıştır, yani STL koordinatları parça koordinatlarıdır (Y yukarı). Dilimleyicide baskı yönüne göre döndürülmelidir (bkz. 2.1).

| No | SLDPRT (`cad\parcalar\`) | STL (`cad\stl\`) | STEP (`cad\step\`) |
|---|---|---|---|
| 01 | `01_Taban.SLDPRT` | `01_Taban.STL` | `01_Taban.STEP` |
| 02 | `02_Govde_Kolon.SLDPRT` | `02_Govde_Kolon.STL` | `02_Govde_Kolon.STEP` |
| 03 | `03_Kol1_Omuz_Dirsek.SLDPRT` | `03_Kol1_Omuz_Dirsek.STL` | `03_Kol1_Omuz_Dirsek.STEP` |
| 04 | `04_Kol2_Dirsek_Bilek.SLDPRT` | `04_Kol2_Dirsek_Bilek.STL` | `04_Kol2_Dirsek_Bilek.STEP` |
| 05 | `05_Uc_Efektor.SLDPRT` | `05_Uc_Efektor.STL` | `05_Uc_Efektor.STEP` |
| 06 | `06_Mil_Burcu.SLDPRT` | `06_Mil_Burcu.STL` | `06_Mil_Burcu.STEP` |
| 07 | 07 kaldırıldı (R3): pot kaplini hazır alınır, bkz. Bölüm 3 K1. Eski dosyalar `cad/arsiv/` klasöründe | — | — |
| 08 | `08_Pot_Braket.SLDPRT` | `08_Pot_Braket.STL` | `08_Pot_Braket.STEP` |
| 09 | `09_Miknatis_Tutucu.SLDPRT` | `09_Miknatis_Tutucu.STL` | `09_Miknatis_Tutucu.STEP` |
| 10 | `10_AS5600_Braket.SLDPRT` | `10_AS5600_Braket.STL` | `10_AS5600_Braket.STEP` |
| 11 | `11_Ara_Pul.SLDPRT` | `11_Ara_Pul.STL` | `11_Ara_Pul.STEP` |
| 12 | `12_Taret_Pulu.SLDPRT` | `12_Taret_Pulu.STL` | `12_Taret_Pulu.STEP` |

Montaj dosyaları (`cad\montaj\00_Robot_Kol_Montaj_Pot.SLDASM`, `cad\montaj\00_Robot_Kol_Montaj_AS5600.SLDASM`) baskı parçası değildir. `STD_*` ön ekli parçalar (rulman, cıvata, saplama, somun, hazır kaplin `STD_Kaplin_D19L25_6x8`, pot, AS5600 modülü, uç pimi) yalnızca montaj görselleştirme/girişim kontrolü içindir ve basılmaz (`Kaydet(PRT, null)`: STL/STEP üretilmez).

---

### Notlar / tutarsızlıklar

Plan/istek ile kod arasındaki farklar ve kod içindeki dikkat çeken noktalar (kodu esas alınmıştır, değerler sessizce değiştirilmemiştir):

1. **Yaw yay kanalı yarıçapları.** İstekte "r 25.5–33.5", kodda iç r = 29.5 − 3 − 0.5 = **26.0**, dış r = 29.5 + 3 + 0.5 = **33.0**. Açı ±(140 + asin(3/29.5)) = ±145.836° ("±(140 + 5.8)°" ile uyumlu). Y aralığı R3'te 96–103 (R2'de 88–95), tasarımla uyumlu. Rapor kod değerini (26.0–33.0) kullanır.
2. **Uç efektör pim deliği.** Plan "X 58…81.3", kod `Ek(L − 32, kesik + 1)` = X **58…81.469** (kesik = 80.469). Koni ucu X = 80.469 (planın sınır kutusunda 80.5, STL 80.47). Kodun yorum satırındaki "~80.3" değeri hesapla (80.469) uyuşmaz.
3. **Masa delikleri açısı.** Plan "R58'de 45° aralıklarla". Kod 4 deliği (±41.01, ±41.01) konumlarına yerleştirir: R58 çemberi üzerinde **45°, 135°, 225°, 315°** açılarında, yani 90° aralıkla (45° ofsetli). "45° aralık" ifadesi 8 delik çağrıştırır, 4 delik vardır.
4. **Sensör M3 delikleri (Taban).** Kodda Y 59–69 (`BoslukH − 1 … BoslukH + 9`), ancak Y60 altı sensör boşluğudur. Etkin derinlik **Y60–69 = 9 mm** (plandaki "9 mm derinlik" ile uyumlu).
5. **Delik çapı 8.4 / 8.3 / 8.5 karışımı.** `Olcu.MilDelik = 8.3` yalnızca Kol1, Kol2, Uç efektör dil göbeği deliğinde kullanılır. Burç ve pullarda (06, 11, 12) 8.4, kolon saplama deliğinde 8.5, mıknatıs tutucu mil deliğinde 8.2 sabit yazılıdır. Plan 06 için "delik Ø8.4" yazar (uyumlu).
6. **Havşa derinliği.** Braketlerde `M3_Bas_Havsasi` Ø6.0, derinlik 3.2 (yTop − 3.2), plaka kalınlığı 3.0: havşa 0.2 mm ayağa girer (ayak Ø7, havşa Ø6 → 0.5 mm yan duvar). İstenen "havşa 3.2" ile uyumlu, ancak ayak üst yüzünü hafifçe oyar.
7. **Tırnak deliği konumu (R2).** Eski 2.8 × 2.6 dikdörtgen (merkez ~7.9, −Z tarafı) kaldırıldı. Kodda `PotTirnakR = 7.8`, `PotTirnakD = 3.2`: Ø3.2 yuvarlak delik, merkezden 7.8 mm, **+X tarafında** (braket ayağı doğrultusu); böylece pot bacakları ±Z yönüne bakar. AS5600 braketindeki pin yarığı −Z tarafında kalır (Z −10.5…−7.0).
8. **Baskı yönü ve destek (plan ile kod yorumu).** Plan baskı yönü/destek belirtmez. `Dil()` içindeki kod yorumu "kollar yan yatırılarak desteksiz basılabilir" der. Geometri çözümlemesi (bu raporun önerisi) Z yukarı basımda Kol1/Kol2 için iki destek ihtiyacı gösterir: (a) dil göbeği ve gövde plakasının alt yüzü (Z = −8), alttaki yanağın dış yüzünden (Z = −18.5) 10.5 mm yukarıda kalır; (b) üst yanağın alt yüzü (Z = +8.5) çatal aralığı üzerinde, X = L − 24…L + 20 aralığında asılıdır. Y yukarı alternatifinde de gövde alt yüzü (Y = −12) destek ister. Dolayısıyla "desteksiz" iddiası bu geometri için doğrulanmadı. Taban için Ø52 boşluk tavanı (Y60) en fazla ≈47 mm köprü gerektirir. Önerilen yönler ve destekler bu raporun önerisidir, dilimleyicide doğrulanmalıdır.
9. **Katman kalınlığı.** Planda 0.12–0.16 mm yalnızca "kolon omuz yuvaları" için anılır. Kol1 ve Kol2'nin çatal yuvaları (Ø22.2, aynı 608ZZ) de aynı hassasiyeti gerektirir. Rapor planı izleyerek uzuvlar için 0.2 mm bırakmıştır. Yuvalar yatay ise Z yukarı basımda dairesel çıkar, bu nedenle 0.2 mm yeterli olabilir. Kolonda ise Y yukarı basımda yuvalar yataydır (0.12–0.16 mm gerekçesi).
10. **Braket dolgu oranı.** Plan, kaplin/tutucu/burç/pullar için %100, uzuvlar için %35–40 yazar. 08 ve 10 braketleri için değer vermez. Rapor %100 önermiştir (öneri).
11. **Hacim farkı.** SolidWorks hacmi STL hacminden %0.1–0.3 yüksektir (tesselasyon). Plan değerleri korunmuştur. Taban X sınırı planda −69.6…70, STL −69.65…69.90 (tesselasyon).
12. **Çatal gövde taşması.** `Kol_Govde` uzunluğu L − 24 + 1 olduğundan boyunduruk ön yüzünden (X = L − 24) 1 mm çatal aralığına taşar (Z ±8, Y ±12). Boyunduruk genişliği 17.02 (iç aralığın 17 mm'sine 0.01 mm bindirme için), bu da boyunduruğun yanaklarla birleşmesini sağlar.
13. **Altıgen lokma (R3'te kaldırıldı).** R2'deki 07_Pot_Kaplin ve 09_Miknatis_Tutucu altıgen lokması (AF 13.1) ve `Lokma_Set_Vidasi` kaldırıldı. 09'da yerine Ø8.2×12 mil deliği ve Y = 6'da radyal M3 `Mil_Set_Vidasi` geldi.
14. **Kilit dosyaları.** `cad\parcalar` içinde `~$01_Taban.SLDPRT` ... `~$09_Miknatis_Tutucu.SLDPRT` SolidWorks kilit dosyaları vardır (parçalar SolidWorks'te açık veya düzgün kapatılmamış). Dosya listesi (2.5) bunları dışlar.
15. **Tahmini değerler.** Kütle, filament uzunluğu ve süre değerleri bir hesap modelinden gelir (2.1 ve 2.4), dilimleyici çıktısı değildir. Baskı sıcaklıkları genel PLA değerleridir. Kupon ölçüleri öneridir. Plan belgesinde bunların karşılığı yoktur.
16. **R2 revizyonu (2026-11-29):** piyasa araştırmasına göre güncellendi, bkz. docs/revizyonlar/REVIZYON_R2.md. R2'de pot braketi tırnak deliği ve plaka altı değişti.
17. **R3 revizyonu (2026-11-29):** bkz. `docs/revizyonlar/REVIZYON_R3.md`. Taban 8 mm yükseldi (Y değerleri A4'e göre), 07_Pot_Kaplin kaldırıldı (hazır kaplin K1, bkz. Bölüm 3), 08, 09, 10 yeni ölçülere geçti, 01–05'e açık kablo kanalları eklendi (R3 açık oyukları **R5'te kaldırılıp kapalı tünellerle değiştirilmiştir**, bkz. madde 18). A, A_yatay, V_kabuk, STL hacim ve sınır kutuları R3 sonrası yeniden hesaplanmamıştır (R2 değerleri "(R2)" veya "hesaplanmadı" ile işaretlidir). Kütle, filament ve süre toplamları R3 hacimlerinden, PLA 1.24 g/cm³ ile yaklaşık olarak hesaplanmıştır ("~"). `cad/stl` içeriği dilimleyicide yeniden doğrulanmalıdır.
18. **R5 revizyonu (2026-12-02):** bkz. `docs/revizyonlar/REVIZYON_R5.md`. R3'teki açık kablo oyukları kaldırılarak 01–05 parçalarına kapalı kablo tünelleri (gövde 9 × 9, yanak 9 × 7, geçiş bacası 9 × 10; tabanda 9 × 12 arka port) eklendi; SolidWorks hacimleri güncellendi (01: 257.9, 02: 192.0, 03: 86.2, 04: 80.2, 05: 29.2 cm³). Kollar −Z yüzü tablada basılır, tünel tavanları 9 mm köprü ile desteksiz basılır. Kütle/süre ve STL çapraz kontrolü R5 için yeniden hesaplanmadı.

## 3. Standart Mekanik Parçalar, Bağlantı Elemanları ve Montaj

Bu bölümde kolda kullanılan standart (satın alınan) parçalar, her mafsalın sıkma yığını (stack-up), hangi parçanın hangi uzuvla döndüğü, montaj sırası, kablo yönlendirme ve bakım anlatılır. Bölüm R3 revizyonuna (bkz. `docs/revizyonlar/REVIZYON_R3.md`, `docs/piyasa/04_kaplin.md`) ve R5 revizyonuna (bkz. `docs/revizyonlar/REVIZYON_R5.md`, kapalı kablo tünelleri) göre güncellenmiştir. Tüm ölçüler mm, açılar derecedir. Pitch mafsallarında eksen z, taban (yaw) mafsalında eksen Y yönündedir (CAD'de Y yukarı). Konumlar `cad/uretec/RobotKolUretec.cs` içindeki `Olcu` sabitlerinden ve `PitchDonanim()` / `Montaj()` fonksiyonlarından hesaplanmıştır. Standart parça ölçüleri genel bilgiye dayanır; emin olunmayanlar "(doğrulanmadı)" ile işaretlidir.

Kullanılan kod sabitleri: yanak dış yüzü `YanakDis` = 18.5, yanak iç yüzü `YanakIc` = 8.5, rulman iç yüzü `DudakDis` = 11.5, dil genişliği `Dil` = 16, ara pul `AraPulT` = 3.5, pul `PulKal` = 1.6, nyloc yüksekliği `NylocH` = 8, rulman `RulmanB` = 7, kaplin boyu `KaplinL` = 25, kaplin–somun boşluğu `KaplinBosluk` = 0.5, kaplin altı `KaplinAlt` = 10.1 (yüzeyden), pot braketi plaka altı `PotBraketPlakaAlt` = 39.6, mil taşması `MilTasma` = 11.3.

### 3.1 Standart parçalar tablosu

| Kod | Tanım | Standart | Metrik ölçüler | Sınıf | Adet | Kullanım yeri |
|---|---|---|---|---|---|---|
| R1 | 608ZZ rulman | DIN 625 / ISO 15 | d = 8, D = 22, B = 7; çift metal kapaklı; iç bilezik omuz Ø ≥ 10 (NTN verisi); dinamik yük ~3.3 kN (doğrulanmadı) | — | 8 | Her eksende 2 (taban, omuz, dirsek, bilek) |
| K1 | Hazır esnek (helisel) kaplin, alüminyum, M3 set vidalı | — (Motorobit "Esnek Kaplin 6.35x8mm"; yedek: Direnc.net 6.3×8) | D = 19, L = 25; delikler 6.35 (pot tarafı) ve Ø8 (mil tarafı), her biri 12.5 derinlikte; her yarıda M3 set vidası, uçtan 3.5 mm içeride (set vidası ölçüsü ve konumu doğrulanmadı); fiyat ≈58.80 TL + KDV/adet | Alüminyum | 4 (yalnız pot varyantı) | Pot mili ile M8 mil ucunu birleştirir (3 pitch mafsalı + taban) |
| C1 | M8×60 altıgen başlı cıvata, **tam dişli** | DIN 933 / ISO 4017 | Hatve 1.25; anahtar ağzı 13; baş yüksekliği 5.3 | 8.8 | 3 | Omuz, dirsek, bilek mili |
| C2 | M8 saplama (tij), 75 mm kesilir (M8×75 saplama da olur) | DIN 975 | Hatve 1.25; boy 75; çapak alınır | — (doğrulanmadı) | 1 | Taban (yaw) mili |
| S1 | M8 nyloc (fiberli) somun | DIN 985 / ISO 10511 | Hatve 1.25; anahtar ağzı 13; yükseklik h = 8 | Sınıf 8 (doğrulanmadı) | 5 | 3 pitch mafsalı + taban 2 (üst somun tarette yan yuva 13.3×8.3; alt somun alt rulmanın altında) |
| P1 | M8 pul | DIN 125-A M8 (DIN 433 Türkiye'de bulunamadı) | 8.4 × 16 × 1.6 | Çelik (A2 de olur) | 7 | Pitch mafsallarında 2'şer (6) + tabanda alt somunun altında (1) |
| V1 | M3×45 imbus (silindir başlı) vida | DIN 912 / ISO 4762 | Baş Ø5.5 × 3; alyen 2.5; braket 42.6 mm olduğu için vida kılavuz deliğinde 5.6 mm tutar | 8.8 veya A2-70 (doğrulanmadı) | 8 | Pot braketi → yanak / taban tavanı (4 braket × 2) |
| V2 | M3×35 imbus vida | DIN 912 | Baş Ø5.5 × 3; alyen 2.5; 4.7 mm tutma | 8.8 veya A2-70 (doğrulanmadı) | 8 | AS5600 braketi (yalnız AS5600 varyantı; V1 yerine) |
| V3 | M3 set vidası (çukur uçlu), yalnız AS5600 varyantında | DIN 916 / ISO 4029 | Alyen 1.5; mıknatıs tutucuda (09) alttan 6 mm'de radyal, mil dişine basar | 45H (doğrulanmadı) | 4 (yalnız AS5600) | Mıknatıs tutucunun mil set vidası. Pot varyantında gerekmez (K1 kendi vidalarıyla gelir). V4 (M3×8) kaldırıldı |
| V5 | Masa bağlantı vidası: 4×20 sunta vidası (kendinden kılavuzlu) + M4 pul (DIN 125, Ø9). Masa metal ya da plakaysa M4×20 cıvata + somun | — | Taban flanşı 4 × Ø4.5, R58 çemberinde | — | 4 | Tabanı masaya bağlama (zorunlu) |
| D1 | Ø3 paslanmaz veya gümüş çelik çubuktan 30 mm kesilen pim (alternatif: Ø3 matkap ucunun sapı) | — (DIN 6325 3×30 Türkiye'de bulunamadı) | Ø3 × 30; delik Ø3.1; ucu bilek ekseninden 90 mm | — | 1 | Uç efektör ölçüm ucu |
| O1 | M3 ısıl gömme somun (opsiyonel; M3×5.7, pirinç) | — | Yanaktaki Ø2.6 delik dişi bozulursa Ø4.0'a büyütülüp somun ısıtılarak basılır | — | 0–16 | Yanak M3 dişlerinin tekrar sökülüp takılmaya dayanıklılığı için |
| Y1 | Orta mukavemetli diş kilitleyici (ör. Loctite 243) | — | — | — | az | Tabandaki iki somuna (üst ve alt) da sürülür |
| Y2 | İki bileşenli epoksi veya CA yapıştırıcı | — | — | — | az | Uç pimi, mıknatıslar, AS5600 kartı |
| Y3 | Küçük kablo bağı 2.5×100 | — | 2.5 × 100 | — | ~10 | Servis halkalarını toplama |

Pot önerisi: WH148 L15 kaplinle çalışır (mil kapline 7.5 mm girer). Kaplinin set vidası teslimde uçtan 4.5 mm'den daha içeride ölçülürse WH148 L20 alınmalıdır (mil 12.5 mm girer).

Yığında yer alan baskı parçaları (adet için Bölüm 2): 06_Mil_Burcu (Ø11.5×22, delik Ø8.4, 1 adet), 11_Ara_Pul (Ø11.5×3.5, 6 adet), 12_Taret_Pulu (Ø11.5×1.0, 1 adet), 09_Miknatis_Tutucu (yalnız AS5600; Ø18 × 15.5), 08_Pot_Braket (42 × 42.6 × 24) veya 10_AS5600_Braket (42 × 33.5 × 24). 07_Pot_Kaplin (baskı) kaldırılmıştır; yerine hazır kaplin K1 kullanılır.

Notlar:
* M8 cıvata deliği baskı parçalarında Ø8.3 (`MilDelik`), ara pul ve burç deliği Ø8.4, taretteki cıvata deliği Ø8.5.
* DIN 931 (kısmi dişli) cıvatada M8×60'ın diş boyu b = 22 olur (doğrulanmadı) ve diş z = 17.9'da başlar; nyloc somun z = 20.1'de oturduğu için dişle somun arasında yalnız 2.2 mm pay kalır. Bu yüzden tam dişli DIN 933 seçilmiştir.
* Pullar CAD montajında modellenmemiştir; pul konumları aşağıdaki hesaplardan gelir.

### 3.2 Sıkma yığını (stack-up)

#### 3.2.1 Pitch mafsalı (omuz, dirsek, bilek) — z ekseni boyunca

Orijin dilin orta düzlemidir (z = 0). Çatal yanakları z = ±8.5…±18.5 arasındadır. Cıvata başı `−zo−w` = −20.1 konumundadır; somun +20.1'de başlar, kaplin 28.6'da başlar (yanak dış yüzünden 10.1 mm). Aşağıdaki yığın yanak dış yüzünden (z = 18.5) itibaren: pul 1.6, nyloc 8, boşluk 0.5, K1 25, boşluk 1, pot burcu (plaka altına 3.5 mm taşar), plaka alt yüzü 39.6 mm'de (R2'de 31.6 idi).

| Sıra | Parça | z başlangıç | z bitiş | Kalınlık | Hangi uzuvla döner |
|---|---|---|---|---|---|
| 1 | C1 cıvata başı (baş yüksekliği 5.3) | −25.4 | −20.1 | 5.3 | Dönen uzuv (dil) |
| 2 | P1 pul | −20.1 | −18.5 | 1.6 | Dönen |
| 3 | R1 rulman (−z yanak yuvasında) | −18.5 | −11.5 | 7 | İç bilezik dönen, dış bilezik çatalda sabit |
| 4 | 11_Ara_Pul | −11.5 | −8 | 3.5 | Dönen |
| 5 | Dil (uzuv gövdesi) | −8 | 8 | 16 | Dönen |
| 6 | 11_Ara_Pul | 8 | 11.5 | 3.5 | Dönen |
| 7 | R1 rulman (+z yanak yuvasında) | 11.5 | 18.5 | 7 | İç bilezik dönen, dış bilezik sabit |
| 8 | P1 pul | 18.5 | 20.1 | 1.6 | Dönen |
| 9 | S1 nyloc somun (h = 8) | 20.1 | 28.1 | 8 | Dönen |
| 10 | C1 cıvata ucu (tam diş; somundan 11.8 taşar) | — | 39.9 | — | Dönen |
| 11 | K1 kaplin (D19 × L25); Ø8 yuvası 28.6…41.1, Ø6.35 yuvası 41.1…53.6 | 28.6 | 53.6 | 25 | Dönen |
| 12 | Pot mili (WH148 L15, kaplinin Ø6.35 yuvasında) | 46.1 | 61.1 | 15 (kaplinde 7.5 mm kavrama: 46.1…53.6; L20 milde 12.5, mil ucu 41.1) | Dönen |
| 13 | M7×0.75 burç (pot, braket plakasından geçer) | 54.6 | 61.1 | 6.5 (burç ucu ile kaplin üstü arası 1 mm; plakanın altına 3.5 mm taşar) | Sabit |
| 14 | Pot braketi plakası | 58.1 | 61.1 | 3 | Sabit |
| 15 | Pot gövdesi (CAD modelinde Ø17 flanş, derinlik 9.2) | 61.1 | 70.3 | 9.2 | Sabit |

AS5600 varyantında 11–15 yerine: mıknatıs tutucu (09, Ø18 × 15.5) 28.6…44.1; mıknatıs Ø6 × 2.5 41.6…44.1; AS5600 çipi 45.9…47.4; kart 47.4…49.0; braket plakası 49.0…52.0. Mıknatıs–çip boşluğu 45.9 − 44.1 = 1.8 mm (datasheet aralığı 0.5–3 mm; R2'dekiyle aynı). Tutucunun alttan Ø8.2 × 12 mil deliği vardır; M8 mil ucu bu deliğe 11.3 mm girer. Mil set vidası (V3) alttan 6 mm'de, yani z = 34.6'dadır ve mil dişine basar.

Hesap kontrolleri:

* **Kenetleme boyu:** Baş altı (−20.1) ile somun yüzü (+20.1) arası 40.2 mm. Toplam: 1.6 + 7 + 3.5 + 16 + 3.5 + 7 + 1.6 = 40.2 (tutarlı).
* **Cıvata boyu ve uç konumu:** M8×60 cıvatanın baş altı z = −20.1, ucu z = +39.9'dadır. Somun 20.1…28.1 arasındadır ve cıvata ucu somundan 11.8 mm taşar. Kaplinin alt yüzü somun üstünden 0.5 mm yukarıdadır (28.6); cıvata ucu kaplinin Ø8 deliğine 39.9 − 28.6 = 11.3 mm girer. Ø8 yuvasının tabanı z = 41.1'dedir (uç ile pay 1.2 mm).
* **Diş türü:** DIN 931'de diş z = 17.9'da başlar ve somunun oturması için yalnız 2.2 mm pay kalır; DIN 933 tam dişlide bu sorun yoktur. Somun (20.1…28.1) tamamen dişli bölgededir.
* **Kaplin set vidaları:** Ø8 tarafındaki set vidası kaplin alt yüzünden 3.5 mm içeride, yani z = 32.1'dedir ve doğrudan cıvata dişinin üstüne basar. Pot tarafındaki vida kaplin üst yüzünden 3.5 mm içeride, z = 50.1'dedir.
* **Pot mili ve boşluk:** L15 milin ucu z = 46.1'dedir ve kapline 7.5 mm girer. 3.5 mm'deki M3 vidası milin ucundan 4 mm yukarıya, yani milin 2–5 mm aralığına basar. L20 mil kullanılırsa mil 12.5 mm girer ve tutma daha güvenli olur. Ø6.35 delik ile Ø6 mil arasında 0.35 mm boşluk vardır; set vidası mili delik duvarına bastırarak bu boşluğu kapatır, kaplin bu yüzden en fazla 0.175 mm eksen kaçıklığıyla çalışır. Esnek kaplin bu kaçıklığı tolere eder ve açı okumasına etkisi ihmal edilebilir düzeydedir. İstenirse mile tek kat bakır folyo ya da bant sarılarak boşluk kapatılabilir.
* **Pot yüksekliği:** Braket plaka altı 58.1, kaplin üstü 53.6: aralık 4.5 mm. Burç ucu (54.6) kaplin üstünden 1 mm uzaktadır; burç taşması (3.5 mm) + pot somunu bu aralığa sığar (somun ölçüsü doğrulanmadı).
* **M3 braket vidası (V1):** Başlık havşa derinliği 3.2 olduğundan baş altı z = 61.1 − 3.2 = 57.9; vida 45 mm uzunlukta ucu z = 12.9'a iner. Yanak dış yüzü 18.5 olduğundan kavrama 18.5 − 12.9 = 5.6 mm. Yanak iç yüzü 8.5 olduğundan vida dil aralığına girmez. Braket 42.6 mm olduğu için R2'deki M3×40 yetmez; M3×45 gerekir.
* **M3 braket vidası, AS5600 (V2):** Plaka üstü 52.0, baş altı 48.8, uç 13.8, kavrama 18.5 − 13.8 = 4.7 mm. Bu yüzden AS5600 braketi için M3×35 seçilmiştir.
* **Pul:** DIN 125-A M8 pul (8.4×16×1.6) yalnız iç bileziğe basmalıdır (iç bilezik omuz Ø ≥ 10; dış bilezik içi ~Ø19–20). Ø16 pul ZZ kapağına hafif taşar; 608 kapakları içeride olduğu için pratikte sorun olmaz (doğrulanmadı).
* **Ara pul:** Ø11.5; iç bilezik omuzu 10.5–11.5 aralığında olduğundan yalnız iç bileziğe basar, Ø14 dudak deliğinden temassız geçer. Dil z = ±8, yanak iç yüzü ±8.5: dil–yanak boşluğu 0.5 mm.
* **Ön yük tahmini (tahmini):** T = K·d·F, K ≈ 0.2 alınırsa 1–1.5 N·m için F ≈ 625–940 N. Ara pul halka alanı π/4·(11.5² − 8.4²) = 48.4 mm²; basınç ≈ 13–19 MPa. PLA'nın basma dayanımı yaklaşık 50–70 MPa (doğrulanmadı) olduğundan emniyetlidir, fakat 1.5 N·m üstü önerilmez.

#### 3.2.2 Taban (yaw) mafsalı — Y ekseni boyunca

Y = 0 taban alt yüzüdür; sensör boşluğu (Ø52, R26) Y = 0…60 arasındadır (R2'de 52 idi; taban 8 mm yükseltildi, böylece pot gövdesinin alt yüzü masadan 8.2 mm yukarıda kalır). Konumlar `Olcu` sabitlerinden (`AltRulmanY` = 60, `UstRulmanUstY` = 96, `TaretAltY` = 97, `SomunY0` = 102) ve `Montaj()` taban bölümünden gelir. Kaplin alt rulman yüzünden **aşağı** doğru uzanır: pul + alt somun + 0.5 mm boşluk, sonra kaplin (alt yüzü yüzeyden 35.1 mm uzakta).

Taban yükseklikleri: alt rulman 60…67, üst rulman 89…96, taret pulu 96…97, taret 97…116.5, taret somun yuvası 102…110.3, kolon cıvata cebi Ø8.5'in üst ucu 124.5. 01_Taban yüksekliği 102'dir.

| Sıra | Parça | Y başlangıç | Y bitiş | Kalınlık | Hangi uzuvla döner |
|---|---|---|---|---|---|
| 1 | Pot gövdesi (CAD: Ø17 flanş × 9.2) | 8.2 | 17.4 | 9.2 | Sabit (taban) |
| 2 | Pot braketi plakası | 17.4 | 20.4 | 3 | Sabit |
| 3 | M7×0.75 burç (plakadan geçer; plakanın üstüne 3.5 taşar) | 17.4 | 23.9 | 6.5 | Sabit |
| 4 | Pot mili (WH148 L15, kaplinin Ø6.35 yuvasında) | 17.4 | 32.4 | 15 (kaplinde 7.5 mm kavrama: Y 24.9…32.4; L20 milde 12.5) | Dönen (kolon) |
| 5 | K1 kaplin (D19 × L25) | 24.9 | 49.9 | 25 | Dönen |
| 6 | C2 saplama (kaplinin Ø8 yuvasına 11.3 girer) | 38.6 | 113.6 | 75 | Dönen |
| 7 | S1 alt nyloc somun | 50.4 | 58.4 | 8 | Dönen |
| 8 | P1 pul | 58.4 | 60 | 1.6 | Dönen |
| 9 | R1 alt rulman (tabanda yuva Y 60…67) | 60 | 67 | 7 | İç bilezik dönen, dış bilezik tabanda sabit |
| 10 | 06_Mil_Burcu | 67 | 89 | 22 | Dönen |
| 11 | R1 üst rulman (yuva Y 89…96) | 89 | 96 | 7 | İç bilezik dönen, dış bilezik sabit |
| 12 | 12_Taret_Pulu | 96 | 97 | 1 | Dönen |
| 13 | Taret (02_Govde_Kolon, taban üstünden 1 mm boşlukla) | 97 | 116.5 | 19.5 | Dönen |
| 14 | S1 üst nyloc somun (tarette yandan yuva 13.3×8.3) | 102 | 110 (yuva 110.3) | 8 | Dönen |
| 15 | C2 saplama ucu | — | 113.6 | — | Dönen |

Hesap kontrolleri:

* **Burç boyu:** (89 − 7) − (60 + 7) = 22 (kodla birebir).
* **Saplama:** Saplamanın alt ucu Y = 38.6, üst ucu Y = 113.6'dır (75 mm). Alt uç kaplinin Ø8 deliğine 49.9 − 38.6 = 11.3 mm girer. Üst uç, somunun üst yüzünden (Y = 110) 3.6 mm taşar; tarette Ø8.5 delik Y = 124.5'e kadar açıktır (pay 10.9 mm).
* **Neden saplama:** R2'deki M8×60 cıvatanın başı alt boşlukta kalıyordu; hazır kaplin altıgen başı tutamaz, yuvarlak bir mil ucu gerekir.
* **Kenetleme zinciri:** Alt somunun üst yüzü (Y = 58.4) ile üst somunun alt yüzü (Y = 102) arası 43.6 mm: pul (1.6) + rulman (7) + burç (22) + rulman (7) + taret pulu (1) + taret (5, Y 97…102) = 43.6 (tutarlı).
* **Diş kavraması:** Saplama tam dişlidir; hem alt somun (50.4…58.4) hem üst somun (102…110) tamamen dişli bölgededir. İki somuna da orta mukavemetli diş kilitleyici sürülür.
* **Kaplin:** Alt yüzü Y = 24.9, üst yüzü Y = 49.9; kaplin üstü alt somunun alt yüzünden (50.4) 0.5 mm aşağıdadır. Ø8 tarafı üstte, saplamayı tutar; Ø6.35 tarafı altta, pot milini tutar. Ø8 tarafı set vidası Y = 46.4'te, pot tarafı set vidası Y = 28.4'tedir.
* **Taban M3 vidası:** V1 (M3×45) taban tavanına (Y = 60) vidalanır. Baş altı Y = 60 − 39.4 = 20.6; uç Y = 65.6; kavrama 5.6 mm. Vidalar eksenden ±16 mm'de, alt rulman yuvasından (R11.1) 3.6 mm et payıyla geçer.
* **Pot gövdesi ve boşluk:** Pot Y = 8.2…17.4 aralığında, sensör boşluğunda asılı kalır; plaka köşe yarıçapı 24.2 < 26 (boşluk R26). Pot gövdesinin alt yüzü masadan 8.2 mm yukarıdadır.
* **Yaw dönüş sınırı:** Taban üstünde Ø6 durdurucu pim (R29.5), taret altında ±140° yay kanalı vardır; saplama/rulman yığınından bağımsızdır (Bölüm 1).

### 3.3 Hangi parça hangi uzuvla döner ve açı ölçümü

Her mafsal bir "sabit uzuv" ve bir "dönen uzuv" arasındadır. Taşıyıcı (sabit) uzuvda çatal (yanaklar + rulman yuvaları) bulunur, dönen uzuvda dil bulunur.

| Mafsal | Sabit (taşıyıcı) uzuv: çatal, rulman dış bileziği, braket, sensör gövdesi | Dönen uzuv: dil, cıvata / saplama, somunlar, pullar, ara pullar, rulman iç bileziği, kaplin / mıknatıs tutucu, sensör mili | Ölçülen açı |
|---|---|---|---|
| Taban (yaw) | Taban (01) | Kolon + taret (02) | θ1 |
| Omuz | Kolon çatalı (02) | Kol1 (03) | θ2 (dikey = 90°) |
| Dirsek | Kol1 çatalı (03) | Kol2 (04) | θ3 |
| Bilek | Kol2 çatalı (04) | Uç efektör (05) | θ4 |

Bu düzenin nedeni şudur: C1 cıvata / C2 saplama, nyloc somunlar, pullar ve ara pullar rulman iç bileziklerini ve dili tek parça halinde kenetler; dolayısıyla bütün bu grup dönen uzuvla birlikte döner. Rulman dış bilezikleri yanak yuvalarına preslendiği için sabittir. Hazır kaplin (K1, veya AS5600 varyantında mıknatıs tutucu) Ø8 tarafıyla cıvata (saplama) ucuna set vidalarıyla bağlandığından dönen uzuvun açısını bire bir izler. Sensör gövdesi braket ve 2 adet M3 vida ile yanağa (taban tavanına) bağlıdır, yani sabit uzuvla birliktedir. Potansiyometre milinin (veya mıknatısın) sensör gövdesine göre dönmesi iki uzuv arasındaki bağıl açıdır. Eksenel boşluk yoktur (kenetli yığın), dolayısıyla ölçülen açı yalnız kaplinin set vidası kayması, Ø6.35 delik–Ø6 mil boşluğu (0.35 mm) ve sensör hatasıyla sınırlıdır.

### 3.4 Adım adım montaj talimatı

Genel kural: Sıkma momenti yaklaşık 1–1.5 N·m (elle; PLA ezilmesin). Önce tüm kuru montajı yapın, ardından sıkın. **R5 kablo kuralı:** Kabloları parçaları birleştirmeden önce kapalı tünellerden geçirin (bkz. 3.4.1). Tabanı masaya bağlamadan önce yaw mafsalını ve alt boşluktaki kaplin set vidalarını kurun (alt boşluğa yalnız alttan erişilir).

| Adım | İş | Kullanılan parça kodları ve adetler | Sıkma / not |
|---|---|---|---|
| 0 | Hazırlık: baskı parçalarını kontrol edin, yuvaları temizleyin; Ø22.2 yuvaya test kuponu veya rulmanla deneme yapın. Teslimde kaplini kumpasla ölçün: D19 × L25, set vidasının uca uzaklığı, Ø8 tarafının M8 dişine geçişi (dar gelirse diş ucunu zımparayla hafifçe düzeltin) | R1 (deneme), K1 (ölçüm) | Rulman hafif presle girmeli. Set vidası uçtan 4.5 mm'den içerideyse L15 pot yerine WH148 L20 alın |
| 1 | Taban rulmanları: alt rulmanı (Y 60…67) ve üst rulmanı (Y 89…96) yuvalara dıştan presleyin; mil burcunu (06) arasına bırakın | R1 ×2, 06_Mil_Burcu ×1 | Dudak (Ø14) rulmanı durdurur |
| 2 | Yaw saplaması: saplamayı 75 mm'ye kesin, kesik ucun çapağını alın. Üst M8 nyloc somunu taretin yan yuvasına (Y 102…110.3) sürün ve somun dişine diş kilitleyici sürün. Taret pulunu (12) üst rulmanın iç bileziğine koyun; tareti taban pimi yay kanalına girecek şekilde oturtun (pimin kanalda ortada olduğu konum θ1 = 0). Saplamayı alttan rulmanlardan, burçtan ve taretin Ø8.5 deliğinden geçirip üst somuna vidalayın (Y 38.6…113.6). Alttan pul (Y 58.4…60) ve alt nyloc somunu (Y 50.4…58.4) takıp sıkın; alt somunun dişine de diş kilitleyici sürün | S1 ×2, 12_Taret_Pulu ×1, P1 ×1, C2 ×1, Y1 | ~1–1.5 N·m; diş kilitleyici yalnız saplama dişine ve somuna (PLA'ya değmesin; doğrulanmadı) |
| 3 | Omuz mafsalı: ara pulları çatalın içinden dudak deliğine bırakın, kol1 dilini çatala sürün; rulmanları preslayın; sıra: pul, M8×60 (DIN 933), rulman, ara pul, dil, ara pul, rulman, pul, nyloc somun | R1 ×2, 11_Ara_Pul ×2, P1 ×2, C1 ×1, S1 ×1 | ~1–1.5 N·m; 13 mm anahtarla baş ve somun |
| 4 | Dirsek mafsalı: kol2 dili kol1 çatalında, aynı sıra | R1 ×2, 11_Ara_Pul ×2, P1 ×2, C1 ×1, S1 ×1 | ~1–1.5 N·m |
| 5 | Bilek mafsalı: uç efektör dili kol2 çatalında, aynı sıra | R1 ×2, 11_Ara_Pul ×2, P1 ×2, C1 ×1, S1 ×1 | ~1–1.5 N·m |
| 6 | Pitch mafsallarında kaplin (omuz, dirsek, bilek): pul ve nyloc somun takıldıktan sonra kaplinin Ø8 tarafını cıvata ucuna geçirin; kaplinin alt yüzü somunun üstünden 0.5 mm yukarıda kalacak şekilde (yüzeyden 10.1 mm) durdurun ve Ø8 tarafın set vidalarını (cıvata dişinin üstüne, z ≈ 32.1) sıkın. AS5600 varyantında bunun yerine mıknatıs tutucuyu aynı konuma takın ve alttan 6 mm'deki mil set vidasını (V3) sıkın | K1 ×3 (pot varyantı) veya 09_Miknatis_Tutucu ×3 + V3 ×3 (AS5600) | Set vidaları elle (1.5 mm alyen). Braket takılmadan önce yapılır (erişim için) |
| 7 | Pitch mafsallarında braket ve pot: potu braket plakasına takın; burç Ø7.4 delikten geçer, tırnak ayak tarafındaki (+X) Ø3.2 deliğe oturur; pot bacakları ±Z (plakanın kısa kenarı) yönüne baksın. Pot somunu plaka altındaki aralıkta ince ağızlı anahtar veya pensle sıkılır (somun ölçüsü doğrulanmadı). Braketi 2× M3×45 ile yanağa vidalayın ve pot milini kaplinin Ø6.35 tarafına sokun; mil L15'te 7.5 mm, L20'de 12.5 mm kavrar. Pot orta konumu: omuz θ2 = 90°, diğerleri θ = 0. Ardından pot tarafı set vidasını sıkın (vida milin ucundan 4 mm yukarıya, 2–5 mm aralığına basar). Kaplin Ø6.35 deliği ile Ø6 mil arasında 0.35 mm boşluk vardır; set vidası mili delik duvarına bastırarak kapatır. AS5600 varyantında modülü çip mıknatısa bakacak şekilde plaka altına yapıştırın (Y2) ve braketi 2× M3×35 ile vidalayın | V1 ×6 (pot varyantı) veya V2 ×6 (AS5600), Y2 | M3 vidaları hafif (≈0.3–0.5 N·m, tahmini); set vidaları elle |
| 8 | Taban kaplini ve potu: kaplinin Ø8 tarafını saplamanın alt ucuna geçirin (alt somunun 0.5 mm aşağısında, yani kaplin Y 24.9…49.9; saplama kapline 11.3 mm girer) ve Ø8 tarafı set vidalarını sıkın. Ardından taban potunu braketle (V1 ×2, M3×45) taban tavanına (Y = 60) vidalayın, pot milini kaplinin Ø6.35 tarafına sokun ve θ1 = 0'da (pim yay kanalında ortada, pot orta konumda) pot tarafı set vidasını sıkın. Bu set vidaları yalnız alttan erişilebilir olduğu için tabanı masaya bağlamadan (adım 10'dan önce), ters çevrilmiş halde ayarlanır. AS5600 varyantında yalnız mıknatıs tutucu ve V3 | K1 ×1, V1 ×2 (veya V2 ×2, V3 ×1), Y1 | Elle; 1.5 mm alyen. Masaya bağlandıktan sonra bu vidalar ayarlanamaz |
| 9 | Uç pimi: Ø3 çubuktan 30 mm kesilmiş pimi, ucu bilek ekseninden tam 90 mm olacak şekilde yapıştırın; mesafeyi kumpasla ölçüp firmware'e girin | D1 ×1, Y2 | — |
| 10 | Masaya bağlama: tabanı (Ø140 flanş) masaya yerleştirin, flanş deliklerinden (4×Ø4.5, R58) bağlayın | V5 ×4 (4×20 sunta vidası + M4 pul; metal masada M4×20 cıvata + somun) | Zorunlu; vidasız kol devrilir. Taban kaplin set vidaları bu adımdan önce ayarlanmış olmalıdır (adım 8) |
| 11 | Kablolama ve kalibrasyon: parçalar birleştirilmeden önce kapalı tünellerden geçirilen kabloların (bkz. 3.4.1) mafsal servis halkalarını toplayıp bağlayın, sıfır pozu ve kazanç ayarını yapın (RAPOR.md §9 adım 6) | Y3 | — |

#### 3.4.1 Kablo yönlendirme

R5 revizyonunda R3'teki açık kablo oyukları (3 mm ağızlı) kaldırılmış, yerlerine parçaların içinden geçen **kapalı kablo tünelleri** eklenmiştir.

**Tünel kesiti:** Gövdede 9 × 9, yanakta 9 × 7, geçiş bacasında 9 × 10 kesitlidir. Bu kesit, jumper kablonun Dupont başlığının (2.5 × 2.5 × 14) ve zil telinin tünelden itilerek geçmesine izin verir; 9 × 10 geçiş bacasında 14 mm'lik başlık 90° köşeyi dönebilir (köşeyi dönebilecek en uzun parça yaklaşık 27 mm).

**Tünel ve port konumları:**

| Parça | Tünel / port | Konum |
|---|---|---|
| 03/04 Kol | Pot portu | Yanak dış yüzünde, x = L−22…L−13.5, 8.5 × 9 |
| 03/04 Kol | Yanak tüneli | x = L−35…L−13.5, z = 10…17 (kesit 9 × 7) |
| 03/04 Kol | Geçiş bacası | x = L−35…L−25, z = −4.5…17; yanak tünelinden gövde tüneline iner |
| 03/04 Kol | Gövde tüneli | x = 24…L−25, kesit ±4.5 (9 × 9) |
| 03/04 Kol | Gövde yan portu | +Z yüzü, x = 24…34; buradan servis halkasıyla üst uzva geçer |
| 05 Uç efektör | Gövde tüneli ve yan port | Buton cebinden x = 24'e kadar tünel; x = 24…32'de yan port |
| 02 Kolon | Omuz potu portu | +Z yüzünde, Y = 178…187 |
| 02 Kolon | Dikey tünel | Kolon içinde, Y = 106…187, z = 10…17 |
| 02 Taret | Radyal tünel | Taret içinde, Y = 106…113, z = 10…41; taretin yan yüzüne açılır |
| 01 Taban | Arka port | Arka (−X) duvarda 9 × 12, Y = 44…56; alt boşluğa açılır (R3 dış oyuğu kaldırıldı) |

**Kablo yolu (kablolar parçaları birleştirmeden önce tünellerden geçirilir):**

1. Uç efektörde (05) buton kabloları buton cebinden gövde tüneline itilir ve x = 24…32'deki yan porttan çıkar.
2. 03/04 kollarda kablolar pot portundan (x = L−22…L−13.5) yanak tüneline girer, geçiş bacasından gövde tüneline iner ve gövde yan portundan (x = 24…34, +Z yüzü) çıkar.
3. Mafsalları **8–10 cm servis halkasıyla** (dışarıda kalacak şekilde) geçip bir sonraki uzvun portuna girer.
4. Kolonda (02) omuz potu portundan (Y = 178…187) giren kablolar dikey tünelden (Y = 106…187) iner, taret içindeki radyal tünelden (z = 10…41) taret yan yüzüne çıkar.
5. Taret kenarından **~20 cm yaw servis halkası** (dışarıda kalacak şekilde) ile tabanın arka (−X) duvarındaki 9 × 12 portundan (Y = 44…56) alt boşluğa girer.
6. Kablolar alt boşluğun içinden tabandaki 14 mm genişlikli kablo çıkış yarığına iner ve dışarı çıkar. Taban potunun kabloları boşluğun içinden doğrudan bu yarığa gider.

Döner mafsallarda slip-ring olmadığı için servis halkaları dışarıda kalır. Kabloyu çatal aralığından (dil–yanak boşluğu) geçirmeyin. Halkalar küçük kablo bağıyla (2.5×100, ~10 adet) toplanır; bağı tünelin dışında, halkanın iki ucunda atın ve mafsal hareketini kısıtlamayacak kadar gevşek bırakın.

**Kablo sayısı (en kalabalık kesit, kolon):**
* Pot varyantı: 3 wiper + 5V + GND + buton = 6 kablo.
* AS5600 varyantı: 3×(SDA, SCL) + VCC + GND + buton = 9 kablo. Her AS5600 kendi TCA9548A kanalına gittiği için SDA/SCL hatları ortak kullanılamaz.

**Baskı yönü:** Kollar −Z yüzü tablaya gelecek şekilde basılır; tünel tavanları 9 mm köprü ile basılır ve destek gerekmez. Bacalar ve portlar dikey ya da yukarı açıktır.

Bir adımın tamamlanmasından sonra toplam kontrol: R1 8, K1 4 (pot), C1 3, C2 1, S1 5 (adım 2: 2; adım 3–5: 3), P1 7 (adım 2: 1; adım 3–5: 6), V1 8 (veya V2 8), V3 4 (yalnız AS5600), V5 4, D1 1, Y3 ~10 — Bölüm 3.1 tablosu ile aynıdır.

Dönme ve boşluk testi: Mafsalları elle döndürün; takılma veya gıcırtı olmamalı. Eksenel boşluk kalırsa 0.1–0.2 mm şim eklenir.

### 3.5 Gerekli el aletleri

| Alet | Kullanım |
|---|---|
| 13 mm açık / lokma anahtar (2 adet tercih edilir) | M8 cıvata başı ve nyloc somunlar |
| 2.5 mm alyen anahtar | M3 DIN 912 braket vidaları (V1/V2) |
| 1.5 mm alyen anahtar | M3 set vidaları (K1 kaplin, V3 mıknatıs tutucu) |
| Uygun uçlu tornavida (sunta vidası; metal masada M4 için 7 mm anahtar, doğrulanmadı) | Masa bağlantı vidası (V5) |
| İnce ağızlı anahtar veya pens | Pot somunu (plaka altında dar aralık) |
| Kumpas | Kaplin ölçümü, uç pimi mesafesi (90 mm), yuva ve boşluk kontrolü |
| Yan keski, ince eğe | Saplamayı 75 mm kesme ve çapak alma |
| Küçük mengene veya tahta tokmak / rulman presleme aracı | 608ZZ presleme (yalnız dış bileziğe bastırın) |
| Tork ölçüm anahtarı veya elle tork tecrübesi | ~1–1.5 N·m (isteğe bağlı) |
| Zımpara | Baskı tırtıklarını temizleme; kaplin Ø8 deliğine dar gelen diş ucunu düzeltme |
| Havya | Kablolama |
| Filler (şim) 0.1–0.2 mm; 0.5 mm filler | Eksenel boşluk ayarı; kaplin–somun 0.5 mm boşluğu |

### 3.6 Bakım ve kontrol

* **Boşluk kontrolü:** Her mafsalı eksen yönünde itip çekin; eksenel oynama olmamalı. Oynama varsa nyloc somunu yeniden sıkın veya 0.1–0.2 mm şim ekleyin. Radyal oynama için uzuvu uçtan yan yönde zorlayın.
* **Periyodik sıfır kontrolü:** Her ölçüm oturumundan önce kolu sıfır pozuna getirin (θ1 = θ2 = θ3 = θ4 = 0: tamamen yatay ve ileri) ve ham sensör değerlerini kontrol edin. Sapma varsa SIFIRLA ile yeniden sıfırlayın, kaplin set vidalarının kaymadığından emin olun.
* **Sıkma kontrolü:** Düzenli olarak nyloc somunları, kaplin (K1) ve mıknatıs tutucu (V3) set vidalarını ve M3 braket vidalarını kontrol edin. Nyloc somun yeniden kullanıldıkça kilit etkisi azalır; birkaç kez söküldükten sonra değiştirin (genel bilgi).
* **Kablo kontrolü:** Servis halkalarının mafsal hareketinde gerilmediğini ve tünel portlarında sürtünmediğini görsel olarak kontrol edin.
* **Rulmanlar:** Temiz tutun, aşırı yağlamayın; gıcırtı veya sertleşme görülürse rulmanı değiştirin.
* **PLA ezilmesi / sünme:** Yuva ve pul çevresinde çatlak ya da şekil değişimi için görsel kontrol yapın; uzun süre aşırı sıkılı bırakılan parçalar sünebilir (doğrulanmadı).
* **Yer çekimi:** Mafsallar serbesttir; kol bırakılınca düşer (RAPOR.md §11). Kayıt anında kol elle tutulmalıdır.

### Notlar / tutarsızlıklar

1. **Kaplin–plaka aralığı (R3):** Plaka alt yüzü 39.6 mm'dedir (`KaplinAlt` + `KaplinL` + 1 + 3.5); kaplin üstü ile plaka arası 4.5 mm, burç ucu ile kaplin arası 1 mm'dir. Kodda `Olcu.PotBraketPlakaAlt` üstünde eski bir yorum satırı kalmışsa (R2: "7 mm ... ≥ 3 mm") güncel değerlerle çelişir ve silinmelidir (bu dosyada kod değiştirilmedi).
2. **Flanş delik aralığı:** Plan "R58'de 45° aralıklarla" der; kodda delikler (±a, ±a), a = R/√2 konumundadır, yani 45°, 135°, 225°, 315° (**birbirleri arasında 90°** aralık). Delik sayısı (4) ve Ø4.5 aynıdır.
3. **Kaplin ölçüleri doğrulanmadı (R3 §C):** Kaplinin set vidası konumu ve ölçüsü (M3, uçtan 3.5 mm varsayıldı) ve delik derinliği (12.5 + 12.5 varsayıldı) satıcı verisine dayanır, teslimde kumpasla ölçülmelidir. Kaplinin Ø8 deliğinin M8 dişine oturup oturmadığı da teslimde denenecektir.
4. **Set vidası erişimi:** Kaplinde her yarıda bir set vidası vardır ve iki yarının vidaları birbirine 90° döndürülmüş yüzlerdedir (CAD modeli). Pot tarafı vidasına braket takılıyken erişim, braket ayağıyla aynı doğrultuda olmayan yüzden yapılmalıdır; bu çıkarım koddaki dönüşümlerden yapılmıştır (doğrulanmadı). Ø8 tarafı vidaları braketten önce sıkılır.
5. **AS5600 vida payı:** V2 (M3×35) ucu z = 13.8'de biter. Daha uzun vida kullanılmamalı; kavrama 4.7 mm'dir.
6. **CAD'de eksik parçalar:** CAD montajında pullar, set vidaları, M3 braket vidaları, M4 masa vidaları ve pot somunu modellenmemiştir; bu parçaların konumları kod sabitlerinden hesaplanmıştır (3.2). Montajda cıvata (M8×60), saplama (M8×75), nyloc somun, kaplin, rulman, ara pul ve baskı parçaları vardır.
7. **608ZZ dinamik yük:** `docs/SENSOR_MCU_ANALIZ.md` §5 yalnız d/D/B ve iç/dış bilezik omuz ölçülerini verir (doğrulandı); ~3.3 kN değeri genel bilgidir (doğrulanmadı).
8. **Tam dişli cıvata:** DIN 933 seçildiği için diş bölgesi tüm gövdeyi kapsar; kenetlemede dişin pullara ve iç bileziklere temasının tolerans etkisi doğrulanmadı.
9. **Pot gövdesi yüksekliği (9.2) ve ölçüleri:** `STD_Pot_WH148_L15` modelindeki datasheet ölçüsüdür (Ø17 flanş × 9.2, burç 6.5, mil 15, tırnak, radyal bacaklar); gerçek pot gövdesi, somun ölçüsü ve bacakların gövde ön yüzünden yüksekliği (2–4 mm) kumpasla doğrulanmalıdır (doğrulanmadı).
10. **Tork değerleri:** Planda M8 için 1–1.5 N·m verilmiştir; M3 vidalar (0.3–0.5 N·m) ve M4 masa vidası için değer plan veya kaynaklarda yoktur, "tahmini" olarak yazılmıştır.
11. **Kaplin tedariki:** Birçok mağaza sayfası otomatik okumaya kapalı olduğundan fiyat ve ölçüler arama özetinden alınmıştır (bkz. `docs/piyasa/04_kaplin.md`). Yedek: Direnc.net 6.3×8.
12. **R2 ve R3 revizyonları (2026-11-29):** R2'de pot L15 (L20 de uyar), Ø3 çubuktan kesilen uç pimi, sunta vidalı masa bağlantısı ve DIN 125-A pul güncellendi. R3'te hazır kaplin K1 getirildi, 07_Pot_Kaplin kaldırıldı, C1 M8×60 DIN 933'e, taban cıvatası M8 saplamaya geçti, taban 8 mm yükseltildi, açık kablo kanalları eklendi (R3 açık oyukları **R5'te kaldırılıp kapalı tünellerle değiştirilmiştir**, bkz. madde 13; `docs/revizyonlar/REVIZYON_R3.md`). Doğrulanamayanlar: kaplin set vidası konumu/ölçüsü, pot somun ölçüsü, bacakların gövde yüksekliği (parçalar gelince kumpasla ölçülmeli).
13. **R5 revizyonu (2026-12-02):** `docs/revizyonlar/REVIZYON_R5.md` uygulanmıştır. R3 açık kablo oyukları kaldırılıp yerlerine kapalı kablo tünelleri (gövde 9 × 9, yanak 9 × 7, geçiş bacası 9 × 10; tabanda 9 × 12 arka port) getirilmiştir. Kablolar parçalar birleştirilmeden önce tünellerden geçirilir; servis halkaları dışarıda kalır.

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
