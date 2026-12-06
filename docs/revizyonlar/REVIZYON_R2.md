# Revizyon R2: Piyasa Araştırmasına Göre Değişiklikler (2026-11-29)

Kaynak raporlar:
* `01_pot_kaplin.md`: KLS4-WH148 ve Alpha RV16AF datasheet çizimleri, TR satıcıları, kaplin.
* `02_mekanik.md`: DIN/ISO standartları, TR satıcıları, diş kavrama hesabı.
* `03_elektronik.md`: buton, kartlar, modüller.

## A. Çizimde (CAD) değişenler

| # | Parça | Eski | Yeni | Gerekçe |
|---|---|---|---|---|
| 1 | 08_Pot_Braket | Plaka altı Y = 32.6, üstü 35.6; kutu 42 × 35.6 × 24 | Plaka altı **Y = 31.6**, üstü **34.6**; kutu **42 × 34.6 × 24** | WH148 burcu 6.2–6.5 mm (eskiden 7 varsayılmıştı). Plaka–kaplin arası 7 → **6 mm**. L15 mille de yeterli kavrama |
| 2 | 08_Pot_Braket, tırnak deliği | 2.8 × 2.6 dikdörtgen, merkezden ~7.9, −Z tarafında | **Ø3.2 yuvarlak, merkezden 7.8 mm, +X tarafında** (braket ayağı doğrultusu) | Datasheet: tırnak merkezden 7.8, panel deliği Ø3 (+0.2), bacaklara 90° |
| 3 | Pot yönü | (tanımsız) | Bacaklar ±Z yönünde, plakanın kısa kenarından dışarı bakar | Datasheet: bacaklar radyal, uçları eksenden ~16.5 mm. Plakaya çarpmaz, lehim kolay |
| 4 | 07_Pot_Kaplin | Mil deliği Ø6.1 Y 13…24 (11 mm), mil set vidası Y = 19.5, cıvata ucu boşluğu Y 7…12 | Mil deliği **Ø6.1 Y 12…24 (12 mm)**, mil set vidası **Y = 21**, cıvata ucu boşluğu **Y 7…11.5** | L15 milde 6 mm, L20 milde 11 mm kavrama. Set vidası iki mil boyunda da mile basar |
| 5 | 05_Uc_Efektor, buton cebi | Üst panel 3 mm (cep Y −13…+9) | Üst panel **2.5 mm** (cep Y −13…+9.5) | PBS-110'un panel kalınlığı en fazla 3.0 mm, sınırda kalmasın |
| 6 | STD pot modeli | STD_Pot_WH148_L20: Ø16 gövde, derinlik 9.5, burç 7, mil 20 | **STD_Pot_WH148_L15**: **Ø17 flanş**, derinlik **9.2**, burç **6.5**, mil **15**, tırnak, radyal bacaklar | Datasheet ölçüleri |

Pitch mafsalı sıkma yığınında konumlar şöyle değişir (yanak dış yüzü z = 18.5):

| Eleman | Eski | Yeni |
|---|---|---|
| Kaplin | 20.1…44.1 | değişmedi |
| Braket plakası | 51.1…54.1 | **50.1…53.1** |
| Pot gövdesi | 54.1…63.6 | **53.1…62.3** |
| Burç | — | **46.6…53.1** (kaplin üstüyle arasında 2.5 mm) |
| Mil ucu (L15) | — | **38.1** (kaplinde 6 mm kavrama) |

Taban (Y, aşağı doğru): braket plakası 17.4…20.4 (eskiden 16.4…19.4), pot gövdesi 8.2…17.4 (eskiden 6.9…16.4).

M3×40 braket vidası değişmedi:

- Havşa tabanı = 34.6 − 3.2 = 31.4 mm.
- Vida boyu 40 mm olduğundan yanağa 8.6 mm girer; kılavuz deliği 9 mm derinliğinde, 0.4 mm pay kalır.

## B. Parça listesinde değişenler

