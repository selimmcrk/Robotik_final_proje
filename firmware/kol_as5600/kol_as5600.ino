/*
  ==========================================================================
  kol_as5600.ino  -  4 Eksenli Pasif (Motorsuz) Robot Kol  -  VARYANT M
  Sensör   : 4 x AS5600 manyetik enkoder (12 bit, 360°, temassız)
             + TCA9548A I2C çoklayıcı (hepsi 0x36 adresinde olduğu için)
  Kart     : ESP32 DevKit (ESP32-WROOM-32)
  Kütüphane: yalnızca çekirdekle gelen Wire.h ve Preferences.h (harici yok)
  Şartname : docs/TASARIM_SPEC.md (tüm değerler oradan alınmıştır)
  ==========================================================================

  NE YAPAR?
    Kol elle hareket ettirilir. Her eksendeki AS5600 mutlak açıyı okur, ileri
    kinematik ile uç noktanın (x, y, z) koordinatı hesaplanır ve seri porttan
    ~20 Hz ile yayınlanır. KAYDET butonuna 1. basışta A, 2. basışta B konumu
    kaydedilir; A–B arası mesafe (|AB|) ve eksen başına dönülen açılar
    (Δθ1..Δθ4) yazdırılır. 3. basış yeni bir ölçüm başlatır (yeni A).

  BAĞLANTI (ayrıntı: firmware/BAGLANTI.md)
    I2C SDA / SCL            -> GPIO21 / GPIO22  (TCA9548A ana tarafı)
    TCA9548A kanal 0..3      -> eksen 1..4 AS5600 (SDx/SCx)
    KAYDET butonu            -> GPIO27 ile GND arası (INPUT_PULLUP)
    SIFIRLA butonu           -> GPIO26 ile GND arası (INPUT_PULLUP)
    AS5600 DIR pini          -> GND (saat yönü = artan; boşta bırakmayın!)

  SERİ PROTOKOL (115200 baud, satır tabanlı, ondalık nokta, virgül ayraç)
    J,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               canlı, ~20 Hz
    A,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               A kaydedildi
    B,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               B kaydedildi
    R,<dx>,<dy>,<dz>,<dist>,<dt1>,<dt2>,<dt3>,<dt4> sonuç
    # ile başlayan satırlar insan içindir (log / açıklama / UYARI).
    Açılar derece, uzunluklar mm, 2 ondalık.

  SERİ KOMUTLAR
    r : ham RAW ANGLE değerlerini, STATUS bilgisini ve ham_sıfır'ı yazdır
    z : sıfır pozu kalibrasyonu (SIFIRLA butonunu 3 s basılı tutmakla aynı)
    a : butonsuz A kaydı
    b : butonsuz B kaydı (önce A kaydedilmiş olmalı)
    h : yardım

  KALİBRASYON
    Açı formülü:  açı = sar180( İŞARET × (ham − ham_sıfır) × 360/4096 )
    * Kazanç sabittir (360/4096 °/adım), iki nokta kalibrasyonu gerekmez.
    * R satırındaki Δθ, eksenin A'dan B'ye gerçekte döndüğü açıdır (çok turlu
      izleme); ±180°'yi aşan dönüşler de doğru sayılır. Uyarı: ölçüm sırasında
      bir sensör uzun süre okunamazsa (I2C hatası) bu izleme bozulabilir.
    * Sıfır pozu: kolu tamamen yatay ve ileri getirin (θ1=θ2=θ3=θ4=0),
      SIFIRLA'yı 3 s basılı tutun veya 'z' gönderin. ham_sıfır değerleri
      ESP32 Preferences (NVS flash) alanına yazılır, açılışta yüklenir.
    * İşaret kontrolü: her ekseni şartnamedeki + yönde (θ1: yukarıdan bakınca
      saat yönü tersi; θ2..θ4: yukarı kaldırma) çevirin; J satırındaki açı
      azalıyorsa o eksenin ISARET değerini -1 yapın (veya DIR pinini VCC'ye
      alın) ve kartı tekrar yükleyin.
*/

#include <Arduino.h>
#include <Wire.h>
#include <Preferences.h>
#include <math.h>

// ======================= MEKANİK SABİTLER (mm) ===========================
// Nominal değerler; baskıdan sonra kumpasla ölçülüp burada güncellenmelidir.
const double L1 = 200.0;   // Masa yüzeyi -> omuz ekseni yüksekliği
const double L2 = 160.0;   // Omuz ekseni -> dirsek ekseni
const double L3 = 140.0;   // Dirsek ekseni -> bilek ekseni
const double L4 = 90.0;    // Bilek ekseni -> uç nokta (A/B ölçüm ucu)

