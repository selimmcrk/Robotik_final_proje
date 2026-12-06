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
