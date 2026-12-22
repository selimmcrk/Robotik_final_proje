# Proje Durumu ve Yapılacaklar

Son güncelleme: **2026-12-23** (sürüm 1.8.2)

Projeyi devralan biri için özet: neler bitti, fiziksel kolda neler bulundu, sırada ne var.
Projenin baştan sona öyküsü [PROJE_HIKAYESI.md](PROJE_HIKAYESI.md) dosyasında. Kalibrasyonun nasıl yapılacağı ayrıntılı olarak [KALIBRASYON_REHBERI.md](KALIBRASYON_REHBERI.md) dosyasında.

> ## Kaldığımız yer (2026-12-22)
> * **Dört eksen de kalibre edildi** (potlar sökülüp takıldıktan sonra baştan). Değerler kartın EEPROM'unda, tablo §2.7'de.
> * **Kol dimdik yukarıdayken dört açı da 0** (v1.7.0). Sıfırlamak için kolu dimdik tutup **SIFIRLA'ya 3 s basın**, bilgisayar gerekmez.
> * **Kalan:** A–B mesafe doğrulaması. Son ölçümlerde 100 mm, ≈ 95 mm çıktı.
>   Kaplin kayması 2026-12-23'teki gezdirme testinde görülmedi. SIFIRLA sonrası mesafe yeniden ölçülmedi. Üç işaret testinde kart, 295 mm'yi 285 mm ölçtü (**≈ %3.4 kısa**).
>   Bu, uç masaya dayalıyken oldu; nedeni kesinleşmedi (§2.7). L1–L3 de henüz ölçülmedi.
> * **Kol uç pimi olmadan kullanılıyor.** Firmware'de L4 = 80 mm. Pim takılırsa 90 yapılmalı.
> * **Tabanı sola 95°'den fazla çevirmeyin**, pot ucuna dayanıyor.
> * **Firmware'i doğrulamalı yükleyin** (`arduino-cli upload --verify`), nedeni §2.7'de.
> * Ham kayıtlar: [2026-12-22](kalibrasyon_kayitlari/2026-12-22_oturum.md), [2026-12-20](kalibrasyon_kayitlari/2026-12-20_oturum.md) (geçersiz, potlar sonradan söküldü).

---

## 1. Tamamlananlar

| İş | Durum | Kaynak |
|---|---|---|
| Tasarım şartnamesi, kinematik, çalışma alanı, hata bütçesi | Bitti | `docs/TASARIM_SPEC.md`, `pc/` |
| Parametrik CAD (SolidWorks API üreteci), STL ve STEP | Bitti (R7) | `cad/uretec/RobotKolUretec.cs` |
| Parçaların siparişi ve 3D baskı | Bitti | `siparis/` |
| **Fiziksel montaj** (taban, kolon, Kol-1, Kol-2, uç efektör, rulmanlar, miller, kaplinler) | **Bitti** | Rapor §3 |
| **Elektronik: kablolama ve lehim** (4 pot, 2 buton, LCD 2004 I²C, Arduino Uno) | **Bitti** | `firmware/BAGLANTI.md` |
| Firmware (`kol_pot.ino`, LCD destekli), karta yüklü | Bitti | `firmware/kol_pot/` |
| Kalibrasyon yardımcı betiği | Bitti (1.5.0) | `pc/kalib_oku.py` |
| **Yazılımsal kalibrasyon firmware'i** (seri komutla sıfır/kazanç/işaret, EEPROM; uca dayanma uyarısı), karta yüklü | **Bitti (1.6.0)** | `firmware/kol_pot/` |
| **Kalibrasyon: dört eksen** | **Bitti** (2026-12-22, §2.7); mesafe doğrulaması kaldı | `docs/KALIBRASYON_REHBERI.md` |

