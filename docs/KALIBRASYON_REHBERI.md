# Kalibrasyon Rehberi: Varyant P (4 × pot + Arduino Uno)

Bu rehber, monte edilmiş ve kablolanmış kolun potansiyometrelerini sıfırdan kalibre etmek içindir.
Projeyi ilk kez açan biri de yalnızca bu dosyayı izleyerek kalibrasyonu bitirebilmelidir.
Projenin şu anki durumu ve kalibrasyonda nerede kalındığı: [PROJE_DURUMU.md](PROJE_DURUMU.md).

| | |
|---|---|
| Firmware | [`firmware/kol_pot/kol_pot.ino`](../firmware/kol_pot/kol_pot.ino) |
| Yardımcı betik | [`pc/kalib_oku.py`](../pc/kalib_oku.py) (ham değer okuma, canlı gösterge, tarama, kazanç hesabı) |
| Bağlantılar | [`firmware/BAGLANTI.md`](../firmware/BAGLANTI.md) |
| Açı ve ölçü tanımları | [`docs/TASARIM_SPEC.md`](TASARIM_SPEC.md) |
| Süre | İlk kez ≈ 1.5–2 saat; sonradan yalnız sıfır pozu ≈ 5 dakika |

---

## 0. Önce şunu anlayın: üç parametre, üç ayrı neden

Firmware her eksenin açısını şu formülle hesaplar:

```
açı = İŞARET × (ham − ham_sıfır) × KAZANÇ        [derece]
```

