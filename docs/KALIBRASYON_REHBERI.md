# Kalibrasyon Rehberi: Varyant P (4 × pot + Arduino Uno)

Bu rehber, monte edilmiş ve kablolanmış kolun potansiyometrelerini kalibre etmek içindir.
Projeyi ilk kez açan biri de yalnızca bu dosyayı izleyerek kalibrasyonu bitirebilmelidir.
Projenin şu anki durumu ve kalibrasyonda nerede kalındığı: [PROJE_DURUMU.md](PROJE_DURUMU.md).

| | |
|---|---|
| Firmware | [`firmware/kol_pot/kol_pot.ino`](../firmware/kol_pot/kol_pot.ino) (**v1.6.0 ve sonrası**: yazılımsal kalibrasyon komutları) |
| Yardımcı betik | [`pc/kalib_oku.py`](../pc/kalib_oku.py) (komut gönderme, ham değer okuma, canlı gösterge, tarama, çok noktalı hesap) |
| Bağlantılar | [`firmware/BAGLANTI.md`](../firmware/BAGLANTI.md) |
| Açı ve ölçü tanımları | [`docs/TASARIM_SPEC.md`](TASARIM_SPEC.md) |
| Süre | İlk kez ≈ 30–45 dk; kaplin kayarsa yalnız sıfır ≈ 1 dk |

> **v1.6.0'dan itibaren kalibrasyon tamamen yazılımla yapılır.** Potları kaplinde tam ortalamaya,
> kolu yatay tutmaya ya da kodu yeniden yüklemeye gerek yoktur. Bütün değerler seri komutlarla
> kartın EEPROM'una yazılır ve her açılışta oradan yüklenir.

---

## 0. Temel fikir: üç parametre, üç ayrı neden

Firmware her eksenin açısını şu formülle hesaplar:

```
açı = İŞARET × (ham − ham_sıfır) × KAZANÇ        [derece]
```