// ======================= PİNLER ==========================================
const int PIN_SDA     = 21;
const int PIN_SCL     = 22;
const int PIN_KAYDET  = 27;   // KAYDET butonu (GND'ye)
const int PIN_SIFIRLA = 26;   // SIFIRLA / kalibrasyon butonu (GND'ye)

// ======================= I2C ADRESLERİ / REGISTERLAR ======================
const uint8_t TCA_ADRES      = 0x70;  // TCA9548A (A0=A1=A2=GND)
const uint8_t AS5600_ADRES   = 0x36;
const uint8_t REG_STATUS     = 0x0B;  // bit5 MD, bit4 ML, bit3 MH
const uint8_t REG_RAW_ANGLE  = 0x0C;  // 0x0C üst 4 bit, 0x0D alt 8 bit
const uint8_t STATUS_MD      = 0x20;  // mıknatıs algılandı
const uint8_t STATUS_ML      = 0x10;  // mıknatıs zayıf (çok uzak)
const uint8_t STATUS_MH      = 0x08;  // mıknatıs güçlü (çok yakın)
const uint8_t TCA_KANAL[4]   = {0, 1, 2, 3};  // eksen 1..4 -> kanal 0..3

// ======================= KALİBRASYON SABİTLERİ ===========================
const double KAZANC = 360.0 / 4096.0;          // derece / adım (12 bit)
// Eksen başına işaret (+1 / -1). Bkz. yukarıdaki "İşaret kontrolü".
const int ISARET[4] = {+1, +1, +1, +1};

// ======================= ZAMANLAMA / FİLTRE =============================
const double   IIR_ALFA           = 0.5;    // açı için sarma-duyarlı IIR filtre
const uint32_t OKUMA_PERIYOT_MS   = 5;      // sensör güncelleme ~200 Hz
const uint32_t YAYIN_PERIYOT_MS   = 50;     // canlı J satırı ~20 Hz
const uint32_t STATUS_PERIYOT_MS  = 1000;   // mıknatıs kontrolü
const uint32_t UYARI_TEKRAR_MS    = 5000;   // aynı uyarının tekrar aralığı
const uint32_t DEBOUNCE_MS        = 30;
const uint32_t UZUN_BASIS_MS      = 3000;   // SIFIRLA 3 s -> kalibrasyon
const uint8_t  KALIB_ORNEK        = 16;     // kalibrasyonda ortalama örnek sayısı

// ======================= VERİ YAPILARI ==================================
struct Poz {
  double t[4];          // θ1..θ4 [derece], [-180, 180) aralığına sarılı (J/A/B satırları)
  double u[4];          // θ1..θ4 sarılmamış (çok turlu) açı [derece], yalnızca Δθ için
  double x, y, z;       // uç nokta [mm]
};

struct Buton {
  int           pin;
  bool          kararli;
  bool          sonHam;
  uint32_t      sonDegisim;
  uint32_t      basmaAni;
  bool          uzunTetik;
};

#define OLAY_YOK       0
#define OLAY_BASILDI   1
#define OLAY_BIRAKILDI 2

// ======================= GLOBAL DEĞİŞKENLER =============================
Preferences tercih;

uint16_t hamAci[4]      = {0, 0, 0, 0};     // son geçerli RAW ANGLE (0..4095)
uint16_t hamSifir[4]    = {0, 0, 0, 0};     // sıfır pozundaki RAW ANGLE
double   aciFiltre[4]   = {0, 0, 0, 0};     // filtrelenmiş eksen açısı [derece], [-180,180)
// Sarılmamış (çok turlu) filtrelenmiş açı. Her örnekte (5 ms) yalnızca kısa yoldan
// fark eklenir; elle 5 ms'de 180°'den fazla dönülemeyeceği için gerçek dönüş izlenir.
// Böylece ±180° sınırını aşan veya 180°'den büyük dönüşlerde Δθ doğru çıkar.
double   aciSurekli[4]  = {0, 0, 0, 0};
bool     ilkOkuma[4]    = {true, true, true, true};
uint8_t  sonStatus[4]   = {0, 0, 0, 0};
bool     miknatisVar[4] = {false, false, false, false};
uint32_t hataSayac[4]   = {0, 0, 0, 0};
uint32_t sonHataUyari[4]   = {0, 0, 0, 0};
uint32_t sonMiknatisUyari[4] = {0, 0, 0, 0};
bool     kalibVar = false;

