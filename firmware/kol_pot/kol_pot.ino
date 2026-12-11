/*
  ==========================================================================
  kol_pot.ino  -  4 Eksenli Pasif (Motorsuz) Robot Kol  -  VARYANT P
  Sensör   : 4 x 10 kΩ lineer döner potansiyometre (B10K, WH148/RV16)
  Kart     : Arduino Nano / Uno (ATmega328P)  veya  Arduino Uno R4 Minima/WiFi
  Şartname : docs/TASARIM_SPEC.md (tüm değerler oradan alınmıştır)
  ==========================================================================

  NE YAPAR?
    Kol elle hareket ettirilir. Her eksendeki pot açısı okunur, ileri kinematik
    ile uç noktanın (x, y, z) koordinatı hesaplanır ve seri porttan ~20 Hz ile
    yayınlanır. KAYDET butonuna 1. basışta A, 2. basışta B konumu kaydedilir;
    A–B arası mesafe (|AB|) ve eksen başına dönülen açılar (Δθ1..Δθ4) yazdırılır.
    3. basış yeni bir ölçüm başlatır (yeni A).

  BAĞLANTI (ayrıntı: firmware/BAGLANTI.md)
    Pot θ1..θ4 orta uç (wiper) -> A0, A1, A2, A3   (pot uçları 5V ve GND)
    KAYDET butonu              -> D2 ile GND arası (INPUT_PULLUP)
    SIFIRLA butonu             -> D3 ile GND arası (INPUT_PULLUP)
    LCD 2004 + I2C (PCF8574)   -> VCC=5V, GND=GND, SDA=A4, SCL=A5
                                  (Uno'da AREF yanındaki SDA/SCL pinleri de aynı hat)

  LCD EKRAN (20x4, I2C)
    Kütüphane: "LiquidCrystal I2C" (Frank de Brabander, 1.1.x) - Kütüphane
    Yöneticisi'nden kurulur. Adres açılışta otomatik bulunur (0x27, sonra 0x3F).
    Ekran yoksa ya da bulunamazsa kod seri port ile normal çalışmaya devam eder.
    Ekran yanıyor ama yazı yoksa: I2C modülündeki mavi trimpot ile kontrastı ayarlayın.
    Ekran ölçümü yavaşlatmasın diye her seferinde yalnızca bir satır, o da
    değiştiyse yazılır (tam ekran ~4 Hz). Türkçe karakter (ı, ş, ğ...) kullanılmaz.

    Canlı ekran:            B kaydından sonra (4 s + 4 s), sonra canlıya döner:
      T1  -30.0 T2   60.0     |AB| =   123.45 mm      Eksen donusleri dT
      T3 -100.0 T4  -40.0     dx  -12.3 dy   45.6     d1   30.0 d2  -10.0
      X  175.7  Y  101.4      dz  -20.1 (mm)          d3    5.0 d4    0.0
      Z  159.9 AB  123.4mm    KAYDET: yeni A          KAYDET: yeni A
    Son satır durumu gösterir: "KAYDET: A kaydi", "B bekliyor" ya da son |AB|.

  SERİ PROTOKOL (115200 baud, satır tabanlı, ondalık nokta, virgül ayraç)
    J,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               canlı, ~20 Hz
    A,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               A kaydedildi
    B,<t1>,<t2>,<t3>,<t4>,<x>,<y>,<z>               B kaydedildi
    R,<dx>,<dy>,<dz>,<dist>,<dt1>,<dt2>,<dt3>,<dt4> sonuç
    # ile başlayan satırlar insan içindir (log / açıklama).
    Açılar derece, uzunluklar mm, 2 ondalık.

  SERİ KOMUTLAR (Seri Monitör'den tek karakter gönderin)
    r : ham ADC değerlerini ve ham_sıfır değerlerini yazdır (kalibrasyon için)
    z : sıfır pozu kalibrasyonu (SIFIRLA butonunu 3 s basılı tutmakla aynı)
    a : butonsuz A kaydı
    b : butonsuz B kaydı (önce A kaydedilmiş olmalı)
    h : yardım

  KALİBRASYON
    Açı formülü:  açı = İŞARET × (ham − ham_sıfır) × KAZANÇ   [derece]

    1) Sıfır pozu (ham_sıfır): Kolu tamamen yatay ve ileri getirin
       (θ1 = θ2 = θ3 = θ4 = 0). SIFIRLA butonunu 3 s basılı tutun veya 'z'
       gönderin. Değerler EEPROM'a yazılır, her açılışta otomatik yüklenir.

    2) İki nokta kazanç kalibrasyonu (her eksen için ayrı ayrı, isteğe bağlı
       ama hassasiyet için önerilir):
         a. Ekseni 0° konumuna getirin (gönye/açı ölçer veya baskılı şablon),
            'r' gönderin, o eksenin ham değerini not edin  -> ham0
         b. Ekseni +90° konumuna getirin, 'r' gönderin       -> ham90
         c. KAZANÇ = 90 / (ham90 − ham0)   [derece / ADC adımı]
            Sonuç negatif çıkarsa: KAZANÇ'ı mutlak değer olarak girin ve o
            eksenin İŞARET değerini -1 yapın.
         d. Aşağıdaki KAZANC[] dizisine yazın, kartı tekrar yükleyin.
         e. Ardından 1. adımdaki sıfır pozu kalibrasyonunu tekrarlayın.
       Varsayılan kazanç = 300° / ADC_MAKS (10 bit için 300/1023 ≈ 0.293 °/adım).
       Bu, potun elektriksel açısının ~300° olduğu kabulüne dayanır; gerçek
       potlar 270–300° arasındadır, bu yüzden iki nokta kalibrasyonu önerilir.
*/