**Tasarımdan farklar (fotoğraflarla görüldü, [fotograflar/](fotograflar/)):** KAYDET düğmesi uç efektörde değil, kutu kapağında SIFIRLA'nın yanında; kutu kapağı kırmızı yerine siyah; taban ahşap bir levhaya vidalı.

**Kartın hesabı kontrol edildi:** Fotoğraftaki T1 = 14.5, T2 = 35.6, T3 = 117.9, T4 = −7.0 için formül (−193.4; −50.0; 138.1) verir, ekran bununla 1 mm içinde aynı. Bu yalnız hesabı doğrular, açıların doğruluğunu değil.

Projede kalan tek büyük iş mesafe doğrulaması (§4, madde 1–2).

---

## 2. Fiziksel kolda bulunanlar (2026-12-19 oturumu)

Ölçümler Arduino Uno (CH340, COM10) üzerinden `pc/kalib_oku.py` ile alındı. Firmware'de kazançlar varsayılan değerdeydi
(300/1023 = 0.29326 °/adım), işaretlerin hepsi +1'di.

### 2.1 Gürültü normal
Kol hiç oynatılmadan 10 s boyunca `J` satırındaki açıların oynaması:

| Eksen | T1 | T2 | T3 | T4 |
|---|---|---|---|---|
| Oynama (max − min) | 0.09° | 0.18° | 0.10° | 0.08° |
| Ham değerin std'si | 0.10 | 0.17 | 0.06 | 0.05 adım |

Kol dururken LCD'deki küçük oynama bu titremeden kaynaklanır ve **bir arıza değildir**. Uçtaki etkisi ≈ 1 mm'den azdır.
İstenirse firmware'e küçük bir ölü bant eklenebilir (yapılacaklar 9).

### 2.2 Pitch potları ortalanmadan sıkılmıştı
Kol tamamen dik pozdayken (θ2 = 90°, θ3 = θ4 = 0) okunan ham değerler. Bu pozda üç pot da ≈ 512 göstermeliydi:

| Eksen | Ham | Ortadan sapma | Sonuç |
|---|---|---|---|
| θ2 omuz | 350 | −162 adım ≈ 47° | Çalışma aralığının bir ucunda ≈ 15–26° pot uca dayanıyor |
| θ3 dirsek | 380 | −132 adım ≈ 39° | ≈ 6–17° dayanıyor |
| θ4 bilek | 689 | +177 adım ≈ 52° | ≈ 20–30° dayanıyor |

(Aralıklar potun elektriksel açısına göre değişir: 300° ise küçük değer, 270° ise büyük değer.)

İlk okumada kol garip bir pozdaydı ve omuz ham değeri ≈ 1 çıktı. Bu bir kablo arızası değildi, pot o pozda uca dayanmıştı.
Kol dik poza alınınca değer 350'ye çıktı.

**Yapılan:** Potları kaplinde yeniden ortalama işine başlandı. Rehberdeki yöntem: kol dikken pot tarafındaki set vidası gevşetilir,
pot mili çevrilerek ham ≈ 512 yapılır. Oturumun sonunda alınan, kol pozu bilinmeyen bir okumada omuz 499, bilek 473, dirsek 315 idi.
Yani omuz ve bilek ayarlanmış olabilir, dirsek henüz ayarlanmamış görünüyor.

**Sonuç (2026-12-20):** Fiziksel ortalama denendi. Ama set vidası sıkılırken pot mili her seferinde kayıyor ve ayar bozuluyordu.
Bu yüzden fiziksel ortalamadan vazgeçildi, kalibrasyon yazılıma taşındı (v1.6.0, bkz. 2.5).
Potun tam ortada olması artık gerekmiyor; tek şart, çalışma aralığında uca dayanmaması.

### 2.3 EEPROM'daki eski sıfır kaydı (çözüldü)
`ham_sifir = 58.09, 315.04, 393.24, 687.35`. Potlar ortalanmadan önce SIFIRLA'ya uzun basılınca alınmıştı.
LCD'de dururken T1 ≈ 179° görünmesinin nedeni buydu. 2026-12-20'de yazılımsal sıfırla değiştirildi (2.5).