Poz  anlik, pozA, pozB;
bool aKayitli = false;

Buton btnKaydet  = {PIN_KAYDET,  false, false, 0, 0, false};
Buton btnSifirla = {PIN_SIFIRLA, false, false, 0, 0, false};

uint32_t sonOkuma = 0, sonYayin = 0, sonStatusKontrol = 0;

// ======================= YARDIMCI MATEMATİK =============================
// Açıyı [-180, 180) aralığına sarar
double sar180(double a) {
  a = fmod(a + 180.0, 360.0);
  if (a < 0) a += 360.0;
  return a - 180.0;
}

// ======================= I2C KATMANI ====================================
void i2cHataUyar(int eksen, const char *islem, uint8_t kod) {
  hataSayac[eksen]++;
  uint32_t simdi = millis();
  if (sonHataUyari[eksen] == 0 || simdi - sonHataUyari[eksen] >= 2000) {
    sonHataUyari[eksen] = simdi;
    Serial.printf("# UYARI: I2C hatasi, eksen %d (%s), kod=%u, toplam=%lu\n",
                  eksen + 1, islem, (unsigned)kod, (unsigned long)hataSayac[eksen]);
  }
}

// TCA9548A kanal seçimi: 0x70 adresine (1 << kanal) yazılır
bool tcaSec(int eksen) {
  Wire.beginTransmission(TCA_ADRES);
  Wire.write((uint8_t)(1 << TCA_KANAL[eksen]));
  uint8_t kod = Wire.endTransmission();
  if (kod != 0) { i2cHataUyar(eksen, "TCA kanal secimi", kod); return false; }
  return true;
}

// AS5600'dan n bayt oku (register adresinden başlayarak)
bool as5600Oku(int eksen, uint8_t reg, uint8_t *buf, uint8_t n) {
  Wire.beginTransmission(AS5600_ADRES);
  Wire.write(reg);
  uint8_t kod = Wire.endTransmission(false);    // tekrarlı START
  if (kod != 0) { i2cHataUyar(eksen, "AS5600 register adresi", kod); return false; }
  uint8_t gelen = Wire.requestFrom((uint8_t)AS5600_ADRES, n);
  if (gelen != n) {
    while (Wire.available()) Wire.read();
    i2cHataUyar(eksen, "AS5600 okuma", 0xFF);
    return false;
  }
  for (uint8_t i = 0; i < n; i++) buf[i] = (uint8_t)Wire.read();
  return true;
}

// RAW ANGLE (12 bit) okuma
bool hamAciOku(int eksen, uint16_t &deger) {
  if (!tcaSec(eksen)) return false;
  uint8_t b[2];
  if (!as5600Oku(eksen, REG_RAW_ANGLE, b, 2)) return false;
  deger = (uint16_t)(((uint16_t)(b[0] & 0x0F) << 8) | b[1]);
  return true;
}

// STATUS okuma ve mıknatıs kontrolü
void statusKontrol(int eksen, bool zorla) {
  if (!tcaSec(eksen)) return;
  uint8_t st;
  if (!as5600Oku(eksen, REG_STATUS, &st, 1)) return;
  sonStatus[eksen] = st;
  bool md = (st & STATUS_MD) != 0;
  uint32_t simdi = millis();
  bool degisti = (md != miknatisVar[eksen]);
  miknatisVar[eksen] = md;
  if (!md) {
    if (zorla || degisti || simdi - sonMiknatisUyari[eksen] >= UYARI_TEKRAR_MS) {
      sonMiknatisUyari[eksen] = simdi;
      Serial.printf("# UYARI: Eksen %d miknatis algilanmadi (STATUS=0x%02X). "
                    "Miknatis-sensor mesafesini kontrol edin.\n", eksen + 1, st);
    }
  } else if (zorla || degisti) {
    if (st & STATUS_ML)
      Serial.printf("# UYARI: Eksen %d miknatis ZAYIF (cok uzak), STATUS=0x%02X\n", eksen + 1, st);
    else if (st & STATUS_MH)
      Serial.printf("# UYARI: Eksen %d miknatis GUCLU (cok yakin), STATUS=0x%02X\n", eksen + 1, st);
    else
      Serial.printf("# Eksen %d miknatis OK (STATUS=0x%02X)\n", eksen + 1, st);
  }
}