#include <Arduino.h>
#include <EEPROM.h>
#include <math.h>
#include <stddef.h>   // offsetof
#include <string.h>   // memset
#include <stdlib.h>   // dtostrf

// LCD 2004 I2C ekran. 0 yapılırsa LCD kodu derlenmez (kütüphane de gerekmez).
#define LCD_KULLAN 1
#if LCD_KULLAN
  #include <Wire.h>
  #include <LiquidCrystal_I2C.h>   // "LiquidCrystal I2C" (Frank de Brabander)
#endif

// ======================= MEKANİK SABİTLER (mm) ===========================
// Nominal değerler; baskıdan sonra kumpasla ölçülüp burada güncellenmelidir.
const float L1 = 200.0f;   // Masa yüzeyi -> omuz ekseni yüksekliği
const float L2 = 160.0f;   // Omuz ekseni -> dirsek ekseni
const float L3 = 140.0f;   // Dirsek ekseni -> bilek ekseni
const float L4 = 90.0f;    // Bilek ekseni -> uç nokta (A/B ölçüm ucu)

// ======================= PİNLER ==========================================
const uint8_t POT_PIN[4]   = {A0, A1, A2, A3};  // θ1 taban, θ2 omuz, θ3 dirsek, θ4 bilek
const uint8_t PIN_KAYDET   = 2;                 // KAYDET butonu (GND'ye)
const uint8_t PIN_SIFIRLA  = 3;                 // SIFIRLA / kalibrasyon butonu (GND'ye)

// ======================= LCD 2004 (I2C) ==================================
// (LCD_KULLAN dosyanın başında, #include'ların yanında tanımlıdır.)
const uint8_t  LCD_ADRES[2]       = {0x27, 0x3F};  // PCF8574 / PCF8574A tipik adresleri
const uint8_t  LCD_SUTUN = 20, LCD_SATIR = 4;
// I2C (100 kHz) ile bir karakter ~1.3 ms sürer. Ölçüm ve buton okuması aksamasın diye her
// seferinde yarım satır (10 karakter, ~13 ms) ve yalnızca değiştiyse yazılır.
const uint16_t LCD_PARCA_MS       = 30;     // 8 parça x 30 ms -> tam ekran ~4 Hz
const uint16_t LCD_SONUC_SAYFA_MS = 4000;   // B'den sonra her sonuç sayfası 4 s gösterilir
const uint16_t LCD_MESAJ_MS       = 1500;   // kısa mesajlar (A kaydı, kalibrasyon)

