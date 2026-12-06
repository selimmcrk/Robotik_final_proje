# Elektronik Parça Listesi (Sipariş)

> **Bu bir planlama listesidir (2026-12-01).** Siparişler verildi. Gerçekte nelerin alındığı ve ne ödendiği [`Siparis_Takip.xlsx`](Siparis_Takip.xlsx) dosyasındadır.

Mağaza: **Robotistan**. Fiyatlar KDV dahildir ve 2026-12-01 tarihinde ürün sayfalarından alınmıştır. Fiyat ve stok değişebilir; siparişten önce sepette kontrol edin. **Araştırma sırasında sayfalar ürünleri "Tükendi" gösteriyordu; stoğa tekrar bakın.**

"Gerekli" sütunu projenin ihtiyacıdır. "Alınacak" sütunu kaybolmaya karşı yedekle birlikte sipariş edilecek miktardır.

| # | Parça | Projede kullanım | Gerekli | Alınacak | Birim fiyat (TL) | Tutar (TL) | Link |
|---|---|---|---|---|---|---|---|
| E1 | 10K potansiyometre WH148 (B10K) | 4 eksenin açı sensörü | 4 | 4 | 12.75 | 51.00 | [link](https://www.robotistan.com/10k-potansiyometre-ayarli-direnc) |
| E2 | Arduino tabanlı UNO R3 (CH340), USB kablolu | Mikrodenetleyici | 1 | 1 | 217.84 | 217.84 | [link](https://www.robotistan.com/arduino-tabanli-uno-r3-gelistirme-karti-ch340) |
| E3 | 100 nF seramik kondansatör | Pot wiper–GND gürültü filtresi | 4 | 25 | 1.18 | 29.50 | [link](https://www.robotistan.com/100nf-seramik-kondansator-paketi-10-adet) |
| E4 | Anlık basmalı buton PBS-110 (siyah) | KAYDET (uç efektör) + SIFIRLA (kutu kapağı) | 2 | 2 | 9.28 | 18.56 | [link](https://www.robotistan.com/anlik-basmali-buton-pbs-110-siyah) |
| E5 | 20x4 LCD ekran, mavi üzerine beyaz | Kutu kapağında ölçüm ekranı | 1 | 1 | 354.37 | 354.37 | [link](https://www.robotistan.com/20x4-lcd-ekran-mavi) |
| E6 | **I²C LCD modülü (PCF8574)**, *listeye eklendi* | LCD ürünle birlikte gelmez. 4 kabloyla bağlanmak için şart | 1 | 1 | 61.27 | 61.27 | Robotistan'da "I2C LCD Arayüz Modülü" |
| E7 | 18650 için 2'li pil yuvası (18650-2) | Kutudaki pil yatağı | 1 | 1 | 24.26 | 24.26 | [link](https://www.robotistan.com/18650-pil-icin-2li-pil-yuvasi-18650-2) |
| E8 | IC125B-S mini anahtar (siyah), dikdörtgen on-off rocker (KCD11-101 tipi) | Güç anahtarı (**kutu kapağının üstü**, R6) | 1 | 1 | 10.40 | 10.40 | [link](https://www.robotistan.com/ic125b-s-mini-anahtar) |
| E9 | Mavi mini breadboard (170 delik, yapışkanlı) | Kutudaki ara bağlantılar | 1 | 1 | 14.23 | 14.23 | [link](https://www.robotistan.com/mavi-mini-breadboard-breadboard-mini-self-adhesive-blue) |
| E10 | SUPEX 18650 3.7 V 1200 mAh Li-ion pil (kutup başlı) | Kutunun beslemesi (2 seri) | 2 | 2 | 70.55 | 141.10 | [link](https://www.robotistan.com/supex-18650-37v-1200mah-li-ion-sarjli-pil-kutup-bassiz-175636082113369) |
| E11 | 40 pin dişi–erkek (M-F) jumper kablo, 200 mm | Sensör ve kart bağlantıları | 1 paket | 1 paket | 56.32 | 56.32 | [link](https://www.robotistan.com/40-pin-ayrilabilen-disi-erkek-m-f-jumper-kablo-200-mm) |
| E12 | 40 pin erkek–erkek (M-M) jumper kablo, 200 mm | Breadboard bağlantıları | 1 paket | 1 paket | 61.27 | 61.27 | [link](https://www.robotistan.com/40-pin-ayrilabilen-erkek-erkek-m-m-jumper-kablo-200-mm) |
| E13 | 40 pin dişi–dişi (F-F) jumper kablo, 200 mm | LCD (4 tel) ve diğerleri | 1 paket | 1 paket | 50.13 | 50.13 | [link](https://www.robotistan.com/40-pin-ayrilabilen-disi-disi-f-f-jumper-kablo-200-mm) |
| E14 | **Kablo bağı 3.6 × 150 mm, 100'lü**, *listeye eklendi* | Mafsal servis halkaları, kutu kablo girişi | ~13 | 1 paket | 50.13 | 50.13 | [link](https://www.robotistan.com/36mm-genislik-15cm-uzunluk-kablo-bagi-beyaz-100-adet) |

**Elektronik ürün toplamı: ≈ 1,140 TL**

Kargo: Robotistan 1,500 TL üzerinde ücretsiz. Bu sipariş altında kaldığı için kargo **≈ 100 TL (tahmini)**; kesin tutar sepette görünür.

**Elektronik toplam (kargo dahil): ≈ 1,240 TL**

## Notlar ve kontrol edilecekler
1. **I²C modülü (E6):** Robotistan'ın 20x4 LCD'si I²C modülü olmadan satılıyor. Modül ekranın arkasındaki 16 pine lehimlenir. Modül olmadan bağlantı için 12+ kablo gerekir.
2. **Güç anahtarı (E8):** IC125B-S **dikdörtgen** bir mini rocker anahtardır (KCD11-101 tipi). Ölçüler Robotistan ürün görselindeki teknik çizimden alındı:
   - Panel kesimi 13.8 × 9.2, çerçeve 15 × 10.5, gövde 13.2 × 9 (tırnaklarla 14.5), toplam boy 19 mm.
   - Kapağın üstündeki dikdörtgen kesim **14.0 × 9.4** (baskı payıyla). Kesim çevresinde kapak alttan 1.5 mm'ye inceltildi ki tırnaklar tutsun.
   - IC133 ya da başka bir anahtar alınırsa `KutuOlcu.AnahtarW` ve `AnahtarH` değerleri ürünün panel kesimine göre değiştirilip kutu yeniden üretilir.
3. **Breadboard (E9):** Sayfadaki ölçü 45.7 × 35.56 mm. Kutudaki cep 47.6 × 35.6 mm olduğundan kısa kenarda yalnızca 0.04 mm boşluk kalıyor. Baskıda sıkı gelirse cep `BbCepY1` değeri 0.6 mm büyütülerek genişletilir.
4. **Pil (E10):** Ölçü 18 × 65 mm, kutudaki yatakla uyumlu. 1200 mAh kapasite, 2 seri hücreyle (7.4 V) Uno ve LCD'yi birkaç saat besler (tahmini). Koruma devresi olup olmadığı okunamadı. Pilleri 2S şarj cihazıyla ya da tek tek şarj edin.
5. **Potansiyometre (E1):** Mil boyu (L15 ya da L20) sayfadan okunamadı. Kaplin L15 ile de çalışır; gelince mil boyunu ölçün (bkz. `docs/piyasa/04_kaplin.md`).
6. **İnce kablo:** Robotistan'da 26 AWG silikon kablo bulunamadı. Jumper kablolar (26 AWG) kesilip uzatılarak kol içindeki kablo kanallarında kullanılabilir.
