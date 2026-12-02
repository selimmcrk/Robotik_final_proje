# Elektronik Kutusu ve LCD Ekran: Tasarım Şartnamesi (R4)

Bu şartname, kolun yanına konacak 3D baskı elektronik kutusunu tanımlar. Kutunun içine şunlar girer:
- Arduino Uno R3 ya da Nano. Nano, kutuya bir adaptör plakasıyla takılır.
- Seri bağlı 2'li 18650 pil yatağı.
- 170 delikli mini breadboard.
- Koldan gelen sensör kabloları.

Kapakta 20×4 karakterli bir LCD ekran (2004, I²C arka modüllü) bulunur.

Bileşen ölçüleri araştırmadan alındı (bkz. §6). Araştırmayı Gemini 4 Neon Medium yaptı. Kaynakla doğrulanamayan değerler **(doğrulanmadı)** olarak işaretli. Bu değerler `Olcu` sınıfında parametre olarak tutulur; parça gelince kumpasla ölçülüp güncellenmelidir.

## 1. Kararlar

| Konu | Karar | Gerekçe |
|---|---|---|
| Ekranın yeri | **Kutunun kapağına gömülü** | Arduino ile LCD arasında yalnız 4 kısa I²C kablosu olur (5V, GND, SDA, SCL). Ayrı bir kutu ikinci bir kablo demeti, ikinci bir muhafaza ve ikinci bir montaj demektir; besleme ve I²C hattı da uzar. Kutu masada kolun yanında durduğu için kapaktaki ekran rahat okunur. Kapak 4 vidayla açılır; LCD kablosu 20 cm Dupont olduğundan kapak, ekran bağlıyken kutunun yanına yatırılabilir. Böylece içerideki kablolara rahatça ulaşılır. |
| Ekran tipi | **LCD 2004 (20×4) + PCF8574 I²C** | "4×16" (1604) Türkiye'de I²C modüllü olarak az bulunuyor. 2004 yaygın; aynı 4 satırı verir ve satır başına 20 karakter, `AB=123.4mm` gibi satırlara yer bırakır. Kapaktaki pencere iki ekrana da uyar: 1604'ün görüntü alanı daha dar, delik aralığı farklıdır (82×55). |
| Kart | **Arduino Uno R3** (kutuya ayak üstüne vidalanır) | Nano kullanılırsa: Uno ayaklarına vidalanan **15_Nano_Plakasi** üstüne mini breadboard, Nano da onun üstüne takılır. USB penceresi iki kartın soketine de uyar. |
| Besleme | 2×18650 seri (7.4 V nominal, 8.4 V dolu) → on-off anahtar (kapakta, R6) → **VIN** | Uno ve Nano VIN için 7–12 V ister. Pil 7 V'un altına inince 5 V hattı kararsızlaşır. Daha uzun çalışma için 5 V'luk bir step-down çevirici ile 5V pini beslenebilir (opsiyonel). Şarj harici 2S şarj cihazıyla yapılır ya da hücreler çıkarılıp şarj edilir. 2S BMS kartı (HX-2S, ~46×20×3.5) opsiyoneldir. |
| Kod yükleme | Sol duvarda **USB penceresi** 19×18.5 | Uno'nun USB-B soketine, plakadaki Nano'nun mini-USB soketine ve kablo fişlerinin plastik başına yetecek büyüklükte. Kart kutudan çıkarılmadan kod yüklenir. DC jack için de ayrı pencere var. |

## 2. Koordinatlar
- SolidWorks'te Y yukarı. Kutunun **plan koordinatları (sx, sy)** Üst düzlem sketch koordinatlarıdır: model X = sx, model Z = −sy.
- Orijin kutunun **iç** sol-ön köşesi, taban üst yüzü hizasında.
- İç hacim: sx 0…**IW = 170**, sy 0…**ID = 115**, Y 0…**IH = 55**.
- Duvar kalınlığı **t = 2.5**. Taban Y −2.5…0. Duvarlar sx −2.5…172.5, sy −2.5…117.5 aralığında, Y −2.5…55.
- Dış ölçü: **175 × 120 × 57.5**. Kapakla birlikte 60.5.
- Duvarlar: sol sx = −2.5…0, sağ sx = 170…172.5, ön sy = −2.5…0, arka sy = 115…117.5.

