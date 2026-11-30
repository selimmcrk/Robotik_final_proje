# 02 - Mekanik standart parçalar: piyasa ve ölçü araştırması

Tarih: 2026-11-29. Yöntem: web araması + sayfa okuma. Güven düzeyleri: **[STD]** standart/standart tablosunu yansıtan çok sayıda kaynak, **[KAT]** üretici/dağıtıcı kataloğu, **[SAT]** satıcı sayfası, **[ARA]** arama özeti (doğrulanmamış). Fiyatlar 2026-11 tarihli sayfa/arama özetlerinden; değişkendir, KDV dahil/hariç farkı not edildi. Hiçbir şey satın alınmadı.

Genel sınırlama: Hepsiburada, Trendyol, n11, Koçtaş sayfaları doğrudan okunamadı (HTTP 403); bu sitelerin fiyatları yalnızca arama özetinden gelir (**[ARA]**). Robolink, Direnc.net, Robotistan sayfaları doğrudan okundu (**[SAT]**). civata.com.tr erişilemedi (alan adı çözülmedi); bu satıcı için veri yok.

---

## 1. 608ZZ rulman

| Özellik | Tasarım | Bulunan | Kaynak / güven |
|---|---|---|---|
| d x D x B | 8 x 22 x 7 | 8 x 22 x 7 | Direnc.net, Robolink [SAT]; SKF/NTN/FAG [KAT] |
| İç bilezik omuz da min | ~10 (tasarımda Ø11.5 pul/burç) | da min = 10 | SKF 608-2Z arama özeti [KAT/ARA] |
| Dış bilezik yuva omzu Da max | ~20 (tasarımda yuva dudağı Ø14) | Da max = 20, ra max = 0.3 | SKF 608-2Z arama özeti [KAT/ARA] |
| Dinamik / statik yük | - | Bkz. aşağıdaki not | çelişkili |

**Yük değerleri (çelişki).** Arama özeti iki farklı değer verdi: (a) SKF W 608-2Z (paslanmaz "W" seri) için C = 1.99 kN, C0 = 0.78 kN [RS Online listesi, ARA]; (b) elektrokit SKF tablosu C ≈ 3.4 kN, ve diğer kaynaklarda 608 krom çelik için 3.45 / 1.37 kN [ARA]. PDF metni okunamadı. Sonuç: krom çelik markalı 608 için C ≈ 3.45 kN, C0 ≈ 1.37 kN olması muhtemel ama doğrulanmadı; paslanmaz sürüm yaklaşık yarısı. SKF ürün sayfası çekilemedi (içerik boş geldi). Bu projede (elle hareket, motorsuz) yük çok düşük olduğundan hangisi olursa olsun yeterli; tasarım hesabına girecekse SKF sayfasından teyit edin.

**da / Da karşılaştırması.** Tasarımdaki Ø11.5 iç bileziğe basan pul: da min 10 ≤ 11.5, uygun. (Bir kaynak da max = 12 verdi; tek kaynak, güven düşük. 11.5 < 12 olduğundan yine uygun.) Yuva dudağı Ø14: Da max 20'den küçük ve iç bilezik dış çapından (~12) büyük, yani dönen parçaya değmeden dış bileziği taşır; uygun. Dış bilezik iç omuz çapı (D1) bulunamadı; Ø16 DIN 125 puluna bkz. madde 3.

**TR fiyat / bulunabilirlik: KOLAY.**
- Robolink 3D yazıcı rulmanı 608ZZ: 15.00 TL/adet (havale 14.55; 50+ için 14.25; 100+ için 13.50), "100+ stokta" - https://www.robolinkmarket.com/3d-yazici-rulmani-608zz [SAT]
- Direnc.net 608ZZ: 18.36 TL KDV dahil (15.30 + KDV) - https://www.direnc.net/608-zz-3d-printer-rulmani [SAT]
- Pazar yeri paketleri (arama özeti): n11 "608 2RS 10 adet" 328 TL (~33 TL/adet, 2RS), 50 adet 608ZZ ilanları mevcut; Hepsiburada/Trendyol'da 608ZZ listeleri var [ARA]. Linkler: https://www.hepsiburada.com/608zz-rulman-x-s47240 , https://www.trendyol.com/608zz-rulman-y-s17247
- Yurt dışı referans: ~0.57-0.70 EUR/USD (3DJAKE, Olimex) [SAT].

