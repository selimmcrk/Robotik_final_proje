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
