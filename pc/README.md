# PC Araçları — 4 Eksenli Pasif Robot Kol

Bu klasör, elle hareket ettirilen 4 eksenli robot kolun bilgisayar tarafı Python araçlarını içerir.
Tüm ölçüler, formüller ve seri protokol `../docs/TASARIM_SPEC.md` şartnamesinden gelir.

## Gereksinimler

* Python 3.11
* `numpy` ve `pyserial` (başka dış kütüphane gerekmez; matplotlib kullanılmaz)

## Dosyalar

| Dosya | Görev |
|---|---|
| `kinematik.py` | İleri kinematik, A→B mesafe ve Δθ hesabı, Jacobian, ADC hata analizi, ters kinematik ve ulaşılabilirlik kontrolü |
| `test_kinematik.py` | Birim testleri (şartnamedeki 5 test vektörü, A→B mesafe örnekleri, simetri testleri, Jacobian/ters kinematik testleri) |
| `calisma_alani.py` | Eklem sınırları içinde çalışma alanı taraması, masa yüzeyinde erişim yarıçapı, sensör çözünürlüğü kaynaklı uç hatası |
| `calisma_alani_sonuc.txt` | `calisma_alani.py` çıktısı |
| `izleyici.py` | Seri porttan (Arduino/ESP32) gelen veriyi canlı gösteren, A/B/R olaylarını tablo halinde yazdıran ve CSV'ye kaydeden konsol aracı |
| `kalib_oku.py` | Pot kalibrasyon yardımcısı: ham değer ortalama (`--etiket`), canlı gösterge (`--canli`), doyma taraması (`--tara`), kayıtlardan kazanç/işaret hesabı (`--hesapla`), tek komut (`--komut z`). Kullanım: `../docs/KALIBRASYON_REHBERI.md` |
| `kalib_kayit.csv` | `kalib_oku.py` varsayılan ölçüm kaydı (yerel, git'e girmez; rehber tarihli ayrı bir dosya önerir) |
| `olcumler.csv` | `izleyici.py` gerçek ölçüm kayıtları (ilk ölçümde oluşur) |
| `olcumler_simule.csv` | `--simule` modundaki sahte ölçümler (gerçek kayıtlarla karışmasın diye ayrı) |

Komutları `pc` klasörü içinden çalıştırın (PowerShell):

```powershell
cd "C:\Users\cirak\Desktop\Robotik_final_proje\pc"
```

## 1. Kinematik kütüphanesi (`kinematik.py`)

```python
import kinematik as k

k.ileri_kinematik(30, 30, -60, -60)          # -> (225.0, 129.904, 120.0)  mm
s = k.aci_ile_olcum((0, 45, -90, -45), (30, 30, -60, -60))
print(s.mesafe, s.dx, s.dy, s.dz, s.dt)      # |AB| ≈ 130.605 mm, Δθ = (30, -15, 30, -15)
print(s.satir())                             # "R,..." şartname biçiminde

k.ulasilabilir_mi(250, 100, 0)               # masadaki (250,100) noktasına ulaşan eklem açıları veya None
k.ters_kinematik(250, 100, 0, phi=-60)       # uç yönelimi φ = θ2+θ3+θ4 verilerek kapalı form çözümler
k.adc_hatasi(0, 0, 0, 0)                     # 1 ADC adımının bu pozda uçta yarattığı en kötü hata (mm)
```

Uzuv boyları baskıdan sonra kumpasla ölçülüp değiştiyse:

```python
boy = k.UzuvBoylari(L1=201.5, L2=159.8, L3=140.2, L4=90.4)
k.ileri_kinematik(0, 0, 0, 0, boy)
```

(Kalıcı olarak değiştirmek için `kinematik.py` başındaki `L1..L4` sabitlerini ve firmware'deki değerleri güncelleyin.)

## 2. Testler

```powershell
python -m unittest -v test_kinematik
```

22 test; şartnamedeki 5 test vektörü 0.01 mm toleransla doğrulanır.

## 3. Çalışma alanı analizi

```powershell
python calisma_alani.py            # 1° ızgara (~10.7 milyon poz, birkaç saniye)
python calisma_alani.py --adim 0.5 # daha ince (daha yavaş)
```

Sonuç ekrana ve `calisma_alani_sonuc.txt` dosyasına yazılır. Özet (nominal boylar, 1° ızgara):

* Maksimum erişim: omuzdan 390 mm, yatayda 390 mm (kol gergin, z = 200 mm); uç z aralığı −84.7 … 590 mm.
* Masa yüzeyinde (z = 0 ± 2 mm) önde ulaşılabilen yarıçap: **r ∈ [0, 330.1] mm** (θ1 ile ±135°).
  Kuramsal sınır 334.8 mm'dir; θ2 ≥ −20° sınırı bunu biraz düşürür. r_min ≈ 0 kuramsaldır,
  pratikte taban gövdesinin yarıçapı alt sınırı belirler. Kol geriye katlanarak (θ2 > 90°)
  arkada 276 mm'ye kadar erişilir; bu, θ1 sınırı dışındaki 90°'lik bölgeyi de kapsar.
* 1 ADC adımı (10-bit, 300°/1023 = 0.293°) en kötü durum uç hatası: **4.15 mm** (kol gergin);
  masa yüzeyinde en kötü 3.98 mm, ortalama 2.93 mm; tüm alanda RMS 0.64 mm.
  AS5600 (12-bit) ile en kötü durum 1.24 mm (≈3.3× daha iyi).
* |AB| iki kayıttan hesaplandığı için en kötü durumda hata iki katına çıkabilir; ölçüm
  hassasiyeti için uzuv boylarını kumpasla ölçmek ve kalibrasyonu dikkatli yapmak gerekir.

## 4. Seri port izleyicisi (`izleyici.py`)

```powershell
python izleyici.py --listele                 # portları listele
python izleyici.py --port COM5               # 115200 baud ile dinle
python izleyici.py --port COM5 --baud 115200 --csv olcumler.csv
python izleyici.py --port COM5 --ayirici ";" # Türkçe Excel için noktalı virgül ayırıcı
python izleyici.py --simule --sure 10        # cihaz olmadan 10 s sahte veri ile test
```

* `--port` verilmezse ya da port açılamazsa mevcut portlar listelenir ve program çıkar
  (çıkış kodu 1 / 2). Arduino IDE'nin Seri Monitörü açıksa port meşgul olur; önce onu kapatın.
* `J` satırları tek satırda (`\r`) canlı güncellenir: açılar, uç koordinatı ve "A bekleniyor / B bekleniyor" durumu.
* `A`, `B` satırları tablo satırı olarak, `R` satırı Δθ1..4, Δx, Δy, Δz ve |AB| ile yazılır.
* PC, A ve B satırlarındaki koordinatlardan mesafeyi kendisi de hesaplar; firmware'in `R` değeri ile
  0.05 mm'den fazla fark varsa uyarı verir.
* Her `R` olayında `olcumler.csv`'ye bir satır eklenir (A ve B'nin açıları/koordinatları, Δ değerleri,
  |AB|, PC kontrol mesafesi ve fark). Dosya yoksa başlık satırıyla oluşturulur.
* `#` ile başlayan satırlar `[cihaz]` önekiyle gösterilir; tanınmayan satırlar yok sayılır ve sayılır.
* `--sure N`: N saniye sonra otomatik çıkış (test için). Normalde Ctrl+C ile çıkılır.

### CSV sütunları

`zaman, olcum_no, kaynak, A_t1..A_t4, A_x, A_y, A_z, B_t1..B_t4, B_x, B_y, B_z, dx, dy, dz, mesafe, dt1..dt4, pc_mesafe, fark_mm`

Açılar derece, uzunluklar mm, ondalık ayırıcı nokta.

## Ölçüm akışı (özet)

1. Kartı bağla, `python izleyici.py --port COMx` çalıştır; canlı satır akmaya başlar.
2. Ucu A noktasına götür, KAYDET butonuna bas → `A` satırı.
3. Kolu elle B'ye götür, tekrar bas → `B` ve `R` satırları; sonuç CSV'ye eklenir.
4. Üçüncü basış yeni ölçüm başlatır.