* `ham`: potun ADC değeri (Uno'da 0…1023).
* Üç parametrenin her biri farklı bir şeye bağlıdır. Hangisinin ne zaman yeniden ölçüleceği buna göre belirlenir:

| Parametre | Neye bağlı? | Nerede saklanır? | Ne zaman yeniden ölçülür? |
|---|---|---|---|
| **KAZANÇ** (°/adım) | Yalnız potun kendisi (elektriksel açısı ≈ 270–300°) | `kol_pot.ino` → `KAZANC[]` (koda yazılır, kart yeniden yüklenir) | Yalnız pot **değiştirilirse**. Kaplin gevşetilip yeniden sıkılırsa **değişmez** |
| **İŞARET** (+1 / −1) | Potun takılış yönü ve 5V/GND uçlarının sırası | `kol_pot.ino` → `ISARET[]` | Pot ters takılırsa ya da 5V/GND uçları yer değiştirirse |
| **ham_sıfır** | Pot milinin kaplin içinde hangi açıda sıkıldığı | Kartın EEPROM'u (`z` komutu ya da SIFIRLA 3 s) | Kaplin vidası **her gevşetildiğinde**, pot her sökülüp takıldığında |

> **Altın kural:** Pot sökülüp takıldığında ya da kaplin kaydığında bütün kalibrasyon bozulmaz. Yalnızca
> ham_sıfır bozulur ve bu **tek bir komutla (`z`) 5 dakikada** yeniden alınır (Adım 6). Kazancı bir kez
> doğru ölçtüyseniz o pot için bir daha ölçmeniz gerekmez.

Bu yüzden sıralama önemlidir:
1. Önce mekanik işleri bitirin: potları ortalayın (Adım 2) ve doyma olmadığını görün (Adım 3).
2. Sonra kazancı ve işareti ölçün (Adım 4–5).
3. **En son** sıfır pozunu alın (Adım 6).

Sıfır pozunu aldıktan sonra kaplin vidası gevşerse yalnızca Adım 6'yı tekrarlayın.

---

## 1. Gerekenler

| Malzeme | Ne için |
|---|---|
| PC + Python 3.11 + `pyserial` (`py -3 -m pip install pyserial`) | `pc/kalib_oku.py` |
| Arduino IDE + "LiquidCrystal I2C" kütüphanesi (Frank de Brabander) | Firmware'i yeniden yüklemek |
| USB kablosu (kart CH340 klonuysa CH340 sürücüsü) | Kart ↔ PC |
| Telefonda **eğim ölçer / su terazisi** uygulaması | Pitch açılarını (θ2, θ3, θ4) ölçmek |
| Kağıda çizilmiş ya da basılmış **iletki şablonu** (0°, ±45°, ±90° çizgileri) | Taban açısını (θ1) ölçmek |
| Kumpas | Uzuv boyları L1…L4 |
| Cetvel ya da milimetrik kağıt | Son doğrulama (A–B mesafesi) |
| M3 set vidası için **1.5 mm alyan** (kaplin vidaları) | Potu ortalamak |
| Kitap, kutu, maskeleme bandı | Kolu belli pozlarda sabit tutmak |

**Port:** Arduino IDE'nin **Seri Monitörü ve Seri Çizici'si kapalı olmalı**, aksi halde `kalib_oku.py` portu açamaz.
Portu öğrenmek için:

```powershell
py -3 pc\kalib_oku.py
```

Örnek çıktı: `COM10 - USB-SERIAL CH340`. Aşağıdaki komutlarda `COM10` yerine kendi portunuzu yazın.
`kalib_oku.py` portu her açtığında Uno kendini resetler. Bu normaldir, EEPROM'daki kayıt silinmez.

---

## 2. Açı tanımları (karıştırmayın)

Şartnamedeki tanımlar ([TASARIM_SPEC.md](TASARIM_SPEC.md) §1):

* **θ1 (taban):** Yukarıdan bakınca **saat yönünün tersi (+)**. θ1 = 0 iken kol masanın +x yönüne, yani "ileri" bakar.
* **θ2 (omuz):** Kol-1'in **yatayla** yaptığı açı. Kol-1 ileri yatayken 0°, dikken 90°, geriye yatmışken 180°.
* **θ3 (dirsek):** Kol-2'nin Kol-1'e göre açısı. Kol-2, Kol-1'in **düz devamıysa** 0°.
* **θ4 (bilek):** Uç efektörün Kol-2'ye göre açısı. Düz devamıysa 0°.
* θ2, θ3 ve θ4'te **pozitif yön**, uzvu kaldırma yönüdür. Kol yandan bakınca saat yönünün tersine döner:
  ileriden yukarıya, yukarıdan geriye doğru.

Telefonun eğim ölçeri, üstüne konduğu uzvun **yatayla** yaptığı açıyı (mutlak açı, φ) verir. Eklem açılarına dönüşüm:

```
θ2 = φ(Kol-1)
θ3 = φ(Kol-2) − φ(Kol-1)
θ4 = φ(Uç)    − φ(Kol-2)
```

İşi kolaylaştırmak için ölçülen uzvun "altındaki" uzuvlar **dik** tutulur. Kol dikken telefon her uzvun açısını kolayca verir:

```
          θ3 = 0 (düz devam)              Kol-1 dik (θ2 = 90) iken Kol-2'nin pozisyonu:
              |
     geri  \  |  /  ileri                 Kol-2 dik yukarı         -> θ3 =   0
   (+45)    \ | /    (-45)                Kol-2 45° öne eğik       -> θ3 = -45
             \|/                          Kol-2 öne yatay          -> θ3 = -90
  (+90) ------o------ (-90)               Kol-2 45° geriye eğik    -> θ3 = +45
      geri yatay   ileri yatay            Kol-2 geriye yatay       -> θ3 = +90
              |
            Kol-1 (dik)
```

"İleri", θ1 = 0 iken kolun baktığı yöndür (+x). θ4 için de aynısı geçerlidir: Kol-1 ve Kol-2 dik, uç efektör eğilir.

---

## Adım 1: Bağlantı ve gürültü kontrolü (5 dk)

Kola dokunmadan:

```powershell
py -3 pc\kalib_oku.py --port COM10 --n 40 --etiket "durgun"
```

* Dört eksende de `std` değeri 0.5'in altında olmalı. Tipik değer 0.03–0.2'dir.
* Kol dururken LCD'de açıların ±0.1° oynaması **normaldir**. Bu ADC'nin son basamağının titremesidir ve uçta ≈ 1 mm'den az bir etki yapar.
* Hiçbir eksen `<- POT UCA DAYALI` uyarısı vermemeli. Ham değer 0 ya da 1023'e yapışmamalı.
  * **Kol garip bir pozdaysa** bir eksenin uca dayanması normal olabilir. Kolu dik poza alıp tekrar ölçün.
  * Değer pozdan bağımsız olarak hep 0 ise: wiper GND'ye kısa devre ya da kopuk.
  * Hep 1023 ise: wiper 5V'a kısa devre.
  * Bağlantı tablosu: [BAGLANTI.md](../firmware/BAGLANTI.md) §1.1.
* `std` 1'den büyükse: kablo temassız ya da ölçüm sırasında kol oynadı. Wiper ile GND arasına 100 nF kondansatör eklemek yardımcı olur.

---

## Adım 2: Potları ortalama (mekanik, eksen başına ≈ 10 dk)

**Neden?** Pot yalnızca ≈ 300° döner (orta konumdan ±150°). Eklemlerin çalışma aralığı ±117.7°'ye (omuzda 235°'ye) kadar çıkar.
Kaplin, pot milini ortadan 40–50° kaymış halde sıkarsa eklem aralığının bir ucunda pot sonuna dayanır:

* O bölgede ölçüm donar, kart hareketi görmez.
* Pot zorlanıp kırılabilir.

Bu sorunu **yazılım ya da kalibrasyon düzeltemez**, mekanik olarak düzeltilmelidir.

**Her pot, eksen aşağıdaki pozdayken ortada (ham ≈ 512) olmalıdır:**

| Eksen | Ortalama pozu | Hedef ham | Tolerans |
|---|---|---|---|
| θ1 taban | Kol ileri bakıyor (θ1 = 0) | 512 | ±20 |
| θ2 omuz | **Kol-1 dimdik yukarı (θ2 = 90°)**, yatay değil! | 512 | ±15 |
| θ3 dirsek | Kol-2, Kol-1'in düz devamı (θ3 = 0) | 512 | ±20 |
| θ4 bilek | Uç efektör, Kol-2'nin düz devamı (θ4 = 0) | 512 | ±20 |

En kolay yol: kolu tamamen **dik** poza alın (Kol-1, Kol-2 ve uç dik yukarı, taban ileri). Bu tek pozda dört pot da ortada olmalıdır.

1. Canlı göstergeyi açın:
   ```powershell
   py -3 pc\kalib_oku.py --port COM10 --canli
   ```
   Ekranda her eksen için ham değer ve parantez içinde **ortadan farkı** görünür, ör. `T2  351.4 (-160.1)`.
   Hedef, parantez içindeki değerin 0'a yakın olmasıdır.
2. Ayarlanacak uzvu ortalama pozunda sabitleyin (bant, kitap ya da ikinci bir kişi).
3. Kaplinin **yalnızca pot tarafındaki** (Ø6.35, potun girdiği uç) set vidalarını 1.5 mm alyanla gevşetin.
   **M8 mil tarafındaki vidalara dokunmayın**, onlar uzvu mile bağlar.
4. Uzvu oynatmadan pot milini parmakla çevirin. Parantez içindeki değer 0'a yaklaşmalı.
   * 100 adım ≈ 29° demektir; 160 adımlık bir sapma yaklaşık sekizde bir tur eder.
5. Vidaları sıkın. Sıkarken mil biraz dönebilir, sıktıktan sonra değere tekrar bakın. Tolerans içindeyse bitti.
6. Diğer eksenlere geçin. Ctrl+C ile çıkın.

**Taban (θ1) için not:** Basılı tabanda kaplin vidalarına ulaşacak bir yol **yoktur** (tasarım eksikliği, bkz.
[PROJE_DURUMU.md](PROJE_DURUMU.md) "Bilinen sorunlar"). Mevcut kolda tabana sonradan bir erişim deliği delindi; alyan oradan girer.
Taban potunu ayarlarken kol ileri baksın: tablanın kenarına ya da masaya bir referans çizgisi çizin.

---

