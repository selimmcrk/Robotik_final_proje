# Projenin Hikâyesi

Bu belge projeyi hiç bilmeyen biri için yazıldı. Ne yaptığımızı, nerede hata yaptığımızı, hatayı nasıl çözdüğümüzü ve bugün baştan yapsak neyi değiştireceğimizi tarih sırasıyla anlatır. Tarihler git geçmişinden, [değişiklik günlüğünden](../CHANGELOG.md) ve [RAPOR.md](../RAPOR.md) Ek B'den alındı.

**Proje bir cümleyle:** Motoru olmayan, elle hareket ettirilen dört eksenli bir kol. Ucu A noktasından B noktasına götürülür; her eksendeki potansiyometre açıyı ölçer, Arduino da A–B mesafesini hesaplayıp ekranda gösterir.

**Bugünkü durum:** Kol çalışıyor ve dört ekseni kalibre edildi. Mesafeyi ise olduğundan kısa ölçüyor: 100 mm yerine yaklaşık 95 mm. Hedef ±3 mm idi, henüz tutmadı.

![Kolun bitmiş hâli](fotograflar/kol_genel.jpg)

| Aşama | Tarih (2026) | Sürümler |
|---|---|---|
| [1. Tasarım](#1-tasarım) | 23 Kasım – 2 Aralık | [v1.0.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.0.0) – [v1.2.2](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.2.2) |
| [2. Malzeme ve sipariş](#2-malzeme-ve-sipariş) | 1 – 6 Aralık | [v1.1.1](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.1.1), [v1.3.1](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.3.1) |
| [3. Baskı ve montaj](#3-baskı-ve-montaj) | 6 – 19 Aralık | [v1.3.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.3.0), [v1.5.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.5.0) |
| [4. Arduino programı](#4-arduino-programı) | 29 Kasım – 22 Aralık | [v1.4.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.4.0), [v1.6.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.6.0), [v1.7.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.7.0) |
| [5. Kalibrasyon ve ölçüm](#5-kalibrasyon-ve-ölçüm) | 19 – 23 Aralık | [v1.6.1](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.6.1), [v1.7.0](https://github.com/selimmcrk/Robotik_final_proje/releases/tag/v1.7.0) |

---

## 1. Tasarım

**Ne yaptık?** Derste çizilen kolu ([ders notu](ders/RobotikDersteYazılanlar.pdf)) ölçülendirdik: 200 mm kolon, ardından 160, 140 ve 90 mm uzuvlar. Model elle çizilmedi. Bir C# programı SolidWorks'ü çalıştırıp bütün parçaları üretiyor ([RobotKolUretec.cs](../cad/uretec/RobotKolUretec.cs)). Bir ölçüyü değiştirince model baştan üretiliyor ve parçaların çarpışıp çarpışmadığı yeniden deneniyor.

![Kolun SolidWorks montajı](../cad/montaj/gorsel_Pot_izometrik.png)

**Hatalar ve çözümler**

| Hata | Çözüm |
|---|---|
| Potansiyometre kaplini önce 3D baskı olarak tasarlandı | Hazır esnek kaplin seçildi; mil boyları ve taban yüksekliği buna göre değişti (R3, 29 Kasım) |
| Kablolar için açılan 3 mm ağızlı oyuklar kabloyu gizlemiyordu, kablo başlığı da sığmıyordu | Parçaların içinden geçen kapalı 9 × 9 mm tüneller yapıldı (R5, 2 Aralık) |
| Kutudaki anahtar yuvarlak sanıldı ve kapağa yuvarlak delik açıldı | Aynı gün üretici çizimine bakıldı, delik dikdörtgene çevrildi (R6, 2 Aralık) |
| **Taban kaplininin vidalarına ulaşacak delik unutuldu** | Tasarımda fark edilmedi, montajda ortaya çıktı (3. aşama) |

**Daha iyisi:** Çarpışma testi parçaların sığdığını gösterir, alyan anahtarının girip girmediğini göstermez. Her vida için "buna hangi aletle, nereden ulaşacağım?" diye sormalıydık. Hazır parçaların ölçülerini de çizimden önce almalıydık.

## 2. Malzeme ve sipariş

**Ne yaptık?** Önce fiyat araştırması ve sipariş listesi hazırladık (1 Aralık), sonra dört mağazadan sipariş verdik (6 Aralık). Kargo dahil **2.660,01 TL** ödendi; filament ve baskı buna dahil değil. Ayrıntı: [sipariş klasörü](../siparis/).

**Hatalar ve çözümler**

| Hata | Çözüm |
|---|---|
| Rulman, cıvata, pim ve somun beş ayrı mağazadan listelenmişti | Bazı ucuz parçalar listeden çıkarıldı, yerel hırdavatçıya bırakıldı |
| Kargo yine de 598,98 TL tuttu (ödenenin yaklaşık %23'ü) | Çözülmedi |
| Listedeki mini breadboard yerine orta boy alındı | Kutudaki yuva mini boya göre çizilmişti; uyumu kayda geçmedi |

**Daha iyisi:** Bütün hırdavat tek mağazadan alınabilecek şekilde seçilebilirdi. Filament ve baskı bedeli de baştan kaydedilseydi projenin gerçek maliyeti bilinirdi.

## 3. Baskı ve montaj

**Ne yaptık?** 13 çeşit parça baskıya gönderildi: masaya oturan kısım siyah, dönen kısımlar kırmızı ([liste](../siparis/baski/)). Montaj, kablolama ve lehim 19 Aralık'ta bitmişti. Kol ahşap bir levhaya vidalandı, elektronik kutusu da yanına kondu.

![Kol katlanmış durumda, ekran çalışıyor](fotograflar/kol_katli.jpg)

**Tasarımdan farklar:** KAYDET düğmesi kolun ucunda değil, kutunun kapağında. Kutu kapağı kırmızı değil, siyah basıldı.

**Hatalar ve çözümler**

| Hata | Çözüm |
|---|---|
| Taban kaplininin vidalarına alyan girmiyordu | Tabanın yan duvarına elle delik açıldı. **Bu delik CAD dosyalarında hâlâ yok** |
| Fiberli somun M8 cıvataya zor geçti; zorlarken kolon omuzun hemen altından çatladı | Çatlak yapıştırıldı. Ölçüme etkisi henüz denenmedi |
| Belgede omuz potansiyometresinin yanlış konumda ortalanması yazıyordu | 13 Aralık'ta düzeltildi: omuz, kol **dikken** ortalanır (v1.4.1) |
| Potansiyometreler ortalanmadan sıkıldı, 39–52° kaymışlardı | Yeniden ortalama denendi ama vida sıkılırken mil hep kaydı. Ayar yazılıma taşındı (4. aşama) |
| Çelik uç pimi takılmadı | Uç boyu yeniden ölçüldü (80 mm) ve programa girildi |

**Daha iyisi:** Bütün kolu basmadan önce tek bir mafsalı basıp denemeliydik. Vida erişimi, kaplin ve zor geçen somun sorunu o denemede ortaya çıkardı. Fiberli somunu da önce parça dışında cıvataya alıştırmalıydık.

## 4. Arduino programı

**Ne yaptık?** Program açıları okuyor, uç noktasını hesaplıyor, A ve B'yi kaydedip farkı gösteriyor ([kol_pot.ino](../firmware/kol_pot/kol_pot.ino)). LCD ekran desteği 11 Aralık'ta, bilgisayardan komutla kalibrasyon 20 Aralık'ta eklendi. 22 Aralık'tan beri kol dimdikken dört açı da 0 görünüyor; sıfırlamak için bir düğmeye 3 saniye basmak yetiyor.

**Hatalar ve çözümler**

| Hata | Çözüm |
|---|---|
| Kart yaklaşık 1,3 saniyede bir yeniden başlıyordu. 20 Aralık'ta nedeni bulunamadı | 22 Aralık'ta karttaki program geri okundu: 22.106 bayttan biri yanlıştı. Yükleme USB üzerinde bozuluyor, yükleyici de bunu denetlemiyormuş. `--verify` seçeneğiyle çözüldü |
| Kart bazen ekranı ararken takılıp kalıyordu | Ekran hattı açılışta kurtarılıyor; ekran yanıt vermezse ölçüm yine sürüyor. Kablo çıkarılarak denenmedi |
| Kayan kaplinin verdiği anlamsız kazanç kabul ediliyordu | Fiziksel olarak mümkün olmayan değerler artık reddediliyor |

**Daha iyisi:** Yüklemeyi ilk günden doğrulamalıydık. İki gün nedeni bilinmeyen bir arıza, tek bir seçenekle önlenebilirdi.

## 5. Kalibrasyon ve ölçüm

**Ne yaptık?** Her eksende "potansiyometredeki bir birim kaç derece?" sorusunu yanıtladık.

- **20 Aralık:** Omuz, dirsek ve bilek kalibre edildi. Taban edilemedi, çünkü kaplin kayıyordu.
- **22 Aralık:** Potansiyometreler sökülüp takıldı, dört eksen baştan kalibre edildi.
- **23 Aralık:** Kol dimdikken sıfırlandı, gezdirilip geri getirildi; dört açı da 0'a yakın döndü.

Ham kayıtlar: [20 Aralık](kalibrasyon_kayitlari/2026-12-20_oturum.md), [22 Aralık](kalibrasyon_kayitlari/2026-12-22_oturum.md).

**Hatalar ve çözümler**

| Hata | Çözüm |
|---|---|
| Taban 90° döndüğünde potansiyometre yalnızca 57° döndü: mil kapline tam oturmamıştı | Potansiyometreler yeniden takıldı; 22 ve 23 Aralık'ta kayma görülmedi |
| Taban açısını kâğıt kenarına gözle hizalamak 14° yanılttı | Uç üç noktaya değdirildi, aralar cetvelle ölçüldü ve açı kosinüs teoremiyle bulundu |
| Mesafe kısa ölçülüyor: 100 mm → yaklaşık 95 mm, 295 mm → yaklaşık 285 mm | **Çözülmedi.** Omuz açısındaki 2–3°'lik hata bir testi büyük ölçüde açıklıyor, ama omuz düzeltmesi 100 mm ölçümünü iyileştirmedi |

**Daha iyisi:** Uzuv boylarını montajdan önce kumpasla ölçmeli, uzuvlara 0° ve 90° için dayama yüzeyi koymalı ve mesafe testini son günlere bırakmamalıydık. Aşınmayan ve sona dayanmayan [AS5600 manyetik sensör](SENSOR_MCU_ANALIZ.md) de daha uygun olurdu; bu seçenek tasarlandı ama üretilmedi.

---

## Kısaca öğrendiklerimiz

1. Formülün doğru olması ölçümün doğru olmasına yetmiyor. Sonucu sensörün mile nasıl bağlandığı belirliyor.
2. Parçanın sığması yetmez, aletin de girmesi gerekir.
3. Mekanikte tutturulamayan ayar bazen yazılımda kolayca yapılabilir.
4. Göz yanıltır. Açıyı ölçemiyorsanız uzunluk ölçüp hesaplayın.
5. "Yükledim" demek "doğru yüklendi" demek değildir.

## Sırada ne var?

100 ve 200 mm aralıkları farklı konumlarda beşer kez ölçmek, uzuv boylarını kumpasla almak, erişim deliğini CAD'e eklemek. Güncel liste: [PROJE_DURUMU.md](PROJE_DURUMU.md).