**Muadil/kalite notu.** Paten/3D yazıcı rulmanları genelde marka belirtilmeyen Çin üretimi (ABEC-1/3 sınıfı iddia edilir). Bu iş (elle hareket, düşük devir, düşük yük) için yeterli; ancak iç bilezik bore toleransı ve radyal boşluk değişken olabilir. SKF/NTN/FAG 608 (RS Online SNR £2.94, NTN Zoro $7.49) çok daha pahalı, gerekmiyor. Kapak türü: ZZ (metal kapak) toz tutmaz ama sürtünmesi düşük; 2RS (lastik) daha çok sürtünür. Projede ZZ doğru seçim.

---

## 2. DIN 931 / ISO 4014 M8x50 ve M8x60 (8.8, kısmi dişli)

**Standart ölçüleri (M8, p = 1.25):**

| Ölçü | Değer | Kaynak / güven |
|---|---|---|
| s (anahtar ağzı) | 13 | Westfield, McMaster [STD] |
| k (baş yüksekliği) | 5.3 nominal (min 5.15) | McMaster 5.3; Westfield min 5.15 [STD] |
| e (köşe çapı) | min 14.38 | Westfield, PGB [STD] |
| b (diş boyu, l ≤ 125) | 22 (= 2d + 6) | Westfield "b min. ≤125 = 22", McMaster "22", Finlandiya listeleri [STD] |
| DIN 931 ile ISO 4014 | M8 için aynı | Wermac: M10, 12, 14, 22 hariç aynı [KAT] |

Not: b standartta referans/asgari bir değerdir; gövde (dişsiz) uzunluğu en fazla l - b = 28 (50'lik) / 38 (60'lık). Dişin gerçek başlangıcı bu değerden **önce** (daha baş tarafında) olabilir, hiçbir zaman daha sonra olamaz. Bu yüzden hesapta "diş başlangıcı ≤ l - b" kullanıldı (en kötü durum).

### Diş kavrama hesabı

**Pitch mafsalı, M8x50.** Baş altından istif: pul 1.6 + rulman 7 + ara pul 3.5 + dil 16 + ara pul 3.5 + rulman 7 + pul 1.6 = **40.2 mm**. Nyloc somun h = 8 → somun 40.2 ... 48.2.
- Diş başlangıcı (en kötü): 50 - 22 = **28 mm**
- Somunun bütün yüksekliği (40.2 ... 48.2) 28'in ötesinde, yani dişli bölgede. Kavrama payı: 40.2 - 28 = **12.2 mm** (dişli bölgede somun öncesi boşluk). Somun tam diş kavrar: EVET.
- Cıvata ucu çıkıntısı: 50 - 48.2 = **1.8 mm** (= 1.44 hatve). Nyloc'un naylon halkasının içinden geçmesi için ucun somun üstünü en az ~1 hatve (1.25) geçmesi beklenir: sağlıyor, ama pay yalnızca 0.55 mm. Boy toleransı (cıvata ±~1 mm mertebesi) ve istif toleransları (rulman 7 -0.12, pullar 1.6 ±0.2 vb.) birlikte bu payı sıfıra indirebilir. **Sınırda; M8x55 önerilir** (çıkıntı 6.8 mm, diş başlangıcı 33 < 40.2 yine tamam) ya da istifte en az 0.5 mm yer açın (ör. ek 0.5-1 mm pul).
- Yan etki: diş başlangıcı 28 ve dil/ara pul sınırı 28.1 çakışıyor; yani ikinci ara pul (28.1-31.6), ikinci rulman (31.6-38.6) ve pul (38.6-40.2) cıvatanın **dişli** kısmı üzerinde duruyor (12.2 mm). Rulman iç deliği (8 mm) diş tepelerine (Ø7.76-7.94) oturur; kayma/boşluk 8.8 kalite tipik gövde (Ø ~7.78-8.00) ile de 0.02-0.22 mm civarı. Pitch ekseni için tolere edilebilir ama rulman radyal oyunu cıvata gövde toleransına bağlı; hassas oturma gerekiyorsa Ø8 h6 mil/ayar pimi ya da burç kullanın.

