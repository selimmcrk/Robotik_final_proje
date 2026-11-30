# 4 Eksenli Pasif Robot Kol ile Koordinat Tablasında A–B Mesafe ve Eksen Açısı Ölçümü

**Ders:** Robotik (Elektrik-Elektronik Mühendisliği, 4. sınıf), final projesi

**Tasarım araçları:** SolidWorks 2026 SP5.2 (API ile parametrik üretim), Arduino IDE 1.8.19, Python 3.11

![Robot kol montajı, potansiyometre varyantı](cad/montaj/gorsel_Pot_izometrik.png)

## Özet

Bu projede **motorsuz**, elle hareket ettirilen 4 eksenli bir robot kol tasarlandı. Kol, ders çizimindeki yapıyı izler:
taban dönmesi (θ1, yaw), omuz (θ2), dirsek (θ3) ve bilek (θ4) eksenleri. Son üç eksen birbirine paralel yatay
pitch eksenleridir. Her eksene bir açı sensörü bağlıdır. Kolun ucu koordinat tablasında **A** noktasından **B**
noktasına götürülür. Mikrodenetleyici bu sırada iki iş yapar:

- Eksen açılarından **ileri kinematik** ile uç noktasının koordinatlarını hesaplar.
- **|AB| mesafesini**, **Δx, Δy, Δz** bileşenlerini ve **her eksende dönülen açıyı (Δθ1…Δθ4)** verir.

Sensör için iki yöntem tasarlandı. Aynı kol, sensör braketi ve kaplin/mıknatıs tutucu değiştirilerek iki yöntemle de kurulabilir:

- **P varyantı:** dersin önerdiği döner potansiyometre + Arduino Uno R4 Minima (veya Nano).
- **M varyantı:** temassız AS5600 manyetik enkoder + TCA9548A + ESP32.

Rapor, projede kullanılan **bütün parçaları** ölçüleriyle birlikte verir:

| Bölüm | İçerik |
|---|---|
| 1 | Robot kolun genel ölçüleri ve kinematiği |
| 2 | 3D baskı parçalarının tüm ölçüleri |
| 3 | Cıvata metrikleri, rulmanlar, sıkma yığınları ve montaj |
| 4 | Elektronik malzemeler ve ölçüleri, elektronik kutusu ve LCD ekran (§4.6) |
| 5 | Ana malzeme listesi (BOM) |

### Temel sayılar

| Büyüklük | Değer |
|---|---|
| Uzuv boyları L1 / L2 / L3 / L4 | 200 / 160 / 140 / 90 mm |
| Omuzdan erişim | 390 mm |
| Masa yüzeyinde erişim | r ≤ 335 mm, ±140° yay |
| Eklem sınırları | θ1 ±140°, θ2 −27.7°…207.7°, θ3 ve θ4 ±117.7° (SolidWorks girişim testiyle) |
| Baskı parçası | 11 çeşit; P varyantında 17, M varyantında 21 adet |
| Filament | yaklaşık 0.5 kg PLA, yaklaşık 32 saat baskı (tahmini) |
| Standart mekanik parça | 8× 608ZZ rulman, 3× M8×60 cıvata (DIN 933) + 1× M8 saplama 75 mm, 5× M8 nyloc somun, 7× M8 pul, 4× hazır 6.35×8 esnek kaplin (D19×L25), M3 braket vidaları, Ø3×30 pim |

### Doğrulama

| Kontrol | Sonuç |
|---|---|
| SolidWorks girişim kontrolü (iki montaj, tüm donanım dahil) | **0 girişim** |
| Montajdan okunan uç noktası ile ileri kinematik formülü | Birebir aynı |
| Python kinematik testleri | 22/22 geçti |
| Firmware mantık testleri | 167/167 geçti |
| Nano ve ESP32 firmware derlemesi | Temiz |
| Bağımsız mekanik gözden geçirme (iki ayrı açıdan) | Bulunan 3 kritik sorun düzeltildi |
| Kablo gizleme | Uzuvlarda, kolonda, tarette ve tabanda kablo kanalları (R3) |