## 3. 13_Kutu_Govde (baskı, PLA, 3 duvar, %20)

| Unsur | Geometri |
|---|---|
| Kabuk | Dış dikdörtgen (−2.5, −2.5)…(172.5, 117.5), Y −2.5…55. İç boşluk (0, 0)…(170, 115), Y 0…56 kesilir |
| Kapak köşe kolonları (4) | Her iç köşede 8×8 kare kolon, Y 0…55 (duvarlarla birleşik): (0…8, 0…8), (162…170, 0…8), (0…8, 107…115), (162…170, 107…115). Ortalarında Ø2.5 kılavuz deliği, 12 mm derin (Y 43…55+1); merkezler (4,4), (166,4), (4,111), (166,111) |
| Uno ayakları (4) | Ø6 silindir, Y 0…6, ortasında Ø2.5 kılavuz deliği (Y 0…7). Uno kart orijini (UnoX0, UnoY0) = **(8, 50)**; Uno delikleri kart koordinatında (13.97, 2.54), (15.24, 50.80), (66.04, 7.62), (66.04, 35.56). Ayak merkezi = (8 + x, 50 + y) |
| USB penceresi | Sol duvarda, sy 85…104, Y 7…25.5 (19 × 18.5) |
| DC jack penceresi | Sol duvarda, sy 51.5…63.5, Y 7…20 |
| Pil yatağı çerçevesi | Pil yatağının oturduğu iç alan sx 9…91, sy 0…47 (ön duvar bir kenar; ön-sol köşe kolonuyla çakışmasın diye sağa kaydırıldı). Çerçeve duvarları 2 kalın, 8 yüksek (Y 0…8): sol sx 7…9, sağ sx 91…93, arka sy 47…49; sx 7…93 boyunca |
| Pil kelepçe yarıkları (4) | Tabanda 3 × 4 boydan boya yarık (Y −3.5…1): sx 35…38 ve 62…65; sy 2…6 ve 41…45. Pil yatağı kablo bağıyla tabana bağlanır |
| Breadboard cebi | Çerçeve 1.5 yüksek (Y 0…1.5), 1.5 kalın. İç alan sx 100…147.6, sy 62…97.6 (breadboard 47×35 + 0.6 pay). Çerçeve dış kenarı iç alanın 1.5 dışında |
| Güç anahtarı | R6'da kapağa taşındı (bkz. §9). Ön duvardaki KCD1 kesimi kaldırıldı |
| Kablo girişi | Sağ duvarda Ø12 delik, merkez sy 100, Y 40 |
| Kablo bağı kulağı | Blok sx 152…162, sy 96…104, Y 0…8. Ortasında sy yönünde boydan boya 4 × 2.5 yarık: sx 155…159, Y 4…6.5 |
| SIFIRLA butonu | Kapakta (bkz. §4) |

Not: Kablo girişi ile kulak koldan gelen kablo demetini tutar (gerilim azaltma). Demet kulaktan kablo bağıyla sabitlenir.

## 4. 14_Kutu_Kapak (baskı, PLA, %20)
- Plaka (−2.5, −2.5)…(172.5, 117.5), kalınlık 3. Parça kendi koordinatında Y 0…3; montajda Y = 55'e yerleşir (alt yüzü duvar üstünde).
- **Köşe vida delikleri:** Ø3.4 delik, köşe kolonu merkezlerinde. Üstten Ø6.5 × 1.5 havşa. Vida M3×10.
- **LCD penceresi:** Merkez (**LcdCx, LcdCy**) = **(115, 57.5)**, ölçü **82 × 32** (2004 görüntü alanı 76 × 25.2 + pay). Görüntü alanının karta göre konumu doğrulanmadı; pencere bu yüzden geniş tutuldu.
- **LCD ayakları (4):** Kapağın alt yüzünden aşağı Ø6 × **9.5** (bezel yüksekliği, doğrulanmadı), Y −9.5…0. Merkezleri (LcdCx ± 46.5, LcdCy ± 27.5) (delik aralığı 93 × 55). Ortada Ø2.1 kılavuz deliği, 8 mm derin. Vida M2.5×6 (LCD delikleri Ø2.5–3.5).
- **SIFIRLA butonu deliği:** Ø7.2, merkez (35, 30) (PBS-110).