**Taban, M8x60.** Kenetleme Y 50.4 -> 94 = **43.6 mm**; somun 43.6 ... 51.9 (yuva 94-102.3 = 8.3 mm).
- Diş başlangıcı (en kötü): 60 - 22 = **38 mm** < 43.6: somunun tamamı dişte, pay 5.6 mm. Tam diş kavraması: EVET.
- Cıvata ucu çıkıntısı: 60 - 51.9 = **8.1 mm**. Mekanik olarak sorun yok (naylon halkayı geçer) ama somun yuvası 102.3'te bitiyorsa uç yuvanın ötesine 8.1 mm çıkar: o noktada deliğin/boşluğun açık olması gerekir. Gerekirse M8x55 (çıkıntı 3.1 mm, diş başlangıcı 33 < 43.6 uygun). M8x55 TR'de bulunuyor mu doğrulanmadı.
- Çekme/kesme: tabanda cıvata gövdesi dişsiz kısımda (50.4 ... 98) yüklenir; 8.8'de çekme 800 MPa, akma 640 MPa [ARA, TR satıcı özetleri].

**TR bulunabilirlik.**
- Hepsiburada/Çiçeksepeti/n11'de M8 DIN 931 8.8 cıvata bol: Çetin M8x80, M8x200 (DIN 931, yarım diş) [ARA]; Şenzen M8x50 8.8 siyah 10'lu paket; Norm "8x130 DIN931 50 adet". **M8x50 ve M8x60 için kısmi dişli (DIN 931) ilanı bulundu ama bir kısmı satıcı tarafından "stoğa göre DIN 931 veya DIN 933 gönderilecektir" şeklinde yazılmış.** Doğrulanmış tam DIN 931 M8x50 ilanı bulunamadı.
  - M8x60: n11 "M8x60 Din 931 8.8 Kalite Çelik Civata Siyah" https://www.n11.com/urun/m8x60-din-931-88-kalite-celik-civata-siyah-52163445 (fiyat okunamadı) [ARA]
  - M8x50: https://www.hepsiburada.com/senzen-m8x50-anahtar-basli-civata-8-8-siyah-1-paket-10-adet-pm-HBC00004XBIKC (DIN 931 ya da 933 olabilir; fiyat okunamadı) [ARA]
  - Fiyat referansları: Çiçeksepeti M8x60 100 adet ~914 TL; Hepsiburada Norm DIN933 M8x50 100 adet 925 TL (tam diş) => ~9 TL/adet [ARA].
- Bulunabilirlik: **ORTA** (cıvata kolay bulunur; DIN 931 yarım diş teyidi ve küçük adet için paket 10-25 adet satılması sorun).
- **DIN 933 / ISO 4017 (tam dişli): KOLAY** (M8x50, M8x60 çok ilan var). Ancak bu projede tam dişli cıvata önerilmez: rulman iç deliği diş tepelerinde döner, gövde dişsiz (Ø8) değil, kesme dayanımı ve rulman oturması kötüleşir. Mecbur kalınırsa rulman altına/ile ayar burcu kullanın.

**Öneri:** M8x50 yerine pitch'te M8x55; taban M8x60 kalsın. Sipariş notu: "DIN 931 / ISO 4014, yarım dişli, 8.8, kısmi diş" ve satıcıdan DIN 933 yerine geçmeyeceğini yazılı teyit isteyin.

---

## 3. DIN 985 M8 nyloc ve pullar (DIN 125-A, DIN 433)

