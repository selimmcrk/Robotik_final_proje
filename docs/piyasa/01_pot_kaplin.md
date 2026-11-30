# Piyasa ve Olcu Arastirmasi 01: Potansiyometre ve Kaplin

Tarih: 2026-11-29. Guven duzeyleri: **[DS]** = uretici datasheet (cizimden okundu), **[SS]** = satici sayfasi, **[AO]** = arama ozeti (dogrulanmamis).
Not: Cizim olculeri PDF sayfalarinin goruntusunden okundu; kucuk puntolu ifadelerde (ozellikle bacak eksenel konumu) belirsizlik var, asagida isaretlendi.

## KONU 1 - Potansiyometre

### 1a) Turkiye satici bulgulari

| Urun | Bulgu | Kaynak | Guven |
|---|---|---|---|
| Robotistan 100K WH148 | Mil capi ~6 mm, mil boyu "~13-16 mm"; 14,02 TL (KDV dahil); **stokta yok** (bildirim secenegi) | https://www.robotistan.com/100k-potansiometer-wh148 | SS |
| Robotistan 20K WH148 | Mil boyu/olcu yazmiyor (fiyat alani 0 TL gorunuyor, hatali) | https://www.robotistan.com/20k-potentiometer-wh148-en | SS |
| Robotistan 1K, 2K, 250K WH148 | Seri mevcut (2K: 9,31 TL); **10K (B10K) WH148 sayfasi bulunamadi** | https://www.robotistan.com/2k-potentiometer-wh148-en , https://www.robotistan.com/1k-potansiometer-wh148 | AO |
| Direnc.net "10K Potans" (Spike, DSTK3930) | 6,85 TL KDV dahil; lineer/log, mil boyu, mil tipi **yazmiyor** | https://www.direnc.net/10k-potans | SS |
| Direnc.net multi-turn (3590) kategorisi | Var; urun detayi okunamadi | https://www.direnc.net/multi-turn-potentiometer-10-turns | SS |
| Idefix (rodevino 5 adet 10K potansiyometre) | Listede cikti, olcu/mil boyu dogrulanmadi | https://www.idefix.com/rodevino-5-adet-10k-potansiyometre-ayarli-direnc-10k-p-9688182 | AO |

- Motorobit, Ozdisan, Samm, Hepsiburada, Trendyol, N11: WH148 B10K L20 icin dogrudan urun sayfasi **bulunamadi** (arama araci bu sitelerde sonuc dondurmedi; elle kontrol gerekir).
- RV24YN20S: aramada hicbir sonuc **bulunamadi**. RV16 (Alpha) TR satici sayfasi **bulunamadi**.
- TR'de L20 + tirtikli (18T) kombinasyonunun net satis sayfasi bulunamadi. Yurt disinda var: Piekarz.pl "WH148-1A-2 20V B10K, mil 6 mm, 20 mm, metal, knurled, 300 deg" (https://piekarz.pl/en/shaft-potentiometers-and-trimmers/6, AO). Handsontec: mil 7 mm (kisa) tirtikli (https://handsontec.com/index.php/product/10k-single-turn-wh148-potentiometer/, SS). eBay/AliExpress'te "WH148 B10K shaft 20mm" ilanlari var (AO).
- Piyasada en yaygin WH148 mil boyu **15 mm** (cok sayida satici), 20 mm ayri varyant. Uretici (KLS) L secenekleri: L15, L20, L25, L30 [DS].
- Satin alirken: ilanda "L20 / 20 mm mil", "18T tirtikli yarikli" ve "tek kanal (3 pin, duz bacak)" ifadesi aranmali; yoksa satici sorulmali.

### 1b) Olculu teknik cizim (KLS4-WH148 Series, 16 mm)

Kaynak: https://www.rcscomponents.kiev.ua/datasheets/kls4-wh148-datasheet.pdf (sayfa 2-3: WH148-1A-1..1A-5, sayfa 4: 1B) [DS].
Alpha karsilastirma: Taiwan Alpha "16mm Rotary Type, Metal Shaft Series" (RV16AF-20/30/41) - https://static.rapidonline.com/pdf/571098_v1.pdf [DS].