## 5. 15_Nano_Plakasi (yalnız Nano kullanılırsa, baskı, PLA %40)
- Plaka sx 9…78, sy 50…113, kalınlık 3. Uno ayaklarının üstüne oturur, Y 6…9.
- **Delikler:** Uno ayak merkezlerinde Ø3.4. Vida M3×8.
- **Breadboard cebi:** 1.5 derin (Y 7.5…9): sx 10…57.6, sy 76.7…112.3. Breadboard bu cebe yapıştırılır; Nano breadboard'un orta kanalına takılır, mini-USB soketi sol duvardaki pencereye bakar.

## 6. Hazır parçalar (CAD'de basitleştirilmiş model, montaj ve girişim için)

| Parça | Model | Kaynak |
|---|---|---|
| STD_Arduino_Uno | Kart 68.6 × 53.4 × 1.6, Ø3.2 delikler. USB-B blok sx −6.2…9.8, sy 38…50, kart üstünden 11 yüksek. DC jack blok sx −1.8…11.7, sy 3.3…12.3, 11 yüksek. Header blokları 2.5 genişlik, 8.5 yükseklik: üst sx 17…66, sy 50.9…53.4; alt sx 27…66, sy 0…2.5 | arduino.cc çizimi (delikler yüksek güvenilir; USB taşması doğrulanmadı) |
| STD_Arduino_Nano | Kart 43.2 × 18 × 1.6. Mini-USB blok 7 × 7.8 × 4, karttan 1.5 taşar. Pin ara blokları 2.5 yüksek, aralık 15.24 | arduino.cc (USB-C klon ölçüsü doğrulanmadı) |
| STD_Pil_Yatagi_2x18650 | Taban 78 × 41 × 2, uç duvarlar 2 × 41 × 20, 2 hücre Ø18.3 × 65 (X boyunca, merkezler sy 10.5 ve 30.5, Y 11.5) | TR mağazaları: 74–78 × 40–46 × 15–21 (kalıba göre değişir; çerçeve 82 × 47) |
| STD_Breadboard_170 | 47 × 35 × 8.5 | Pololu, SparkFun |
| STD_LCD2004_I2C | Kart 98 × 60 × 1.6, delikler 93 × 55. Bezel 97 × 40 × 9.5 üstte, ortalı. I²C modülü 42 × 19 × 12 altta | Waveshare; bezel ve modül ölçüsü doğrulanmadı |

Montaj: `00_Kutu_Montaj_Uno` ve `00_Kutu_Montaj_Nano`. Hepsi birim rotasyonla, (sx, Y, −sy) ötelemesiyle yerleştirilir.
- **Uno:** orijin (8, 6, −50). Kartın altı Y = 6, ayak üstünde.
- **Pil yatağı:** (11, 0, −3).
- **Breadboard:** (100.3, 0, −62.3).
- **LCD:** kartın merkezi (115, 45.5 − 1.6 = 43.9, −57.5). Kartın üstü Y 45.5, bezel 45.5…55; kapak 55'te.
- **Kapak:** (0, 55, 0).
- **Nano montajında Uno yerine:**
  - Plaka (0, 6, 0). Plakanın sketch'i kutu plan koordinatlarında çizilir, Y 0…3.
  - Breadboard (10.3, 7.5, −77) → Y 7.5…16.
  - Nano kart orijini (11.9, 18.5, −85.5): kart sx 11.9…55.1, sy 85.5…103.5. Pin ara blokları Y 16…18.5, kart Y 18.5…20.1, mini-USB Y 20.1…24.1 (USB penceresi Y 7…25.5 içinde).
  - Nano modelinde yerel orijin kartın köşesidir: kart x 0…43.2, sy 0…18. USB blok x −1.5…5.5, sy 5.1…12.9, Y 1.6…5.6. Pin blokları sy 0.13…2.63 ve 15.37…17.87, x 0…38.1, Y −2.5…0.
- **Kontrol:** Bütün bileşenler arasında girişim 0 olmalı. Kapak ayağının LCD kartına, Uno kartının ayaklara değmesi temas sayılır, girişim değil.

## 7. Malzeme listesi (kutu)