**DIN 985 M8:** s = 13, toplam yükseklik h(m) = **8** [KAT/ARA: B&Q "Total Thickness 8 mm, hexagon height 5.5"; Zoro/RS ürün adlarında "8 mm Ht"]. Yani tasarımdaki h = 8 doğru; metal altıgen gövde 5.5, geri kalanı naylon halka kubbesi. DIN 985 yerini ISO 10511 (alçak tip, 8 mm M8'de) almıştır. Köşe çapı e için kaynak bulunamadı (M8 altıgen için genelde ~14.4, [STD], doğrulanmadı).
- TR adı: "fiberli somun". **KOLAY.** Örnekler: Koçtaş İlta Life M8 fiberli çelik somun 50 adet DIN 985 ~397 TL (~8 TL/adet) https://www.koctas.com.tr/ilta-life-m8-fiberli-celik-somun-50-adet-din-985/p/5001712528 ; Can M8 DIN 985 25 adet https://www.hepsiburada.com/can-m8-din-985-fiberli-somun-25-adet-pm-HB00000GTEAP ; Ayaz M8 100 adet https://www.n11.com/urun/ayaz-m8-fiberli-somun-100-adet-din-985-7219022 ; Çiçeksepeti 20 adet https://www.ciceksepeti.com/m8-fiberli-somun-din-985-20-adet-kcm42513631 [ARA; fiyatlar özetten].

**DIN 125-A M8: 8.4 x 16 x 1.6** [STD: Würth, RS, ehorst, lemu]. TR: Norm DIN 125 M8 galvaniz 100 adet (Trendyol), Gijontek, Değirmenci, "Ayaz M8 çelik pul 100 adet DIN 125" 147.78 TL (~1.5 TL/adet) [ARA]. **KOLAY.**
**DIN 433 (ISO 7092) M8: 8.4 x 15 x 1.6** [STD: McMaster, Aspen Fasteners spec: dış çap min 14.57, kalınlık 1.4-1.8]. TR'de DIN 433 M8 için ilan **bulunamadı** (arama sonuç vermedi). Bulunabilirlik: **ZOR/belirsiz**; "küçük pul / ince pul / M8 DIN 433" diye ayrıca aranmalı. Yedek: DIN 125-A (16 mm) kullanın.

**Tasarım yorumu:** Ø16 DIN 125-A, 608'in yüzünde iç bileziğin (Ø ~10-12) üstünden geçip dış bileziğin iç omzuna ya da kapağına yaklaşır; SKF'den D1/dış bilezik iç omuz çapı bulunamadı. Tasarımın Ø11.5 pul/burcu rulman için doğru; 1.6 mm'lik DIN 125 pulunu rulmanın üzerine doğrudan koymayın, Ø11.5 burç/ara pul kullanın ya da DIN 433 (Ø15) denenebilir; güven için D1 değerini SKF sayfasından alın.

---

## 4. M3 vidalar, set vidaları, ısıl gömme somun

**DIN 912 M3 (ISO 4762):** baş Ø5.5 (tol. +0/-0.18), baş yüksekliği 3 (+0/-0.14), alyen **2.5**, soket derinliği 1.3 - McMaster, Accu [STD]. Tasarımla birebir uyumlu. 12.9 sınıfta baş Ø5.68'e kadar çıkabilir (Accu) - Ø5.5'e güvenmeyin, yuvaya Ø5.8-6.0 boşluk bırakın.
- M3x30: Koçtaş İlta Life 8.8 siyah 3x30 50 adet 699 TL (~14 TL/adet, pahalı) https://www.koctas.com.tr/ilta-life-imbus-siyah-celik-civata-din-912-8-8-kalite-3x30-mm-50-adet/p/5002022692 ; Marinox A2 M3 paslanmaz (M3x30, M3x40 seçenekli) 50 adet 549 TL https://www.hepsiburada.com/marinox-m3-paslanmaz-imbus-civata-din912-a2-aisi-304-kalite-p-HBCV0000EQYFVG [ARA].
- M3x40: Koçtaş "3x40 imbus DIN 912 A2/70 10 adet" ve n11 paslanmaz 50 adet mevcut (fiyat okunamadı); aynı ailede 3x45 10 adet 300 TL, 3x50 10 adet 310 TL (~30 TL/adet) [ARA].
- Bulunabilirlik: **KOLAY** (M3x30), **KOLAY-ORTA** (M3x40). M3x40 paslanmaz (A2) pahalıdır; 8.8/12.9 siyah daha ucuz olabilir.

**DIN 916 M3 (ISO 4029, çukur uçlu set vida):** anahtar **s = 1.5** (2.5 DEĞİL), çukur uç çapı ~1.15-1.4, minimum alyen derinliği t = 1.2 (M3x4) - Fabory, TME veri sayfası [KAT]. Tasarım notunda "alyen 2.5" sadece DIN 912 için geçerli; set vidayı 1.5 mm alyenle sıkacaksınız.
- **M3x4 TR'de var:** Robotistan "M3 4mm Setskur" 0.80 TL + KDV (0.96 TL), 10'lu, **ancak tükendi** (paket mi birim fiyat mı belirsiz) https://www.robotistan.com/m3-4mm-setskur-civata [SAT]; Hepsiburada M3x4 siyah 20 adet [ARA]; Venoa 540 parça kit (M3x4/5/8 her biri 20 adet) https://www.hepsiburada.com/venoa-ps540-paslanmaz-setskur-vida-seti-m3-m4-m5-cantali-540-parca-pm-HBC000076PPW1 [ARA].
- **M3x5:** Robotistan 1.10 TL, https://www.robotistan.com/m3-3mm-setskur-bolt-screw-pin-10-pcs sayfasından listeli; Trendyol Norm DIN 916 14.9 M3x5 100 adet https://www.trendyol.com/pd/norm/din-916-14-9-kalite-setskur-icten-altigen-konik-uclu-civata-100-adet-boy-x5-cap-m3-p-957334140 [SAT/ARA]. **M3x8** Robotistan'da set vida olarak yok; Trendyol Norm A2 M3x8 100 adet var.
- **Uyarı (uç tipi):** Trendyol başlıkları DIN 916'yı "konik uçlu" diye yazıyor; Robotistan "konik yapıda sivri" diyor. DIN 916 çukur uçludur, DIN 914 konik uçludur. Sipariş etmeden uç tipini teyit edin.
- **Taşma hesabı (duvar 3.95, izin ~1.5 mm taşma):** M3x4: taşma 4 - 3.95 = 0.05 mm (vida neredeyse hiç taşmaz, lokmayı sıkamayabilir - toleransla temassız kalabilir). **M3x5: 5 - 3.95 = 1.05 mm (≤ 1.5, uygun).** M3x8 taşma 4.05 > 1.5, kullanılamaz. **Öneri: M3x5** (M3x4 de TR'de var ama stok zayıf ve taşma yetersiz).

**M3 ısıl gömme somun (heat-set insert):** CNC Kitchen standart M3 = **M3 x 5.7 mm**, pirinç, 100 adet $10.99 - Prusa/CNC Kitchen mağazası [KAT]. Dış çap/delik tablosu görsel olduğundan okunamadı. Delik çapı önerileri: 4.0 mm (Accu: PLA/PETG/ABS için tipik M3 insert pilot deliği, max dış çap 4.4) [KAT]; CNC Kitchen kopyası 4.5 mm diyor (resmi olmayan yansıma, güven düşük). **Öneri: delik Ø4.0 ile başlayın, test kuponuyla 4.0-4.5 arasında deneyin; derinlik ≥ insert boyu + 0.5-1 mm.** M3x4x5 (yani M3, boy 5, dış çap 4) adlı satıcı ilanları da var; bunlar CNC Kitchen M3x5.7'den farklıdır, delik/derinlik tasarımı değişir.
- TR: Robolink M3x5.75 pirinç insert 10 adet 73.50 TL (~7.35 TL/adet; "100+ stokta") https://www.robolinkmarket.com/m3x575mm-pirinc-insert-10-adet [SAT]; Trendyol Ceksan M3 insert 50 adet 319.90 TL, 100 adet 509.90 TL (~5.1-6.4 TL/adet; boy yazmıyor) https://www.trendyol.com/ceksan/m3-insert-cakma-somun-ic-somun-princ-somun-100-adet-p-333720832 ; Jewval M3x5x4 50 adet https://www.trendyol.com/pd/jewval/m3-ic-somun-insert-cakma-somunu-m-3-pirinc-somunlari-50-adet-m3-somun-3x5x4-p-45282584 [ARA]. 460 parça insert seti + yerleştirme aparatı https://www.trendyol.com/ticaro/460-adet-pirinc-insert-somun-seti-isil-yerlestirme-disli-insert-m2-m2-5-m3-m4-m5-m6-heat-set-insert-3d-yazici-plastik-cakma-somun-gomme-somun-p-1159267056 [ARA].
- Bulunabilirlik: **KOLAY**. Isıl işlem için havya ucu gerekir (lehim havyası + insert ucu).
- **Karşılaştırma:** Plastiğe doğrudan M3 diş açma (Ø2.6 delik) tekrar sökme-takmada diş yer; set vida ve dil bağlantısında özellikle bu risk yüksek. Insert önerilir: ~7 TL/adet, set vida duvarında duvar kalınlığı 3.95 insert boyu 5.7 mm'den kısa kalır, bu yüzden **insert kullanımı için duvar ≥ 6.5-7 mm gerekir (3.95 yetmez)**. Duvar kalınlaştırılamıyorsa kısa insert (M3x4-5 mm, Dış Ø~4-4.6) ya da somun cebi (altıgen cep + M3 somun) daha uygun.

---

## 5. Ø3 x 30 çelik pim

- **DIN 6325** (sertleştirilmiş silindirik pim, tolerans m6; bir TR ilanı h6 diyor, 58-62 HRC) ve **ISO 2338** (tolerans m6/h8) farklıdır. Standart tabloları okunamadı; "DIN 6325 m6, ISO 2338 h8" bilgisi bu araştırmada doğrulanmadı. TR'de **Ø3x30 için doğrudan ilan bulunamadı**; yalnızca Hepsiburada'da Eksmold 12x30 DIN 6325 (Ø12, 58-62 HRC, h6) var: https://www.hepsiburada.com/eksmold-12x30-duz-tespit-pimi-din6325-pm-HBC0000AXSVS3 (kaynak tek satıcı [SAT/ARA]).
- Alternatif (kolay): 304 paslanmaz Ø3 çubuk (50 cm / 1 m) - Hepsiburada https://www.hepsiburada.com/paslanmaz-cubuk-mil-3mm-50-cm-boylarda-304-kalite-adet-seciniz-pm-HBC0000E4LDTX , Trendyol PÇS 304 Ø3 1 m https://www.trendyol.com/pcs-paslanmaz/paslanmaz-celik-304-cubuk-mil-o-3-mm-1-metre-p-122506943 ; n11 krom mil 3 mm 246.50 TL (muhtemelen 1 m) [ARA]. 30 mm'ye kesmek gerekir (taşlama/kesme). 304 paslanmaz çubuk sertleştirilmemiş, mildir (çekilmiş, tolerans h9-h11 civarı).
- **Gümüş çelik (silver steel) Ø3:** TR'de bu isimle bulunamadı (araştırma sonucu yok). Alternatifler: ejektör pimi, ölçü pimi, 3 mm çelik kaynak teli. "Silindirik pim 3x30 DIN 7 / DIN 6325" için endüstriyel bağlantı elemanı bayisi gerekebilir.
- 3D yazıcı mili olarak Ø3: Robolink/Robotistan'da 3 mm krom mil yok (6, 8, 10 mm var). Bulunabilirlik: **ZOR** (3x30 hazır sertleştirilmiş pim), **ORTA** (3 mm paslanmaz çubuk keserek).
- **Öneri:** pimi M3 cıvata gövdesiyle (örn. M3x30 DIN 912) değiştirmek veya 304 Ø3 çubuğu kesmek. İç delik toleransı pim m6/h8 için 3D baskıda zaten +0.1-0.2 boşluk/sıkı geçme gerekir; pim sertliği kritik değil.

---

## 6. M4x20 YHB ve DIN 9021 M4 pul

- **M4x20 YHB:** "ahşap vidası" ile "YHB" aynı şey değildir. YHB = yıldız havşa başlı **metrik** vida (M4 diş); "sunta/ahşap vidası 4x20" kendinden kılavuzlu ahşap vidasıdır. Tasarımda hangisi isteniyor netleştirin. Her ikisi de TR'de **KOLAY**: Hepsiburada "YHB Sunta Vidası 4x20 mm" https://www.hepsiburada.com/yhb-sunta-vidasi-4x20-mm-pm-HB00000KY9UY ; Robolink M4 YHB set (20 adet M4x20 + 100 pul) 451.50 TL, 9 stokta https://www.robolinkmarket.com/m4-yhb-vida-somun-ve-pul-seti-390-parca [SAT]. Ahşaba vidalanacaksa sunta/ahşap vidası, somunlu bağlantıysa M4 YHB metrik.
- **DIN 9021 M4: 4.3 x 12 x 1.0** (kalınlık 0.9-1.1) - McMaster, Westfield [STD]. Tasarımla uyumlu. TR'de DIN 9021 M4 için doğrudan ilan **bulunamadı**; Robolink set pulları ölçü belirtmiyor. "M4 geniş pul / büyük pul DIN 9021" araması gerekir. Bulunabilirlik: **ORTA**. Yedek: DIN 125 M4 (4.3 x 9 x 0.8) daha küçük çaplı; basma alanı azalır.

---

## 7. Esnek kaplin D19 L25 (6x8 ve 5x8) - bilgi amaçlı

| Ürün | Dış çap | Boy | Malzeme | Fiyat | Kaynak |
|---|---|---|---|---|---|
| 6x8 Robolink | 19 | 25 | Alüminyum, 16 g | 81.00 TL (havale 78.57) | https://www.robolinkmarket.com/3d-printer-esnek-kaplin-6x8mm-coupler [SAT]; listede "tükendi" işaretli |
| 5x8 Robolink | 19 | 25 | Alüminyum | 75.00 TL (havale 72.75) | https://www.robolinkmarket.com/3d-printer-kaplin-5x8mm-coupler [SAT]; stok belirsiz |
| 5x8 Robotistan | 18 (sayfada) | 25 | Alüminyum | 68.21 TL KDV dahil, stokta yok | https://www.robotistan.com/flexible-coupling-5x8mm-d19l25 [ARA] |
| 5x8 Motorobit / Hepsiburada / n11 | 19 | 25 | Alüminyum | n11 3D Yazıcı Kaplin 5x8x25; Motorobit 4 adet M3 montaj vidası içerir | https://www.motorobit.com/3d-printer-coupling-5mmx8mm [ARA] |
| D19L25 çok delikli (Hepsiburada) | 19 | 25 | Alüminyum | 419.90 TL | [ARA] |

- Set vidası boyutu hiçbir sayfada yazmıyor; tipik olarak M3 (motorobit "4 adet M3 montaj vidası" diyor) - M3 olduğuna dair doğrudan kaynak yok.
- Satıcıda "yarı esnek/rigid" ve "hassas (poliüretan) 270 TL" kaplinler de var; "esnek" ibaresini kontrol edin (Robolink 5x8 rigid kaplin ayrı ürün).
- Pot kaplini alternatifi: Potansiyometre mili (6 mm) ile 8 mm mil arası: 6x8 uyuyor; fiyat 70-80 TL. Hafif/ucuz seçenek 3D baskı kaplin veya kelepçe bağlantısı olabilir. Bulunabilirlik: **KOLAY** (5x8), **KOLAY-ORTA** (6x8, stok durumu değişken).

---

## Uyumsuzluklar ve değişiklik önerileri (özet)

1. M8x50 pitch cıvatası: diş kavraması tamam (somun 40.2-48.2, diş ≤28'den başlıyor) ama uç çıkıntısı yalnızca **1.8 mm** (min ~1.25); toleransla sınırda. **M8x55'e geçin** ya da 0.5-1 mm ek pay bırakın.
2. M8x60 taban: kavrama tamam (diş ≤38, somun 43.6-51.9); uç somunun 8.1 mm ötesine çıkıyor, yuvanın arkasında boşluk olmalı; M8x55 alternatif.
3. Pitch'te ikinci rulman + 2 ara pul diş üzerinde duruyor (12.2 mm); gövde Ø8 yerine diş tepesi - rulman oturması gevşek olabilir; hassasiyet gerekiyorsa burç.
4. DIN 433 M8 TR'de bulunamadı; DIN 125-A (Ø16) kullanın; rulman yüzü için Ø11.5 burç gerekli.
5. DIN 916 M3 alyen **1.5 mm** (2.5 değil). M3x4 mevcut ama stoksuz; **M3x5 önerilir** (taşma 1.05 mm). "Konik uçlu" ilanlar DIN 914 olabilir.
6. Insert: M3x5.7 için duvar 3.95 yetersiz (≥ 6.5-7 mm); kısa insert (M3x4-5) veya cepli somun düşünün; delik Ø4.0 başlangıç.
7. Ø3x30 sertleştirilmiş pim TR'de bulunamadı; 304 Ø3 çubuğu kesin ya da M3 cıvata kullanın.
8. M4x20 "ahşap" mi "YHB" mi netleştirin; DIN 9021 M4 TR'de bulunamadı (özel arayın).
9. 608 yük değerleri çelişkili (3.45/1.37 kN muhtemel krom çelik; 1.99/0.78 paslanmaz W seri). SKF sayfasından teyit önerilir, bu uygulama için yük ihmal edilebilir.
10. Bulunamayanlar: civata.com.tr (erişim yok), DIN 433 M8 TR, DIN 9021 M4 TR, Ø3x30 DIN 6325 TR, D1 (dış bilezik iç omuz çapı), insert dış çapı/delik tablosu (resim).
