# Proje Durumu ve Yapılacaklar

Son güncelleme: **2026-12-20** (sürüm 1.6.0)

Projeyi bu konuşmalara erişimi olmadan devralan biri için özet: neler bitti, fiziksel kolda neler bulundu,
sırada ne var. Kalibrasyonun nasıl yapılacağı ayrıntılı olarak [KALIBRASYON_REHBERI.md](KALIBRASYON_REHBERI.md) dosyasında.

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
| **Kalibrasyon** | **Devam ediyor**: sıfır alındı, kazanç ve işaret kaldı (bkz. §2.5) | `docs/KALIBRASYON_REHBERI.md` |

Projede kalan tek büyük iş kalibrasyon. Ardından gerçek ölçüm sonuçlarıyla raporun güncellenmesi gelecek.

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

---

## 4. Yapılacaklar (sırayla)

Ayrıntılar [KALIBRASYON_REHBERI.md](KALIBRASYON_REHBERI.md) içinde, adım numaraları rehbere göredir.

- [x] Yazılımsal kalibrasyon firmware'i (v1.6.0) karta yüklendi; dik pozda sıfır alındı (2.5).
- [ ] **1. Taban kaplininin pot milini tuttuğunu doğrula.** Tabanı ±45° çevirip 0'a geri getirin; ham değer aynı yere dönmeli (±2 adım).
- [ ] **2. Uca dayanma taraması** (Adım 2), dört eksen. Özellikle tabanın hangi yönde kaç dereceden sonra dayandığını not edin.
- [ ] **3. İki nokta kazanç ve işaret** (Adım 3, `pN=A`), dört eksen.
- [ ] **4. Dik pozda son sıfır** (Adım 4, `s1=0 s2=90 s3=0 s4=0`).
- [ ] **5. L1…L4'ü kumpasla ölç**, firmware ve `pc/kinematik.py`'ye yaz (Adım 5).
- [ ] **6. Doğrulama** (Adım 6): dik poz, yön, yatay, 100 ve 200 mm A–B ölçümleri. Sonuçları rehberin kayıt formuna ve buraya yaz.
- [ ] 7. (İsteğe bağlı) LCD'de ±0.1° titremeyi gizlemek için firmware'e küçük bir ölü bant ya da histerezis ekle.
- [ ] 8. (İsteğe bağlı) Taban potunu erişim deliğinden yeniden ortalayarak tabanın tam ±140° aralığını kullanılabilir yap.
- [ ] 9. CAD: taban erişim deliğini üretece ekle (3.1), STL ve STEP'i yeniden üret, CHANGELOG'a yaz.
- [ ] 10. Rapor: gerçek kalibrasyon değerleri ve doğrulama sonuçlarıyla §4.5 ve sonuç bölümünü güncelle; `RAPOR.docx`'i yeniden üret.