### 2.4 Taban potu
* Taban potu kaplin miline ulaşıyor, ama **kaplinin set vidalarına ulaşmak mümkün değildi** (bkz. 3.1).
  Tabana elle bir erişim deliği delindi; vidalara bu delikten ulaşıldı.
* Oturumun sonundaki okumalarda taban ham değeri büyük oynadı: bir okumada ≈ 1, bir okumada std ≈ 19.
  Bu okumalar sırasında taban elle dönüyor olabilir. Yine de taban kaplininin pot milini **gerçekten sıkı tuttuğu doğrulanmadı.**
  Rehberin Adım 1–3'ünde ilk kontrol edilecek eksen bu.
* 2026-12-20'de kol dik ve taban ileri bakarken taban ham değeri **274** idi, yani ortadan ≈ 70–80° uzakta.
  Bu yüzden taban bir yönde ≈ 75–80°'den sonra potun ucuna dayanacak. Hangi yönde olduğu Adım 2 taramasıyla belirlenecek.
  Firmware bu bölgede LCD'de `!` gösterir. Koordinat tablası güvenli bölgede kullanılabilir ya da pot erişim deliğinden yeniden ortalanabilir.

### 2.5 Yazılımsal kalibrasyon (firmware v1.6.0, 2026-12-20)
* Firmware'e seri komutlar eklendi:
  * `sN=A`: tek eksen sıfırı.
  * `pN=A`: iki nokta kazanç ve işaret.
  * `kN=G`, `iN=±1`, `v=1`.
* Değerler EEPROM kaydı sürüm 2'de saklanıyor. Eski sürüm 1 kaydı açılışta otomatik taşındı (kartta doğrulandı).
* Kart: Arduino Uno. Derleme `arduino-cli` ile: program %67, RAM %66, uyarı yok. Yükleme COM10 üzerinden.
* **Alınan sıfır:** Kol tamamen dik, taban ileri bakarken `s1=0 s2=90 s3=0 s4=0` gönderildi:

  | Eksen | T1 | T2 | T3 | T4 |
  |---|---|---|---|---|
  | Dik pozdaki ham | 274.2 | 506.0 | 555.9 | 529.3 |
  | ham_sıfır (EEPROM) | 274.19 | 198.97 | 555.94 | 529.25 |

  Kart resetlendikten sonra değerlerin korunduğu doğrulandı.
* **Henüz yapılmadı:** Kazanç ve işaret varsayılanda (0.29326, +1). Yani yön ve ölçek **doğrulanmadı**.
  Özellikle T2'nin ham_sıfırı, işaret varsayımıyla hesaplandı: işaret yanlışsa Kol-1 yatayken T2 0 yerine 180 gösterir.
  Rehberin Adım 3'ü (her eksende iki nokta, `pN=A`) bunu düzeltir.

### 2.6 Kalibrasyon oturumu (2026-12-20)
> Bu değerler artık **geçersiz**: potlar sonradan sökülüp takıldı. Güncel tablo §2.7'de.

Ham kayıt: [kalibrasyon_kayitlari/2026-12-20_oturum.md](kalibrasyon_kayitlari/2026-12-20_oturum.md).
Yöntem: rehber Adım 3, iki nokta (`pN=A`), telefon eğim ölçeri. Komutlar `pc/kalib_oku.py --dinle` ile tek port oturumunda gönderildi.

**Kartın EEPROM'undaki değerler (oturum sonu, `r` çıktısı):**

