# Revizyon R3: hazır kaplin ve kablo kanalları (2026-11-29)

Bu revizyonda iki şey değişti:
1. Pot kaplini artık baskıyla üretilmiyor, hazır alınıyor. Seçilen kaplin D19×L25 boyutlarında, 6.35×8 delikli esnek alüminyum kaplin (Motorobit). Seçimin gerekçesi `docs/piyasa/04_kaplin.md` dosyasında.
2. Sensör kablolarını gizlemek için parçalara kablo kanalları eklendi.

Bütün geometri `cad/uretec/RobotKolUretec.cs` dosyasında; ölçülerin kaynağı bu dosyadaki `Olcu` sınıfı.

## Doğrulama (SolidWorks 2026, `hepsi` + `sinir`)
- Pot ve AS5600 montajlarında girişim **0**.
- Örnek pozda (30, 60, −100, −40) montajdan okunan uç noktası (175.695, 101.437, 159.941). İleri kinematikle birebir aynı.
- Eklem sınırları değişmedi:
  - θ1 ±140°
  - θ2 −27.7°…207.7°
  - θ3 ve θ4 ±117.7°
- Bütün baskı parçaları tek gövde.

## A. Mekanik değişiklikler

### A1. Mil ve kaplin zinciri (her eksende aynı)
Sıralama (yanak dış yüzünden ya da taban alt rulman yüzünden itibaren):
1. Pul: 1.6
2. Nyloc somun: 8
3. Boşluk: 0.5
4. **Hazır kaplin: 25.** Kaplinin alt yüzü yüzeyden 10.1 mm uzakta.
5. Kaplinin üst yüzü yüzeyden 35.1 mm uzakta.
6. Boşluk: 1
7. Pot burcu (plakanın altına 3.5 mm taşar)
8. **Pot braketi plakasının alt yüzü 39.6 mm'de** (R2'de 31.6 idi).

Bu zincirde:
- M8 mil, somundan sonra kaplinin Ø8 deliğine **11.3 mm** girer.
- Pot mili kapline L15'te **7.5 mm**, L20'de **12.5 mm** girer.
- Set vidası (M3) kaplin ucundan 3.5 mm içeride.

### A2. Pitch mafsalları (omuz, dirsek, bilek)
Cıvatalar **M8×50 yerine M8×60** oldu (DIN 933 tam dişli, 8.8, 3 adet).
- Cıvata başının alt yüzü z = −20.1, ucu z = +39.9.
- Nyloc somun z = 20.1…28.1 arasında. Cıvata ucu somundan 11.8 mm taşar.
- Tam dişli seçildi, çünkü DIN 931'de (kısmi dişli) M8×60'ın dişi z = 17.9'da başlıyor ve somunun oturması için yalnızca 2.2 mm pay kalıyor.

### A3. Taban (yaw) mili
- M8×60 cıvatanın yerine **M8 saplama (DIN 975 tij, 75 mm kesilir)** kullanılıyor. Saplama Y = 38.6…113.6 arasında.
  - Neden: tabandaki cıvatanın başı alt boşlukta kalıyordu. Hazır kaplin altıgen başı tutamaz, yuvarlak bir mil ucu gerekiyor.
- Somunlar:
  - Üst somun: taretteki yandan sürülen yuvada (Y = 102…110.3).
  - Alt somun: yeni, pul + nyloc, alt rulmanın altında (Y = 50.4…58.4).
  - İki somuna da orta mukavemetli diş kilitleyici sürülür.
- Saplamanın alt ucu kaplinin Ø8 deliğine 11.3 mm girer. Kaplin Y = 24.9…49.9 arasında.

### A4. Taban 8 mm yükseltildi
Neden: Yeni zincirle pot, alt boşlukta masaya değecekti. Yükseltmeyle pot gövdesinin alt yüzü masadan 8.2 mm yukarıda kalıyor.