## Adım 3: Doyma taraması (eksen başına 1 dk)

Her eksenin bütün çalışma aralığında potun uca dayanmadığını doğrulayın. Komutu çalıştırın ve 20 saniye içinde **o ekseni yavaşça
bir uçtan (mekanik durdurucusundan) diğer uca, sonra geri** götürün:

```powershell
py -3 pc\kalib_oku.py --port COM10 --tara 20 --etiket "tara_t2"
```

* İlgili eksende `doymuş örnek = %0` olmalı. `min` değeri 5'ten büyük, `max` değeri 1018'den küçük olmalı.
* `aralık`, eksenin döndüğü açıyı kabaca verir: omuzda ≈ 235°, dirsek ve bilekte ≈ 235°, tabanda ≈ 280°.
* Doyma varsa Adım 2'ye dönün ve potu daha iyi ortalayın.
* Her eksen için tekrarlayın (`tara_t1`, `tara_t3`, `tara_t4`).
* Bu adımda bir ekseni hareket ettirirken diğer eksenlerin değeri de değişebilir. Yalnız hareket ettirdiğiniz ekseni değerlendirin.

---

## Adım 4: Kazanç ve işaret ölçümü (çok noktalı, ≈ 30–40 dk)

Her eksende en az **4–5 farklı bilinen açıda** ham değer kaydedilir. Betik bu noktalara doğru uydurur
(en küçük kareler) ve kazancı, işareti ve potun doğrusallığını verir. İki noktalı yöntemden daha sağlamdır,
çünkü kötü ölçülmüş bir nokta hemen "sapma" olarak görünür.

**Başlamadan önce:** Eski kayıtları karıştırmamak için yeni bir kayıt dosyası kullanın, ör.
`--kayit pc\kalib_2026-12-20.csv`. Bu dosya adını bu adımdaki **bütün** komutlarda ve Adım 5'te aynı yazın.

**Her ölçümde:**
1. Uzvu açıya getirin. Telefonu uzvun düz bir yüzeyine koyun ve açıyı **±0.5°** içinde tutun.
2. Kol tamamen hareketsizken komutu çalıştırın. Komut ≈ 3 saniye sürer, bu sırada dokunmayın.
3. Çıktıda `UYARI: std > 1` görürseniz o ölçümü tekrarlayın.
4. Her açıyı tercihen **iki kez** ölçün (uzvu uzaklaştırıp geri getirerek). Bu, kaplin boşluğunu da ortaya çıkarır.

