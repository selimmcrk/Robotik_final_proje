# Değişiklik Günlüğü

Bu projenin sürüm numaraları [Semantic Versioning](https://semver.org/lang/tr/) mantığıyla verilir:
- **MAJOR:** Kolun kinematiği ya da ana yapısı değişirse artar.
- **MINOR:** Yeni bir parça ya da özellik eklenirse artar.
- **PATCH:** Ölçü düzeltmesi ya da belge güncellemesi yapılırsa artar.

Tasarım revizyonları (R1…R4) raporun Ek B bölümünde ayrıntılı anlatılır.

## [1.8.2] - 2026-12-23 (Kolondaki çatlak belgelere eklendi)

### Eklenenler
- Montajda fiberli somun zorlanırken kolonun omuz altından çatladığı ve yapıştırıldığı rapora, proje hikâyesine ve duruma (§3.4) yazıldı.
- Çatlağın omuz açısına etkisi hesaplandı: 1° eğilme kenarda 0.7 mm açılma demektir. Farkın bir bölümünü açıklayabilir; ölçülerek denenmedi. Deneme adımı yapılacaklara eklendi.

## [1.8.1] - 2026-12-23 (Fotoğraflar ve okul bilgileri)

### Eklenenler
- **Fotoğraflar** (`docs/fotograflar/`): bitmiş kol, dik ve katlanmış konum, çalışan ekran. Raporda, README'de ve proje hikâyesinde kullanıldı. Arka plandaki ilgisiz ayrıntılar bulanıklaştırıldı.
- Rapor kapağına ve puan tablosuna üniversite, bölüm, ders kodu (EEE4165), dönem ve öğretim elemanı yazıldı. Teslim tarihi boş.

### Düzeltilenler
- **Rapor gerçek kola göre düzeltildi:** KAYDET düğmesi uç efektörde değil kutu kapağında; kutu kapağı siyah; taban ahşap levhaya vidalı.
- Ekrandaki uç konumu, fotoğraftaki açılarla formülden yeniden hesaplandı: 1 mm içinde aynı.

## [1.8.0] - 2026-12-23 (Teslim raporu ve puan tablosu)

### Eklenenler
- **Final raporu** (`teslim/Robotik_Final_Raporu.docx` ve `.pdf`, 15 sayfa): amaç, kinematik, tasarım, maliyet, elektronik, yazılım, kalibrasyon, hata analizi, sorunlar ve iyileştirmeler. Kaynak metin ve üretici betik `teslim/kaynak/` içinde. `RAPOR.md` ayrıntılı teknik kaynak olarak kaldı.
- **Puan tablosu** (`teslim/Puan_Tablosu_BOS.xlsx`): tek sayfa A4, 12 öğrencilik boş şablon. Doldurulmuş kopyalar kişisel veri içerdiği için `.gitignore` ile dışarıda tutulur.
- **`docs/PROJE_HIKAYESI.md`:** Projeyi bilmeyenler için tarih sırasıyla ne yapıldı, nerede hata yapıldı, nasıl çözüldü, ne daha iyi olabilirdi.

### Değişenler
- **`README.md` baştan düzenlendi:** kısa tanıtım, güncel sonuç, "nereden okumalı" tablosu.
- `docs/PROJE_DURUMU.md`: omuz açısının 22 Aralık ölçüm hatasındaki payı hesapla eklendi (§2.7).

### Bilinen
- Mesafe doğrulaması hâlâ bitmedi (100 mm → yaklaşık 95 mm). Rapor bunu açıkça yazar.
- Raporun kapağında ve puan tablosunda üniversite, fakülte, ders kodu, dönem ve öğretim elemanı alanları boştur (sarı).
- Firmware ve CAD değişmedi. Testler: firmware 237/237, kinematik 22/22.

## [1.7.0] - 2026-12-22 (Kol dimdikken dört açı da 0)

### Değişenler
- **Omuz açısı (T2) artık dikten ölçülüyor:** dik 0°, öne yatay −90°. Önce yatay 0°, dik 90° idi. Kol dimdikken LCD'de dört açı da 0 görünür. X/Y/Z ve |AB| hesabı aynı.
- **SIFIRLA 3 s / `z`:** Artık kol **dimdikken** yapılır. Seri komut karşılığı `s1=0 s2=0 s3=0 s4=0`. `p2` ve `t2` etiketleri de dikten ölçülür.
- EEPROM kaydı sürüm 3: eski kaydın omuz sıfırı açılışta bir kez kendiliğinden taşınır (kartta doğrulandı).
- Yalnız `kol_pot.ino`, `kalib_oku.py` ve rehber değişti. Şartname, rapor, `pc/kinematik.py` ve AS5600 firmware'inde θ2 hâlâ yataydan ölçülür: θ2 = T2 + 90.
- Testler: firmware 237/237.

## [1.6.2] - 2026-12-22 (Dört eksen yeniden kalibre edildi)

### Kalibrasyon (kartın EEPROM'unda; ayrıntı `docs/PROJE_DURUMU.md` §2.7)
- Potlar sökülüp takıldığı için dört eksen baştan kalibre edildi: taban 0.26379, omuz 0.26017, dirsek 0.26030, bilek 0.26623 °/adım; işaretler +1, −1, −1, −1.
- Taban bu kez kaymadı. Kazancı üç işaret ve cetvelle ölçüldü; kağıt kenarına gözle hizalama 14° yanıltmıştı.
- Açık: uç masaya dayalıyken mesafeler ≈ %3.4 kısa ölçülüyor (295 mm yerine 285 mm). A–B doğrulaması yapılmadı.

### Değişenler
- **Firmware L4 = 80 mm** (önce 90): kol uç pimi olmadan monte edildi, değer cetvelle ölçüldü. Pim takılırsa 90 yapılmalı.
- **Firmware, LCD hattı:** Açılışta I²C hattı kurtarılıyor. Hat takılırsa ölçüm sürüyor ve ekran 5 s'de bir yeniden deneniyor (AVR). LCD kablosu çıkarılarak denenmedi.
- Rehber: taban için üç işaret yöntemi, pimsiz L4 ve doğrulamalı yükleme eklendi.

### Bulunanlar
- **Kartın sürekli yeniden başlaması bozuk yüklemeden kaynaklanıyor.** Karttaki program geri okununca bir bayt yanlış çıktı (0x1EAF). `arduino-cli upload --verify` ile düzeldi. v1.6.0'da görülen aynı belirtinin nedeni de büyük ihtimalle bu.
- Derleme (Uno): program %68, RAM %66, uyarı yok. Testler: firmware 232/232, kinematik 22/22.

## [1.6.1] - 2026-12-20 (Kalibrasyon oturumu: omuz, dirsek, bilek tamam; taban kaplini kayıyor)

### Kalibrasyon sonuçları (kartın EEPROM'unda; ayrıntı `docs/PROJE_DURUMU.md` §2.6)
- **Omuz** 0.26473 °/adım (≈ 271°), **dirsek** 0.26045 (≈ 266°), **bilek** 0.26942 (≈ 276°). Üçünün de işareti −1 (potlar şartname yönüne göre ters takılı). Hesapla uca dayanma yok.
- **Taban kalibre edilemedi:** Pot kapline tam oturmuyor, kaplin kayıyor. Taban 90° dönünce pot ≈ 57° dönüyor, geri dönüşte ≈ 7° fark kalıyor. Geçici olarak `k1=0.26487` (diğer potların ortalaması) yazıldı; taban açısı şu an güvenilmez.
- Oturumun ham seri kaydı: `docs/kalibrasyon_kayitlari/2026-12-20_oturum.md`.

### Düzeltilenler
- **Firmware kazanç sınırı:** 0.5×…2× yerine 0.75×…1.20× varsayılan (≈ 0.22–0.35 °/adım). Kayan kaplinin verdiği 0.422'lik sahte kazanç artık reddediliyor. Testlere sınır kontrolleri eklendi (232/232).
- **Rehber:** `--komut` her çalıştığında portu yeniden açar ve Uno resetlenir; `pN=A`'nın 1. noktası silinir. Rehber artık iki nokta için `--dinle` ya da Seri Monitör kullanmayı söylüyor. Yanlış poz ve kaplin kayması kontrolleri ile sorun giderme satırları eklendi.

### Eklenenler
- `pc/kalib_oku.py --dinle DOSYA`: Portu tek oturumda açık tutar, dosyaya eklenen her satırı karta gönderir. Kart yeniden başlarsa uyarı verir.
- `docs/PROJE_DURUMU.md`: "Kaldığımız yer" kutusu, §2.6 kalibrasyon sonuçları, §3.3 taban kaplini sorunu ve denenebilecekler.

### Bilinen
- v1.6.0'ın ilk yüklemesinden sonra kart ≈ 1.3 s'de bir kendini yeniden başlatıyordu. Aynı kod yeniden yüklenince düzeldi, nedeni bulunamadı. v1.6.1 yüklemesi kararlı (Uno: program %67, RAM %66, uyarı yok).

## [1.6.0] - 2026-12-20 (Yazılımsal kalibrasyon)

### Neden
- Potları kaplinde fiziksel olarak ortalamak denendi. Ama set vidası sıkılırken pot mili her seferinde kayıyor ve ayar bozuluyordu. Kalibrasyon bu yüzden tamamen yazılıma taşındı.

### Eklenenler
- **Seri kalibrasyon komutları (`firmware/kol_pot/kol_pot.ino`).** Bütün değerler EEPROM'a yazılır; kodu düzenleyip yeniden yüklemek gerekmez:
  - `sN=A`: "N. eksen şu an A derecede". Yalnız o eksenin sıfırı alınır. Kol dikken `s1=0 s2=90 s3=0 s4=0` yeterli; kolu yatay tutmak gerekmez.
  - `pN=A`: iki nokta kazanç ölçümü (iki farklı açıda, en az 20° ara). Kazanç, işaret ve sıfır hesaplanır. Makul olmayan kazanç reddedilir.
  - `kN=G`, `iN=±1`: kazanç ve işareti doğrudan yazar (ör. `pc/kalib_oku.py --hesapla` çok noktalı sonucu). `v=1` varsayılana döndürür.
  - Satır sonu gerekmez: komut boşluk, satır sonu ya da 0.4 s beklemeyle biter. Eski tek harfli komutlar (`r`, `z`, `a`, `b`, `h`) aynı.
- **Uca dayanma uyarısı.** Pot 0 ya da 1023'e dayanınca LCD'de açının yanında `!` görünür ve seri porta `# UYARI` yazılır. A/B kaydında da uyarı verilir. Uca dayalı bir eksende sıfır ya da kazanç alınmaz.
- **Testler:** `test_firmware_mantik.py`'ye 9. bölüm eklendi: sıfır ve iki nokta formüllerinin Python karşılığı, komut ve EEPROM kontrolleri. 229/229 geçti.

### Değişenler
- **EEPROM kaydı sürüm 2:** ham_sıfır, kazanç ve işaret birlikte saklanıyor. Sürüm 1 kaydı açılışta otomatik okunup taşınıyor (kartta doğrulandı). Koddaki `KAZANC[]` ve `ISARET[]` artık yalnız varsayılan.
- `r` çıktısına `# ISARET` satırı eklendi; `# KAZANC` etkin (EEPROM) değerleri gösteriyor.
- `pc/kalib_oku.py`: `--komut` birden çok komutu tek satırda gönderiyor; `--hesapla` sonucu seri komut satırı olarak da veriyor.
- **`docs/KALIBRASYON_REHBERI.md` yeni yönteme göre yeniden yazıldı:** uca dayanma kontrolü, iki nokta kazanç, dik pozda sıfır. Fiziksel ortalama artık yalnız pot uca dayanıyorsa gerekiyor ve tolerans genişledi. `firmware/BAGLANTI.md` §3 ve `docs/PROJE_DURUMU.md` güncellendi.
- **Derleme (Uno, arduino-cli):** program %67 (21,702 B), RAM %66 (1,363 B), uyarı yok.

### Fiziksel kolda yapılan
- Firmware karta yüklendi. Kol dik ve taban ileri bakarken `s1=0 s2=90 s3=0 s4=0` ile sıfır alındı; reset sonrası korunuyor.
- Kazanç ve işaret henüz ölçülmedi, varsayılanda (ayrıntı `docs/PROJE_DURUMU.md` §2.5).

## [1.5.0] - 2026-12-19 (Fiziksel kol ve kalibrasyon rehberi)

### Durum
- **Kol fiziksel olarak tamamlandı:** baskı, montaj, kablolama ve lehim bitti, `kol_pot` firmware'i Arduino Uno'da çalışıyor. Projede kalan iş kalibrasyon.

### Eklenenler
- **`docs/KALIBRASYON_REHBERI.md`:** Varyant P için baştan sona kalibrasyon rehberi.
  - Adımlar: bağlantı ve gürültü kontrolü, potları kaplinde ortalama, doyma taraması, telefon eğim ölçeri ve kağıt iletki şablonuyla çok noktalı kazanç ve işaret ölçümü, firmware'e yazma, sıfır pozu, uzuv boyları, doğrulama.
  - Hangi parametrenin neye bağlı olduğu anlatılıyor: kazanç yalnız pota bağlı; ham_sıfır ise kaplin her gevşetildiğinde yeniden alınır.
  - Bir şey değiştiğinde yalnız hangi adımın tekrarlanacağı, sorun giderme tablosu ve kayıt formu.
- **`docs/PROJE_DURUMU.md`:** Tamamlananlar, fiziksel kolda ölçülen bulgular, bilinen sorunlar ve sıralı yapılacaklar listesi.
- **`pc/kalib_oku.py`:** Seri port kalibrasyon yardımcısı.
  - Ham değer ortalaması ve etiketli kayıt (`--etiket "t2=90"`).
  - Canlı gösterge (`--canli`), doyma taraması (`--tara`).
  - Kayıtlardan en küçük kareler ile kazanç, işaret, sıfır tahmini ve doğrusallık hesabı (`--hesapla`); firmware'e yapıştırılacak satırları da üretir.
  - Tek komut gönderme (`--komut z`).

### Bulunanlar (fiziksel kol, ayrıntı `docs/PROJE_DURUMU.md` §2–3)
- **Gürültü normal:** Kol dururken açılar ±0.1° oynuyor. Bu ADC'nin son basamağı, arıza değil.
- **Pitch potları ortalanmadan sıkılmıştı:** Kol dikken omuz 350, dirsek 380, bilek 689 okundu (beklenen ≈ 512). Bu 40–50°'lik kayma, eklem aralığının bir ucunda potun uca dayanmasına yol açıyordu. Yeniden ortalamaya başlandı.
- **Tasarım eksikliği:** Taban kaplininin set vidalarına tabanda erişim yolu yok. Fiziksel tabana elle bir erişim deliği delindi. CAD'e eklenmesi yapılacaklar listesinde.
- EEPROM'da potlar ortalanmadan önce alınmış geçersiz bir sıfır kaydı var. Kalibrasyonun Adım 6'sında değiştirilecek.

### Değişenler
- `README.md`: "Durum ve kalibrasyon" bölümü eklendi. `firmware/BAGLANTI.md` §3 ve `pc/README.md` rehbere yönlendiriyor.
- `.gitignore`: `pc/kalib_kayit.csv` yerel ölçüm kaydı olarak dışarıda bırakıldı.
- Firmware ve CAD değişmedi.

## [1.4.1] - 2026-12-13 (omuz potu montaj notu düzeltmesi)

### Düzeltilenler
- **Omuz potunun montaj konumu (belge):** `firmware/BAGLANTI.md` §1.1 ve rapor §4 her potun sıfır pozunda (kol yatay) ortalanmasını söylüyordu. Bu, tasarım şartnamesi ve rapor §1 / §3.4 ile çelişiyordu. Omuz (θ2: −27.7…207.7°) yatayda ortalanırsa θ2 ~150°'yi geçince pot mekanik sonuna dayanır. Doğrusu: omuz potu kol dikken (θ2 = 90°), diğerleri θ = 0'da ortada. BAGLANTI.md'ye eksen tablosu ve `r` ile ham değer kontrolü eklendi. Rapor §3.6'daki "omuz için dikey" ifadesi sıfır pozuyla karışmasın diye düzeltildi. Firmware değişmedi.

## [1.4.0] - 2026-12-11 (LCD 2004 ekran firmware desteği)

### Eklenenler
- **LCD 2004 (I²C) firmware desteği (`firmware/kol_pot/kol_pot.ino`):**
  - **Adres:** Açılışta 0x27 / 0x3F otomatik bulunur. Ekran yoksa ölçüm seri portla sürer.
  - **Canlı ekran:** θ1..θ4, uç noktası X/Y/Z ve durum satırı (KAYDET: A / B bekliyor / son |AB|).
  - **B kaydından sonra:** |AB| ile dx/dy/dz sayfası, ardından dθ1..dθ4 sayfası 4'er saniye gösterilir.
  - **Kısa mesajlar:** A kaydı, sıfır pozu kalibrasyonu, ölçüm sıfırlama.
  - **Zamanlama:** Ölçüm ve butonlar aksamasın diye ekran her 30 ms'de yarım satır (10 karakter) ve yalnızca değiştiyse yazılır. Tam ekran ≈ 4 Hz. `lcd.clear()` kullanılmadığı için titreme olmaz.
  - **Derleme ve bellek:** Uno'da temiz derlendi, uyarı yok. Program %47 (15,430 B), RAM %55 (1,140 B).
  - **Kapatma:** `#define LCD_KULLAN 0` ile kapatılabilir.
- **Testler:** `test_firmware_mantik.py` dosyasına LCD kontrolleri eklendi (bağlantı, zamanlama, 20×4 yerleşimin taşmaması ve çakışmaması). 204/204 geçti.

### Değişenler
- **Belgeler:** `BAGLANTI.md` §1.3, TASARIM_SPEC pin tablosu ve rapor §4.6 güncellendi. Eski plandaki opsiyonel OLED yerine LCD 2004 + I²C yazıldı (A4/A5).
## [1.3.1] - 2026-12-06 (Klasör düzeni ve sipariş kayıtları)

### Eklenenler
- **`siparis/` klasörü:** Siparişle ilgili her şey artık burada.
  - `Siparis_Takip.xlsx`: Gerçekte alınanlar, ödenenler ve baskı maliyeti.
  - `Elektronik Parça Listesi.md`, `Hırdavat Parça Listesi.md`: Planlama listeleri. Başlarına "gerçek sipariş için Siparis_Takip.xlsx" notu eklendi.
  - `baski/`: Baskıya gönderilen 13 STL ve `Parça Adetleri.txt` (adet ve renk). STL'ler `cad/stl` ile birebir aynı.
  - `arsiv/`: İlk link listeleri (`.txt`).

### Değişenler (dosya taşımaları)
- **Revizyon notları:** `docs/piyasa/REVIZYON_R2`, `R3`, `R5` → `docs/revizyonlar/`. `docs/piyasa/` artık yalnız piyasa araştırmalarını içeriyor.
- **Ders notu:** `RobotikDersteYazılanlar.pdf` → `docs/ders/`.
- **Eski taslaklar:** `eski_RAPOR_kisa.md` ve `00_PLAN.md` → `docs/arsiv/`.
- **Eski parçalar:** `cad/_eski_R2` → `cad/arsiv`.
- **Hata bütçesi betiği:** `docs/hata_butcesi.py` → `pc/hata_butcesi.py`.
- **Bağlantılar:** README, rapor bölümleri, TASARIM_SPEC ve GitHub rehberindeki dosya yolları yeni yerlere göre güncellendi. README'deki klasör tablosu yenilendi. Rapor ve Word dosyası yeniden üretildi.

### Doğrulama
- Belgelerde olmayan bir dosyaya giden bağlantı kalmadı.
- Python kinematik testleri ve `hata_butcesi.py` yeni yerinde çalışıyor.
- Tasarımda ve geometride değişiklik yok.
## [1.3.0] - 2026-12-06 (R7: Baskı renkleri ve SOLIDWORKS 2027)

### Eklenenler
- **Baskı renkleri (PLA+):** Masaya sabitlenen taban ve iç parçalar siyah. Dönen kolon ve taret, Kol-1, Kol-2, uç efektör ve kutu kapağı kırmızı. Kutu gövdesi siyah.
- **Renklerin atanması:** Renkler SolidWorks parçalarına ve montaj görsellerine atanıyor (`Parca.RenkBul`). Hazır parçalar görselde metalik gri; elektronik kartlar kendi renklerinde.
- **Filament önerisi:** PLA+. Gerekçesi rijitlik; esneme ölçüm hatasına dönüşür.
- **Filament miktarı:** Siyah ≈ 350–400 g, kırmızı ≈ 300–350 g; ikisinden de 1'er kg makara. Rapor §5.4'te ve Hırdavat listesinde.

### Değişenler
- **SOLIDWORKS 2027 uyumu:** Varsayılan parça veya montaj şablonu boşsa üreteç şablonu SolidWorks klasörlerinden kendisi buluyor.
- **Görseller:** Referans düzlemleri ve eksenler gizlendi.
- **Doğrulama:** Bütün parçalar ve montajlar 2027'de yeniden üretildi. Girişim 0, uç noktası ileri kinematikle birebir aynı, menteşe 0–110° temiz.
## [1.2.2] - 2026-12-02 (R6.1: Dikdörtgen anahtar kesimi)

### Düzeltilenler
- **Anahtar şekli:** Kapaktaki on-off anahtar yuvası düzeltildi. IC125B-S yuvarlak değil, **dikdörtgen** bir mini rocker anahtar (KCD11-101 tipi). Ölçüler Robotistan ürün sayfasındaki teknik çizimden alındı: panel kesimi 13.8 × 9.2, çerçeve 15 × 10.5, gövde 13.2 × 9, toplam boy 19 mm.
- **Kapaktaki kesim:** R6'daki yuvarlak Ø15.2 deliğin yerine **14.0 × 9.4 dikdörtgen kesim** açıldı (baskı payıyla). Tırnaklar tutsun diye kesimin çevresinde kapak alttan 1.5 mm'ye inceltildi (22 × 16 cep).
- **Anahtar modeli:** Basit model dikdörtgen olarak yeniden çizildi.
- **Doğrulama:** Kutu montajlarında ve menteşe testinde (0–110°) girişim 0.
- **Belgeler:** Elektronik parça listesi (E8 satırı ve notu), rapor (§4.6, BOM, Ek B), KUTU_TASARIM §9 güncellendi.
## [1.2.1] - 2026-12-02 (R6: Kapakta on-off anahtar)

### Değişenler
- **Güç anahtarı kapağa taşındı:** Önceden ön duvardaydı, şimdi kapağın üstünde. Yuvarlak mini anahtar (IC125B-S) için Ø15.2 delik açıldı. IC133 için delik `AnahtarD = 20.2` yapılarak büyütülür.
- **Kapak inceltmesi:** Anahtarın tırnakları tutsun diye delik çevresinde kapak alttan 1.5 mm'ye inceltildi (Ø26 cep).
- **Ön duvar:** Eski KCD1 kesimi kaldırıldı.
- **Montaj modeli:** Anahtarın basit modeli eklendi. Kutu montajlarında ve menteşe testinde (0–110°) girişim 0.
- **Parça listesi ve rapor:** Anahtar satırları KCD1 yerine IC125B-S ve kapak konumuyla güncellendi.
## [1.2.0] - 2026-12-02 (R5: Kapalı kablo tünelleri ve menteşeli kutu kapağı)

### Eklenenler
- **Robot kolda kapalı kablo tünelleri:** Jumper ve zil teli içinden itilerek geçer; Dupont konnektörü köşeleri döner. Kesit gövdede 9 × 9, yanakta 9 × 7.
  - **Kollar:** pot portu → yanak tüneli → geçiş bacası → gövde tüneli → yan port.
  - **Uç efektör:** buton tüneli.
  - **Kolon ve taret:** dikey ve radyal tünel.
  - **Taban:** alt boşluğa açılan kablo portu.
- **Menteşeli kutu kapağı:** 2 menteşe, pim olarak M3×30 vida ve fiberli somun. Kapak 110°'ye kadar girişimsiz açılır (SolidWorks testi).
- **Mıknatıslı kilit:** 4 adet Ø6×2 mıknatıs. Ön duvarda parmak tutamağı.
- **Kutu içi kablo kanalları:** Sağ (K1) ve arka (K2) kanal L şeklinde birleşir; tarak çıkışları var. Ayrı basılan kapaklar: `16_Kutu_Kanal_Kapagi_Sag` ve `17_Kutu_Kanal_Kapagi_Arka`.
- **Üreteç:** Yeni `mentese` modu, kapağın açılma girişim testini çalıştırır. Kapağın 110° açık görseli eklendi.
- **Belgeler:** `docs/revizyonlar/REVIZYON_R5.md`, `docs/KUTU_TASARIM.md` §8.

### Değişenler
- **Kol:** R3'teki açık kablo oyukları (3 mm ağız) kaldırıldı; yerlerine kapalı tüneller geldi. Taban dış yüzündeki oyuk yerine iç port var.
- **Kutu:**
  - Kapak vidaları (4× M3×10) kaldırıldı.
  - Arka köşe kolonları kaldırıldı.
  - Ø12 kablo deliği ve kablo bağı kulağı yerine 11 × 8 kablo giriş penceresi geldi.
- **Hırdavat listesi:** M3×10 yerine M3×30, M3 fiberli somun ve mıknatıs eklendi. Tahmini toplam yaklaşık 3,000 TL.

### Doğrulama
- Bütün kol ve kutu montajlarında girişim 0.
- Uç noktası ileri kinematikle birebir aynı.
- Eklem sınırları değişmedi.
## [1.1.1] - 2026-12-01 (Sipariş listeleri ve maliyet)

### Eklenenler
- **Sipariş listeleri:** `Elektronik Parça Listesi.md` ve `Hırdavat Parça Listesi.md`. Her parçada şunlar yazıyor:
  - mağaza linki,
  - projede nerede kullanıldığı,
  - gerekli ve alınacak adet (yedekler dahil),
  - birim fiyat ve tutar.
- **Maliyet:** Kargo dahil tahmini toplam yaklaşık 2,950 TL (elektronik ≈ 1,240, hırdavat ≈ 1,705).
- **Listede eksik olan parçalar eklendi:**
  - I²C LCD modülü,
  - kablo bağı,
  - M3×45, M3×10 ve M3×6 imbus cıvatalar, M2.5×6 vida,
  - sunta vidası,
  - diş kilitleyici.
- **Kontrol notları:** Anahtar kesim ölçüsü, breadboard cebi toleransı, LCD'nin I²C modülü ve Robotsepeti paket belirsizliği. Ayrıca kargodan tasarruf önerileri.
- **`docs/GITHUB_REHBERI.md`:** Elle commit, push, sürüm yükseltme ve çakışma çözme rehberi.

### Değişenler
- Rulman adedi 8 → 10. 10 adet ve üzerinde birim fiyat düştüğü için 10 rulman, 8 rulmandan daha ucuz.
## [1.1.0] - 2026-11-30 (R4: Elektronik kutusu ve LCD ekran)

### Eklenenler
- **13_Kutu_Govde:** 175 × 120 × 57.5 mm elektronik kutusu. İçine şunlar sığar:
  - Arduino Uno ya da Nano,
  - 2'li 18650 pil yatağı,
  - 170 delikli mini breadboard,
  - koldan gelen sensör kabloları.
- **Kutu açılmadan kod yükleme:** Sol duvarda USB ve DC jack pencereleri var.
- **Koldan gelen kablolar:** Ø12 kablo girişinden girer, içerideki kulağa kablo bağıyla sabitlenir.
- **Güç:** KCD1 güç anahtarı yuvası. Pil yatağı çerçevesi ve kablo bağı yarıkları. Breadboard cebi.
- **14_Kutu_Kapak:** **LCD 2004 (20×4, I²C)** penceresi, LCD montaj ayakları ve SIFIRLA butonu deliği. Kapak 4 M3 vidayla sökülür ve içerideki kablolara rahatça ulaşılır.
- **15_Nano_Plakası:** Nano ve mini breadboard'u Uno ayaklarına bağlayan adaptör.
- **Hazır parça modelleri:** Uno, Nano, 2×18650 yatak, mini breadboard ve LCD 2004 için basitleştirilmiş modeller. Uno ve Nano için ayrı kutu montajları var; ikisinde de girişim 0.
- **Üreteç:** Yeni `kutu` modu (`RobotKolUretec.exe <cad> kutu`).
- **Belgeler:** `docs/KUTU_TASARIM.md` şartnamesi, rapor §4.6 (ekran yeri kararı, besleme, LCD bağlantısı), malzeme listesi güncellemesi.

### Değişenler
- Mikrodenetleyici olarak Arduino Uno veya Nano seçildi. SIFIRLA butonu kutu kapağına taşındı.

## [1.0.0] - 2026-11-29 (R3: ilk yayın)

### İçerik
- **4 eksenli pasif robot kol:** taban yaw ekseni ve 3 paralel pitch ekseni.
  - Kol boyları L1/L2/L3/L4 = 200/160/140/90 mm.
  - Eklem sınırları SolidWorks girişim testiyle doğrulandı.
- **Parametrik SolidWorks 2026 API üreteci (C#):** 3D baskı parçalarını, hazır parça modellerini, pot ve AS5600 montajlarını, STL ve STEP dosyalarını üretir.
- **Sensör varyantları:**
  - WH148 potansiyometre + Arduino.
  - AS5600 manyetik enkoder + TCA9548A + ESP32.
- **R3 değişiklikleri:**
  - Pot kaplini artık hazır: D19×L25, 6.35×8 esnek kaplin.
  - M8×60 pitch milleri ve M8 saplamalı taban mili.
  - Taban 8 mm yükseltildi.
  - Uzuvlarda kablo kanalları.
- **Firmware:** Uç noktasında A ve B kaydı; |AB|, Δx/Δy/Δz ve Δθ1…Δθ4 hesabı.
- **PC tarafı:** kinematik, testler, çalışma alanı ve seri port izleyici.
- **Belgeler:** Bütün parçaları, ölçüleri, cıvataları ve malzeme listesini içeren rapor (RAPOR.md / RAPOR.docx) ve piyasa araştırmaları.