| Eksen | KAZANÇ (°/adım) | Pot açısı | İŞARET | ham_sıfır | Noktalar | Durum |
|---|---|---|---|---|---|---|
| T1 taban | 0.26487 | — | +1 | 371.74 | 0° ham 371.7; "90°" ham 583.6 | **Geçici.** Kaplin kayıyor |
| T2 omuz | 0.26473 | ≈ 271° | −1 | 845.88 | 90° ham 505.9; 0° ham 845.9 | Kalibre |
| T3 dirsek | 0.26045 | ≈ 266° | −1 | 550.02 | 0° ham 550.0; −90° ham 895.6 | Kalibre |
| T4 bilek | 0.26942 | ≈ 276° | −1 | 523.74 | 0° ham 523.7; −90° ham 857.9 | Kalibre |

* **Uca dayanma (hesapla):**
  * Omuz: tüm aralıkta (−27.7…207.7°) ham 61…950.
  * Dirsek: ±117.7°'de ham 98…1002. Öne tam bükmede sınıra (1023) yakın, ama içeride.
  * Bilek: ham 87…961.
* **Üç pitch potunun işareti −1:** Potlar şartnamedeki pozitif yöne göre ters takılı. Varsayılan +1 ile açılar ters çıkacaktı.
* **Omuz kontrolü:** Kalibrasyondan sonra kol "dik" dururken T2 ≈ 94.5° okundu. Kol-1 o sırada 4–5° geriye yatık olabilir.
  Doğrulamada (yapılacaklar 6) telefonla kontrol edilmeli.
* **Dirsekte yanlış ilk nokta:** İlk `p3=0` gönderildiğinde Kol-2 aslında öne yataydı (ham 896). Doğru pozda (ham 550) yeniden gönderildi ve eskisinin yerine geçti.
  Ham 896'nın daha sonra "öne yatay" ölçümüyle (895.6) aynı çıkması, kaplinin kaymadığını doğruluyor.
