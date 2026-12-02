# 4 Eksenli Pasif Robot Kol: A–B Mesafe ve Eksen Açısı Ölçümü

**Sürüm 1.2.2**: kapakta on-off anahtar (IC125B-S için dikdörtgen kesim); 1.2.0 ile robot kolda kapalı kablo tünelleri, menteşeli kutu kapağı ve kutu içi kablo kanalları. Tüm değişiklikler: [CHANGELOG.md](CHANGELOG.md), sürümler: [Releases](https://github.com/selimmcrk/Robotik_final_proje/releases).

Robotik dersi (EEM 4. sınıf) final projesi. Kol motorsuzdur, elle hareket ettirilir. Dört eksenli bir koldur (4R): taban yaw ekseni ve üç paralel pitch ekseni. Her eksende bir açı sensörü var. Kolun ucu koordinat tablasında A noktasından B noktasına götürülür. Mikrodenetleyici iki konum arasındaki farkı hesaplar:

- uç noktasının yer değiştirmesi (Δx, Δy, Δz) ve |AB| mesafesi,
- her eksende dönülen açı (Δθ1…Δθ4).

![Montaj](cad/montaj/gorsel_Pot_izometrik.png)

## Hızlı bakış
| | |
|---|---|
| Uzuv boyları L1 / L2 / L3 / L4 | 200 / 160 / 140 / 90 mm |
| Eklem sınırları | θ1 ±140°, θ2 −27.7°…207.7°, θ3 ve θ4 ±117.7° |
| P varyantı | 4× WH148 B10K pot + Arduino Uno veya Nano, hazır 6.35×8 esnek kaplin |
| M varyantı | 4× AS5600 + TCA9548A + ESP32 |
| Üretim | 3D baskı (PLA), 608ZZ rulmanlar, M8 miller, kablo kanalları |
| Elektronik kutusu | Uno/Nano + 2×18650 + mini breadboard; kapakta LCD 2004 (I²C); USB penceresi ile kutu açılmadan kod yükleme ([şartname](docs/KUTU_TASARIM.md)) |

**Sipariş listeleri:** [Elektronik Parça Listesi](Elektronik%20Par%C3%A7a%20Listesi.md) ve [Hırdavat Parça Listesi](H%C4%B1rdavat%20Par%C3%A7a%20Listesi.md) (link, adet, fiyat; kargo dahil toplam ≈ 3,000 TL). **Elle commit/push:** [docs/GITHUB_REHBERI.md](docs/GITHUB_REHBERI.md).

Ayrıntılar **[RAPOR.md](RAPOR.md)** dosyasında; Word sürümü [RAPOR.docx](RAPOR.docx). Raporda bütün parçalar, ölçüler, cıvatalar, malzeme listesi (BOM) ve montaj adımları var.

## Klasörler
| Yol | İçerik |
|---|---|
| `cad/uretec/` | SolidWorks API ile çalışan parametrik model üreteci (C#). **Geometrinin tek kaynağı burası** |
| `cad/parcalar/`, `cad/montaj/` | Üreteçten çıkan SolidWorks parçaları ve montajlar (pot ve AS5600) |
| `cad/stl/`, `cad/step/` | Baskı (STL) ve değişim (STEP) dosyaları |
| `firmware/` | Arduino (`kol_pot`) ve ESP32 (`kol_as5600`) kodları, bağlantılar (`BAGLANTI.md`) |
| `pc/` | Kinematik, testler, çalışma alanı hesabı ve seri port izleyici |
| `docs/` | Tasarım şartnamesi, sensör/MCU analizi, piyasa araştırması ve revizyonlar (`docs/piyasa/REVIZYON_R*.md`), rapor bölümleri |

## Modeli değiştirmek
SolidWorks dosyaları elle düzenlenmez, üreteçten üretilir.

1. Ölçüyü `cad/uretec/RobotKolUretec.cs` içindeki `Olcu` sınıfında değiştirin.
2. SolidWorks 2026'yı açın; COM ile başlatılınca açılış ekranında kapanabiliyor, bu yüzden elle açılmalı.
3. Çalıştırın:
   ```powershell
   cd cad\uretec
   .\build.ps1
   .\bin\RobotKolUretec.exe ..\..\cad hepsi    # parçalar + montajlar, girişim ve kinematik kontrolü
   .\bin\RobotKolUretec.exe ..\..\cad sinir    # eklem sınırı girişim testi
   .\bin\RobotKolUretec.exe ..\..\cad kutu     # elektronik kutusu, kapak (LCD), Nano plakası, kanal kapakları ve kutu montajları
   .\bin\RobotKolUretec.exe ..\..\cad mentese  # kapak açılma (menteşe) girişim testi
   ```
   `build.ps1`, SolidWorks interop DLL'lerini kurulum klasöründen kopyalar. Bu DLL'ler lisanslı olduğu için repoda yok.
4. Ölçü değiştiyse `docs/TASARIM_SPEC.md` ve rapor bölümlerini (`docs/rapor_bolumleri/`) güncelleyin.
5. `RAPOR.md` bölümler birleştirilerek oluşur. Word sürümü şununla üretilir: `python docs/rapor_bolumleri/md2docx.py RAPOR.md RAPOR.docx` (Word gerekir).

## Testler
```powershell
python pc\test_kinematik.py
python firmware\test_firmware_mantik.py
```