// ======================= ADC ÇÖZÜNÜRLÜĞÜ ==================================
// Uno R4 (Renesas RA4M1) 14 bit ADC destekler; klasik AVR kartlar 10 bittir.
#if defined(ARDUINO_UNOR4_MINIMA) || defined(ARDUINO_UNOR4_WIFI)
  #define ADC_BIT 14
#else
  #define ADC_BIT 10
#endif
#define ADC_MAKS ((float)((1UL << ADC_BIT) - 1UL))   // 1023 veya 16383

// ======================= KALİBRASYON SABİTLERİ ===========================
// Potun elektriksel dönme açısı (derece). WH148/RV16 için tipik 270–300°.
#define POT_ELEKTRIKSEL_ACI 300.0f
// Varsayılan kazanç [derece / ADC adımı] = 300 / 1023 (10 bit) veya 300 / 16383 (14 bit)
#define VARSAYILAN_KAZANC (POT_ELEKTRIKSEL_ACI / ADC_MAKS)

// Eksen başına kazanç. İki nokta kalibrasyonu sonrası buraya yazın
// (ör. 90.0f / (ham90 - ham0)).
const float KAZANC[4] = {VARSAYILAN_KAZANC, VARSAYILAN_KAZANC,
                         VARSAYILAN_KAZANC, VARSAYILAN_KAZANC};

// Eksen başına işaret (+1 / -1). Şartnamedeki pozitif yönde (θ1: yukarıdan
// bakınca saat yönü tersi; θ2..θ4: yukarı kaldırma) açı artmıyorsa -1 yapın.
const int8_t ISARET[4] = {+1, +1, +1, +1};

// ======================= ZAMANLAMA / FİLTRE =============================
const uint8_t  ORNEK_SAYISI      = 16;     // 16x oversampling (ortalama)
const float    IIR_ALFA          = 0.25f;  // Basit IIR: f += alfa*(yeni - f)
const uint16_t OKUMA_PERIYOT_MS  = 10;     // Sensör güncelleme ~100 Hz
const uint16_t YAYIN_PERIYOT_MS  = 50;     // Canlı J satırı ~20 Hz
const uint16_t DEBOUNCE_MS       = 30;     // Buton sıçrama süzme süresi
const uint16_t UZUN_BASIS_MS     = 3000;   // SIFIRLA 3 s -> sıfır pozu kalibrasyonu

// ======================= EEPROM KAYDI ====================================
const uint16_t EEPROM_SIHIR  = 0x5242;  // 'RB'
const uint8_t  EEPROM_SURUM  = 1;
const int      EEPROM_ADRES  = 0;

// ======================= VERİ YAPILARI ==================================
struct KalibKayit {
  uint16_t sihir;
  uint8_t  surum;
  uint8_t  adcBit;       // kayıt hangi ADC çözünürlüğünde alındı
  float    hamSifir[4];
  uint8_t  saglama;      // basit XOR sağlama toplamı
};

struct Poz {
  float t[4];            // θ1..θ4 [derece]
  float x, y, z;         // uç nokta [mm]
};

struct Buton {
  uint8_t       pin;
  bool          kararli;       // süzülmüş durum (true = basılı)
  bool          sonHam;        // son okunan ham durum
  unsigned long sonDegisim;    // ham durumun son değiştiği an
  unsigned long basmaAni;      // süzülmüş basışın başladığı an
  bool          uzunTetik;     // uzun basış işlemi yapıldı mı
};

// Buton olayları
#define OLAY_YOK    0
#define OLAY_BASILDI 1
#define OLAY_BIRAKILDI 2

// ======================= GLOBAL DEĞİŞKENLER =============================
float hamFiltre[4];             // filtrelenmiş ham ADC değeri
float hamSifir[4];              // sıfır pozundaki ham değer
bool  filtreIlk = true;

Poz   anlik;                    // anlık poz
Poz   pozA, pozB;
bool  aKayitli = false;         // true: A kaydedildi, B bekleniyor

Buton btnKaydet  = {PIN_KAYDET,  false, false, 0, 0, false};
Buton btnSifirla = {PIN_SIFIRLA, false, false, 0, 0, false};