| Parça | Adet |
|---|---|
| 13_Kutu_Govde, 14_Kutu_Kapak (baskı) | 1 + 1 |
| 15_Nano_Plakasi (baskı, yalnız Nano) | 1 |
| Arduino Uno R3 (veya Nano V3) | 1 |
| 18650 Li-ion hücre, korumasız düz başlı (65 mm) | 2 |
| 2'li 18650 pil yatağı, seri, kablolu | 1 |
| Mini breadboard 170 delik | 1 |
| LCD 2004 + PCF8574 I²C modülü | 1 |
| IC125B-S dikdörtgen mini on-off rocker (kapakta 14.0 × 9.4 kesim) | 1 |
| PBS-110 Ø7 buton (SIFIRLA) | 1 |
| M3×10 (kapak) | 4 |
| M3×6 (Uno) | 4 |
| M3×8 (Nano plakası) | 4 |
| M2.5×6 (LCD) | 4 |
| Kablo bağı | 3 |
| Dupont dişi–dişi 20 cm (LCD) | 4 |
| Opsiyonel: 2S BMS (HX-2S), 5 V step-down | — |

## 8. R5 değişiklikleri: menteşeli kapak, mıknatıslı kilit ve iç kablo kanalları

Bu bölüm §3 ve §4'teki bazı unsurların yerini alır. Koordinatlar §2'deki gibidir.

### 8.1 Kaldırılanlar
- **Gövde (13):** Arka iki köşe kolonu kalkıyor (sol arka 0…8 × 107…115, sağ arka 162…170 × 107…115). Ön iki kolondaki Ø2.5 kılavuz delikleri, sağ duvardaki Ø12 kablo girişi ve kablo bağı kulağı (yarığıyla birlikte) da kalkıyor.
- **Kapak (14):** 4 köşe vida deliği ve havşaları kalkıyor.

### 8.2 Menteşe (arka kenarda, 2 adet)
- **Eksen:** X boyunca, sy = **122**, Y = **54**. Pim olarak M3×30 imbus vida ve M3 fiberli somun kullanılır. Bütün parmak delikleri Ø3.3.
- **Menteşe A ve B:** Her birinde 3 parmak vardır: gövde – kapak – gövde. Parmaklar arasında 0.5 mm boşluk bırakılır.
  - Menteşe A: gövde parmakları sx 15…23 ve 32…40, kapak parmağı sx 23.5…31.5.
  - Menteşe B: gövde parmakları sx 130…138 ve 147…155, kapak parmağı sx 138.5…146.5.
- **Gövde parmağı:** Ø8 silindir (eksen etrafında, Y 50…58, sy 118…126). Altında arka duvara bağlanan gövde: sy 117.5…122, Y 46…54.
- **Kapak parmağı:** Kapağın kendi koordinatında (kapak Y 0…3; montajda Y + 55) Ø8 silindir, merkezi (sy 122, Y −1). Kapağın arka kenarına bağlanan gövde: sy 117.5…122, Y −1…3.
- **Kapak baskısı:** Kapak üst yüzü (Y 3) tablaya gelecek şekilde, ters basılır. Parmak silindirinin üstü (Y 3) kapak yüzüyle aynı hizadadır, bu yüzden tablaya oturur.
- **Kapak açılması:** Kapak arka eksen etrafında döner, ön kenarı yukarı kalkar. Kapalıyken arka kenarı duvarın üstüne oturur.

### 8.3 Mıknatıslı kilit ve parmak tutamağı
- **Mıknatıs cepleri:** Ø6.2, iki ön köşe kolonunun ortasında, (4, 4) ve (166, 4).
  - Gövdede: Y 52.8…55+1, Ø6×2 mıknatıs için.
  - Kapakta: alt yüzden Y 0…2.2 (üstte 0.8 et kalır).
  - Toplam 4 adet Ø6×2 neodimyum mıknatıs, yapıştırılır. **Kutuplar çekecek yönde takılır.**
- **Parmak tutamağı:** Ön duvarın üst kenarında 20 × 5 çentik (sx 75…95, Y 50…55). Kapağın ön kenarı buradan tutulup kaldırılır.

### 8.4 İç kablo kanalları (gövde 13)
Kanallar tabana basılı U şeklindedir: duvarlar 1.5 kalın, 9 yüksek (Y 0…9). Üstlerine ayrı basılan kapaklar oturur.
- **K1 (sağ kanal):** Sağ duvar boyunca uzanır.
  - Duvarları: sol duvar sx 158.5…160 (sy 10…105.5), sağ duvar sx 168.5…170 (sy 10…115). İç genişlik sx 160…168.5.
  - Ön ucu (sy 10) açıktır; kablolar oradan anahtara ve pile gider.