* `ham`: potun ADC değeri (Uno'da 0…1023).
* Üç parametre de EEPROM'da saklanır:

| Parametre | Neye bağlı? | Komut | Ne zaman yeniden alınır? |
|---|---|---|---|
| **ham_sıfır** | Pot milinin kaplin içinde hangi açıda sıkıldığı | `sN=A` | Kaplin vidası **her gevşetildiğinde**, pot her sökülüp takıldığında |
| **KAZANÇ** (°/adım) | Yalnız potun kendisi (elektriksel açısı ≈ 270–300°) | `pN=A` (iki nokta) ya da `kN=G` | Yalnız pot **değiştirilirse** |
| **İŞARET** (+1 / −1) | Potun takılış yönü ve 5V/GND uçlarının sırası | `pN=A` ya da `iN=±1` | Pot ters takılırsa ya da 5V/GND uçları yer değiştirirse |

`N` eksen numarasıdır: 1 taban, 2 omuz, 3 dirsek, 4 bilek. `A` açıdır (derece).

> **Altın kural:** Pot sökülüp takıldığında ya da kaplin kaydığında yalnızca ham_sıfır bozulur.
> Kol **dik** dururken tek bir komutla (`s1=0 s2=0 s3=0 s4=0`) 1 dakikada yeniden alınır.
> Kazanç ve işaret bir kez ölçüldüyse o pot için bir daha ölçülmez.

**Potun fiziksel olarak ortada olması gerekmez.** Yazılım, potun hangi açıda sıkıldığını ham_sıfır ile telafi eder.
Tek mekanik şart: eklem çalışma aralığında gezerken pot ucuna (0 ya da 1023) **dayanmamalı**. Dayanırsa:
* LCD'de o açının yanında `!` görünür.
* Seri porta `# UYARI: Pot ucuna dayandi` yazılır.
* O konumda alınan ölçüm geçersizdir.

---

## 1. Gerekenler

| Malzeme | Ne için |
|---|---|
| PC + Python 3.11 + `pyserial` (`py -3 -m pip install pyserial`) | `pc/kalib_oku.py` |
| USB kablosu (kart CH340 klonuysa CH340 sürücüsü) | Kart ↔ PC |
| Telefonda **eğim ölçer / su terazisi** uygulaması | Pitch açılarını (θ2, θ3, θ4) ölçmek |
| Kağıda çizilmiş ya da basılmış **iletki şablonu** (0°, ±45°, ±90° çizgileri) | Taban açısını (θ1) ölçmek |
| Kumpas, cetvel ya da milimetrik kağıt | Uzuv boyları ve son doğrulama |
| 1.5 mm alyan (kaplinin M3 set vidaları) | Yalnız pot uca dayanıyorsa (Adım 2) |

Arduino IDE yalnızca firmware'i ilk kez yüklemek için gerekir. Kalibrasyon için gerekmez.

**Komut göndermenin üç yolu:**
1. **Tek seferlik komutlar** (`sN=A`, `kN=G`, `iN=±1`, `r`): `pc/kalib_oku.py --komut`
   ```powershell
   py -3 pc\kalib_oku.py --port COM10 --komut "s1=0 s2=0 s3=0 s4=0"
   ```
2. **İki nokta (`pN=A`) için portu açık tutan oturum.** `--komut` her çalıştığında portu yeniden açar.
   Uno port her açıldığında **resetlenir**, `pN=A`'nın RAM'de tutulan 1. noktası da silinir.
   Bu yüzden iki nokta ölçümünde portu tek oturumda açık tutan `--dinle` modunu kullanın:
   ```powershell
   py -3 -u pc\kalib_oku.py --port COM10 --dinle pc\komutlar.txt
   ```
   * Bu pencere açık kalır.
   * `pc\komutlar.txt` dosyasına her satır eklediğinizde (Not Defteri'nde yazıp kaydederek ya da `Add-Content pc\komutlar.txt "p2=0"` ile) satır karta gönderilir ve cevabı pencerede görünür.
   * Kart bir sebeple yeniden başlarsa `!!! KART YENIDEN BASLADI` uyarısı çıkar. O zaman bekleyen 1. noktayı yeniden gönderin.
3. **Arduino IDE → Seri Monitör** (115200 baud): kutuya komutu yazıp Enter. Seri Monitör de portu açık tuttuğu için `pN=A` için uygundur.

* Port: `py -3 pc\kalib_oku.py` portları listeler, ör. `COM10 - USB-SERIAL CH340`. Aşağıda `COM10` yerine kendi portunuzu yazın.
* Seri Monitör ile `kalib_oku.py` aynı anda açık olamaz. Biri portu tutarken diğeri "açılamadı" der.
* `kalib_oku.py` portu her açtığında Uno resetlenir. Bu normaldir, EEPROM'daki kalibrasyon silinmez.

**Komutların tam listesi:**

| Komut | Anlamı |
|---|---|
| `r` | Ham değerler, ham_sıfır, kazanç ve işareti yazdır |
| `sN=A` | "N. eksen şu an A derecede." Yalnız o eksenin sıfırını alır. Ör. `s1=0`, `s3=-90` |
| `pN=A` | İki nokta kazanç ölçümü. Bir açıda gönderin, sonra en az 20° farklı başka bir açıda tekrar gönderin. Kazanç, işaret ve sıfır hesaplanır |
| `kN=G` | Kazancı doğrudan yaz (°/adım), ör. `k2=0.28492` |
| `iN=+1` / `iN=-1` | İşareti doğrudan yaz |
| `z` | Kol **dimdik yukarıdayken** dört eksenin sıfırı birden (SIFIRLA butonuna 3 s basmakla aynı; bilgisayar gerekmez) |
| `v=1` | Kalibrasyonu varsayılana döndür (kazanç 0.29326, işaret +1, sıfır ADC ortası) |
| `h` | Yardım |

Birden çok komut boşlukla ayrılarak tek seferde gönderilebilir.

---

## 2. Açı tanımları (karıştırmayın)

Şartnamedeki tanımlar ([TASARIM_SPEC.md](TASARIM_SPEC.md) §1):

* **θ1 (taban):** Yukarıdan bakınca **saat yönünün tersi (+)**. θ1 = 0 iken kol "ileri" bakar (koordinat tablasının +x yönü).
* **θ2 (omuz, LCD'de T2):** Kol-1'in **dikten** sapması. **Dik 0°**, ileri yatay −90°, geriye yatay +90°.
  * v1.7.0'dan önce ve tasarım belgelerinde (şartname, rapor, `pc/kinematik.py`, AS5600 firmware'i) θ2 yataydan ölçülür: θ2(tasarım) = T2 + 90.
* **θ3 (dirsek):** Kol-2'nin Kol-1'e göre açısı. Düz devamıysa 0°.
* **θ4 (bilek):** Uç efektörün Kol-2'ye göre açısı. Düz devamıysa 0°.
* θ2, θ3 ve θ4'te **pozitif yön**, uzvu kaldırma yönüdür: yandan bakınca ileriden yukarıya, yukarıdan geriye.

Telefonun eğim ölçeri, üstüne konduğu uzvun **yatayla** yaptığı açıyı (mutlak açı, φ) verir:

```
θ2 = φ(Kol-1) − 90°
θ3 = φ(Kol-2) − φ(Kol-1)
θ4 = φ(Uç)    − φ(Kol-2)
```

Kolaylık için ölçülen uzvun altındaki uzuvlar **dik** tutulur:

```
          θ3 = 0 (düz devam)              Kol-1 dik (θ2 = 0) iken Kol-2'nin pozisyonu:
              |
     geri  \  |  /  ileri                 Kol-2 dik yukarı         -> θ3 =   0
   (+45)    \ | /    (-45)                Kol-2 45° öne eğik       -> θ3 = -45
             \|/                          Kol-2 öne yatay          -> θ3 = -90
  (+90) ------o------ (-90)               Kol-2 45° geriye eğik    -> θ3 = +45
      geri yatay   ileri yatay            Kol-2 geriye yatay       -> θ3 = +90
              |
            Kol-1 (dik)
```

θ4 için de aynısı geçerlidir: Kol-1 ve Kol-2 dik, uç efektör eğilir.

---

## Adım 1: Bağlantı kontrolü (2 dk)

Kola dokunmadan:

```powershell
py -3 pc\kalib_oku.py --port COM10 --n 30 --etiket "durgun"
```

* `std` dört eksende de 0.5'in altında olmalı (tipik 0.03–0.2).
* Kol dururken LCD'de açıların ±0.1° oynaması **normaldir**. Bu ADC'nin son basamağıdır, uçta 1 mm'den az etki eder.
* `<- POT UCA DAYALI` uyarısı çıkarsa:
  * Kol garip bir pozda olabilir. Dik poza alıp tekrar okuyun.
  * Değer pozdan bağımsız olarak hep 0 ise wiper GND'ye kısa devre ya da kopuk; hep 1023 ise 5V'a kısa devre. Bkz. [BAGLANTI.md](../firmware/BAGLANTI.md) §1.1.

---

## Adım 2: Uca dayanma kontrolü (eksen başına 1 dk)

Her ekseni bütün çalışma aralığında gezdirip potun uca dayanmadığını doğrulayın. Komutu çalıştırın ve 20 saniye içinde
o ekseni **yavaşça bir uçtan (mekanik durdurucusundan) diğer uca, sonra geri** götürün:

```powershell
py -3 pc\kalib_oku.py --port COM10 --tara 20 --etiket "tara_t2"
```

* İlgili eksende `doymuş örnek = %0` olmalı. `min` 5'ten büyük, `max` 1018'den küçük olmalı.
* Dört eksen için tekrarlayın. Yalnız hareket ettirdiğiniz eksenin satırına bakın.

**Doyma varsa** (yalnız o zaman) potu kaplinde döndürmek gerekir. Kol dikken o potun ham değeri ≈ 512'ye yaklaşmalı.
**Tam olması gerekmez:**
* Omuz, dirsek ve bilekte 512 ± 60 yeterli.
* Tabanda mümkün olduğunca yakın olsun (aşağıdaki nota bakın).

Yöntem:
1. Canlı göstergeyi açın: `py -3 pc\kalib_oku.py --port COM10 --canli`. Parantez içi ortadan farkı gösterir.
2. Kaplinin **yalnız pot tarafındaki** set vidasını gevşetin. M8 mil tarafına dokunmayın.
3. Pot milini çevirip parantez içini tolerans içine getirin, vidayı sıkın.
4. Sıkarken birkaç adım kaymasının **önemi yok**. Bu sapmayı Adım 4'teki yazılımsal sıfır telafi eder.

> **Taban için not:** Pot ≈ 270–300° döner, tabanın mekanik aralığı ise ±140° = 280°. Taban potu ortadan uzakta sıkılmışsa
> taban bir yönde potun ucuna dayanır, ör. ham ≈ 274 ise sağa ya da sola ≈ 75–80°'den sonra. Bunu yazılım düzeltemez.
> İki seçenek var:
> * Koordinat tablasını kolun önüne koyup tabanı o güvenli bölgede kullanın. LCD'deki `!` sınırı gösterir.
> * Ya da tabandaki erişim deliğinden potu yeniden ortalayın.

---

## Adım 3: Kazanç ve işaret (eksen başına ≈ 3 dk, iki nokta)

> **Önce portu açık tutan oturumu başlatın** (§1, yol 2: `--dinle` ya da Seri Monitör). Aşağıdaki
> `--komut "pN=A"` gösterimi yalnızca hangi komutun gönderileceğini anlatır. İki noktayı **aynı oturumda** gönderin,
> yoksa 1. nokta resetle silinir.

Her eksen iki **bilinen** açıya getirilir ve her açıda `pN=A` komutu gönderilir. Kart kazancı, işareti ve sıfırı kendisi hesaplar
ve EEPROM'a yazar. Açıları telefonla ±0.5° içinde ayarlayın. İki açı birbirine ne kadar uzaksa sonuç o kadar hassas olur
(en az 20°, tercihen 90°).

### 3.1 Omuz (θ2): telefon Kol-1'in üstünde
1. Kol-1'i **dik** getirin (telefon 90°): `py -3 pc\kalib_oku.py --port COM10 --komut "p2=0"`
2. Kol-1'i **ileri yatay** getirin (telefon 0°; altına kitap ya da kutu koyun): `--komut "p2=-90"`

### 3.2 Dirsek (θ3): Kol-1 dik sabit, telefon Kol-2'nin üstünde
1. Kol-2 **dik**, Kol-1'in devamı: `--komut "p3=0"`
2. Kol-2 **öne yatay**, telefon 0°: `--komut "p3=-90"`. Öne doğru bükmek negatiftir, bkz. §2.

### 3.3 Bilek (θ4): Kol-1 ve Kol-2 dik, telefon uç efektörün üstünde
1. Uç **dik**: `--komut "p4=0"`
2. Uç **öne yatay**: `--komut "p4=-90"`

### 3.4 Taban (θ1): kağıt iletki şablonu
> **Önerilen: üç işaret yöntemi (gönye gerekmez).** Kağıt kenarına gözle hizalama 2026-12-22'de 14° yanılttı.
> 1. Uç masaya hafifçe değecek şekilde kolu öne eğin (ör. T2 ≈ −90, T3 ≈ −52, T4 ≈ −38). Sonra **yalnız tabanı** çevirin.
> 2. Kabaca 75° sağda, önde ve 75° solda ucun değdiği yere nokta koyun. Her noktada ham değeri okuyun (h_sağ, h_ön, h_sol).
> 3. Noktalar arasını cetvelle ölçün: a = SAĞ–ÖN, b = ÖN–SOL, c = SAĞ–SOL.
> 4. A = arccos((a² + b² − c²) / (2ab)). Sağdan sola toplam dönüş = 360° − 2A. **k1 = (360 − 2A) / |h_sol − h_sağ|**.
> 5. `k1=...` gönderin, ucu ÖN noktasına getirip `s1=0` gönderin. Sola dönünce T1 artmalı, artmıyorsa `i1` ile çevirin.
>
> Aşağıdaki şablon yöntemi yedektir.

Şablonu masaya, merkezi taban ekseninin altına gelecek şekilde bantlayın. 0° çizgisi kolun "ileri" yönü olsun.
Uç pimini çizgilere değdirin. Yukarıdan bakınca **sola dönüş pozitiftir.**
1. Önde 0° çizgisi: `--komut "p1=0"`
2. Sol 90° çizgisi: `--komut "p1=90"`. Taban o yönde uca dayanıyorsa (`HATA ... ucuna dayali`) bunun yerine sağ 90°'yi kullanın: `p1=-90`.

Her ikinci noktadan sonra şuna benzer bir çıktı gelir:

```
# KALIBRASYON: T2 kazanc = 0.28492 derece/adim (pot ~291 derece), isaret = 1, ham_sifir = 350.10 (EEPROM).
```

* Kazanç 0.26–0.30 arasında olmalı. Pot ≈ 270–300° demektir. Bu koldaki üç pitch potu **0.260–0.270** (266–276°) çıktı.
  * Firmware 0.22–0.35 dışındaki değeri reddeder (`HATA: hesaplanan kazanc ... makul degil`). Bu durumda açı yanlış girilmiştir, pot uca dayanmıştır ya da **kaplin kayıyordur**.
  * **Kaplin kayması testi:** Ekseni 1. noktaya geri getirip `r` gönderin. Ham değer ilk okumadan birkaç adımdan fazla farklıysa pot mili uzuvla birlikte tam dönmüyordur. Önce kaplini düzeltin.
* **Yanlış poz uyarısı:** 1. noktayı göndermeden önce `r` ile ham değere bakın. Aynı pozun önceki değerinden çok farklıysa (ör. 556 yerine 896) uzuv sandığınız pozda değildir.
  Aynı komutu doğru pozda yeniden göndermek, yanlış 1. noktanın yerine geçer.
* İlk noktadan sonra fikrinizi değiştirirseniz ilk noktayı yeniden göndermeniz yeterli. 20°'den yakın bir açı yeni ilk nokta sayılır.

> **Daha hassas, isteğe bağlı:** Çok noktalı ölçüm. Her eksende 4–5 açıda `--etiket "t2=-45"` gibi kayıt alın.
> Sonra `py -3 pc\kalib_oku.py --hesapla --kayit DOSYA.csv` çalıştırın. Çıktının sonunda `kN=... iN=...` komut satırı hazır gelir.
> Bu yöntem potun doğrusallığını da gösterir (`en büyük sapma` 1°'nin altında olmalı).

---

## Adım 4: Sıfır (her kaplin ayarından sonra; 1 dk)

Adım 3, sıfırı da ayarlar. Ama son ve en kolay doğrulanan referans olarak **kol dikken** sıfırı bir kez daha alın:

1. Kolu tamamen dik getirin: Kol-1, Kol-2 ve uç dik yukarı, taban ileri (şablonun 0° çizgisi). Telefonla her uzvun 90° olduğunu kontrol edin.
2. Gönderin:
   ```powershell
   py -3 pc\kalib_oku.py --port COM10 --komut "s1=0 s2=0 s3=0 s4=0"
   ```
3. Çıktıda dört satır `# KALIBRASYON: Tn = ... derece kabul edildi` görünür. LCD'de "Tn SIFIRI ALINDI" yazar.

Tek bir eksen kaydıysa yalnız onu düzeltin, ör. tabanı ileri getirip `s1=0`.
**En kolayı:** kol dimdikken SIFIRLA butonunu 3 saniye basılı tutun (ya da `z` gönderin). Aynı işi yapar.

---

## Adım 5: Uzuv boylarını ölç (15 dk)

Firmware L1 = 200, L2 = 160, L3 = 140 (nominal) ve L4 = 80 mm kullanır. L4, uç pimi **takılı olmayan** kolda ölçülen değerdir; 30 mm'lik pim takılırsa 90 yapın.

| Boy | Nereden nereye | Nasıl ölçülür |
|---|---|---|
| L1 | Masa yüzeyi → omuz ekseni (M8 mil merkezi) | Masadan milin üst kenarına, eksi 4 mm (mil yarıçapı) |
| L2 | Omuz mili merkezi → dirsek mili merkezi | İki milin **dış kenarları** arası, eksi 8 mm (bir mil çapı) |
| L3 | Dirsek mili merkezi → bilek mili merkezi | Aynı yöntem |
| L4 | Bilek mili merkezi → uç piminin ucu | Mil dış kenarından pim ucuna, eksi 4 mm |

Fark 1 mm'den büyükse yeni değerleri `firmware/kol_pot/kol_pot.ino` (`const float L1 = ...` … `L4`) ve `pc/kinematik.py` içine yazın,
sonra firmware'i yükleyin. Yükleme EEPROM'daki kalibrasyonu **silmez**.

---

## Adım 6: Doğrulama (20 dk)

1. **Dik poz:** Beklenen `T1 ≈ 0`, `T2 ≈ 0`, `T3 ≈ 0`, `T4 ≈ 0`, `X ≈ 0`, `Z ≈ 580` (pim takılıysa 590).
2. **Yön:** Her uzvu yukarı kaldırınca açısı artmalı. Tabanı sola çevirince T1 artmalı.
   Ters çıkarsa `iN=-1` (ya da `iN=+1`) ile düzeltin, sonra Adım 4.
3. **Yatay:** Kol-1 ileri yatay (telefon 0°) iken `T2 ≈ −90` olmalı (±1°). Taban şablonun ±45° çizgilerinde `T1 ≈ ±45` olmalı.
4. **A–B mesafesi:** Milimetrik kağıt ya da cetvel üzerinde aralarında **100 mm** ve **200 mm** olan işaretler belirleyin.
   * Uç pimini birinci işarete koyun, KAYDET'e basın. Sonra ikinciye götürüp tekrar basın. LCD'de `|AB|` görünür.
   * Her mesafeyi 5 kez, farklı kol pozlarıyla tekrarlayın. Kaydetmek için:
     ```powershell
     py -3 pc\izleyici.py --port COM10 --csv pc\olcumler.csv
     ```
   * **Hedef:** 100 mm'de ±3 mm, 200 mm'de ±5 mm. Hata bütçesi: [pc/hata_butcesi.py](../pc/hata_butcesi.py), rapor §4.5.
5. Hata büyükse kontrol sırası:
   * Uzuv boyları (Adım 5).
   * Sıfır (Adım 4).
   * Kazancı şüpheli eksen (Adım 3, açıları daha dikkatli ölçerek).
   * Kaplin boşluğu: uzvu tutup zorlayın; değer oynuyorsa set vidası gevşektir.

---

## Adım 7: Sonradan bir şey değişirse

| Ne oldu? | Yapılacak |
|---|---|
| Kaplin vidası gevşedi ya da aynı pot sökülüp takıldı | Vidayı sıkın, kol dikken **yalnız** `sN=...` (Adım 4). Kazanç aynı kalır |
| Pot yenisiyle değiştirildi | O eksende Adım 2 ve Adım 3, sonra Adım 4 |
| Pot kablosunun 5V/GND uçları değişti | `iN` ile işareti çevirin, sonra Adım 4 |
| Firmware yeniden yüklendi | Gerekmez; EEPROM korunur. `r` ile kontrol edin |
| LCD'de bir açının yanında `!` var | O pot uca dayalı, o konumdaki ölçüm geçersiz. Eklemi geri getirin; sık oluyorsa Adım 2 |
| Açılışta "EEPROM'da gecerli kalibrasyon yok" | Adım 3 ve 4 |
| Her şey karıştı, baştan başlamak istiyorum | `v=1`, sonra Adım 3 ve 4 |

---

## Sorun giderme

| Belirti | Olası neden | Çözüm |
|---|---|---|
| `kalib_oku.py`: "COM10 açılamadı" | Seri Monitör ya da başka bir betik portu tutuyor | Onları kapatın |
| Port listesi boş | Kablo yalnız şarj kablosu ya da CH340 sürücüsü yok | Başka kablo deneyin, sürücüyü kurun |
| `HATA: Tn potu ucuna dayali; sifir alinmadi` | O eksen pot sınırında | Eklemi biraz oynatın; olmuyorsa Adım 2 |
| `HATA: hesaplanan kazanc ... makul degil` | İki noktadan birinde açı yanlış girildi ya da pot uca dayalıydı | Adım 3'ü o eksen için tekrarlayın |
| Değer rastgele zıplıyor (std > 5) | Wiper kopuk (pin boşta) | Lehimi ve kabloyu kontrol edin |
| Kol dururken açı ±0.1° oynuyor | ADC'nin son basamağı | Normal. İsteğe bağlı: wiper–GND arasına 100 nF |
| Açı ters yönde artıyor | İşaret | `iN=-1` / `iN=+1`, sonra Adım 4 |
| Uzvu zorlayınca açı değişiyor ama uzuv dönmüyor | Kaplin boşluğu ya da gevşek set vidası | Vidaları sıkın, sonra Adım 4 |
| Seri Monitör'de komut çalışmıyor | Satır sonu ayarı | Hangi ayarda olursa olsun 0.4 s sonra işlenir; olmazsa "Newline" seçin |
| `pN=A` 2. noktada yeni "1. nokta" diyor | Arada kart resetlendi (`--komut` portu yeniden açtı) ya da iki açı 20°'den yakın | `--dinle` ya da Seri Monitör ile iki noktayı aynı oturumda gönderin |
| Kart sürekli yeniden başlıyor (`J` satırı gelmiyor, açılış mesajı tekrar ediyor) | Yükleme bozuk: 2026-12-22'de karttaki programda bir bayt yanlış bulundu | Doğrulamalı yeniden yükleyin: `arduino-cli upload --verify ...` ya da Arduino IDE → Tercihler → "Yüklemeden sonra kodu doğrula". EEPROM korunur |
| Kazanç çok büyük (pot > 360° gibi) ya da geri dönünce ham değer farklı | Kaplin kayıyor | Set vidalarını sıkın (tırtıklı milde dişe oturtarak), sonra yeniden ölçün |

---

## Adım 8: Kayıt formu (doldurup PROJE_DURUMU.md'ye işleyin)

`py -3 pc\kalib_oku.py --port COM10 --komut r` çıktısındaki değerleri yazın:

| Eksen | Dik pozda ham | Tarama min / max | KAZANÇ | İŞARET | ham_sıfır |
|---|---|---|---|---|---|
| θ1 taban | | | | | |
| θ2 omuz | | | | | |
| θ3 dirsek | | | | | |
| θ4 bilek | | | | | |

| Ölçülen boy | L1 | L2 | L3 | L4 |
|---|---|---|---|---|
| mm | | | | |

| Doğrulama | Gerçek | Ölçülen ortalama | En büyük hata |
|---|---|---|---|
| Dik poz Z | 580 (pimli 590) | | |
| A–B | 100 mm | | |
| A–B | 200 mm | | |