unsigned long sonOkuma = 0;
unsigned long sonYayin = 0;

// ---- LCD durumu ----
#if LCD_KULLAN
LiquidCrystal_I2C lcd27(0x27, LCD_SUTUN, LCD_SATIR);
LiquidCrystal_I2C lcd3F(0x3F, LCD_SUTUN, LCD_SATIR);
LiquidCrystal_I2C *lcd = NULL;     // bulunan adresteki ekran (yoksa NULL)
#endif
#define EKRAN_CANLI   0
#define EKRAN_SONUC   1            // |AB|, dx, dy, dz
#define EKRAN_DTETA   2            // dθ1..dθ4
#define EKRAN_MESAJ   3            // kısa bilgi mesajı
uint8_t       ekranMod   = EKRAN_CANLI;
unsigned long ekranBitis = 0;      // geçici ekranın biteceği an (millis)
char          lcdTampon[4][21];    // ekranda şu an yazılı olan satırlar
char          lcdHedef[4][21];     // yazılması istenen satırlar
uint8_t       lcdParca = 0;        // sıradaki yarım satır (0..7)
unsigned long sonLcdYazim = 0;
char          mesaj1[21], mesaj2[21];
bool          sonucVar = false;    // en az bir A-B ölçümü yapıldı mı
float         sonAB = 0, sonDx = 0, sonDy = 0, sonDz = 0, sonDt[4] = {0, 0, 0, 0};

// ======================= YARDIMCI FONKSİYONLAR ==========================
// Sağlama yalnızca 'saglama' alanından ÖNCEKİ baytları kapsar. (sizeof-1 KULLANMAYIN:
// Uno R4 (ARM) yapıyı 4 bayta hizalar, sizeof = 24 olur; sizeof-1 hem 'saglama'nın
// kendisini hem de dolgu baytlarını katar ve kayıt hiçbir zaman geçerli çıkmaz.
// AVR'de offsetof(saglama) = sizeof-1 = 20 olduğu için eski kayıtlar geçerli kalır.)
uint8_t saglamaHesapla(const KalibKayit &k) {
  const uint8_t *p = (const uint8_t *)&k;
  uint8_t s = 0xA5;
  for (size_t i = 0; i < offsetof(KalibKayit, saglama); i++) s ^= p[i];
  return s;
}

void kalibrasyonYukle() {
  KalibKayit k;
  EEPROM.get(EEPROM_ADRES, k);
  bool gecerli = (k.sihir == EEPROM_SIHIR) && (k.surum == EEPROM_SURUM) &&
                 (k.adcBit == ADC_BIT) && (k.saglama == saglamaHesapla(k));
  if (gecerli) {
    for (uint8_t i = 0; i < 4; i++) hamSifir[i] = k.hamSifir[i];
    Serial.println(F("# Kalibrasyon EEPROM'dan yuklendi."));
  } else {
    // Kayıt yok: pot ortası sıfır kabul edilir.
    for (uint8_t i = 0; i < 4; i++) hamSifir[i] = ADC_MAKS / 2.0f;
    Serial.println(F("# UYARI: EEPROM'da gecerli kalibrasyon yok. Ham sifir = ADC ortasi."));
    Serial.println(F("# UYARI: Kolu sifir pozuna getirip SIFIRLA'yi 3 s basili tutun (veya 'z')."));
  }
}

void kalibrasyonKaydet() {
  KalibKayit k;
  memset(&k, 0, sizeof(k));      // dolgu baytları (ARM) belirsiz kalmasın
  k.sihir  = EEPROM_SIHIR;
  k.surum  = EEPROM_SURUM;
  k.adcBit = ADC_BIT;
  for (uint8_t i = 0; i < 4; i++) k.hamSifir[i] = hamSifir[i];
  k.saglama = saglamaHesapla(k);
  EEPROM.put(EEPROM_ADRES, k);   // put() yalnızca değişen baytları yazar
}

