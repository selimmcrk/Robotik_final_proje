# Revizyon R5: kapalı kablo tünelleri, menteşeli kutu kapağı, kutu içi kablo kanalları (2026-12-02)

Geometrinin tek kaynağı `cad/uretec/RobotKolUretec.cs` (`Olcu`, `KutuOlcu`). Kutunun ayrıntıları `docs/KUTU_TASARIM.md` §8'de.

## Doğrulama (SolidWorks 2026)
- Kol pot ve AS5600 montajlarında girişim 0.
- Örnek pozda (30, 60, −100, −40) montajdan okunan uç noktası (175.695, 101.437, 159.941). İleri kinematikle birebir aynı.
- Eklem sınırları değişmedi: θ1 ±140°, θ2 −27.7°…207.7°, θ3 ve θ4 ±117.7°.
- Kutu montajlarında (Uno ve Nano) girişim 0.
- **Menteşe testi:** Kapak ve LCD 0°, 30°, 60°, 90° ve 110° açıldığında girişim 0.
- Bütün baskı parçaları tek gövde.

## A. Robot kol: açık oyuklar yerine kapalı kablo tünelleri
R3'teki 3 mm ağızlı oyuklar kaldırıldı. Kablo bu oyuklarda görünebiliyordu ve Dupont konnektörü oyuğa sığmıyordu. Yerlerine parçanın içinden geçen **kapalı tüneller** geldi.
- **Tünel kesiti:** Gövdede 9 × 9, yanakta 9 × 7.
- **Neden 9 mm:** Jumper kablonun Dupont başlığı (2.5 × 2.5 × 14) ve zil teli tünelden itilerek geçer. Kesit 9 × 10 olduğundan 14 mm'lik başlık 90° köşeyi dönebilir. Bu köşeyi dönebilecek en uzun parça yaklaşık 27 mm.
- **Kol 03/04 kablo yolu:**
  1. Kablo pot portundan girer. Port yanak dış yüzünde, x = L−22…L−13.5 aralığında, 8.5 × 9.
  2. Yanak tünelinden geçer: x = L−35…L−13.5, z = 10…17.
  3. Geçiş bacasından gövdeye iner: x = L−35…L−25, z = −4.5…17.
  4. Gövde tünelinden geçer: x = 24…L−25, kesit ±4.5.
  5. Gövde yan portundan çıkar: x = 24…34, +Z yüzü. Buradan servis halkasıyla üst uzva geçer.
- **05 Uç efektör:** Buton cebinden x = 24'e kadar tünel, x = 24…32'de yan port.
- **02 Kolon:**
  1. Omuz potu portu: +Z yüzünde, Y = 178…187.
  2. Kolon içinde dikey tünel: Y = 106…187, z = 10…17.
  3. Taret içinde radyal tünel: Y = 106…113, z = 10…41. Taretin yan yüzüne açılır.
- **01 Taban:** Arka dış yüzdeki oyuk kaldırıldı. Yerine arka (−X) duvarda 9 × 12 port açıldı: Y = 44…56, alt boşluğa açılır. Kablolar boşluğun içinden kablo çıkış yarığına iner.
- **Baskı yönü:** Kollar −Z yüzü tablaya gelecek şekilde basılır. Tünel tavanları 9 mm köprü ile basılır, destek gerekmez. Bacalar ve portlar dikey ya da yukarı açıktır.
- **Montaj:** Kabloları parçaları birleştirmeden önce tünellerden geçirin. Mafsallardaki servis halkaları (8–10 cm, yaw'da ~20 cm) dışarıda kalır.
- **Hacimler (cm³):**

| Parça | Önce | R5 |
|---|---|---|
| 01 | 256.8 | 257.9 |
| 02 | 195.5 | 192.0 |
| 03 | 92.9 | 86.2 |
| 04 | 85.9 | 80.2 |
| 05 | 29.9 | 29.2 |

## B. Elektronik kutusu
- **Menteşeli kapak:** Arka kenarda 2 menteşe var. Her menteşede gövde–kapak–gövde sırasıyla 3 parmak, Ø8 silindir ve Ø3.3 delik bulunur. Eksen sy 122, Y 54'te. Pim olarak M3×30 vida ve M3 fiberli somun kullanılır. Kapak arka kenarından açılır; 110°'ye kadar test edildi.
- **Kilit:** Ön köşelerde 4 adet Ø6×2 mıknatıs var. İkisi gövdedeki ön kolonlarda, ikisi kapağın altında. Ön duvarda 20 × 5 parmak tutamağı var. Kapak vidaları (4× M3×10) kaldırıldı.
- **İç kablo kanalları:** Kanallar U kesitli, 9 yüksek, iç genişlikleri 8.5 ve 8.
  - **K1:** Sağ duvar boyunca uzanır.
  - **K2:** Arka duvar boyunca uzanır.
  - İkisi L şeklinde birleşir. Duvarlarda breadboard'a ve öne bakan 6 mm'lik tarak çıkışları var.
  - Ayrı basılan ve yerine oturan kapakları var: `16_Kutu_Kanal_Kapagi_Sag` ve `17_Kutu_Kanal_Kapagi_Arka`.
- **Kablo girişi:** Sağ duvarda 11 × 8 pencere, doğrudan K1'in içine açılır. Eski Ø12 delik ve kablo bağı kulağı kaldırıldı.
- **Arka köşe kolonları kaldırıldı:** Kanalların köşede birleşmesi ve menteşe için.
- **Hacimler (cm³):** 13 = 147.1, 14 = 56.6, 16 = 2.8, 17 = 2.6.
- **Yeni malzemeler:**
  - M3×30 imbus: 2 adet
  - M3 fiberli somun: 2 adet
  - Ø6×2 neodimyum mıknatıs: 4 adet
- **Kaldırılan malzeme:** 4× M3×10.

## C. Doğrulanmadı
- Mıknatıs tutma kuvveti. Kapak, LCD ile birlikte yaklaşık 80 g (tahmini).
- Menteşe parmaklarının baskı toleransı. Parmaklar sıkı gelirse Ø3.3 delikler 3.4'e büyütülür.