| Ölçü | R2 | R3 |
|---|---|---|
| Alt boşluk yüksekliği (R26) | 52 | **60** |
| Alt rulman | 52…59 | **60…67** |
| Üst rulman / taban üstü | 81…88 | **89…96** |
| Taret pulu | 88…89 | **96…97** |
| Taret | 89…108.5 | **97…116.5** |
| Taret somun yuvası | 94…102.3 | **102…110.3** |
| Kolon cıvata cebi Ø8.5 üst ucu | 116.5 | **124.5** |
| 01_Taban yüksekliği | 94 | **102** |

- L1 = 200 değişmedi. Kolon (taret üstünden omuz boyunduruğuna kadar) 8 mm kısaldı.
- Kinematik ve çalışma alanı değişmedi.

### A5. Parça değişiklikleri

| Parça | R2 | R3 |
|---|---|---|
| 07_Pot_Kaplin (baskı) | Ø21×24, altıgen lokma | **Kaldırıldı.** Yerine hazır kaplin K1 kullanılıyor. Eski dosyalar `cad/_eski_R2/` klasöründe |
| 08_Pot_Braket | 42 × 34.6 × 24, plaka 31.6 | **42 × 42.6 × 24, plaka 39.6**, 5.0 cm³ |
| 09_Miknatis_Tutucu | Ø21×15, altıgen lokma | **Ø18 × 15.5.** Alttan Ø8.2×12 mil deliği, alttan 6 mm'de radyal M3 set vidası (mil dişine basar), üstte Ø6.15×2.5 mıknatıs cebi. 3.2 cm³ |
| 10_AS5600_Braket | 42 × 24.5 × 24, plaka 21.5 | **42 × 33.5 × 24, plaka 30.5**, 4.4 cm³. Mıknatıs ile çip arası 1.8 mm, değişmedi |
| 01_Taban | 94 yüksek, 248.3 cm³ | **102 yüksek, 256.8 cm³.** Arka dış yüzde kablo kanalı var |
| 02_Govde_Kolon | Y 89…220, 210.5 cm³ | **Y 97…220, 195.5 cm³.** Kolon ve taret üstünde kablo kanalı var |
| 03_Kol1 | 97.5 cm³ | **92.9 cm³** (kablo kanalları) |
| 04_Kol2 | 89.8 cm³ | **85.9 cm³** (kablo kanalları) |
| 05_Uc_Efektor | 30.3 cm³ | **29.9 cm³** (buton kablo kanalı) |

### A6. Kablo kanalları (yeni)
**Kesit:** Kanalın ağzı 3 mm, iç genişliği 6.5 mm, toplam derinliği 6 mm. Ağzın iki yanındaki dudaklar 1.5 mm kalın. Kablolar (26–28 AWG silikon, Ø1–1.2) ağızdan tek tek bastırılarak yerleştirilir ve dudaklar onları içeride tutar. Kanal 10 kabloya kadar alır.

Kanalların hepsi sensör tarafında (+Z yüzü):

| Parça | Kanal | Konum |
|---|---|---|
| 03/04 Kol | Yanak kanalı | Yanak dış yüzünde (z = 18.5), y = 0 hattında, x = L−37…L−13.5. Rulman yuvasına en az 2.2 mm et kalır |
| 03/04 Kol | Geçiş cebi | x = L−37…L−30, z = 2…19.5. Yanak kanalını gövde kanalına bağlar |
| 03/04 Kol | Gövde kanalı | Gövde yan yüzünde (z = 8), x = 24…L−30 |
| 05 Uç efektör | Buton kanalı | Gövde yan yüzünde, x = 24…40. Buton cebine açılır |
| 02 Kolon | Dikey kanal | Kolonun +Z yüzünde, Y = 111.5…186.5. Taretin altından geçer |
| 02 Taret | Radyal kanal | Taret üst yüzünde, +Z yönünde, z = 12.5…41, derinlik 5 |
| 01 Taban | Arka dikey kanal | Arka dış yüzde (−X), Y = 19…97, derinlik 4.5 (boşluğa 2.5 mm duvar kalır). Kablo çıkış yarığına iner |