// ======================= SENSÖR / KİNEMATİK ==============================
double hamdanAci(int eksen, uint16_t ham) {
  return sar180((double)ISARET[eksen] * ((double)ham - (double)hamSifir[eksen]) * KAZANC);
}

void sensorleriGuncelle() {
  for (int i = 0; i < 4; i++) {
    uint16_t h;
    if (!hamAciOku(i, h)) continue;          // hata: son değer korunur
    hamAci[i] = h;
    double yeni = hamdanAci(i, h);
    if (ilkOkuma[i]) { aciSurekli[i] = yeni; ilkOkuma[i] = false; }
    else aciSurekli[i] += IIR_ALFA * sar180(yeni - aciSurekli[i]);   // sarma-duyarlı IIR
    aciFiltre[i] = sar180(aciSurekli[i]);
  }
}

// İleri kinematik (şartname bölüm 2)
void ileriKinematik(Poz &p) {
  const double D2R = M_PI / 180.0;
  double t1   = p.t[0] * D2R;
  double s2   = p.t[1] * D2R;
  double s23  = (p.t[1] + p.t[2]) * D2R;
  double s234 = (p.t[1] + p.t[2] + p.t[3]) * D2R;
  double r = L2 * cos(s2) + L3 * cos(s23) + L4 * cos(s234);
  p.x = r * cos(t1);
  p.y = r * sin(t1);
  p.z = L1 + L2 * sin(s2) + L3 * sin(s23) + L4 * sin(s234);
}

void pozHesapla(Poz &p) {
  for (int i = 0; i < 4; i++) { p.t[i] = aciFiltre[i]; p.u[i] = aciSurekli[i]; }
  ileriKinematik(p);
}

// ======================= KALIBRASYON (Preferences) ======================
void kalibrasyonYukle() {
  tercih.begin("robokol", true);             // salt okunur
  kalibVar = tercih.isKey("h0");
  if (kalibVar) {
    char ad[3] = {'h', '0', 0};
    for (int i = 0; i < 4; i++) { ad[1] = '0' + i; hamSifir[i] = tercih.getUShort(ad, 0); }
  }
  tercih.end();
  if (kalibVar) {
    Serial.printf("# Kalibrasyon yuklendi: ham_sifir = %u, %u, %u, %u\n",
                  hamSifir[0], hamSifir[1], hamSifir[2], hamSifir[3]);
  } else {
    Serial.println("# UYARI: Kayitli kalibrasyon yok (ham_sifir = 0).");
    Serial.println("# UYARI: Kolu sifir pozuna getirip SIFIRLA'yi 3 s basili tutun (veya 'z').");
  }
}

// 12 bitlik ham değerlerin dairesel ortalaması (0/4095 sınırında doğru çalışır)
bool ortalamaHam(int eksen, uint16_t &sonuc) {
  double sx = 0, sy = 0;
  int n = 0;
  for (int k = 0; k < KALIB_ORNEK; k++) {
    uint16_t h;
    if (hamAciOku(eksen, h)) {
      double a = (double)h * (2.0 * M_PI / 4096.0);
      sx += cos(a); sy += sin(a); n++;
    }
    delay(2);
  }
  if (n == 0) return false;
  double a = atan2(sy, sx);
  if (a < 0) a += 2.0 * M_PI;
  long v = lround(a * 4096.0 / (2.0 * M_PI)) % 4096;
  sonuc = (uint16_t)v;
  return true;
}

void sifirPozuKalibrasyonu() {
  uint16_t yeni[4];
  for (int i = 0; i < 4; i++) {
    if (!ortalamaHam(i, yeni[i])) {
      Serial.printf("# HATA: Eksen %d okunamadi, kalibrasyon iptal edildi.\n", i + 1);
      return;
    }
    if (!miknatisVar[i])
      Serial.printf("# UYARI: Eksen %d miknatis algilanmiyor, deger guvenilmez olabilir.\n", i + 1);
  }
  tercih.begin("robokol", false);
  char ad[3] = {'h', '0', 0};
  for (int i = 0; i < 4; i++) {
    hamSifir[i] = yeni[i];
    ad[1] = '0' + i;
    tercih.putUShort(ad, yeni[i]);
  }
  tercih.end();
  kalibVar = true;
  for (int i = 0; i < 4; i++) ilkOkuma[i] = true;   // filtreyi yeni sıfırla başlat
  sensorleriGuncelle();
  aKayitli = false;
  Serial.printf("# KALIBRASYON: Sifir pozu kaydedildi (Preferences). ham_sifir = %u, %u, %u, %u\n",
                hamSifir[0], hamSifir[1], hamSifir[2], hamSifir[3]);
}