Etiketteki açı, şartnamedeki **eklem açısıdır** (§2'deki tanımlar).

### 4.1 Omuz (θ2): Kol-2 ve uç ne durumda olursa olsun, telefon Kol-1'in üstünde

| Poz | Telefonun gösterdiği | Komut |
|---|---|---|
| Kol-1 ileri yatay | 0° | `py -3 pc\kalib_oku.py --port COM10 --kayit pc\kalib_2026-12-20.csv --etiket "t2=0"` |
| 45° yukarı, önde | 45° | `... --etiket "t2=45"` |
| Dik | 90° | `... --etiket "t2=90"` |
| 45° geriye yatık | 45° (geride) | `... --etiket "t2=135"` |
| (isteğe bağlı) hafif aşağı, önde | −20° | `... --etiket "t2=-20"` |

`...`, ilk satırdaki `py -3 pc\kalib_oku.py --port COM10 --kayit pc\kalib_2026-12-20.csv` kısmının aynısıdır.

### 4.2 Dirsek (θ3): Kol-1 **dik** (θ2 = 90°) sabit, telefon Kol-2'nin üstünde

| Kol-2 | Telefon (yatayla) | Etiket |
|---|---|---|
| Öne yatay | 0°, önde | `t3=-90` |
| 45° öne eğik | 45°, önde | `t3=-45` |
| Dik (Kol-1'in devamı) | 90° | `t3=0` |
| 45° geriye eğik | 45°, geride | `t3=45` |
| Geriye yatay | 0°, geride | `t3=90` |

Kol-1'in gerçekten dik olduğunu her ölçümden önce telefonla kontrol edin. Kol-1 dik değilse, ör. 88°'deyse,
θ3 = φ(Kol-2) − φ(Kol-1) formülüyle düzeltilmiş açıyı yazın.

### 4.3 Bilek (θ4): Kol-1 ve Kol-2 **dik**, telefon uç efektörün üstünde

4.2'deki tablonun aynısı; etiketler `t4=-90`, `t4=-45`, `t4=0`, `t4=45`, `t4=90`.

### 4.4 Taban (θ1): kağıt iletki şablonu

1. İletki şablonunu (0°, ±45°, ±90° çizgileri) masaya, **merkezi taban dönme ekseninin tam altına** gelecek şekilde bantlayın.
   0° çizgisi kolun "ileri" (+x) yönü olsun.
2. Kolu öne uzatıp uç pimini masaya değdirin. Pim, şablon merkezinden ≈ 200–300 mm uzakta bir çizginin üzerinde olsun.
   Kolun pitch pozu bu ölçüm için önemli değildir, yalnız taban açısı ölçülür.
3. Yukarıdan bakınca **saat yönünün tersi pozitiftir**: sola dönüş +, sağa dönüş −.

| Uç pimi hangi çizgide | Etiket |
|---|---|
| Sağ 90° | `t1=-90` |
| Sağ 45° | `t1=-45` |
| Önde 0° | `t1=0` |
| Sol 45° | `t1=45` |
| Sol 90° | `t1=90` |

---

## Adım 5: Kazancı hesapla ve firmware'e yaz (10 dk)

```powershell
py -3 pc\kalib_oku.py --hesapla --kayit pc\kalib_2026-12-20.csv
```

Her eksen için şu çıktılar gelir:

* `KAZANÇ`, yani °/adım. Beklenen değer 0.26–0.30 aralığıdır; potun elektriksel açısı ≈ 270–300° demektir.
* `İŞARET`.
* `en büyük sapma`: **1°'nin altında** olmalı. Değilse o eksenin noktalarından biri kötü ölçülmüştür.
  O noktayı tekrar ölçün. Kötü satırı CSV'den Excel ya da Not Defteri ile silebilirsiniz.
* `açı 0'daki ham`: bu değeri Adım 6'nın kontrolü için not edin.
* Bir `UYARI: ... pot uca dayanıyor` satırı çıkarsa Adım 2'ye dönün.

Çıktının sonunda firmware'e yazılacak iki satır hazır gelir, örneğin:

```
const float KAZANC[4] = {0.29326f, 0.28492f, 0.29969f, 0.29326f};
const int8_t ISARET[4] = {+1, +1, -1, +1};
```

1. `firmware/kol_pot/kol_pot.ino` dosyasında `const float KAZANC[4] = ...` (iki satırlık) ve `const int8_t ISARET[4] = ...`
   satırlarını bulun (≈ 128–133. satırlar) ve bu satırlarla değiştirin.
2. Arduino IDE ile yükleyin: Kart: Arduino Uno, port COM10.
3. Seri Monitör'ü kapatın, sonra kontrol edin:
   ```powershell
   py -3 pc\kalib_oku.py --port COM10 --komut h
   ```
   `# KAZANC` satırında yeni değerler görünmeli.

> İşaret düzeltmesini **ya** `ISARET[]` ile **ya da** potun 5V/GND uçlarını değiştirerek yapın, ikisini birden yapmayın.
> Kabloyla düzeltirseniz kazancı yeniden ölçmeniz gerekmez, ama `ISARET` değerini +1 bırakın.

Firmware yeniden yüklenince EEPROM'daki sıfır kaydı **silinmez**. Ama kazanç ve işaret değiştiği için **Adım 6 zorunludur**.

---

## Adım 6: Sıfır pozu (her kaplin ayarından sonra tekrar; 5 dk)

**Sıfır pozu:** θ1 = θ2 = θ3 = θ4 = 0. Taban ileri bakar. Kol-1, Kol-2 ve uç efektör **tek düz çizgide, yatay, ileri** uzanır.
Uç, masadan ≈ 200 mm yüksekte ve tabandan ≈ 390 mm ileridedir.

1. Kolu bu poza getirin. Kol yerçekimiyle düşer, Kol-1 ve Kol-2'nin altına kitap ya da kutu koyarak destekleyin.
2. Telefonu sırayla Kol-1, Kol-2 ve uç efektörün üstüne koyun. Üçü de **0.0° ± 0.3°** göstermeli.
   Taban, şablonun 0° çizgisinde olmalı.
3. Kola dokunmadan sıfırı kaydedin:
   ```powershell
   py -3 pc\kalib_oku.py --port COM10 --komut z
   ```
   Ya da kartın SIFIRLA butonunu **3 saniye** basılı tutun. LCD'de "SIFIR POZU KAYDEDILDI" yazar.
   Çıktıda `# KALIBRASYON: Sifir pozu kaydedildi (EEPROM). ham_sifir = ...` satırı görünür.
4. **Kontrol:** `ham_sifir` değerlerini Adım 5'teki `açı 0'daki ham` değerleriyle karşılaştırın.
   Fark 3 adımdan (≈ 1°) küçük olmalı.
   * Fark büyükse sıfır pozu tam yatay değildir ya da Adım 4'ten sonra kaplin kaymıştır. Pozu düzeltip tekrar `z` gönderin.
5. Bu pozda LCD ve `J` satırı yaklaşık şunu göstermeli:
   `T1..T4 ≈ 0`, `X ≈ 390`, `Y ≈ 0`, `Z ≈ 200` (uzuv boyları nominalse).

---

## Adım 7: Uzuv boylarını ölç (15 dk)

Firmware nominal boyları kullanır: L1 = 200, L2 = 160, L3 = 140, L4 = 90 mm. Baskı ve montaj farkları uçta birkaç mm hata yapar.

| Boy | Nereden nereye | Nasıl ölçülür |
|---|---|---|
| L1 | Masa yüzeyi → omuz ekseni (M8 mil merkezi) | Kumpasın derinlik çubuğu ya da cetvel ile masadan milin üst kenarına, eksi 4 mm (mil yarıçapı) |
| L2 | Omuz mili merkezi → dirsek mili merkezi | Kumpasla iki milin **dış kenarları** arası, eksi 8 mm (bir mil çapı) |
| L3 | Dirsek mili merkezi → bilek mili merkezi | Aynı yöntem |
| L4 | Bilek mili merkezi → uç piminin ucu | Mil dış kenarından pim ucuna, eksi 4 mm |

Yeni değerleri iki yere yazın:

* `firmware/kol_pot/kol_pot.ino` → `const float L1 = ...` … `L4` (≈ 91–94. satırlar). Sonra kartı yeniden yükleyin.
  Bu değişiklik sıfır kaydını bozmaz.
* `pc/kinematik.py` başındaki `L1..L4` sabitleri (PC tarafındaki hesap ve testler için).

---

## Adım 8: Doğrulama (20 dk)

1. **Dik poz:** Kol-1, Kol-2 ve uç dik, taban ileri. Beklenen: `T2 ≈ 90`, `T3 ≈ 0`, `T4 ≈ 0`, `X ≈ 0`, `Z ≈ L1+L2+L3+L4 ≈ 590`.
2. **Taban:** Uç pimi şablonun ±45° ve ±90° çizgilerindeyken `T1` bu değerleri ±1° içinde göstermeli.
3. **A–B mesafesi:** Milimetrik kağıt ya da cetvel üzerinde aralarında **100 mm** ve **200 mm** olan işaretler belirleyin.
   * Uç pimini birinci işarete koyun, KAYDET'e basın (A).
   * İkinci işarete götürün, tekrar basın (B). LCD'de `|AB|` görünür.
   * Her mesafeyi 5 kez, farklı kol pozlarıyla tekrarlayın. Sonuçları kaydetmek için:
     ```powershell
     py -3 pc\izleyici.py --port COM10 --csv pc\olcumler.csv
     ```
   * Kayıt formuna (Adım 10) ortalamayı ve en büyük hatayı yazın.
   * **Hedef:** 100 mm'de ±3 mm, 200 mm'de ±5 mm. Hata bütçesi: [pc/hata_butcesi.py](../pc/hata_butcesi.py), rapor §4.5.
4. Hata büyükse kontrol sırası:
   * Uzuv boyları (Adım 7).
   * Sıfır pozu (Adım 6).
   * Sapması büyük eksenin kazancı (Adım 4).
   * Kaplin boşluğu: uzvu tutup potu oynatmadan elle zorlayın; değer oynuyorsa set vidası gevşektir.

---

## Adım 9: Sonradan bir şey değişirse ne yapmalı?

| Ne oldu? | Yapılacak |
|---|---|
| Bir kaplin vidası gevşedi ya da pot sökülüp aynı pot takıldı | O eksende Adım 2 (ortalama), sonra **yalnız Adım 6** (sıfır pozu), sonra Adım 8.1 ile kontrol. Kazanç **aynı kalır** |
| Pot yenisiyle değiştirildi | O eksende Adım 2, 3, 4, 5, sonra Adım 6 |
| Pot kablosunun 5V/GND uçları değişti | Yön ters döner. O eksende `ISARET` değerini çevirin (Adım 5), sonra Adım 6 |
| Firmware yeniden yüklendi (kazanç değişmeden) | Gerekmez; EEPROM'daki sıfır korunur. Emin olmak için Adım 8.1 |
| LCD açıları saçma gösteriyor (ör. dururken T1 = 179°) | EEPROM'da eski ya da yanlış bir sıfır kaydı var. Adım 6 |
| Açılışta "EEPROM'da gecerli kalibrasyon yok" uyarısı | Adım 6 |

---

## Sorun giderme

| Belirti | Olası neden | Çözüm |
|---|---|---|
| `kalib_oku.py`: "COM10 açılamadı" | Seri Monitör ya da başka bir betik portu tutuyor | Onları kapatın |
| Port listesi boş | USB kablosu yalnız şarj kablosu ya da CH340 sürücüsü yok | Başka kablo deneyin, sürücüyü kurun |
| Bir eksen hep ≈ 0 ya da ≈ 1023 | Pot uca dayalı (poz) ya da wiper kısa devre | Kolu dik poza alıp tekrar okuyun; değişmiyorsa kabloyu ölçün |
| Değer rastgele zıplıyor (std > 5) | Wiper kopuk (pin boşta) | Lehimi ve kabloyu kontrol edin |
| Kol dururken açı ±0.1° oynuyor | ADC'nin son basamağı | Normal. İsteğe bağlı: wiper–GND arasına 100 nF |
| Açı ters yönde artıyor | İşaret | Adım 5 (`ISARET`) |
| Uzvu elle zorlayınca açı değişiyor ama uzuv dönmüyor | Kaplin boşluğu ya da gevşek set vidası | Vidaları sıkın, sonra Adım 6 |
| `en büyük sapma` > 1° | Kötü ölçülmüş nokta ya da pot doğrusal değil | O noktayı tekrar ölçün; tekrar çıkarsa daha fazla nokta alın |
| LCD boş | Kontrast | I²C modülündeki mavi trimpot |

---

## Adım 10: Kayıt formu (doldurup PROJE_DURUMU.md'ye işleyin)

| Eksen | Ortalama pozunda ham | Tarama min / max | KAZANÇ | İŞARET | Sapma (°) | ham_sıfır |
|---|---|---|---|---|---|---|
| θ1 taban | | | | | | |
| θ2 omuz | | | | | | |
| θ3 dirsek | | | | | | |
| θ4 bilek | | | | | | |

| Ölçülen boy | L1 | L2 | L3 | L4 |
|---|---|---|---|---|
| mm | | | | |

| Doğrulama | Gerçek | Ölçülen ortalama | En büyük hata |
|---|---|---|---|
| Dik poz Z | 590 | | |
| A–B | 100 mm | | |
| A–B | 200 mm | | |