* **Taban, kaplin kayması:**
  * Taban "ileri"den "90° sola" çevrilince ham değer yalnız 212 adım değişti. Bu, diğer potların kazancıyla ≈ 57° eder; kart kazancı 0.42208 (≈ 432°'lik pot) hesapladı. Fiziksel olarak mümkün değil.
  * Taban tekrar "ileri" getirilince ham değer 371.7 yerine 343.8 okundu (≈ 7° geri dönüş farkı).
  * Sonuç: pot mili tabanla birlikte tam dönmüyor. Kullanıcı da potun kapline tam oturmadığını gözlemledi.
  * Hatalı kazanç yerine EEPROM'a geçici olarak `k1=0.26487` yazıldı.
* **Firmware düzeltmesi (v1.6.1):** Kazanç kabul sınırı 0.5×…2× yerine 0.75×…1.20× varsayılan (≈ 0.22–0.35 °/adım) yapıldı.
  Böylece kayan kaplinin 0.422'si artık reddediliyor.
* **Kartın sürekli yeniden başlaması:**
  * v1.6.0'ın ilk yüklemesinden sonra kart ≈ 1.3 s'de bir kendini yeniden başlatıyordu ve hiç `J` satırı göndermiyordu.
  * Hata ayıklama satırlarıyla yüklenen kopya kararlıydı; aynı kod yeniden yüklenince de kararlı çalıştı: 30 s'de tek açılış, 20 Hz `J`.
  * Neden bulunamadı. En olası açıklama bozuk bir ilk yükleme. v1.6.1 yüklemesi de kararlı: 12 s'de tek açılış, EEPROM korundu.

### 2.7 Yeniden kalibrasyon (2026-12-22)
Dört pot sökülüp takıldığı için kalibrasyon baştan yapıldı. Ham kayıt: [kalibrasyon_kayitlari/2026-12-22_oturum.md](kalibrasyon_kayitlari/2026-12-22_oturum.md).

**Kartın EEPROM'undaki güncel değerler:**

| Eksen | KAZANÇ (°/adım) | Pot açısı | İŞARET | ham_sıfır | Dayanak |
|---|---|---|---|---|---|
| T1 taban | 0.26379 | ≈ 270° | +1 | 657.38 | Üç işaret + cetvel (aşağıda) |
| T2 omuz | 0.26017 | ≈ 266° | −1 | **498.82** (dikte) | Dik ham 492.1, öne yatay ham 838.0. Mesafelere göre +1.8° düzeltildi, sonra v1.7.0 ile sıfır dik konuma taşındı. 2026-12-23'te kol dimdikken SIFIRLA ile dört sıfır da yeniden alındı; yeni ham_sıfır değerleri (dört eksen) karttan henüz okunmadı |
| T3 dirsek | 0.26030 | ≈ 266° | −1 | 528.23 | 0° ham 528.2; −90° ham 874.0 |
| T4 bilek | 0.26623 | ≈ 272° | −1 | 525.28 | 0° ham 525.3; −90° ham 863.3 |

* **Taban, üç işaret yöntemi:** Kağıt kenarına gözle hizalama 14° yanılttı (sol +402, sağ −292 adım). Bunun yerine ucun masada üç noktası işaretlendi ve aralarındaki mesafeler cetvelle ölçüldü.
  * 295 / 295 / 465 mm → iki dönüş de 76.0°. Pot 289 ve 287 adım saydı, yani doğrusal. Cetvelde ±2 mm hata kazancı en çok ≈ %2 değiştirir.
  * ÖN işaretine dönüşte fark 0.7°: kaplin bu testte kaymadı. §3.3'teki sorun şu an görünmüyor.
  * T1 = 0, ÖN işaretinin yönüdür. Sola ≈ 95°'den sonra pot uca dayanır, sağa 140° serbest.
* **Omuz tekrarlanabilirliği:** Dik 492 / 495, destekli yatay 838 / 837. Kalibrasyon sağlam.
* **Uç pimi takılı değil.** Bilek ekseninden plastik uca 80 mm (çizim 80.5). Firmware L4 = 80 yapıldı; tasarım belgeleri ve `pc/kinematik.py` pimli tasarım değeri 90'da bırakıldı.
* **Açık: uç masaya dayalıyken hata.** Kart uzaklığı 231 mm (gerçek 240), Z'yi −6 mm (gerçek 0) gösterdi; mesafeler ≈ %3.4 kısa çıktı.
  Aynı pozda telefon Kol-1 için −1°, kart −3.6° dedi; bu fark hatayı büyük ölçüde açıklıyor. Olası nedenler: yük altında boşluk ya da esneme, L1–L3 farkları, telefon okuması.
  * Hesapla kontrol (2026-12-23): bu pozdaki iki ham okumada (19:37 ve 19:43) T2 yerine telefonun −1°'si konunca uzaklık 231–233'ten 241–242 mm'ye, Z yaklaşık −10'dan 0–1 mm'ye geliyor. Yani bu testteki hatanın büyük bölümünü omuz açısı tek başına açıklayabilir. +1.8° düzeltme 100 mm ölçümünü iyileştirmediği için neden yine de kesin değil.
* **Kartın çökmesinin nedeni bulundu: bozuk yükleme.** L4 değişikliği yüklendikten sonra kart sürekli yeniden başladı. Karttaki program geri okununca 22.106 bayttan birinin yanlış olduğu görüldü (0x1EAF: 0x06 yerine 0x0E).
  `arduino-cli` yüklemeyi varsayılan olarak doğrulamıyor. `--verify` ile yeniden yüklenince düzeldi (6/6 temiz açılış). 20 Aralık'taki aynı belirtinin nedeni de büyük ihtimalle buydu.
* **A–B ölçümleri ve olası kayma:** 1–2 arası 100 mm, omuz düzeltmesinden önce 94.95, sonra 94.69 ölçüldü; düzeltme bu hatayı gidermedi.
  Düzeltmeden sonra uç kağıttayken Z dört noktada +3…+22 mm çıktı (öncekiler −8…−2 mm idi). Aynı üç noktada taban açısı da ≈ 18–19° farklı okundu.
  Kağıt ya da taban yerinden oynamış, uç kağıda değmemiş ya da omuz/taban kaplini kaymış olabilirdi. 2026-12-23'te sıfırlayıp kolu gezdirince dört açı 0'a yakın döndü, yani kalıcı kayma görülmedi; kağıt/uç teması daha olası.
* **USB bağlantısı yüklemede veri bozuyor:** v1.7.0 yüklenirken doğrulama iki kez, farklı adreslerde hata verdi, üçüncü deneme temiz. Başka kablo ya da USB girişi denenmeli.
* **I²C kilitlenmesi:** Bu yüklemeden önce kart bir kez de LCD'yi ararken takılıp kaldı. Firmware'e hat kurtarma ve zaman aşımı eklendi. LCD kablosu çıkarılarak denenmedi.

---

## 3. Bilinen sorunlar

### 3.1 Tasarım: taban kaplininin vidalarına erişim yolu yok
* **Neden:** Taban kaplini (D19×L25), tabanın alt sensör boşluğunun (Ø52 × 60 mm) içinde kalıyor.
  `cad/uretec/RobotKolUretec.cs`: `Olcu.BoslukR = 26`, kaplin altı rulman yüzünden 10.1 mm aşağıda.
  Boşluk çok dar ve tabanda vidalara açılan bir delik yok. Montajda set vidalarına alyanla ulaşılamadığı görüldü.
* **Çizimdeki ek pay sorunu:** Pot mili kaplinin Ø6.35 tarafına yalnız ≈ 7.5 mm giriyor; yuvanın derinliği 12.5 mm.
  Kaplin vidası ucundan ≈ 3.5 mm içeride olduğu için tutma payı az.
* **Fiziksel koldaki çözüm:** Tabanın yan duvarına elle bir erişim deliği delindi.
* **CAD'de yapılacak:** Üretecin taban parçasına (`01_Taban`), kaplin set vidası yüksekliğinde, Ø6–8 mm'lik radyal bir
  **alyan erişim deliği** eklenmeli. Deliğin açısal konumu, taban döndürülerek vidanın deliğe getirilebileceği şekilde seçilmeli.
  Sonra STL ve STEP yeniden üretilmeli. Deliğin yeri ve çapı, fiziksel parçadaki delikten ölçülmeli. Henüz yapılmadı.

### 3.2 Montaj: potlar kaplinde ortalanmadan sıkılmış
Bkz. 2.2. Kurala göre her pot, eksenin çalışma aralığının ortasında sıkılır: omuz **dikken**, diğerleri θ = 0'da.
Kural `firmware/BAGLANTI.md` §1.1 ve rehberin Adım 2'sinde yazıyor.
v1.6.0'dan beri bu yalnız potun uca dayanmaması için önemli; ham_sıfır yazılımla alınıyor.

### 3.3 Mekanik: taban potu kapline tam oturmuyor, kaplin kayıyor (2026-12-22'de görülmedi)
* **Belirti:** Bkz. 2.6.
  * Taban 90° dönünce pot yalnız ≈ 57° dönüyor.
  * Geri gelince ham değer aynı yere dönmüyor (≈ 7° fark).
  * Kullanıcı gözlemi (2026-12-20): pot mili kapline tam oturmuyor.
* **Olası nedenler:**
  * Pot mili kaplinin Ø6.35 tarafına az giriyor (çizime göre ≈ 7.5 mm; set vidası uçtan ≈ 3.5 mm içeride).
  * WH148'in mili tırtıklı (Ø6, 18 diş); set vidası dişe oturmazsa kayıyor.
  * Vidalara yalnız elle açılan erişim deliğinden ulaşılabiliyor (3.1).
* **Denenebilecekler:**
  1. Pot tarafındaki iki set vidasını da sıkın; sıkarken vidanın tırtıkların arasına oturmasını sağlayın.
  2. Potu braketinde yukarı iterek milin kapline daha derin girmesini sağlayın (gerekirse braket altına pul ya da araya ince bir ara parça).
  3. Mile ince bir bant ya da ısı daralan makaron sararak 6 → 6.35 boşluğunu azaltın.
  4. Kalıcı çözüm, CAD'de: pot braketini yükseltmek ya da daha uzun milli pot (WH148 L20) kullanmak; erişim deliğini parçaya eklemek (yapılacaklar 9).
* **Düzeldiğini anlama testi:** Tabanı ileri → 90° → ileri çevirin; ham değer başlangıçtakine ±2 adım içinde dönmeli.
  `p1=0` / `p1=90` sonucu 0.25–0.30 °/adım çıkmalı.

### 3.4 Mekanik: kolon omuz çatalının altında çatladı, yapıştırıldı
* **Neden (proje sahibinin anlatımı, 2026-12-23):** Montajda fiberli M8 somun cıvataya zor geçti; zorlanırken kolon çatladı ve yapıştırıcıyla (UHU) onarıldı.
* **Etkisi (hesap):** Kalıcı eğiklik sıfırlamada büyük ölçüde telafi edilir. Yük altında esneme telafi edilmez, çünkü pot yalnız çatal ile Kol-1 arasını ölçer. Kolon 40 mm geniş olduğundan 1° eğilme kenarda 0.7 mm, 2.6° eğilme 1.8 mm açılma demektir. Bu nedenle farkın bir bölümünü açıklayabilir, tamamını açıklaması beklenmez.
* **Test (yapılmadı):** Telefonu kolonun çatlağın üstünde kalan yan yüzüne dayayın, Kol-1 öne yatayken ucu hafifçe yukarı itip bırakın. Telefondaki açı 0.3°'den fazla değişiyorsa onarım esniyor demektir; yeniden yapıştırın ya da parçayı yeniden basın.

---

## 4. Yapılacaklar (sırayla)

Ayrıntılar [KALIBRASYON_REHBERI.md](KALIBRASYON_REHBERI.md) içinde, adım numaraları rehbere göredir.

- [x] Yazılımsal kalibrasyon firmware'i (v1.6.0) karta yüklendi; dik pozda sıfır alındı (2.5).
- [x] Omuz, dirsek ve bilek için iki nokta kazanç, işaret ve sıfır (2.6). Hesapla uca dayanma yok.
- [x] Potlar sökülüp takıldıktan sonra dört eksen yeniden kalibre edildi (2.7).
- [x] Kol dimdikken SIFIRLA ile sıfırlandı, kol gezdirilip geri getirildi: dört açı da 0'a yakın (kullanıcı gözlemi, 2026-12-23). Kaplinlerde kayma görülmedi.
- [ ] **1. A–B doğrulaması** (Adım 6): 100 ve 200 mm, farklı pozlarda. Hedef ±3 / ±5 mm. Üç işaret testinde hata ≈ %3.4 idi.
- [ ] **Kolondaki onarımın esneyip esnemediğini dene** (3.4). A–B doğrulamasından önce yapın, 2 dakika sürer.
- [ ] **2. L1, L2, L3'ü ölç** (Adım 5). Doğrulama hatası büyükse önce bu.
- [ ] 7. (İsteğe bağlı) LCD'de ±0.1° titremeyi gizlemek için firmware'e küçük bir ölü bant ya da histerezis ekle.
- [ ] 8. (İsteğe bağlı) Taban potunu erişim deliğinden yeniden ortalayarak tabanın tam ±140° aralığını kullanılabilir yap.
- [ ] 9. CAD: taban erişim deliğini üretece ekle (3.1), STL ve STEP'i yeniden üret, CHANGELOG'a yaz.
- [x] 10. Final raporu gerçek kalibrasyon ve ölçüm sonuçlarıyla yazıldı (`teslim/`, v1.8.0). A–B doğrulaması bitince §9.3 ve §12 güncellenmeli.