| # | Kalem | Eski | Yeni | Gerekçe |
|---|---|---|---|---|
| 1 | Potansiyometre | WH148 B10K **L20**, Ø16 | **WH148 B10K L15** (Türkiye'de en yaygın; L20 de uyar). Ø17 flanş, M7×0.75 × 6.2–6.5 burç, Ø6 18T tırtıklı mil, 300° ±5 dönme | Türkiye'de L20 tırtıklı ürün sayfası bulunamadı |
| 2 | V3 lokma set vidası | M3×4 DIN 916 | **M3×5 DIN 916 (çukur uçlu)**, alyen **1.5** | M3×4 stokta zor bulunuyor. M3×5 dışarı 1.05 mm taşar, braket ayağına 2 mm boşluk var. M3×4 bulunursa o da olur |
| 3 | V4 mil set vidası | M3×8 | değişmedi (dışarı 0.55 mm taşar). Alyen **1.5** | |
| 4 | D1 uç pimi | Ø3×30 DIN 6325 pim | **Ø3 paslanmaz veya gümüş çelik çubuktan 30 mm kesilir** (alternatif: Ø3 matkap ucunun sapı) | DIN 6325 3×30 Türkiye'de bulunamadı |
| 5 | V5 masa vidası | M4×20 ahşap/YHB + Ø12 pul | **4×20 sunta vidası (kendinden kılavuzlu) + M4 pul (DIN 125, Ø9)**. Masa metal ya da plakaysa M4×20 cıvata + somun | DIN 9021 M4 bulunamadı. Ürün tanımı netleştirildi |
| 6 | P1 pul | DIN 125-A veya DIN 433 | **DIN 125-A M8 (8.4×16×1.6)**. DIN 433 Türkiye'de bulunamadı | Ø16 pul ZZ kapağına hafif taşar; 608 kapakları içeride olduğu için pratikte sorun olmaz |
| 7 | C1/C2 cıvata | DIN 931 M8×50 / M8×60 | değişmedi | Diş kavrama doğrulandı (aşağıda). Satıcı DIN 931 yerine 933 gönderirse çalışır, ama kısmi dişli tercih edilir |
| 8 | Opsiyonel | — | **M3 ısıl gömme somun** (M3×5.7, pirinç, ~7 TL/adet). Yanaktaki Ø2.6 delik dişi bozulursa Ø4.0'a büyütülüp basılır | Tekrar sökülüp takılmaya dayanıklılık |
| 9 | KAYDET butonu | PBS-110 Ø7 | değişmedi. Not: gövde boyu kaynaklarda 21 veya 27 mm. 27 mm ise uzvun altından ~6 mm taşar; alt taraf açık olduğu için sorun değil | |
| 10 | Kaplin | 3D baskı | **3D baskı kalıyor** | Hazır alternatif uygun değil (§C) |

Diş kavrama doğrulaması (DIN 931, b = 22):

| Cıvata | Diş başlangıcı (baş altından) | Somun konumu | Uç taşması |
|---|---|---|---|
| Pitch M8×50 | ≤ 28 mm | 40.2…48.2 → tamamen dişte | 1.8 mm (yaklaşık 1.4 hatve); nyloc için yeterli |
| Taban M8×60 | ≤ 38 mm | 43.6…51.9 → tamamen dişte | — |

M8×50 yerine M8×55 kullanılamaz: cıvata ucu kaplinin mil yuvasına girer.

## C. Kaplin: 3D baskı mı, satın alma mı?

**3D baskı.** Bu kaplin, cıvatanın M8 somununa (13 mm altıgen) geçen bir lokma ile potun Ø6 tırtıklı milini birleştiren
özel bir parçadır. Piyasada hazırı yoktur. Hazır alüminyum esnek kaplin (D19 L25) ile karşılaştırma:

- **Bulunabilirlik:** Türkiye'de tam 6×8 ölçüde ürün bulunamadı. Bulunan 6.35×8 kaplinin deliği 6 mm mile gevşek gelir.
- **Montaj değişikliği:** hazır kaplinin Ø8 ucu için cıvatanın en az 8–10 mm dışarı çıkması gerekir; bu da daha uzun cıvata ve braket ister.
- **Ölçüm doğruluğu:** esnek kaplin burulma esnekliği ekler. Bu da doğrudan açı ölçüm hatasına dönüşür.

Baskı kaplin %100 dolguyla basılır. İki set vidası (lokma için M3×5, mil için M3×8) boşluğu sıfırlar.

## D. Doğrulanamayanlar (parçalar gelince kumpasla ölçülmeli)

* WH148'in somun ölçüsü, lineerlik toleransı ve elektriksel açısı (datasheet'te yok).
* Bacakların gövde ön yüzünden yüksekliği. Okunan değer 2–4 mm, belirsiz.
* PBS-110'un gövde boyu (21 veya 27 mm).
* AS5600 modülünde çipin konumu, delik aralığı ve mıknatıs ölçüsü.
* Nano klon kartın ölçüsü 18.5 × 43.2 mm (raporda 18 × 45 yazıyordu).