// ======================= ÇIKTI ==========================================
void pozSatiriYaz(char tip, const Poz &p) {
  Serial.printf("%c,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f\n",
                tip, p.t[0], p.t[1], p.t[2], p.t[3], p.x, p.y, p.z);
}

void olcumSifirla() {
  aKayitli = false;
  Serial.println("# Olcum sifirlandi. KAYDET ile yeni A konumunu kaydedin.");
}

void kaydetA() {
  pozHesapla(pozA);
  aKayitli = true;
  pozSatiriYaz('A', pozA);
  Serial.println("# A kaydedildi. Kolu B konumuna goturup tekrar KAYDET'e basin.");
}

void sonucYaz() {
  double dx = pozB.x - pozA.x;
  double dy = pozB.y - pozA.y;
  double dz = pozB.z - pozA.z;
  double d  = sqrt(dx * dx + dy * dy + dz * dz);
  double dt[4];
  // Δθ sarılmamış açıdan alınır: gerçekte dönülen açıdır (yön dahil). Ör. taban
  // -100°'den 0 üzerinden +120°'ye getirilirse +220° verir (kısa yol -140° DEĞİL).
  // Bu yüzden Δθ, ±180° sarma nedeniyle B.t − A.t'den farklı olabilir.
  for (int i = 0; i < 4; i++) dt[i] = pozB.u[i] - pozA.u[i];

  Serial.printf("R,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f,%.2f\n",
                dx, dy, dz, d, dt[0], dt[1], dt[2], dt[3]);
  Serial.println("# ===== OLCUM SONUCU (A -> B) =====");
  Serial.printf("# dx   = %.2f mm\n", dx);
  Serial.printf("# dy   = %.2f mm\n", dy);
  Serial.printf("# dz   = %.2f mm\n", dz);
  Serial.printf("# |AB| = %.2f mm\n", d);
  Serial.printf("# dTeta1 (taban)  = %.2f derece\n", dt[0]);
  Serial.printf("# dTeta2 (omuz)   = %.2f derece\n", dt[1]);
  Serial.printf("# dTeta3 (dirsek) = %.2f derece\n", dt[2]);
  Serial.printf("# dTeta4 (bilek)  = %.2f derece\n", dt[3]);
  Serial.println("# Yeni olcum icin KAYDET'e basin (yeni A).");
}

void kaydetB() {
  if (!aKayitli) {
    Serial.println("# UYARI: Once A kaydedilmeli ('a' veya KAYDET).");
    return;
  }
  pozHesapla(pozB);
  pozSatiriYaz('B', pozB);
  sonucYaz();
  aKayitli = false;              // bir sonraki KAYDET yeni A olur
}

void hamYaz() {
  for (int i = 0; i < 4; i++) statusKontrol(i, false);
  Serial.printf("# HAM (RAW ANGLE 0..4095),%u,%u,%u,%u\n", hamAci[0], hamAci[1], hamAci[2], hamAci[3]);
  Serial.printf("# HAM_SIFIR,%u,%u,%u,%u%s\n", hamSifir[0], hamSifir[1], hamSifir[2], hamSifir[3],
                kalibVar ? "" : " (kalibrasyon yok)");
  Serial.printf("# STATUS,0x%02X,0x%02X,0x%02X,0x%02X  (MD=0x20 ML=0x10 MH=0x08)\n",
                sonStatus[0], sonStatus[1], sonStatus[2], sonStatus[3]);
  Serial.printf("# I2C_HATA,%lu,%lu,%lu,%lu\n", (unsigned long)hataSayac[0],
                (unsigned long)hataSayac[1], (unsigned long)hataSayac[2], (unsigned long)hataSayac[3]);
}

void yardimYaz() {
  Serial.println("# ---- 4 Eksenli Pasif Robot Kol - Varyant M (AS5600 + TCA9548A, ESP32) ----");
  Serial.println("# Komutlar: r=ham degerler, z=sifir pozu kalibrasyonu,");
  Serial.println("#           a=A kaydet, b=B kaydet, h=yardim");
  Serial.println("# KAYDET (GPIO27): 1. basis A, 2. basis B + sonuc, 3. basis yeni A");
  Serial.println("# SIFIRLA (GPIO26): kisa basis olcumu sifirlar, 3 s basili tutma = sifir pozu kalibrasyonu");
  Serial.println("# Cikti: J/A/B,t1,t2,t3,t4,x,y,z  |  R,dx,dy,dz,dist,dt1,dt2,dt3,dt4");
}