**Kablo yolu:**
1. Pot ayakları uzuvun arka tarafına bakar (kolonda aşağıya). Kablolar oradan yanak kanalına girer.
2. Yanak kanalından geçiş cebi üzerinden gövde kanalına geçer.
3. Gövde kanalının arka ucuna (x = 24) kadar ilerler. Bu nokta üst uzvun çatal diskinin (R20) dışında kalır.
4. Mafsalı **8–10 cm servis halkasıyla** geçip üst uzvun yanak kanalına girer.
5. Kolonda dikey kanaldan inip taret kanalına geçer.
6. Taret kenarından **~20 cm yaw servis halkası** ile tabanın arka kanalına iner.
7. Kablo çıkış yarığından dışarı çıkar. Taban potunun kabloları boşluğun içinden doğrudan bu yarığa gider.

Döner mafsallarda slip-ring olmadığı için servis halkaları dışarıda kalır. Halkalar kablo bağıyla toplanır.

**Kablo sayısı (en kalabalık kesit, kolon):**
- Pot varyantı: 3 wiper + 5V + GND + buton = 6 kablo.
- AS5600 varyantı: 3×(SDA, SCL) + VCC + GND + buton = 9 kablo. Her AS5600 kendi TCA9548A kanalına gittiği için SDA/SCL hatları ortak kullanılamaz.

**Baskı yönü:** Kollar −Z yüzü tablaya gelecek şekilde basılır. Böylece kanal ağızları yukarı bakar, dudaklar yalnızca 1.5 mm çıkıntı yapar ve destek gerekmez.

## B. Malzeme listesi değişiklikleri

| Kod | R2 | R3 |
|---|---|---|
| **K1 (yeni)** | — | **Hazır esnek kaplin D19×L25, delik 6.35×8, alüminyum, M3 set vidalı. 4 adet (yalnız pot varyantı)**, Motorobit, ≈58.80 TL + KDV/adet. Yedek: Direnc.net 6.3×8 |
| C1 | M8×50 DIN 931, 3 adet | **M8×60 DIN 933 (tam dişli) 8.8, 3 adet** |
| C2 | M8×60 DIN 931, 1 adet (taban) | **M8 saplama DIN 975 (tij), 75 mm kesilir, 1 adet** (M8×75 saplama da olur) |
| S1 | M8 nyloc, 4 adet | **5 adet** (tabana alt somun eklendi) |
| P1 | M8 pul DIN 125-A, 7 adet | 7 adet (değişmedi; tabandaki pul artık alt somunun altında) |
| V1 | M3×40 DIN 912, 8 adet (pot braketi) | **M3×45 DIN 912, 8 adet.** Braket 42.6 mm oldu; vidanın kılavuz deliğinde 5.6 mm tuttuğu boy |
| V2 | M3×30 DIN 912, 8 adet (AS5600 braketi) | **M3×35 DIN 912, 8 adet** (4.7 mm tutma) |
| V3 | M3×5 set vidası, 4 adet (kaplin/tutucu lokma) | **Yalnız AS5600 varyantında 4 adet: mıknatıs tutucuda mil set vidası.** Pot varyantında gerekmez |
| V4 | M3×8 set vidası, 4 adet | **Kaldırıldı.** Hazır kaplin kendi vidalarıyla gelir |
| Y1 | Diş kilitleyici (taban somunu) | Tabandaki iki somuna da sürülür |
| Yeni | — | Küçük kablo bağı 2.5×100, ~10 adet (servis halkaları) |

Ayrıca **pot önerisi:** L15 kaplinle çalışır (mil 7.5 mm girer). Kaplinin set vidası teslimde uçtan 4.5 mm'den daha içeride ölçülürse **WH148 L20** alınmalı.

## C. Doğrulanmadı / teslimde ölçülecek
- Kaplinin set vidası konumu ve ölçüsü, delik derinliği.
- Kaplinin Ø8 deliğinin M8 dişine oturup oturmadığı.
- R2'den kalan ölçümler (pot bacak yüksekliği, M7 somunu, PBS-110 boyu, AS5600 çip konumu) hâlâ geçerli.
