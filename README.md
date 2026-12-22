# 4 Eksenli Pasif Robot Kol: A–B Mesafe ve Eksen Açısı Ölçümü

**Sürüm 1.7.0**: dört eksen kalibre edildi ve kol dimdikken dört açı da 0 gösteriyor; mesafe doğrulaması kaldı ([durum](docs/PROJE_DURUMU.md)). 1.6.0 ile kalibrasyon tamamen yazılımla, seri komutlarla yapılıyor (s1=0 s2=90 s3=0 s4=0 gibi; değerler EEPROM'da, potun kaplinde tam ortalanması gerekmiyor). 1.5.0 ile kol fiziksel olarak monte edildi ve kablolandı; ayrıntılı [kalibrasyon rehberi](docs/KALIBRASYON_REHBERI.md), kalibrasyon betiği (`pc/kalib_oku.py`) ve [proje durumu / yapılacaklar](docs/PROJE_DURUMU.md) eklendi. 1.4.1 ile omuz potunun montaj konumu düzeltildi; 1.4.0 ile Arduino Uno firmware'ine LCD 2004 (I²C) ekran desteği; 1.3.x ile klasör düzeni, sipariş kayıtları ve baskı renkleri. Tüm değişiklikler: [CHANGELOG.md](CHANGELOG.md), sürümler: [Releases](https://github.com/selimmcrk/Robotik_final_proje/releases).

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

**Sipariş listeleri:** [Elektronik Parça Listesi](siparis/Elektronik%20Par%C3%A7a%20Listesi.md) ve [Hırdavat Parça Listesi](siparis/H%C4%B1rdavat%20Par%C3%A7a%20Listesi.md) (link, adet, fiyat; kargo dahil toplam ≈ 3,000 TL). **Elle commit/push:** [docs/GITHUB_REHBERI.md](docs/GITHUB_REHBERI.md).

Ayrıntılar **[RAPOR.md](RAPOR.md)** dosyasında; Word sürümü [RAPOR.docx](RAPOR.docx). Raporda bütün parçalar, ölçüler, cıvatalar, malzeme listesi (BOM) ve montaj adımları var.

## Klasörler
| Yol | İçerik |
|---|---|
| `cad/uretec/` | SolidWorks API ile çalışan parametrik model üreteci (C#). **Geometrinin tek kaynağı burası** |
| `cad/parcalar/`, `cad/montaj/` | Üreteçten çıkan SolidWorks parçaları ve montajlar (pot ve AS5600) |
| `cad/stl/`, `cad/step/` | Baskı (STL) ve değişim (STEP) dosyaları |
| `firmware/` | Arduino (`kol_pot`) ve ESP32 (`kol_as5600`) kodları, bağlantılar (`BAGLANTI.md`) |
| `pc/` | Kinematik, testler, çalışma alanı hesabı ve seri port izleyici |
| `siparis/` | Sipariş kayıtları: `Siparis_Takip.xlsx` (gerçekte alınanlar ve ödenenler), planlama listeleri, baskıya gönderilen STL'ler (`baski/`), eski link listeleri (`arsiv/`) |
| `docs/` | Tasarım şartnameleri (`TASARIM_SPEC.md`, `KUTU_TASARIM.md`), sensör/MCU analizi, GitHub rehberi |
| `docs/piyasa/` | Piyasa araştırmaları (pot, mekanik, elektronik, kaplin) |
| `docs/revizyonlar/` | Revizyon notları (`REVIZYON_R2`, `R3`, `R5`); diğer revizyonlar CHANGELOG ve rapor Ek B'de |
| `docs/rapor_bolumleri/` | `RAPOR.md`'yi oluşturan bölümler ve Word dönüştürücü (`md2docx.py`) |
| `docs/ders/` | Ders notu (PDF) |
| `docs/arsiv/`, `cad/arsiv/` | Güncelliğini yitirmiş taslaklar ve eski parçalar (yalnız kayıt için) |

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

## Durum ve kalibrasyon
Kol basıldı, monte edildi, kablolandı ve lehimlendi. Projede kalan iş **kalibrasyon**.

* **Nerede kalındı, ne yapılacak:** [docs/PROJE_DURUMU.md](docs/PROJE_DURUMU.md)
* **Kalibrasyon adım adım:** [docs/KALIBRASYON_REHBERI.md](docs/KALIBRASYON_REHBERI.md)
  - Yazılımsal yöntem (firmware 1.6.0+): uca dayanma kontrolü, iki nokta kazanç ve işaret (`pN=A`), dik pozda sıfır (`sN=A`), uzuv boyları, doğrulama.
  - Bir şey değişince yalnız hangi adımın tekrarlanacağı da rehberde yazıyor.
* **Yardımcı betik:**
  ```powershell
  py -3 pc\kalib_oku.py --port COM10 --canli
  ```
  Kalibrasyon komutları kartın EEPROM'una yazılır (ör. `--komut "s1=0 s2=90 s3=0 s4=0"`); diğer modlar (`--tara`, `--etiket`, `--hesapla`) rehberde.

## Testler
```powershell
python pc\test_kinematik.py
python firmware\test_firmware_mantik.py
```