// 16x oversampling ile tek kanal okuma (ortalama, ADC adımı cinsinden)
float potOku(uint8_t pin) {
  (void)analogRead(pin);         // kanal değişiminden sonraki ilk okumayı at
  uint32_t toplam = 0;
  for (uint8_t i = 0; i < ORNEK_SAYISI; i++) toplam += (uint32_t)analogRead(pin);
  return (float)toplam / (float)ORNEK_SAYISI;
}

void sensorleriGuncelle() {
  for (uint8_t i = 0; i < 4; i++) {
    float yeni = potOku(POT_PIN[i]);
    if (filtreIlk) hamFiltre[i] = yeni;
    else           hamFiltre[i] += IIR_ALFA * (yeni - hamFiltre[i]);
  }
  filtreIlk = false;
}

// İleri kinematik (şartname bölüm 2)
void ileriKinematik(Poz &p) {
  const float D2R = (float)(M_PI / 180.0);
  float t1   = p.t[0] * D2R;
  float s2   = p.t[1] * D2R;
  float s23  = (p.t[1] + p.t[2]) * D2R;
  float s234 = (p.t[1] + p.t[2] + p.t[3]) * D2R;
  float r = L2 * cos(s2) + L3 * cos(s23) + L4 * cos(s234);
  p.x = r * cos(t1);
  p.y = r * sin(t1);
  p.z = L1 + L2 * sin(s2) + L3 * sin(s23) + L4 * sin(s234);
}

void pozHesapla(Poz &p) {
  for (uint8_t i = 0; i < 4; i++)
    p.t[i] = (float)ISARET[i] * (hamFiltre[i] - hamSifir[i]) * KAZANC[i];
  ileriKinematik(p);
}

void sayiYaz(float v) {
  Serial.print(',');
  Serial.print(v, 2);
}

void pozSatiriYaz(char tip, const Poz &p) {
  Serial.print(tip);
  for (uint8_t i = 0; i < 4; i++) sayiYaz(p.t[i]);
  sayiYaz(p.x);
  sayiYaz(p.y);
  sayiYaz(p.z);
  Serial.println();
}

// ======================= LCD EKRAN ======================================
// Not: Ekran içeriği önce lcdHedef[] tamponunda kurulur, lcdGuncelle() bunu parça parça
// ve yalnızca değişen yerleri ekrana yazar (lcd.clear() kullanılmaz -> titreme olmaz).

void hedefTemizle() {
  for (uint8_t r = 0; r < 4; r++) { memset(lcdHedef[r], ' ', 20); lcdHedef[r][20] = 0; }
}

void metinKoy(uint8_t r, uint8_t c, const char *s) {
  while (*s && c < 20) lcdHedef[r][c++] = *s++;
}

// v sayısını tam 'gen' karakterlik, sağa yaslı alana yazar (Uno'da sprintf %f çalışmaz).
// Sayı alana sığmazsa alan '#' ile doldurulur.
void sayiKoy(uint8_t r, uint8_t c, float v, uint8_t gen, uint8_t ond) {
  char t[16];
  if (isnan(v) || isinf(v) || gen > 12) { memset(t, '#', gen); t[gen] = 0; metinKoy(r, c, t); return; }
  dtostrf(v, gen, ond, t);
  if (strlen(t) > gen) { memset(t, '#', gen); t[gen] = 0; }
  metinKoy(r, c, t);
}

void mesajGoster(const char *s1, const char *s2) {
  strncpy(mesaj1, s1, 20); mesaj1[20] = 0;
  strncpy(mesaj2, s2, 20); mesaj2[20] = 0;
  ekranMod   = EKRAN_MESAJ;
  ekranBitis = millis() + LCD_MESAJ_MS;
  lcdParca   = 0;                 // yeni içerik hemen kurulsun
}

