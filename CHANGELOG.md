# Değişiklik Günlüğü

Bu projenin sürüm numaraları [Semantic Versioning](https://semver.org/lang/tr/) mantığıyla verilir:
- **MAJOR:** Kolun kinematiği ya da ana yapısı değişirse artar.
- **MINOR:** Yeni bir parça ya da özellik eklenirse artar.
- **PATCH:** Ölçü düzeltmesi ya da belge güncellemesi yapılırsa artar.

Tasarım revizyonları (R1…R4) raporun Ek B bölümünde ayrıntılı anlatılır.

## [1.1.0] - 2026-11-30 (R4: Elektronik kutusu ve LCD ekran)

### Eklenenler
- **13_Kutu_Govde:** 175 × 120 × 57.5 mm elektronik kutusu. İçine şunlar sığar:
  - Arduino Uno ya da Nano,
  - 2'li 18650 pil yatağı,
  - 170 delikli mini breadboard,
  - koldan gelen sensör kabloları.
- **Kutu açılmadan kod yükleme:** Sol duvarda USB ve DC jack pencereleri var.
- **Koldan gelen kablolar:** Ø12 kablo girişinden girer, içerideki kulağa kablo bağıyla sabitlenir.
- **Güç:** KCD1 güç anahtarı yuvası. Pil yatağı çerçevesi ve kablo bağı yarıkları. Breadboard cebi.
- **14_Kutu_Kapak:** **LCD 2004 (20×4, I²C)** penceresi, LCD montaj ayakları ve SIFIRLA butonu deliği. Kapak 4 M3 vidayla sökülür ve içerideki kablolara rahatça ulaşılır.
- **15_Nano_Plakası:** Nano ve mini breadboard'u Uno ayaklarına bağlayan adaptör.
- **Hazır parça modelleri:** Uno, Nano, 2×18650 yatak, mini breadboard ve LCD 2004 için basitleştirilmiş modeller. Uno ve Nano için ayrı kutu montajları var; ikisinde de girişim 0.
- **Üreteç:** Yeni `kutu` modu (`RobotKolUretec.exe <cad> kutu`).
- **Belgeler:** `docs/KUTU_TASARIM.md` şartnamesi, rapor §4.6 (ekran yeri kararı, besleme, LCD bağlantısı), malzeme listesi güncellemesi.

### Değişenler
- Mikrodenetleyici olarak Arduino Uno veya Nano seçildi. SIFIRLA butonu kutu kapağına taşındı.

## [1.0.0] - 2026-11-29 (R3: ilk yayın)

### İçerik
- **4 eksenli pasif robot kol:** taban yaw ekseni ve 3 paralel pitch ekseni.
  - Kol boyları L1/L2/L3/L4 = 200/160/140/90 mm.
  - Eklem sınırları SolidWorks girişim testiyle doğrulandı.
- **Parametrik SolidWorks 2026 API üreteci (C#):** 3D baskı parçalarını, hazır parça modellerini, pot ve AS5600 montajlarını, STL ve STEP dosyalarını üretir.
- **Sensör varyantları:**
  - WH148 potansiyometre + Arduino.
  - AS5600 manyetik enkoder + TCA9548A + ESP32.
- **R3 değişiklikleri:**
  - Pot kaplini artık hazır: D19×L25, 6.35×8 esnek kaplin.
  - M8×60 pitch milleri ve M8 saplamalı taban mili.
  - Taban 8 mm yükseltildi.
  - Uzuvlarda kablo kanalları.
- **Firmware:** Uç noktasında A ve B kaydı; |AB|, Δx/Δy/Δz ve Δθ1…Δθ4 hesabı.
- **PC tarafı:** kinematik, testler, çalışma alanı ve seri port izleyici.
- **Belgeler:** Bütün parçaları, ölçüleri, cıvataları ve malzeme listesini içeren rapor (RAPOR.md / RAPOR.docx) ve piyasa araştırmaları.
