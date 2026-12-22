# 4 Eksenli Pasif Robot Kol

Balıkesir Üniversitesi, Elektrik-Elektronik Mühendisliği, EEE4165 Robotik dersi final projesi (2026–2027 Güz).

Bu kolun motoru yoktur; elle hareket ettirilir. Ucu A noktasından B noktasına götürülür. Her eksendeki potansiyometre açıyı ölçer, Arduino Uno da şunları hesaplayıp LCD ekranda gösterir:

- A ile B arasındaki mesafe ve Δx, Δy, Δz bileşenleri,
- her eksenin A'dan B'ye kaç derece döndüğü.

![Kolun fotoğrafı: kırmızı uzuvlar, siyah taban ve yanında ekranlı elektronik kutusu](docs/fotograflar/kol_genel.jpg)

## Sonuç ne?

| Konu | Durum |
|---|---|
| Tasarım, 3D baskı, montaj, kablolama | Bitti |
| Arduino programı ve LCD ekran | Çalışıyor |
| Kalibrasyon | Dört eksen kalibre; kol gezdirilip dik konuma dönünce açılar 0'a yakın |
| **Mesafe doğruluğu** | **Hedefi henüz tutmuyor:** 100 mm yaklaşık 95 mm, 295 mm yaklaşık 285 mm ölçüldü (hedef 100 mm'de ±3 mm) |
| Ödenen parça bedeli | 2.660,01 TL (kargo dahil; filament ve baskı hariç) |

## Nereden okumalı?

| Ne arıyorsunuz? | Belge |
|---|---|
| Projeyi baştan sona anlatan rapor | [Final raporu (PDF)](teslim/Robotik_Final_Raporu.pdf) · [Word](teslim/Robotik_Final_Raporu.docx) |
| Ne yapıldı, nerede hata yapıldı, ne daha iyi olabilirdi | **[Projenin hikâyesi](docs/PROJE_HIKAYESI.md)** |
| Şu an ne durumda, sırada ne var | [Proje durumu](docs/PROJE_DURUMU.md) |
| Bütün ölçüler, parçalar ve malzeme listesi | [Teknik tasarım raporu](RAPOR.md) (tasarım aşamasında yazıldı) |
| Kolu kalibre etmek | [Kalibrasyon rehberi](docs/KALIBRASYON_REHBERI.md) |
| Kabloları bağlamak | [Bağlantılar](firmware/BAGLANTI.md) |
| Hangi sürümde ne değişti | [Değişiklik günlüğü](CHANGELOG.md) · [Sürümler](https://github.com/selimmcrk/Robotik_final_proje/releases) |

## Kol nasıl kullanılır?

1. Kolu dimdik yukarı tutun, SIFIRLA düğmesine 3 saniye basın. Dört açı da 0 olur.
2. Ucu A noktasına koyun, KAYDET'e basın.
3. Ucu B noktasına götürün, KAYDET'e yeniden basın. Mesafe ekranda görünür.

Tabanı sola 95°'den fazla çevirmeyin; potansiyometre sonuna dayanır.

## Temel ölçüler

| | |
|---|---|
| Uzuv boyları L1 / L2 / L3 / L4 | 200 / 160 / 140 / 80 mm (uç pimi takılırsa L4 = 90) |
| Tasarımdaki eksen sınırları | Taban ±140°; omuz, dirsek ve bilek dikten ±117,7° |
| Sensör ve kart | 4 adet 10 kΩ potansiyometre, Arduino Uno R3 |
| Mekanik | 3D baskı (PLA+), 608ZZ rulman, M8 miller, 6,35×8 mm esnek kaplin |

Tasarım belgelerinde omuz açısı yataydan ölçülür: θ2 = ekrandaki T2 + 90°. AS5600 manyetik sensörlü ikinci bir seçenek de tasarlandı, ama üretilmedi.

## Klasörler

| Yol | İçerik |
|---|---|
| `teslim/` | Final raporu, boş puan tablosu ve bunları üreten dosyalar |
| `cad/` | SolidWorks parçaları ve montajlar, STL, STEP ve modeli üreten C# programı (`uretec/`) |
| `firmware/` | Arduino programı (`kol_pot`), AS5600 seçeneğinin programı (`kol_as5600`), bağlantılar |
| `pc/` | Kinematik hesabı, seri port izleyici ve kalibrasyon betiği |
| `siparis/` | Alınan parçalar, ödenen tutarlar, baskıya gönderilen dosyalar |
| `docs/` | Projenin hikâyesi, durum, kalibrasyon, şartname, piyasa araştırması, ders notu, fotoğraflar |

## Geliştirmek isteyenler için

**Testler** (Python 3; kinematik için `numpy` gerekir):

```powershell
py -3 pc\test_kinematik.py
```

```powershell
py -3 firmware\test_firmware_mantik.py
```

**Arduino programını yüklerken** yüklemeyi mutlaka doğrulayın (`arduino-cli upload --verify`). Doğrulanmayan bir yüklemede tek bir bayt bozulmuş ve kart sürekli yeniden başlamıştı.

**Modeli değiştirmek:** SolidWorks dosyaları elle düzenlenmez, programdan üretilir.

1. Ölçüyü `cad/uretec/RobotKolUretec.cs` içindeki `Olcu` sınıfında değiştirin.
2. SolidWorks'ü elle açın. Program kendisi başlatınca açılış ekranında kapanabiliyor.
3. Modeli üretin:

   ```powershell
   cd cad\uretec
   .\build.ps1
   .\bin\RobotKolUretec.exe ..\..\cad hepsi    # parçalar, montajlar, çarpışma ve kinematik kontrolü
   .\bin\RobotKolUretec.exe ..\..\cad sinir    # eksen sınırı testi
   .\bin\RobotKolUretec.exe ..\..\cad kutu     # elektronik kutusu
   .\bin\RobotKolUretec.exe ..\..\cad mentese  # kutu kapağının açılma testi
   ```

   `build.ps1`, SolidWorks'ün lisanslı DLL dosyalarını kurulum klasöründen kopyalar; bu yüzden repoda yoktur.
4. Ölçü değiştiyse `docs/TASARIM_SPEC.md` ve `docs/rapor_bolumleri/` içindeki bölümleri de güncelleyin.

**Raporları üretmek** (Microsoft Word gerekir):

```powershell
py -3 teslim\kaynak\rapor_uret.py
```

```powershell
py -3 docs\rapor_bolumleri\md2docx.py RAPOR.md RAPOR.docx
```

Git ile elle çalışmak için: [GitHub rehberi](docs/GITHUB_REHBERI.md).