void ekranIcerigiKur(unsigned long simdi) {
  // Geçici ekranların süresi doldu mu? Sonuç -> dθ sayfası -> canlı
  if (ekranMod != EKRAN_CANLI && (long)(simdi - ekranBitis) >= 0) {
    if (ekranMod == EKRAN_SONUC) { ekranMod = EKRAN_DTETA; ekranBitis = simdi + LCD_SONUC_SAYFA_MS; }
    else                         { ekranMod = EKRAN_CANLI; }
  }
  hedefTemizle();
  switch (ekranMod) {
    case EKRAN_SONUC:                       // |AB| =   123.45 mm
      metinKoy(0, 0, "|AB| =");  sayiKoy(0, 6, sonAB, 9, 2);  metinKoy(0, 16, "mm");
      metinKoy(1, 0, "dx");      sayiKoy(1, 2, sonDx, 7, 1);
      metinKoy(1, 10, "dy");     sayiKoy(1, 12, sonDy, 7, 1);
      metinKoy(2, 0, "dz");      sayiKoy(2, 2, sonDz, 7, 1);  metinKoy(2, 10, "(mm)");
      metinKoy(3, 0, "KAYDET: yeni A");
      break;
    case EKRAN_DTETA:                       // eksen başına dönülen açı (derece)
      metinKoy(0, 0, "Eksen donusleri dT");
      metinKoy(1, 0, "d1");  sayiKoy(1, 2, sonDt[0], 7, 1);
      metinKoy(1, 10, "d2"); sayiKoy(1, 12, sonDt[1], 7, 1);
      metinKoy(2, 0, "d3");  sayiKoy(2, 2, sonDt[2], 7, 1);
      metinKoy(2, 10, "d4"); sayiKoy(2, 12, sonDt[3], 7, 1);
      metinKoy(3, 0, "KAYDET: yeni A");
      break;
    case EKRAN_MESAJ:
      metinKoy(1, 0, mesaj1);
      metinKoy(2, 0, mesaj2);
      break;
    default:                                // CANLI: açılar ve uç noktası
      metinKoy(0, 0, "T1");  sayiKoy(0, 2, anlik.t[0], 7, 1);
      metinKoy(0, 10, "T2"); sayiKoy(0, 12, anlik.t[1], 7, 1);
      metinKoy(1, 0, "T3");  sayiKoy(1, 2, anlik.t[2], 7, 1);
      metinKoy(1, 10, "T4"); sayiKoy(1, 12, anlik.t[3], 7, 1);
      metinKoy(2, 0, "X");   sayiKoy(2, 1, anlik.x, 7, 1);
      metinKoy(2, 10, "Y");  sayiKoy(2, 11, anlik.y, 7, 1);
      metinKoy(3, 0, "Z");   sayiKoy(3, 1, anlik.z, 7, 1);
      if (aKayitli)      metinKoy(3, 9, "B bekliyor");
      else if (sonucVar) { metinKoy(3, 9, "AB"); sayiKoy(3, 11, sonAB, 7, 1); metinKoy(3, 18, "mm"); }
      else               metinKoy(3, 9, "KAYDET: A");
      break;
  }
}

void lcdBaslat() {
#if LCD_KULLAN
  Wire.begin();
  for (uint8_t i = 0; i < 2 && lcd == NULL; i++) {
    Wire.beginTransmission(LCD_ADRES[i]);
    if (Wire.endTransmission() == 0) lcd = (LCD_ADRES[i] == 0x27) ? &lcd27 : &lcd3F;
  }
  if (lcd == NULL) {
    Serial.println(F("# UYARI: LCD bulunamadi (0x27 / 0x3F). SDA=A4, SCL=A5, 5V ve GND baglantisini kontrol edin."));
    return;
  }
  lcd->init();
  lcd->backlight();
  lcd->clear();
  for (uint8_t r = 0; r < 4; r++) { memset(lcdTampon[r], ' ', 20); lcdTampon[r][20] = 0; }
  Serial.print(F("# LCD bulundu, adres 0x"));
  Serial.println(lcd == &lcd27 ? F("27") : F("3F"));
  mesajGoster("4 Eksen Robot Kol", "LCD hazir");
#endif
}