- **K2 (arka kanal):** Arka duvar boyunca uzanır.
  - Duvarları: ön duvar sy 104…105.5 (sx 78…160), arka duvar sy 113.5…115 (sx 78…170). İç genişlik sy 105.5…113.5.
  - Sol ucu (sx 78) açıktır ve Uno'nun dijital header'ına bakar. K1 ile sağ arka köşede L şeklinde birleşir.
- **Tarak çıkışları:** Kanal duvarlarında 6 mm boşluklar.
  - K1 sol duvarında sy 30…36 (ön tarafa) ve sy 75…81 (breadboard'a).
  - K2 ön duvarında sx 100…106 ve 125…131 (breadboard'a).
- **Kablo girişi:** Sağ duvarda dikdörtgen pencere, sy 92…103, Y 1…9 (11 × 8). Pencere doğrudan K1'in içine açılır. Eski Ø12 delik kalkıyor.
- **16_Kutu_Kanal_Kapagi_Sag:** Plaka sx 158.7…169.8, sy 10…104, kalınlık 1.6. Altında yön veren dil: sx 160.2…168.3, 1.5 derin. Montajda Y 9…10.6.
- **17_Kutu_Kanal_Kapagi_Arka:** Plaka sx 78…169.8, sy 104…114.8, kalınlık 1.6. Altında dil: sy 105.7…113.3, sx 78.2…168.3, 1.5 derin. Montajda Y 9…10.6.

### 8.5 Doğrulama
- Uno ve Nano montajlarında girişim 0 olmalı.
- **Menteşe testi:** Gövde sabitken kapak ve LCD menteşe ekseni etrafında 0°, 30°, 60°, 90° ve 110° açıldığında kapak ile gövde arasında girişim olmamalı.

### 8.6 Ek malzemeler
- M3×30 imbus vida: 2 adet
- M3 fiberli somun: 2 adet
- Ø6×2 neodimyum mıknatıs: 4 adet
- Kapağı bağlamak için M3×10 vidalar artık gerekmiyor.

## 9. R6: Kapakta on-off anahtar

- **Yer:** Kapağın üstü, merkez (sx 35, sy 75). SIFIRLA butonunun arkasında, LCD penceresinin solunda.
- **Anahtar (R6.1 düzeltmesi):** IC125B-S **dikdörtgen** bir mini rocker anahtardır (KCD11-101 tipi). Ölçüler Robotistan ürün sayfasındaki teknik çizimden alındı:
  - Panel kesimi 13.8 × 9.2.
  - Çerçeve 15 × 10.5, çerçevenin üstte kalan kısmı 1.5.
  - Gövde 13.2 × 9 (tırnaklarla 14.5). Gövde boyu 10.2, bacaklarla toplam boy 19.
- **Kesim:** 14.0 × 9.4 (baskı payı +0.2). Uzun kenarı sx yönündedir. Başka bir anahtar kullanılırsa `KutuOlcu.AnahtarW` ve `AnahtarH` değiştirilir.
- **R6'daki eski bilgi:** Yuvarlak Ø15.2 delik muadil ürün tahminine dayanıyordu ve yanlıştı; kaldırıldı.
- **Kapak inceltmesi:** Kesim çevresinde alttan 22 × 16 dikdörtgen cep açılır, cepte panel kalınlığı 1.5 mm kalır. Bu tür anahtarların tırnakları yaklaşık 0.8–2 mm'lik panelde tutar; 3 mm'lik kapakta tutmayabilir.
- **Ön duvar:** Eski KCD1 kesimi (19.2 × 13.2) kaldırıldı.
- **Kablolar:** Anahtarın kabloları kapak açılırken esneyecek kadar uzun bırakılır (≈ 15 cm). Kablolar arka kanala (K2) doğru yönlendirilir.
- **Doğrulama:** Anahtarın basit modeli (çerçeve 15 × 10.5 × 1.5, gövde 13.2 × 9 × 17.5) Uno ve Nano montajlarında girişimsiz. Menteşe testinde de 0°–110° aralığında girişim yok.