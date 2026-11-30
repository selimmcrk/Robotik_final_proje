# Hazır Mil Kaplini Piyasa Araştırması (R3)

Araştırmayı iki Sonnet 5.5 alt ajanı yaptı (2026-11-29). Biri Türkiye'deki mağazaları, diğeri üretici datasheet ölçülerini taradı. Birçok mağaza ve üretici sayfası otomatik okumaya kapalıydı (403 veya eksik sayfa). O sayfalardaki değerler arama özetinden alındı ve **(doğrulanmadı)** olarak işaretlendi.

## İhtiyaç
Kaplinin bir tarafı WH148 potun Ø6 tırtıklı milini, diğer tarafı eksenin M8 cıvatasının diş ucunu (≈ Ø7.8–7.9) tutacak. Dış çap en fazla 21 mm olmalı, çünkü braket ayaklarının iç kenarı eksenden 12.5 mm uzakta. Boy 20–30 mm arası olabilir. Kaplinin esnemesi bu aşamada önemli değil.

## Türkiye'de bulunanlar

| Ürün | Mağaza | Fiyat (arama özeti) | D × L | Delik | Not |
|---|---|---|---|---|---|
| **Esnek Kaplin 6.35x8mm (Nema23 uyumlu)**, helisel alüminyum | Motorobit | ≈58.80 TL + KDV | **19 × 25** | 6.35 / 8 | Her tarafta 2 set vidası (ölçüsü doğrulanmadı). En ucuz ve en kolay bulunan seçenek |
| 3D Yazıcı Kaplin 6.3mmx8mm (DSTK22586) | Direnc.net | 132.87 TL (KDV dahil) | doğrulanmadı | 6.3 / 8 | Yedek seçenek |
| 3D Yazıcı Kaplin 5mmx8mm | Direnc.net, Motorobit | 46–59 TL + KDV | 19 × 25 | 5 / 8 | En yaygın model, ama 5 mm deliğin 6 mm'ye büyütülmesi gerekir. Önerilmez |
| D20L25 esnek kaplin 8×8, 8×10, 10×10 | Keskinler, Motorobit | ≈250 TL + KDV | 20 × 25 | 8 / 8 … | Ø6 taraf yok |

- Tam 6.00×8.00 ölçüsünde hazır kaplin Türkiye'de bulunamadı. Ölçüsü en yakın olanlar 6.35×8 ve 6.3×8.
- Çeneli (jaw), körüklü ve küçük rijit 6×8 kaplin için Türkiye'de ürün sayfası bulunamadı.

## Standart ölçüler (datasheet)
- Esnek helisel kaplin D19 L25: 6×8 dahil birçok delik kombinasyonuyla üretiliyor. Satıcılar set vidasını "2× M3" olarak veriyor (doğrulanmadı).
- Misumi E-LMPL (yarıklı esnek kaplin) D20 L25: set vidası M3, vidanın uca uzaklığı 3.0 mm (arama özeti).
- Her yarının delik derinliği ve helisel kesim boyu hiçbir kaynakta yayımlanmamış (doğrulanmadı).

## Seçim
**Motorobit "Esnek Kaplin 6.35x8mm" seçildi: D19 × L25, alüminyum, set vidası M3.** 4 adet alınacak; toplam yaklaşık 235 TL + KDV.

CAD modeli: `STD_Kaplin_D19L25_6x8`.
- Ø8 delik 12.5 mm derinlikte, Ø6.35 delik 12.5 mm derinlikte.
- Set vidaları uçlardan 3.5 mm içeride.

Neden bu kaplin uygun:
- **Mil tarafı:** M8 cıvatanın ucu somundan 11.8 mm taşar ve kaplinin Ø8 deliğine 11.3 mm girer. Set vidası doğrudan dişlerin üstüne basar.
- **Pot tarafı (L15):** Pot mili kapline 7.5 mm girer. 3.5 mm'deki M3 vidası milin 2–5 mm aralığına bastığı için mil tutulur.
  - L20 pot kullanılırsa mil 12.5 mm girer ve tutma daha güvenli olur.
- **Delik boşluğu:** Ø6.35 delik ile Ø6 mil arasında 0.35 mm boşluk kalır. Set vidası mili delik duvarına bastırarak bu boşluğu kapatır.
  - Kaplin bu yüzden 0.175 mm eksen kaçıklığıyla çalışır.
  - Esnek kaplin bu kaçıklığı sorunsuz tolere eder ve açı okumasına etkisi ihmal edilebilir düzeydedir.
  - İstenirse mile tek kat bakır folyo ya da bant sarılarak boşluk kapatılabilir.

## Teslimde kumpasla ölçülecekler
1. Gerçek dış çap ve boy (19 ve 25 mm olmalı).
2. Set vidasının uca uzaklığı ve vida ölçüsü (M3 olmalı).
   - Vida uçtan 4.5 mm'den daha içerideyse L15 potun mili vidaya yetişmez. Bu durumda **WH148 L20** alın.
3. Ø8 tarafın M8 dişine tam geçip geçmediği.
   - Dar gelirse M8 diş ucunu zımparayla hafifçe düzeltin.

## Kaynaklar
- https://www.motorobit.com/esnek-kaplin-635x8mm-nema23-uyumlu
- https://www.direnc.net/3d-yazici-kaplin-63mmx8mm
- https://www.direnc.net/3d-yazici-kaplin-5mmx8mm-coupling
- https://www.keskinlerelektronik.com/urun/d20l25-aluminyum-esnek-kaplin-8mmx8mm
- https://yuyongindustry.com/product/flexible-coupling-d19l25/
- https://vn.misumi-ec.com/vona2/detail/110310701099/?HissuCode=E-LMPL25-10-12 (arama özeti)
- https://www.mwcomponents.com/shop/wac25-8mm-6mm (kelepçeli referans: D25 L30)
- https://funduinoshop.com/en/diy-workshop/hardware/connectors-couplings/flexible-shaft-coupling-d20l25-6.35-x-8-mm