// Her çağrıda en fazla bir yarım satır (10 karakter) yazar; değişmeyen parçaları atlar.
void lcdGuncelle(unsigned long simdi) {
#if LCD_KULLAN
  if (lcd == NULL || (simdi - sonLcdYazim) < LCD_PARCA_MS) return;
  sonLcdYazim = simdi;
  for (uint8_t deneme = 0; deneme < 8; deneme++) {
    if (lcdParca == 0) ekranIcerigiKur(simdi);   // her tur başında içerik bir kez kurulur
    uint8_t r = lcdParca / 2, c = (lcdParca % 2) * 10;
    lcdParca = (lcdParca + 1) % 8;
    if (memcmp(&lcdTampon[r][c], &lcdHedef[r][c], 10) != 0) {
      char parca[11];
      memcpy(parca, &lcdHedef[r][c], 10); parca[10] = 0;
      lcd->setCursor(c, r);
      lcd->print(parca);
      memcpy(&lcdTampon[r][c], parca, 10);
      return;                                     // bu çağrıda bu kadar
    }
  }
#else
  (void)simdi;
#endif
}

void sifirPozuKalibrasyonu() {
  sensorleriGuncelle();
  for (uint8_t i = 0; i < 4; i++) hamSifir[i] = hamFiltre[i];
  kalibrasyonKaydet();
  aKayitli = false;
  Serial.print(F("# KALIBRASYON: Sifir pozu kaydedildi (EEPROM). ham_sifir ="));
  for (uint8_t i = 0; i < 4; i++) sayiYaz(hamSifir[i]);
  Serial.println();
  mesajGoster("SIFIR POZU", "KAYDEDILDI (EEPROM)");
}

void olcumSifirla() {
  aKayitli = false;
  Serial.println(F("# Olcum sifirlandi. KAYDET ile yeni A konumunu kaydedin."));
  mesajGoster("OLCUM SIFIRLANDI", "KAYDET: yeni A");
}

void kaydetA() {
  pozHesapla(pozA);
  aKayitli = true;
  pozSatiriYaz('A', pozA);
  Serial.println(F("# A kaydedildi. Kolu B konumuna goturup tekrar KAYDET'e basin."));
  mesajGoster("A KAYDEDILDI", "B'ye gotur, KAYDET");
}

void sonucYaz() {
  float dx = pozB.x - pozA.x;
  float dy = pozB.y - pozA.y;
  float dz = pozB.z - pozA.z;
  float d  = sqrt(dx * dx + dy * dy + dz * dz);
  float dt[4];
  for (uint8_t i = 0; i < 4; i++) dt[i] = pozB.t[i] - pozA.t[i];

  Serial.print('R');
  sayiYaz(dx); sayiYaz(dy); sayiYaz(dz); sayiYaz(d);
  for (uint8_t i = 0; i < 4; i++) sayiYaz(dt[i]);
  Serial.println();

  Serial.println(F("# ===== OLCUM SONUCU (A -> B) ====="));
  Serial.print(F("# dx   = ")); Serial.print(dx, 2); Serial.println(F(" mm"));
  Serial.print(F("# dy   = ")); Serial.print(dy, 2); Serial.println(F(" mm"));
  Serial.print(F("# dz   = ")); Serial.print(dz, 2); Serial.println(F(" mm"));
  Serial.print(F("# |AB| = ")); Serial.print(d, 2);  Serial.println(F(" mm"));
  Serial.print(F("# dTeta1 (taban)  = ")); Serial.print(dt[0], 2); Serial.println(F(" derece"));
  Serial.print(F("# dTeta2 (omuz)   = ")); Serial.print(dt[1], 2); Serial.println(F(" derece"));
  Serial.print(F("# dTeta3 (dirsek) = ")); Serial.print(dt[2], 2); Serial.println(F(" derece"));
  Serial.print(F("# dTeta4 (bilek)  = ")); Serial.print(dt[3], 2); Serial.println(F(" derece"));
  Serial.println(F("# Yeni olcum icin KAYDET'e basin (yeni A)."));

  // LCD: önce |AB| ve dx/dy/dz sayfası, ardından dθ sayfası, sonra canlı ekran
  sonAB = d; sonDx = dx; sonDy = dy; sonDz = dz;
  for (uint8_t i = 0; i < 4; i++) sonDt[i] = dt[i];
  sonucVar   = true;
  ekranMod   = EKRAN_SONUC;
  ekranBitis = millis() + LCD_SONUC_SAYFA_MS;
  lcdParca   = 0;
}

