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