| Olcu | KLS WH148-1A-2 (duz bacak) | Alpha RV16AF-20 | Not |
|---|---|---|---|
| Govde capi | O17 (on gorunus, tirnakli flans) | O16.5 (yan gorunus) / O17 | |
| Govde derinligi (arka yuzden on yuze/burc omzuna) | **9.2** (1A-4/1A-5: 9.2) | **9.1** | bacaklar haric |
| Burc disi | **M7 x 0.75** | **M7 x 0.75** (siparis kodunda M6/M7/M8/M3/8 secenekleri) | |
| Burc boyu | **6.2** | **6.5** (secenek 5.0/6.5/7.0/8.0) | |
| Mil capi | **O6** (-0.08 tolerans; Alpha O6 -0.05) | O6 | |
| Mil tipi | **18T tirtikli (18 disli), uc yarikli**; "F" (duz/yarikli) secenegi de var | tirtikli | |
| L olcusu | L +/-0.2, **on govde yuzunden (burc omzundan) mil ucuna**, burc dahil (6.2 + tirtik boyu l) | ayni mantik, F/T alt olculer | cizimde L, burc 6.2 ile ayni baslangic cizgisinden basliyor |
| Anti-rotasyon tirnagi | merkezden **7.8** mm, genislik **2.8**; panel deligi detayinda O3 delik, merkezden 7.8 (Alpha: O3.0 +0.2 / O7.5 +0.2) | 7.8 / 2.8 | tirnak govdenin **yan tarafinda**, bacak yonune **90 derece** (on gorunusde bacaklar altta, tirnak solda 9 yonunde); tirnak yuksekligi: Alpha cizimde "1.2" (belirsiz) |
| Panel (plaka) deligi | **O7.2** (KLS) / O7.5 +0.2 (Alpha) | | tasarimdaki O7.4 arada |
| Somun olcusu (anahtar agzi, kalinlik) | **bulunamadi** (cizimde yok) | bulunamadi | kumpasla olc |
| Bacak yonu | **Mile DIK (radyal), govdenin alt kenarindan asagi** (1A-2: duz, 1A-3: uzun duz; 1A-1/1A-4/1A-5 ve Alpha -41: L seklinde bukulu, **mil ters yonune/arkaya** dogru yatay) | duz radyal | hicbiri mil yonune (on tarafa) bakmiyor |
| Bacak mesafesi | 5 + 5 mm (10 mm toplam, 3 bacak) | 5 + 5 | |
| Bacak ucu mesafesi (eksenden) | 1A-2: 12.5 (lehim tirnagi) + 4 = ~16.5 mm eksenden; 1A-3: 18 + 3.5 | 12.5 + 3.5 | |
| Bacagin eksenel konumu | Govdenin **on (burc) tarafina yakin**: cizimde 3.8 / 1.9 olculeri; kesin deger **belirsiz**, on yuzden ~2-4 mm arkada | "3.8", "2", "1.2" | UYARI: okuma belirsiz |
| Toplam donme | **300 +/-5 derece** (Alpha 300 +/-5; satici ilanlari 300 +/-10) | 300 +/-5 | elektriksel aci ayri verilmiyor: **bulunamadi** |
| Direnc toleransi | **+/-20 %** | | |
| Lineerlik toleransi | **bulunamadi** (karbon, B egrisi; datasheet vermiyor) | bulunamadi | |
| Omur | KLS: **10 000 devir**; Alpha: 15 000 | 15 000 | |
| Diger | Mil durdurma dayanimi 6 kgf.cm, cekme/itme 60 N, tork 20-200 gf.cm, 0.125 W (B egrisi) | | |

### 1c) Bacak yonu ve braket plakasi (govde plakanin ustunde, mil O7.4 delikten asagi)