void kaydetB() {
  if (!aKayitli) {
    Serial.println(F("# UYARI: Once A kaydedilmeli ('a' veya KAYDET)."));
    mesajGoster("ONCE A KAYDEDIN", "KAYDET'e basin");
    return;
  }
  pozHesapla(pozB);
  pozSatiriYaz('B', pozB);
  sonucYaz();
  aKayitli = false;              // bir sonraki KAYDET yeni A olur
}

void hamYaz() {
  Serial.print(F("# HAM (ADC "));
  Serial.print(ADC_BIT);
  Serial.print(F(" bit)"));
  for (uint8_t i = 0; i < 4; i++) sayiYaz(hamFiltre[i]);
  Serial.println();
  Serial.print(F("# HAM_SIFIR"));
  for (uint8_t i = 0; i < 4; i++) sayiYaz(hamSifir[i]);
  Serial.println();
  Serial.print(F("# KAZANC (derece/adim)"));
  for (uint8_t i = 0; i < 4; i++) { Serial.print(','); Serial.print(KAZANC[i], 5); }
  Serial.println();
}

void yardimYaz() {
  Serial.println(F("# ---- 4 Eksenli Pasif Robot Kol - Varyant P (Potansiyometre) ----"));
  Serial.println(F("# Komutlar: r=ham degerler, z=sifir pozu kalibrasyonu,"));
  Serial.println(F("#           a=A kaydet, b=B kaydet, h=yardim"));
  Serial.println(F("# KAYDET (D2): 1. basis A, 2. basis B + sonuc, 3. basis yeni A"));
  Serial.println(F("# SIFIRLA (D3): kisa basis olcumu sifirlar, 3 s basili tutma = sifir pozu kalibrasyonu"));
  Serial.println(F("# Cikti: J/A/B,t1,t2,t3,t4,x,y,z  |  R,dx,dy,dz,dist,dt1,dt2,dt3,dt4"));
}

// Yazılımsal debounce; olay döndürür
uint8_t butonGuncelle(Buton &b, unsigned long simdi) {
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
  unsigned long simdi = millis();

  // KAYDET: basma anında işlem
  if (butonGuncelle(btnKaydet, simdi) == OLAY_BASILDI) {
    if (!aKayitli) kaydetA();
    else           kaydetB();
  }

  // SIFIRLA: kısa basış (bırakınca) / uzun basış (3 s dolunca)
  uint8_t olay = butonGuncelle(btnSifirla, simdi);
  if (olay == OLAY_BASILDI) {
    Serial.println(F("# SIFIRLA basildi (3 s basili tutarsaniz sifir pozu kalibrasyonu)."));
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
        Serial.print(F("# Bilinmeyen komut: "));
        Serial.println(c);
        break;
    }
  }
}

// ======================= SETUP / LOOP ===================================
void setup() {
  Serial.begin(115200);
#if defined(ARDUINO_UNOR4_MINIMA) || defined(ARDUINO_UNOR4_WIFI)
  analogReadResolution(14);
  unsigned long t0 = millis();
  while (!Serial && (millis() - t0) < 2000) { }   // USB seri için kısa bekleme
#endif
  pinMode(PIN_KAYDET, INPUT_PULLUP);
  pinMode(PIN_SIFIRLA, INPUT_PULLUP);

  yardimYaz();
  kalibrasyonYukle();
  lcdBaslat();
  sensorleriGuncelle();
  pozHesapla(anlik);
  sonOkuma = sonYayin = millis();
}

void loop() {
  unsigned long simdi = millis();

  if (simdi - sonOkuma >= OKUMA_PERIYOT_MS) {
    sonOkuma = simdi;
    sensorleriGuncelle();
  }

  butonlariIsle();
  komutlariIsle();

  if (millis() - sonYayin >= YAYIN_PERIYOT_MS) {
    sonYayin += YAYIN_PERIYOT_MS;
    if (millis() - sonYayin >= YAYIN_PERIYOT_MS) sonYayin = millis();  // geride kalırsa yakala
    pozHesapla(anlik);
    pozSatiriYaz('J', anlik);
  }

  lcdGuncelle(millis());
}