// ======================= BUTONLAR / KOMUTLAR ============================
uint8_t butonGuncelle(Buton &b, uint32_t simdi) {
  bool ham = (digitalRead(b.pin) == LOW);   // pull-up: basılı = LOW
  if (ham != b.sonHam) {
    b.sonHam = ham;
    b.sonDegisim = simdi;
  }
  if ((simdi - b.sonDegisim) >= DEBOUNCE_MS && ham != b.kararli) {
    b.kararli = ham;
    if (ham) {
      b.basmaAni = simdi;
      b.uzunTetik = false;
      return OLAY_BASILDI;
    }
    return OLAY_BIRAKILDI;
  }
  return OLAY_YOK;
}

void butonlariIsle() {
  uint32_t simdi = millis();

  if (butonGuncelle(btnKaydet, simdi) == OLAY_BASILDI) {
    if (!aKayitli) kaydetA();
    else           kaydetB();
  }

  uint8_t olay = butonGuncelle(btnSifirla, simdi);
  if (olay == OLAY_BASILDI) {
    Serial.println("# SIFIRLA basildi (3 s basili tutarsaniz sifir pozu kalibrasyonu).");
  }
  if (btnSifirla.kararli && !btnSifirla.uzunTetik &&
      (simdi - btnSifirla.basmaAni) >= UZUN_BASIS_MS) {
    btnSifirla.uzunTetik = true;
    sifirPozuKalibrasyonu();
  }
  if (olay == OLAY_BIRAKILDI && !btnSifirla.uzunTetik) {
    olcumSifirla();
  }
}

void komutlariIsle() {
  while (Serial.available() > 0) {
    char c = (char)Serial.read();
    switch (c) {
      case 'r': case 'R': hamYaz(); break;
      case 'z': case 'Z': sifirPozuKalibrasyonu(); break;
      case 'a': case 'A': kaydetA(); break;
      case 'b': case 'B': kaydetB(); break;
      case 'h': case 'H': case '?': yardimYaz(); break;
      case '\r': case '\n': case ' ': break;
      default:
        Serial.printf("# Bilinmeyen komut: %c\n", c);
        break;
    }
  }
}

// ======================= SETUP / LOOP ===================================
void setup() {
  Serial.begin(115200);
  delay(300);
  pinMode(PIN_KAYDET, INPUT_PULLUP);
  pinMode(PIN_SIFIRLA, INPUT_PULLUP);

  Wire.begin(PIN_SDA, PIN_SCL);
  Wire.setClock(400000);
  Wire.setTimeOut(20);             // takılı kalan veriyolunda uzun bekleme olmasın

  yardimYaz();

  // TCA9548A var mı?
  Wire.beginTransmission(TCA_ADRES);
  uint8_t kod = Wire.endTransmission();
  if (kod != 0)
    Serial.printf("# UYARI: TCA9548A (0x%02X) bulunamadi, kod=%u. Kablolari kontrol edin.\n",
                  TCA_ADRES, (unsigned)kod);
  else
    Serial.println("# TCA9548A bulundu.");

  kalibrasyonYukle();
  for (int i = 0; i < 4; i++) statusKontrol(i, true);
  sensorleriGuncelle();
  pozHesapla(anlik);
  sonOkuma = sonYayin = sonStatusKontrol = millis();
}

void loop() {
  uint32_t simdi = millis();

  if (simdi - sonOkuma >= OKUMA_PERIYOT_MS) {
    sonOkuma = simdi;
    sensorleriGuncelle();
  }

  if (simdi - sonStatusKontrol >= STATUS_PERIYOT_MS) {
    sonStatusKontrol = simdi;
    for (int i = 0; i < 4; i++) statusKontrol(i, false);
  }

  butonlariIsle();
  komutlariIsle();

  if (millis() - sonYayin >= YAYIN_PERIYOT_MS) {
    sonYayin += YAYIN_PERIYOT_MS;
    if (millis() - sonYayin >= YAYIN_PERIYOT_MS) sonYayin = millis();
    pozHesapla(anlik);
    pozSatiriYaz('J', anlik);
  }
}