- Standart WH148 (1A-2/1A-3 duz) bacaklari **mile dik, radyal** cikar; mil yonune (plakaya dogru) **bakmaz**. Dolayisiyla plaka duzlemine **paralel** uzanirlar.
- Govde on yuzu plakaya oturdugunda bacaklar plakadan eksenel olarak yaklasik **2-4 mm yukarida** (belirsiz okuma) ve eksenden ~16.5 mm'ye kadar yanal uzanir. Cizimden dogrudan carpma cikmaz, ama bacak/lehim tirnagi plakaya cok yakin: plakada bacak tarafinda **>=5 mm yukseltme veya cep/oyuk** birakmak guvenli; bacak yonunu tirnak yonune 90 derece oldugu icin tasarimda dondurme referansi olarak kullan.
- Bukulu bacakli tipler (WH148-1A-4/1A-5, RV16AF-41) bacagi **arkaya** yatay verir (mil ters yonu), plakaya carpmaz ama baska yone yer ister.
- Mil yonune bakan bacak tipi (WH148-1A-2S: dik PCB braketli) ayri bir urundur (cizimde PCB'ye dik, yatay montaj; bacaklar govdenin arkasinda ve plakaya paralel degil). Hangi tipin alindigi satici ilaninda "3 pin duz" olarak dogrulanmali; gelen parcayi kumpasla olc.

### 1d) Alternatif acisal potansiyometreler

| Aday | Ozellik | TR durumu |
|---|---|---|
| WDD35D4 (SENTOP/Huiren, iletken plastik) | Lineerlik **+/-0.1 %**, elektriksel aci 345 +/-2 (340 secenegi), 1/2/5/10K, tolerans +/-15 %, 2 W, mekanik 360 derece surekli, omur 20 milyon devir, mil O6 (flansli, 3 vidali montaj) | TR satici **bulunamadi**; direct ithalat (https://www.directindustry.com/prod/sentop-shanghai-sibo-m-e-co-ltd/product-235548-2390168.html, AO). CR35D4 uyumlu rulmanli surum. Burc-montajli degil, flans + 3 vida: braket tasarimi degisir |
| RV24YN20S | Aramada **bulunamadi** | - |
| Bourns 3382, 3590S | 3590S **cok turlu** (10 tur): tek tur eklem acisi icin uygun degil (toplam aci 3600 derece, cozunurluk 1 turda dusuk, mekanik sinir/yariklik) | Direnc.net'te 3590 kategorisi var (https://www.direnc.net/multi-turn-potentiometer-10-turns); eklem 300 derece altinda donuyorsa 10 tur potun yalnizca kucuk bir kismi kullanilir (cozunurluk kaybi), bu yuzden uygun degil |
| Alpha RV16AF-41 / RV24 | WH148 ile ayni burc ailesi; Alpha kalite, omur 15 000, mil/burc secenekleri genis | Alpha ile ilgili TR ilan **bulunamadi** |

## KONU 2 - Kaplin

### Piyasa bulgulari

| Urun | Olcu / fiyat | Kaynak | Guven |
|---|---|---|---|
| Motorobit Esnek Kaplin 6.35x8 mm (NEMA23 uyumlu) | 70,56 TL KDV dahil; **O6.35 bir uc, O8 diger uc** (6 mm mil icin gevsek) | https://www.motorobit.com/esnek-kaplin-635x8mm-nema23-uyumlu | AO |
| Motorobit D20L25 Aluminyum Esnek 8x8 mm | O20 x 25 mm | https://www.motorobit.com/d20l25-aluminum-flexible-coupling-8mmx8mm | AO |
| Motorobit Aluminyum Esnek Kaplin 8x10 mm | 70,56 TL KDV dahil | https://www.motorobit.com/aluminyum-esnek-kaplin-8x10mm | AO |
| Motorobit 3D Yazici Kaplin 5x8 mm; Rigid 5x8 | var | https://www.motorobit.com/3d-yazici-kaplin-5mmx8mm , https://www.motorobit.com/5mmx8mm-3d-yazici-rigid-kaplin | AO |
| Direnc.net 3D Yazici Kaplin 6.3x8 mm (DSTK22586) | 132,87 TL KDV dahil; sayfada O ve boy tutarsiz (Dis 6.3?, Ic 8) - sayfa hatali, **boy ve vida bulunamadi** | https://www.direnc.net/3d-yazici-kaplin-63mmx8mm | SS |
| Direnc.net 5x8, 5x5 | var (5x5: 79,39 TL + KDV) | https://www.direnc.net/3d-yazici-kaplin-5mmx8mm-coupling | AO |
| Keskinler D20L25 8x8 | O20 x 25 | https://www.keskinlerelektronik.com/urun/d20l25-aluminyum-esnek-kaplin-8mmx8mm | SS |
| Yurtdisi: D19L25 6x8 (eBay, Ruland vb.) | D19 x L25, iki uc O5/6/6.35/8/10 secenekli; ~3-4 USD | https://www.ebay.de/itm/262246421123 | AO |

- **TR'de dogrudan "6x8 mm" D19L25 esnek kaplin urun sayfasi bulunamadi**; en yakin 6.35x8 (Motorobit). 6.35 mm bore 6 mm mile takildiginda 0.35 mm boslukla yalnizca set vidasina guvenir, 6 mm mil icin onerilmez.
- Set vidasi boyutu: sayfalar belirtmiyor (**bulunamadi**); D19L25 tipinde tipik M3, ancak kaynakla dogrulanmadi.
- Potansiyometre mil uzatma/kaplin (ozel, 6 mm tirtikli mil icin): arama yapilmadi/**bulunamadi**.
- M8 civata notu: hazir kaplinin diger ucu O8 delik; M8 civatanin **duz govdesi (O8)** veya dislinin dis capi (~7.8-8 mm) deligine **girer**, fakat dislinin ucu delikte set vidasiyla tutulacaksa dis tepeleri ezilir; civata bas(O13 altigen)+govde yapilirsa kaplin sadece govdeye oturur. 6 mm mil tirtikli (18T) oldugundan set vidasi tirtigi ezer, yarikli kisma gelecek sekilde sikilmali.
- Esnek kaplin (helisel/sarmal) tek tur aci olcumunde **burulma esnekligi** ekler; aci olcumu icin rijit kaplin (6x8) veya mevcut 3B kaplin daha dogru. Esnek tipte bir miktar donme gecikmesi olabilir.

## Tasarim varsayimiyla karsilastirma

| Olcu | Tasarim degeri | Piyasa/datasheet degeri | Uyumlu mu | Oneri |
|---|---|---|---|---|
| Pot tipi | WH148 B10K L20 | WH148 B10K var; L15 yaygin, L20 ayri varyant (KLS L15/20/25/30) | Kismen (L20 stok riski) | L15 gelirse kaplin/bosluk toleransini kontrol et; ilanda 20 mm yazanini sec |
| Govde capi | 16 | O17 flans (KLS), O16.5 (Alpha) | Hayir (0.5-1 mm buyuk) | Cep/bosluk >=O17.5 olsun; kritik degil, burc ile tutuluyor |
| Govde derinligi | 9.5 | 9.1-9.2 | Evet (guvenli) | 9.5 koru |
| Burc disi | M7x0.75 | M7x0.75 | Evet | - |
| Burc boyu | ~7 | 6.2 (KLS) / 6.5 (Alpha) | Yaklasik | Plaka kalinligi <=5.5 mm (somun icin) tut |
| Mil capi | O6 | O6 (-0.08) | Evet | Kaplin deligi O6.1 uygun |
| Mil tipi | 18T tirtikli yarikli | 18T | Evet | - |
| L olcusu | on yuzden burc dahil 20 | on govde yuzunden (burc omzundan) burc dahil, L +/-0.2 | Evet | Tirtik boyu l = L - 6.2 = 13.8 mm |
| Anti-rotasyon tirnagi | merkezden ~7.9, yuva 2.8x2.6 | 7.8, genislik 2.8, panelde O3 delik/yuva (7.8) | Evet | Yuvayi O3.0 +0.2 ile ac, dibi >=1.2 mm; tirnagi bacagin 90 derece yanina yerlestir |
| Plaka mil deligi | O7.4 | O7.2 (KLS) / O7.5 +0.2 (Alpha) | Evet | 7.4 iyi |
| Bacak yonu | belirsiz / mil yonune bakar mi? | Standart: mile dik radyal, aldaki bukulu: arkaya | Carpma yok (gorunuste) | 2-4 mm yukseklik riski icin bacak tarafina oyuk/yukseltme; gelen parcayi dogrula |
| Somun | - | **bulunamadi** | ? | Gelen somunu kumpasla olc |
| Donme acisi | 300 | 300 +/-5 | Evet | Yazilimda 5 derece marj |
| Lineerlik | - | **bulunamadi** (datasheet yok) | ? | Kalibrasyonla yazilimda duzelt; yuksek hassasiyet icin WDD35D4 |
| Omur | - | 10 000 (KLS) / 15 000 (Alpha) | Ogrenci projesi icin yeterli | - |
| Kaplin (ozel 3B) | O21x24, M8 somun yuvasi, O6.1 mil, M3 set | Hazir: D19L25 6x8; TR'de 6.35x8 mevcut, 6x8 bulunamadi | Alternatif kismen | 3B baski ile devam et; hazir istenirse yurtdisi 6x8 veya 6.35x8'de arada sim koy; M8 civata O8 govdesi deligine girer |
