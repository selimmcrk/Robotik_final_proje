// 4 Eksenli Pasif Robot Kol - SolidWorks API parca/montaj ureteci
// Derleme: build.ps1   Calistirma: RobotKolUretec.exe <cikti_klasoru> [parca|montaj|hepsi]
// Koordinatlar: SolidWorks'te Y yukari. Kol duzlemi = XY (On Duzlem), pitch eksenleri Z yonunde.
// Tum olculer mm cinsinden yazilir, API'ye metre olarak verilir.
using System;
using System.IO;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

public static class Olcu
{
    // --- Kinematik (docs/TASARIM_SPEC.md) ---
    public const double L1 = 200;   // masa -> omuz ekseni
    public const double L2 = 160;   // omuz -> dirsek
    public const double L3 = 140;   // dirsek -> bilek
    public const double L4 = 90;    // bilek -> uc

    // --- 608ZZ rulman ve mil ---
    public const double RulmanD = 22.2;   // yuva capi (22 + baski toleransi)
    public const double RulmanB = 7.0;    // rulman genisligi
    public const double MilDelik = 8.3;   // M8 civata deligi
    public const double DudakDelik = 14;  // rulman yuvasi dudak deligi (ic bilezik serbest)

    // --- Catal (fork) - dil (tongue) mafsal ---
    public const double Dil = 16;         // dil (tongue) genisligi
    public const double Bosluk = 0.5;     // dil - yanak arasi bosluk
    public const double Yanak = 10;       // yanak kalinligi
    public const double YanakR = 20;      // yanak disk yaricapi
    public const double GobekR = 16;      // dil gobek yaricapi
    public const double BossD = 11.5;     // dil cikintisi (ic bilezige basar)
    public const double GovdeH = 24;      // kol govde yuksekligi
    public const double BoyunderinlikYoke = 24; // eksen -> boyunduruk on yuzu
    public const double YanakBoy = 36;    // eksen -> yanak arka ucu
    public const double SensorVidaR = 16; // sensor braketi M3 vida yaricapi
    public const double M3Kilavuz = 2.6;  // M3 vidanin plastige acacagi delik

    public static double IcAralik { get { return Dil + 2 * Bosluk; } }            // 17
    public static double DisGenislik { get { return IcAralik + 2 * Yanak; } }     // 37
    public static double YanakIc { get { return IcAralik / 2; } }                 // 8.5
    public static double YanakDis { get { return IcAralik / 2 + Yanak; } }        // 18.5
    public static double DudakDis { get { return YanakDis - RulmanB; } }          // 11.5 (rulman ic yuzu)

    // --- Taban ---
    // R3: taban 8 mm yukseltildi (hazir kaplin + pot alt boslukta masaya degmesin diye); L1 degismez, kolon kisalir.
    public const double FlansR = 70, FlansH = 6;
    public const double GovdeR = 33;
    public const double BoslukR = 26, BoslukH = 60;   // alt sensor boslugu
    public const double AltRulmanY = 60;              // alt rulman alt yuzu
    public const double UstRulmanUstY = 96;           // ust rulman ust yuzu = taban ustu
    public const double FlansDelikR = 58, FlansDelikD = 4.5;

    // --- Taret / kolon ---
    public const double TaretAltY = 97.0, TaretUstY = 116.5, TaretR = 40;   // 96..97 arasi ayri taret pulu (12)
    public const double DurdurucuR = 29.5, DurdurucuD = 6, DurdurucuH = 6; // taban ustu yaw durdurucu pimi
    public const double YawSinir = 140;                // derece, +-
    public const double KolonX = 40;                  // kolon kesiti X boyu (Z boyu = DisGenislik)
    public const double SomunAF = 13.3, SomunH = 8.3, SomunY0 = 102;

    // --- Mil ve hazir kaplin (R3) ---
    // Her eksende M8 mil somundan disari uzar; hazir 6x8 kaplinin O8 tarafi bu dis ucunu, O6 tarafi pot milini sikar.
    public const double PulKal = 1.6;                 // M8 pul kalinligi
    public const double NylocH = 8;                   // M8 nyloc somun yuksekligi
    public const double KaplinBosluk = 0.5;           // somun ustu - kaplin alti
    // hazir esnek (helisel) kaplin D19xL25, delikler 6.35 x 8 (Motorobit; docs/piyasa/04_kaplin.md)
    public const double KaplinD = 19, KaplinL = 25, KaplinDelikPot = 6.35, KaplinDelikMil = 8;
    public const double KaplinVidaUc = 3.5;           // set vidasi ekseni - kaplin ucu (tipik 3-4, dogrulanmadi)
    public const double KaplinVidaM = 3;              // set vidasi M3, her yarida 2 adet (dogrulanmadi)
    public const double KaplinAlt = PulKal + NylocH + KaplinBosluk;   // yanak/rulman yuzunden kaplin alti 10.1
    public const double MilTasma = 11.3;              // kaplin altindan itibaren mil dis ucu boyu (M8x60 pitch, 75 mm saplama taban)
    public const double AraPulT = 3.5;                // dil ile rulman ic bilezigi arasi ayri ara pul
    // Pot: plaka alti = kaplin ustu + 1 bosluk + 3.5 (WH148 burcu 6.5, plakadan 3.5 tasar; M7 somunu bu bolgede)
    public const double PotBraketPlakaAlt = KaplinAlt + KaplinL + 1 + 3.5; // 39.6
    public const double PotTirnakR = 7.8, PotTirnakD = 3.2;          // datasheet: tirnak merkezden 7.8, panel deligi O3 (+0.2)
    // AS5600: baskili miknatis tutucu mil ucunu O8.2 delik + M3 set vidasiyla sikar
    public const double TutucuD = 18, TutucuDelikDer = 12, MiknatisCepH = 2.5;
    public const double MiknatisTutH = TutucuDelikDer + 1 + MiknatisCepH;               // 15.5
    public const double AsBraketPlakaAlt = KaplinAlt + MiknatisTutH + 1.8 + 1.5 + 1.6; // 30.5 (hava boslugu 1.8)
    public const double PlakaKal = 3;

    // --- Kablo tunelleri (R5): ic 9 x 9 kapali tunel (govde), yanakta 9 x 7. Jumper (Dupont 2.5x2.5x14)
    // ve zil teli icinden itilerek gecer; 90 derece donuslerde 9x10 kesit 14 mm konnektoru dondurur.
    public const double TunelW = 9, TunelYanakZ0 = 10, TunelYanakZ1 = 17;
}

public static class KutuOlcu
{
    // --- Elektronik kutusu ic hacim ve duvar (docs/KUTU_TASARIM.md R5) ---
    public const double IW = 170.0;        // ic genislik (sx)
    public const double ID = 115.0;        // ic derinlik (sy)
    public const double IH = 55.0;         // ic yukseklik (Y)
    public const double T = 2.5;           // duvar ve taban kalinligi
    public const double KapakT = 3.0;      // kapak plaka kalinligi

    // --- On kose kolonlari (2 adet, miknatis cepli) ---
    public const double KoseKolon = 8.0;           // on ic koselerde 8x8 kare kolon

    // --- R5: Arka kenar menteseleri (2 adet, A ve B, pim M3x30) ---
    public const double MentSy = 122.0;            // mentese ekseni plan sy
    public const double MentY = 54.0;              // mentese ekseni govde Y
    public const double MentD = 8.0;               // parmak silindir capi
    public const double MentPimD = 3.3;            // M3 pim deligi capi
    public const double MentWebSy0 = 117.5, MentWebSy1 = 122.0;        // arka duvara baglanan govde sy
    public const double MentGovdeWebY0 = 46.0, MentGovdeWebY1 = 54.0;  // govde parmak baglanti Y
    public const double MentKapakY = -1.0;                             // kapak koordinatinda eksen Y (54 - 55)
    public const double MentKapakWebY0 = -1.0, MentKapakWebY1 = 3.0;   // kapak parmak baglanti Y
    public const double MentAGov1X0 = 15.0, MentAGov1X1 = 23.0;
    public const double MentAKapX0 = 23.5, MentAKapX1 = 31.5;
    public const double MentAGov2X0 = 32.0, MentAGov2X1 = 40.0;
    public const double MentBGov1X0 = 130.0, MentBGov1X1 = 138.0;
    public const double MentBKapX0 = 138.5, MentBKapX1 = 146.5;
    public const double MentBGov2X0 = 147.0, MentBGov2X1 = 155.0;

    // --- R5: Miknatisli kilit (O6x2, 4 adet) ve parmak tutamagi ---
    public const double MiknatisCepD = 6.2;
    public const double MiknatisX1 = 4.0, MiknatisX2 = 166.0, MiknatisSy = 4.0;
    public const double MiknatisGovdeDerin = 2.2;  // govdede Y 52.8..55+1
    public const double MiknatisKapakDerin = 2.2;  // kapakta alt yuzden Y 0..2.2
    public const double TutamakX0 = 75.0, TutamakX1 = 95.0;
    public const double TutamakY0 = 50.0, TutamakY1 = 55.0;

    // --- Arduino Uno yerlesimi ve ayaklari ---
    public const double UnoX0 = 8.0, UnoY0 = 50.0; // Uno kart orijini (plan)
    public const double UnoAyakD = 6.0;            // ayak capi
    public const double UnoAyakH = 6.0;            // ayak yuksekligi (Y 0..6)
    public const double UnoKilavuzD = 2.5;         // M3 kilavuz deligi
    public const double UnoKilavuzDipY = 0.5;      // taban delinmesin diye alt sinir
    // Uno montaj delikleri kart koordinatinda (arduino.cc)
    public static readonly double[][] UnoDelikler = new double[][]
    {
        new double[] { 13.97, 2.54 },
        new double[] { 15.24, 50.80 },
        new double[] { 66.04, 7.62 },
        new double[] { 66.04, 35.56 }
    };

    // --- Sol duvar pencereleri (USB ve DC jack) ---
    public const double UsbSy0 = 85.0, UsbSy1 = 104.0;   // 19 mm genislik
    public const double UsbY0 = 7.0, UsbY1 = 25.5;       // 18.5 mm yukseklik
    public const double DcSy0 = 51.5, DcSy1 = 63.5;      // 12 mm genislik
    public const double DcY0 = 7.0, DcY1 = 20.0;         // 13 mm yukseklik

    // --- 2x18650 pil yatagi cercevesi ve kelepce yariklari ---
    // R4 inceleme: on-sol kose kolonu (sx 0..8) ile cakismasin diye pil alani sx 9..91
    public const double PilCercSolX0 = 7.0, PilCercSolX1 = 9.0;
    public const double PilCercSagX0 = 91.0, PilCercSagX1 = 93.0;
    public const double PilCercArkaY0 = 47.0, PilCercArkaY1 = 49.0;
    public const double PilCercH = 8.0;                  // cerceve duvar yuksekligi
    public const double PilYarikX1a = 35.0, PilYarikX1b = 38.0;
    public const double PilYarikX2a = 62.0, PilYarikX2b = 65.0;
    public const double PilYarikY1a = 2.0, PilYarikY1b = 6.0;
    public const double PilYarikY2a = 41.0, PilYarikY2b = 45.0;

    // --- Breadboard cebi (govde tabaninda, Uno varyanti) ---
    public const double BbCepX0 = 100.0, BbCepX1 = 147.6; // 47 + 0.6 pay
    public const double BbCepY0 = 62.0, BbCepY1 = 97.6;   // 35 + 0.6 pay
    public const double BbCepKal = 1.5;                   // cerceve et kalinligi
    public const double BbCepH = 1.5;                     // cerceve yuksekligi

    // --- On duvar KCD1 guc anahtari kesimi (19.2 x 13.2) ---
    // R6.1: guc anahtari kapak ustunde. IC125B-S = KCD11-101 tipi DIKDORTGEN mini rocker
    // (Robotistan urun gorselindeki teknik cizim): panel kesimi 13.8 x 9.2, flans 15 x 10.5,
    // govde 13.2 x 9 (tirnaklarla 14.5), toplam boy 19 (flans ustu 1.5 + govde 10.2 + bacaklar).
    // Baskida delik ~0.2 kuculdugu icin kesim 14.0 x 9.4. Uzun kenar sx yonunde.
    // Tirnaklar ince panelde tutar: kesim cevresinde kapak alttan 1.5 mm panel kalacak sekilde inceltilir.
    public const double AnahtarCx = 35.0, AnahtarSy = 75.0;   // kapak ustu, SIFIRLA butonunun arkasinda
    public const double AnahtarW = 14.0, AnahtarH = 9.4;       // panel kesimi (13.8 x 9.2 + baski payi)
    public const double AnahtarCepW = 22.0, AnahtarCepH = 16.0, AnahtarPanelT = 1.5;
    public const double AnahtarFlansW = 15.0, AnahtarFlansD = 10.5, AnahtarFlansH = 1.5;   // model: flans
    public const double AnahtarGovdeW = 13.2, AnahtarGovdeD = 9.0, AnahtarGovdeH = 17.5;   // model: govde + bacaklar

    // --- R5: Ic kablo kanallari (K1 sag, K2 arka), tarak cikislari ve kablo giris penceresi ---
    public const double KanalH = 9.0;              // kanal duvar yuksekligi (Y 0..9)
    public const double KanalDuvarT = 1.5;         // kanal duvar kalinligi
    public const double KanalK1SolX0 = 158.5, KanalK1SolX1 = 160.0;
    public const double KanalK1SolSy0 = 10.0, KanalK1SolSy1 = 105.5;
    public const double KanalK1SagX0 = 168.5, KanalK1SagX1 = 170.0;
    public const double KanalK1SagSy0 = 10.0, KanalK1SagSy1 = 115.0;
    public const double KanalK2OnSy0 = 104.0, KanalK2OnSy1 = 105.5;
    public const double KanalK2OnX0 = 78.0, KanalK2OnX1 = 160.0;
    public const double KanalK2ArkaSy0 = 113.5, KanalK2ArkaSy1 = 115.0;
    public const double KanalK2ArkaX0 = 78.0, KanalK2ArkaX1 = 170.0;
    public const double KanalK1Tarak1Sy0 = 30.0, KanalK1Tarak1Sy1 = 36.0;
    public const double KanalK1Tarak2Sy0 = 75.0, KanalK1Tarak2Sy1 = 81.0;
    public const double KanalK2Tarak1X0 = 100.0, KanalK2Tarak1X1 = 106.0;
    public const double KanalK2Tarak2X0 = 125.0, KanalK2Tarak2X1 = 131.0;
    public const double KabloPencSy0 = 92.0, KabloPencSy1 = 103.0; // sag duvar giris penceresi 11x8
    public const double KabloPencY0 = 1.0, KabloPencY1 = 9.0;

    // --- R5: Kanal kapaklari (16 sag, 17 arka) ---
    public const double KanalKapakT = 1.6;         // kapak plaka kalinligi (Y 0..1.6)
    public const double KanalDilH = 1.5;           // alt yon veren dil derinligi (Y -1.5..0)
    public const double KKapSagX0 = 158.7, KKapSagX1 = 169.8;
    public const double KKapSagSy0 = 10.0, KKapSagSy1 = 104.0;
    public const double KKapSagDilX0 = 160.2, KKapSagDilX1 = 168.3;
    public const double KKapSagDilSy0 = 10.2, KKapSagDilSy1 = 103.8;
    public const double KKapArkaX0 = 78.0, KKapArkaX1 = 169.8;
    public const double KKapArkaSy0 = 104.0, KKapArkaSy1 = 114.8;
    public const double KKapArkaDilX0 = 78.2, KKapArkaDilX1 = 168.3;
    public const double KKapArkaDilSy0 = 105.7, KKapArkaDilSy1 = 113.3;

    // --- Kapak LCD 2004 penceresi, ayaklari ve SIFIRLA butonu ---
    public const double LcdCx = 115.0, LcdCy = 57.5;     // LCD merkezi (plan)
    public const double LcdPencW = 82.0, LcdPencH = 32.0; // pencere (goruntu konumu dogrulanmadi)
    public const double LcdDelikAralikX = 93.0, LcdDelikAralikY = 55.0;
    public const double LcdAyakD = 6.0;
    public const double LcdAyakH = 9.5;                  // bezel yuksekligi (dogrulanmadi)
    public const double LcdKilavuzD = 2.1;               // M2.5 kilavuz deligi
    public const double LcdKilavuzDerin = 8.0;
    public const double SifirlaX = 35.0, SifirlaSy = 30.0, SifirlaD = 7.2; // PBS-110

    // --- 15_Nano_Plakasi ---
    public const double NanoPlakaX0 = 9.0, NanoPlakaX1 = 78.0;
    public const double NanoPlakaSy0 = 50.0, NanoPlakaSy1 = 113.0;
    public const double NanoPlakaT = 3.0;
    public const double NanoVidaD = 3.4;                 // M3 gecis deligi
    public const double NanoBbCepX0 = 10.0, NanoBbCepX1 = 57.6;
    public const double NanoBbCepSy0 = 76.7, NanoBbCepSy1 = 112.3;
    public const double NanoBbCepDerin = 1.5;

    // --- STD_Arduino_Uno ---
    public const double UnoW = 68.6, UnoD = 53.4, UnoT = 1.6, UnoDelikD = 3.2;
    public const double UnoUsbX0 = -6.2, UnoUsbX1 = 9.8; // USB tasmasi (dogrulanmadi)
    public const double UnoUsbSy0 = 38.0, UnoUsbSy1 = 50.0, UnoUsbH = 11.0;
    public const double UnoDcX0 = -1.8, UnoDcX1 = 11.7;
    public const double UnoDcSy0 = 3.3, UnoDcSy1 = 12.3, UnoDcH = 11.0;
    public const double UnoHdrH = 8.5;
    public const double UnoHdrUstX0 = 17.0, UnoHdrUstX1 = 66.0, UnoHdrUstSy0 = 50.9, UnoHdrUstSy1 = 53.4;
    public const double UnoHdrAltX0 = 27.0, UnoHdrAltX1 = 66.0, UnoHdrAltSy0 = 0.0, UnoHdrAltSy1 = 2.5;

    // --- STD_Arduino_Nano ---
    public const double NanoW = 43.2, NanoD = 18.0, NanoT = 1.6;
    public const double NanoUsbX0 = -1.5, NanoUsbX1 = 5.5; // USB-C klon olcusu (dogrulanmadi)
    public const double NanoUsbSy0 = 5.1, NanoUsbSy1 = 12.9, NanoUsbH = 4.0;
    public const double NanoPinL = 38.1, NanoPinH = 2.5;
    public const double NanoPinAltSy0 = 0.13, NanoPinAltSy1 = 2.63;
    public const double NanoPinUstSy0 = 15.37, NanoPinUstSy1 = 17.87;

    // --- STD_Pil_Yatagi_2x18650 (kaliba gore degisir, dogrulanmadi) ---
    public const double PilYatakL = 78.0, PilYatakW = 41.0, PilYatakH = 20.0;
    public const double PilTabanT = 2.0, PilDuvarT = 2.0;
    public const double PilHucreD = 18.3, PilHucreL = 65.0;
    public const double PilHucreSy1 = 10.5, PilHucreSy2 = 30.5, PilHucreY = 11.5;

    // --- STD_Breadboard_170 ---
    public const double BbW = 47.0, BbD = 35.0, BbH = 8.5;

    // --- STD_LCD2004_I2C ---
    public const double LcdKartW = 98.0, LcdKartD = 60.0, LcdKartT = 1.6, LcdDelikD = 3.0;
    public const double LcdBezelW = 97.0, LcdBezelD = 40.0, LcdBezelH = 9.5; // bezel olcusu (dogrulanmadi)
    public const double LcdI2cX0 = -41.0, LcdI2cX1 = 1.0;                    // I2C modul olcusu (dogrulanmadi)
    public const double LcdI2cSy0 = 10.0, LcdI2cSy1 = 29.0, LcdI2cH = 12.0;

    // --- Montaj yerlesimleri (plan sx, sy) ---
    public const double PilMontajX = 11.0, PilMontajSy = 3.0;
    public const double BbUnoMontajX = 100.3, BbUnoMontajSy = 62.3;
    public const double BbNanoMontajX = 10.3, BbNanoMontajSy = 77.0;
    public const double NanoMontajX = 11.9, NanoMontajSy = 85.5;
}

public class Parca
{
    public static SldWorks sw;
    public const double MM = 0.001;
    // Test ile dogrulandi: FeatureCut4'te Dir=true kesimi sketch normali (+) yonune yapar.
    public static bool CutDir = true, CutFlipSo = false;
    public ModelDoc2 doc;
    public PartDoc part;
    public SketchManager sm;
    public FeatureManager fm;
    public Feature On, Ust, Sag;   // Front, Top, Right planes
    public string ad;

    // Varsayilan sablon bos ya da yoksa (ör. yeni kurulan SOLIDWORKS 2027) sablon klasorlerinden birini bulur.
    // Birimler her belgede ayrica MMGS yapildigi icin sablonun birimi onemli degil.
    // Referans duzlem/eksen/orijin gorunumlerini kapat (gorseller temiz cıksin)
    public static void RefGizle(ModelDoc2 d)
    {
        try
        {
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
        }
        catch { }
    }

    public static string Sablon(bool parca)
    {
        string tpl = sw.GetUserPreferenceStringValue((int)(parca ? swUserPreferenceStringValue_e.swDefaultTemplatePart
                                                                 : swUserPreferenceStringValue_e.swDefaultTemplateAssembly));
        if (!string.IsNullOrEmpty(tpl) && File.Exists(tpl)) return tpl;
        string uz = parca ? "*.prtdot" : "*.asmdot";
        List<string> kok = new List<string>();
        foreach (string k in new string[] { @"C:\ProgramData\SOLIDWORKS", @"C:\Users\Public\Documents\SOLIDWORKS" })
            if (Directory.Exists(k)) kok.Add(k);
        foreach (string k in kok)
        {
            string[] bul = Directory.GetFiles(k, uz, SearchOption.AllDirectories);
            Array.Sort(bul);
            // once 'templates' altindaki genel sablon, sonra MBD/ornek sablonlar
            foreach (string b in bul) if (b.ToLower().Contains(@"\templates\") && !b.ToLower().Contains(@"\mbd\")) return b;
            foreach (string b in bul) if (b.ToLower().Contains(@"\samples\tutorial\advdrawings\")) return b;
            if (bul.Length > 0) return bul[bul.Length - 1];
        }
        return tpl;
    }
    public Parca(string ad)
    {
        this.ad = ad;
        string tpl = Sablon(true);
        doc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
        if (doc == null) throw new Exception("Yeni parca acilamadi: " + tpl);
        part = (PartDoc)doc;
        sm = doc.SketchManager;
        fm = doc.FeatureManager;
        doc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS);
        RefGizle(doc);
        sm.DisplayWhenAdded = false;
        List<Feature> planes = new List<Feature>();
        Feature f = (Feature)doc.FirstFeature();
        while (f != null && planes.Count < 3)
        {
            if (f.GetTypeName2() == "RefPlane") planes.Add(f);
            f = (Feature)f.GetNextFeature();
        }
        On = planes[0]; Ust = planes[1]; Sag = planes[2];
        On.Name = "DUZ_ON"; Ust.Name = "DUZ_UST"; Sag.Name = "DUZ_SAG";
    }

    public void Sk(Feature plane)
    {
        doc.ClearSelection2(true);
        if (!plane.Select2(false, 0)) throw new Exception(ad + ": duzlem secilemedi");
        sm.InsertSketch(true);
        sm.AddToDB = true;
    }

    public void Daire(double x, double y, double r) { sm.CreateCircleByRadius(x * MM, y * MM, 0, r * MM); }
    public void Dikdortgen(double x1, double y1, double x2, double y2) { sm.CreateCornerRectangle(x1 * MM, y1 * MM, 0, x2 * MM, y2 * MM, 0); }
    public void Cizgi(double x1, double y1, double x2, double y2) { sm.CreateLine(x1 * MM, y1 * MM, 0, x2 * MM, y2 * MM, 0); }
    public void AltiKose(double x, double y, double af)
    {
        // 6-gen: duzluklerden olcu af; koseler +-X yonunde
        double R = af / Math.Sqrt(3.0);
        for (int i = 0; i < 6; i++)
        {
            double a1 = Math.PI / 3 * i, a2 = Math.PI / 3 * (i + 1);
            Cizgi(x + R * Math.Cos(a1), y + R * Math.Sin(a1), x + R * Math.Cos(a2), y + R * Math.Sin(a2));
        }
    }

    // Aktif cizimi sketch duzlem normali boyunca [z0, z1] araligina extrude / cut eder.
    public Feature Ek(double z0, double z1, bool kes, string isim)
    {
        sm.AddToDB = false;
        bool mid = Math.Abs(z0 + z1) < 1e-9 && z1 > 0;
        int t1 = (int)swEndConditions_e.swEndCondBlind;
        int T0 = (int)swStartConditions_e.swStartSketchPlane;
        double so = 0; bool flipSo = false;
        double d = (z1 - z0) * MM;
        if (mid) t1 = (int)swEndConditions_e.swEndCondMidPlane;
        else if (Math.Abs(z0) > 1e-9)
        {
            T0 = (int)swStartConditions_e.swStartOffset;
            so = Math.Abs(z0) * MM; flipSo = z0 < 0;
        }
        Feature f;
        if (!kes)
            f = fm.FeatureExtrusion3(true, false, false, t1, 0, d, 0, false, false, false, false, 0, 0,
                false, false, false, false, true, true, true, T0, so, flipSo);
        else
            f = fm.FeatureCut4(true, false, CutDir && !mid, t1, 0, d, 0, false, false, false, false, 0, 0,
                false, false, false, false, false, true, true, true, true, false, T0, so, flipSo ^ CutFlipSo, false);
        if (f == null)
        {
            sm.InsertSketch(true);
            throw new Exception(ad + ": ozellik olusmadi -> " + isim);
        }
        if (isim != null) f.Name = isim;
        doc.ClearSelection2(true);
        return f;
    }

    public Feature Duzlem(Feature referans, double mesafe, string isim)
    {
        doc.ClearSelection2(true);
        referans.Select2(false, 0);
        Feature p = (Feature)fm.InsertRefPlane((int)swRefPlaneReferenceConstraints_e.swRefPlaneReferenceConstraint_Distance,
            Math.Abs(mesafe) * MM, 0, 0, 0, 0);
        if (p == null) throw new Exception(ad + ": referans duzlem olusmadi " + isim);
        if (mesafe < 0)
        {
            // ters yone cevir
            RefPlaneFeatureData d = (RefPlaneFeatureData)p.GetDefinition();
            d.AccessSelections(doc, null);
            d.ReversedReferenceDirection[0] = true;
            p.ModifyDefinition(d, doc, null);
        }
        p.Name = isim;
        doc.ClearSelection2(true);
        return p;
    }

    public void Eksen(Feature d1, Feature d2, string isim)
    {
        doc.ClearSelection2(true);
        d1.Select2(false, 0);
        d2.Select2(true, 0);
        if (!doc.InsertAxis2(true)) throw new Exception(ad + ": eksen olusmadi " + isim);
        Feature ax = (Feature)doc.FeatureByPositionReverse(0);
        ax.Name = isim;
        doc.ClearSelection2(true);
    }

    public double[] Kutu()
    {
        doc.ForceRebuild3(false);
        object[] bodies = (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, true);
        double[] k = new double[] { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 };
        if (bodies == null) return null;
        foreach (object o in bodies)
        {
            double[] b = (double[])((Body2)o).GetBodyBox();
            for (int i = 0; i < 3; i++) { k[i] = Math.Min(k[i], b[i] / MM); k[i + 3] = Math.Max(k[i + 3], b[i + 3] / MM); }
        }
        return k;
    }

    public int GovdeSayisi()
    {
        object[] bodies = (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, true);
        return bodies == null ? 0 : bodies.Length;
    }

    // R7 baski renkleri (PLA+): sabit govde ve kutu siyah, hareketli kollar ve kutu kapagi kirmizi.
    // Hazir parcalar: metal olanlar gri, elektronik kartlar koyu yesil/mavi.
    public static double[] RenkSiyah = { 0.10, 0.10, 0.11 }, RenkKirmizi = { 0.78, 0.06, 0.08 };
    static double[] RenkBul(string ad)
    {
        if (ad.StartsWith("02_") || ad.StartsWith("03_") || ad.StartsWith("04_") || ad.StartsWith("05_") || ad.StartsWith("14_")) return RenkKirmizi;
        if (char.IsDigit(ad[0])) return RenkSiyah;                                   // diger tum baski parcalari
        if (ad.Contains("Arduino")) return new double[] { 0.05, 0.40, 0.45 };
        if (ad.Contains("LCD")) return new double[] { 0.10, 0.35, 0.15 };
        if (ad.Contains("Breadboard")) return new double[] { 0.85, 0.85, 0.85 };
        if (ad.Contains("Pot") || ad.Contains("AS5600") || ad.Contains("Pil") || ad.Contains("Anahtar")) return new double[] { 0.20, 0.20, 0.25 };
        return new double[] { 0.70, 0.70, 0.72 };                                    // metal: kaplin, civata, somun, rulman, pim
    }

    public void Kaydet(string klasor, string stlKlasor)
    {
        try { part.SetMaterialPropertyName2("", "SOLIDWORKS Materials", "PLA"); } catch { }
        try
        {
            double[] c = RenkBul(ad);
            double[] mp = (double[])doc.MaterialPropertyValues;
            if (mp == null || mp.Length < 9) mp = new double[] { 0, 0, 0, 1, 1, 0.3, 0.3, 0, 0 };
            mp[0] = c[0]; mp[1] = c[1]; mp[2] = c[2];
            doc.MaterialPropertyValues = mp;
            // SW 2027: malzeme (PLA) gorunusu parca rengini bastirir; rengi gorunus katmanina da yaz
            doc.Extension.SetMaterialPropertyValues(mp, (int)swInConfigurationOpts_e.swAllConfiguration, null);
            object[] gv = (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, false);
            if (gv != null) foreach (object o in gv) ((Body2)o).MaterialPropertyValues2 = mp;
        }
        catch (Exception ex) { Console.WriteLine("  ! renk atanamadi: " + ad + " " + ex.Message); }
        doc.ForceRebuild3(false);
        doc.ShowNamedView2("*Isometric", 7);
        doc.ViewZoomtofit2();
        int e = 0, w = 0;
        string yol = Path.Combine(klasor, ad + ".SLDPRT");
        if (File.Exists(yol)) File.Delete(yol);
        bool ok = doc.Extension.SaveAs(yol, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, ref e, ref w);
        if (!ok) throw new Exception(ad + ": kaydedilemedi err=" + e);
        if (stlKlasor != null)
        {
            string stp = Path.Combine(stlKlasor, "..", "step", ad + ".STEP");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(stp)));
            doc.Extension.SaveAs(Path.GetFullPath(stp), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, ref e, ref w);
            string stl = Path.Combine(stlKlasor, ad + ".STL");
            if (File.Exists(stl)) File.Delete(stl);
            ok = doc.Extension.SaveAs(stl, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, ref e, ref w);
            if (!ok) Console.WriteLine("  ! STL kaydedilemedi: " + ad + " err=" + e);
            // STL sonrasi belge STL'ye donmesin diye tekrar SLDPRT olarak kaydet
            doc.Extension.SaveAs(yol, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, ref e, ref w);
        }
        double[] k = Kutu();
        double hacim = 0;
        try
        {
            MassProperty mp = (MassProperty)doc.Extension.CreateMassProperty();
            hacim = mp.Volume * 1e6; // cm3
        }
        catch { }
        Console.WriteLine(string.Format("  {0,-26} govde={1} kutu X[{2:0.0},{3:0.0}] Y[{4:0.0},{5:0.0}] Z[{6:0.0},{7:0.0}] hacim={8:0.0} cm3",
            ad, GovdeSayisi(), k[0], k[3], k[1], k[4], k[2], k[5], hacim));
    }
}

public class Uretec
{
    static SldWorks sw;
    static string OUT, PRT, STL, ASM;

    public static int Main(string[] args)
    {
        OUT = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
        string mod = args.Length > 1 ? args[1] : "hepsi";
        PRT = Path.Combine(OUT, "parcalar"); STL = Path.Combine(OUT, "stl"); ASM = Path.Combine(OUT, "montaj");
        Directory.CreateDirectory(PRT); Directory.CreateDirectory(STL); Directory.CreateDirectory(ASM);

        Console.WriteLine("SolidWorks'e baglaniliyor...");
        sw = (SldWorks)Activator.CreateInstance(Type.GetTypeFromProgID("SldWorks.Application"));
        sw.Visible = true;
        sw.CommandInProgress = true;
        Parca.sw = sw;
        Console.WriteLine("SolidWorks surum: " + sw.RevisionNumber());
        sw.SetUserPreferenceIntegerValue((int)swUserPreferenceIntegerValue_e.swExportStlUnits, (int)swLengthUnit_e.swMM);
        sw.SetUserPreferenceIntegerValue((int)swUserPreferenceIntegerValue_e.swSTLQuality, (int)swSTLQuality_e.swSTLQuality_Fine);
        sw.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swSTLDontTranslateToPositive, true);
        sw.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swInputDimValOnCreate, false);

        try
        {
            if (mod == "liste" || mod == "testkapat")
            {
                object[] docs = (object[])sw.GetDocuments();
                if (docs != null) foreach (object o in docs)
                {
                    ModelDoc2 md = (ModelDoc2)o;
                    string pth = md.GetPathName();
                    Console.WriteLine("  acik: '" + md.GetTitle() + "' yol='" + pth + "' tip=" + md.GetType());
                    if (mod == "testkapat" && string.IsNullOrEmpty(pth) && md.GetType() == 1)
                    {
                        Feature f = (Feature)md.FirstFeature(); bool bizim = false;
                        while (f != null) { if (f.Name == "DUZ_ON") bizim = true; f = (Feature)f.GetNextFeature(); }
                        if (bizim) { sw.CloseDoc(md.GetTitle()); Console.WriteLine("    -> test belgesi kapatildi"); }
                    }
                }
                return 0;
            }
            if (mod == "test")
            {
                Parca t = new Parca("TEST");
                t.Sk(t.Ust); t.Daire(0, 0, 20); t.Ek(0, 10, false, "e1");
                double[] k = t.Kutu(); Console.WriteLine("ext 0..10 Y: " + k[1] + " .. " + k[4]);
                t.Sk(t.Ust); t.Daire(0, 0, 30); t.Ek(20, 30, false, "e2");
                k = t.Kutu(); Console.WriteLine("ext 20..30 Y: " + k[1] + " .. " + k[4]);
                t.Sk(t.Ust); t.Daire(0, 0, 25); t.Ek(-15, -5, false, "e3");
                k = t.Kutu(); Console.WriteLine("ext -15..-5 Y: " + k[1] + " .. " + k[4]);
                t.Sk(t.Ust); t.Dikdortgen(10, 2, 25, 6); t.Ek(-40, 40, false, "e4");
                k = t.Kutu(); Console.WriteLine("rect x10..25 y2..6 on Top -> X " + k[0] + ".." + k[3] + " Z " + k[2] + ".." + k[5]);
                Parca.CutDir = true;
                Func<double> V = () => { t.doc.ForceRebuild3(false); MassProperty m = (MassProperty)t.doc.Extension.CreateMassProperty(); return m.Volume * 1e9; };
                double v0 = V();
                try { t.Sk(t.Ust); t.Daire(0, 0, 5); t.Ek(0, 5, true, "c1"); double v1 = V(); Console.WriteLine("cut 0..5 dV=" + (v0 - v1) + " (beklenen " + (Math.PI * 25 * 5) + ")"); v0 = v1; } catch (Exception ex) { Console.WriteLine(ex.Message); }
                try { t.Sk(t.Ust); t.Daire(0, 0, 5); t.Ek(22, 28, true, "c2"); double v1 = V(); Console.WriteLine("cut 22..28 dV=" + (v0 - v1) + " (beklenen " + (Math.PI * 25 * 6) + ")"); v0 = v1; } catch (Exception ex) { Console.WriteLine(ex.Message); }
                try { t.Sk(t.Ust); t.Daire(0, 0, 5); t.Ek(-12, -8, true, "c3"); double v1 = V(); Console.WriteLine("cut -12..-8 dV=" + (v0 - v1) + " (beklenen " + (Math.PI * 25 * 4) + ")"); v0 = v1; } catch (Exception ex) { Console.WriteLine(ex.Message); }
                try { t.Sk(t.Ust); t.Daire(12, 0, 2); t.Ek(-20, 40, true, "c4"); double v1 = V(); Console.WriteLine("cut mid dV=" + (v0 - v1)); v0 = v1; } catch (Exception ex) { Console.WriteLine(ex.Message); }
                Parca t2 = new Parca("TEST2");
                t2.Sk(t2.Ust); t2.Dikdortgen(10, 2, 25, 6); t2.Ek(0, 3, false, "r");
                k = t2.Kutu(); Console.WriteLine("Top sketch (x10..25, y2..6) -> model X " + k[0] + ".." + k[3] + " Z " + k[2] + ".." + k[5]);
                Parca t3 = new Parca("TEST3");
                t3.Sk(t3.Sag); t3.Dikdortgen(10, 2, 25, 6); t3.Ek(0, 3, false, "r");
                k = t3.Kutu(); Console.WriteLine("Right sketch (x10..25, y2..6) -> model Y " + k[1] + ".." + k[4] + " Z " + k[2] + ".." + k[5] + " X " + k[0] + ".." + k[3]);
                return 0;
            }
            // Bu uretecin daha once actigi belgeleri kapat (cikti klasorundekiler); kullanicinin diger belgelerine dokunma
            object[] acik = (object[])sw.GetDocuments();
            if (acik != null)
            {
                List<string> kapat = new List<string>();
                foreach (object o in acik)
                {
                    ModelDoc2 md = (ModelDoc2)o;
                    string pth = md.GetPathName();
                    if (!string.IsNullOrEmpty(pth) && pth.StartsWith(OUT, StringComparison.OrdinalIgnoreCase)) kapat.Add(md.GetTitle());
                }
                // once montajlar, sonra parcalar
                foreach (string t in kapat) if (t.ToUpper().Contains(".SLDASM") || t.Contains("Montaj")) sw.CloseDoc(t);
                foreach (string t in kapat) sw.CloseDoc(t);
            }
            if (mod == "sinir") { SinirTesti(); return 0; }
            if (mod == "kutu")
            {
                KutuGovde(); KutuKapak(); NanoPlakasi();
                KanalKapagiSag(); KanalKapagiArka();
                UnoModel(); NanoModel(); PilYatagiModel(); BreadboardModel(); LcdModel(); AnahtarModel();
                KutuMontaj(true); KutuMontaj(false);
                sw.CommandInProgress = false;
                Console.WriteLine("TAMAM");
                return 0;
            }
            if (mod == "mentese")
            {
                MenteseTesti();
                sw.CommandInProgress = false;
                Console.WriteLine("TAMAM");
                return 0;
            }
            if (mod == "parca" || mod == "hepsi")
            {
                Taban(); Kolon();
                Kol("03_Kol1_Omuz_Dirsek", Olcu.L2);
                Kol("04_Kol2_Dirsek_Bilek", Olcu.L3);
                UcEfektor();
                MilBurcu(); PotBraket(); MiknatisTutucu(); AsBraket();
                Rulman608(); CivataM8("M8x60", 60); SaplamaM8(); SomunM8(); KaplinModel();
                PotModel(); AsModulModel();
                Pul("11_Ara_Pul", Olcu.AraPulT); Pul("12_Taret_Pulu", Olcu.TaretAltY - Olcu.UstRulmanUstY); UcPimi();
            }
            if (mod == "montaj" || mod == "hepsi") { Montaj(true); Montaj(false); }
        }
        catch (Exception ex)
        {
            Console.WriteLine("HATA: " + ex.Message);
            Console.WriteLine(ex.StackTrace);
            sw.CommandInProgress = false;
            return 1;
        }
        sw.CommandInProgress = false;
        Console.WriteLine("TAMAM");
        return 0;
    }

    static void Kapat(Parca p) { sw.CloseDoc(p.doc.GetTitle()); }

    // ---------------- 01 TABAN ----------------
    static void Taban()
    {
        Parca p = new Parca("01_Taban");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.FlansR); p.Ek(0, Olcu.FlansH, false, "Flans");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.GovdeR); p.Ek(0, Olcu.UstRulmanUstY, false, "Govde");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.BoslukR); p.Ek(0, Olcu.BoslukH, true, "Sensor_Boslugu");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.RulmanD / 2); p.Ek(Olcu.AltRulmanY, Olcu.AltRulmanY + Olcu.RulmanB, true, "Alt_Rulman_Yuvasi");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.DudakDelik / 2); p.Ek(Olcu.AltRulmanY, Olcu.UstRulmanUstY, true, "Mil_Gecis");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.RulmanD / 2); p.Ek(Olcu.UstRulmanUstY - Olcu.RulmanB, Olcu.UstRulmanUstY, true, "Ust_Rulman_Yuvasi");
        p.Sk(p.Ust); p.Daire(Olcu.SensorVidaR, 0, Olcu.M3Kilavuz / 2); p.Daire(-Olcu.SensorVidaR, 0, Olcu.M3Kilavuz / 2);
        p.Ek(Olcu.BoslukH - 1, Olcu.BoslukH + 9, true, "Sensor_Braket_Vidalari");
        double a = Olcu.FlansDelikR / Math.Sqrt(2);
        p.Sk(p.Ust);
        p.Daire(a, a, Olcu.FlansDelikD / 2); p.Daire(-a, a, Olcu.FlansDelikD / 2);
        p.Daire(a, -a, Olcu.FlansDelikD / 2); p.Daire(-a, -a, Olcu.FlansDelikD / 2);
        p.Ek(-1, Olcu.FlansH + 1, true, "Masa_Baglanti_Delikleri");
        p.Sk(p.Ust); p.Dikdortgen(-Olcu.FlansR - 2, -7, -Olcu.BoslukR + 2, 7); p.Ek(-1, 20, true, "Kablo_Cikisi");
        // R3: arka (-X) dis yuzde dusey kablo kanali: taretten inen kablolari kablo cikisina indirir (bosluga 2.5 mm duvar)
        // R5: taretten inen kablolar arka (-X) duvardaki porttan alt bosluga girer, kablo cikisindan cikar
        Tunel(p, p.Sag, -Olcu.TunelW / 2, Olcu.BoslukH - 16, Olcu.TunelW / 2, Olcu.BoslukH - 4, -Olcu.GovdeR - 1, -Olcu.BoslukR + 1, "Kablo_Giris_Portu");
        // yaw mekanik durdurucusu: taban ustunde pim, taret altinda yay kanali (+-YawSinir)
        p.Sk(p.Ust); p.Daire(Olcu.DurdurucuR, 0, Olcu.DurdurucuD / 2);
        p.Ek(Olcu.UstRulmanUstY - 0.5, Olcu.UstRulmanUstY + Olcu.DurdurucuH, false, "Yaw_Durdurucu_Pim");
        // eksenler / referanslar (montaj icin)
        p.Eksen(p.On, p.Sag, "AX_TABAN");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 02 GOVDE / KOLON (taret + kolon + omuz catali) ----------------
    static void Kolon()
    {
        Parca p = new Parca("02_Govde_Kolon");
        double yA = Olcu.L1;                                  // omuz ekseni
        double yYoke = yA - Olcu.BoyunderinlikYoke;           // 176
        double yYanak = yA - Olcu.YanakBoy;                   // 164
        double hz = Olcu.DisGenislik / 2;                     // 18.5
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.TaretR); p.Ek(Olcu.TaretAltY, Olcu.TaretUstY, false, "Taret");
        p.Sk(p.Ust); p.Dikdortgen(-Olcu.KolonX / 2, -hz, Olcu.KolonX / 2, hz); p.Ek(Olcu.TaretUstY - 1, yYoke, false, "Kolon");
        Catal(p, 0, yA, true, yYanak);
        // M8x60 civata deligi ve yandan somun yuvasi
        p.Sk(p.Ust); p.Daire(0, 0, 8.5 / 2); p.Ek(Olcu.UstRulmanUstY - 1, Olcu.TaretUstY + 8, true, "Civata_Deligi");
        p.Sk(p.On); p.Dikdortgen(-Olcu.TaretR - 2, Olcu.SomunY0, Olcu.SomunAF / Math.Sqrt(3) + 0.2, Olcu.SomunY0 + Olcu.SomunH);
        p.Ek(-Olcu.SomunAF / 2, Olcu.SomunAF / 2, true, "Somun_Yuvasi_Yandan");
        // yaw durdurucu yay kanali: taban pimi (onde, +X) bu kanalda +-YawSinir kadar gezer
        {
            double ri = Olcu.DurdurucuR - Olcu.DurdurucuD / 2 - 0.5, ro = Olcu.DurdurucuR + Olcu.DurdurucuD / 2 + 0.5;
            double yarim = Olcu.YawSinir + Math.Asin(Olcu.DurdurucuD / 2 / Olcu.DurdurucuR) * 180 / Math.PI;
            double a = yarim * Math.PI / 180, M = Parca.MM;
            p.Sk(p.Ust);
            p.sm.CreateArc(0, 0, 0, ro * Math.Cos(-a) * M, ro * Math.Sin(-a) * M, 0, ro * Math.Cos(a) * M, ro * Math.Sin(a) * M, 0, 1);
            p.Cizgi(ro * Math.Cos(a), ro * Math.Sin(a), ri * Math.Cos(a), ri * Math.Sin(a));
            p.sm.CreateArc(0, 0, 0, ri * Math.Cos(a) * M, ri * Math.Sin(a) * M, 0, ri * Math.Cos(-a) * M, ri * Math.Sin(-a) * M, 0, -1);
            p.Cizgi(ri * Math.Cos(-a), ri * Math.Sin(-a), ro * Math.Cos(-a), ro * Math.Sin(-a));
            p.Ek(Olcu.TaretAltY - 1, Olcu.UstRulmanUstY + Olcu.DurdurucuH + 1.0, true, "Yaw_Durdurucu_Kanali");
        }
        // R3 kablo kanallari: +Z yuzunde (omuz sensoru tarafi) dusey kanal, taret ustunde radyal kanal
        // R5 kapali kablo tunelleri: omuz potu girisi (+Z yuzu) -> kolon icinde dusey tunel -> taret icinde radyal tunel -> taret yan yuzu
        double tw = Olcu.TunelW / 2, ty0 = Olcu.TaretUstY - 10.5, ty1 = Olcu.TaretUstY - 3.5;   // taret tuneli Y 106..113
        Tunel(p, p.On, -tw, ty0, tw, yA - 13, Olcu.TunelYanakZ0, Olcu.TunelYanakZ1, "Kablo_Tuneli_Kolon");
        Tunel(p, p.On, -tw, yA - 22, tw, yA - 13, Olcu.TunelYanakZ1 - 1, hz + 1, "Kablo_Portu_Omuz");
        Tunel(p, p.Ust, -tw, -Olcu.TaretR - 1, tw, -Olcu.TunelYanakZ0, ty0, ty1, "Kablo_Tuneli_Taret");
        p.Eksen(p.On, p.Sag, "AX_TABAN");
        Feature dOmuz = p.Duzlem(p.Ust, yA, "DUZ_OMUZ");
        p.Eksen(dOmuz, p.Sag, "AX_ON");
        p.Kaydet(PRT, STL);
    }

    // Catal: yanaklar + rulman yuvalari + sensor vida delikleri. dikey=true ise kolon ustunde (eksen (cx,cy), yanaklar asagi uzanir)
    static void Catal(Parca p, double cx, double cy, bool dikey, double geriUc)
    {
        double zi = Olcu.YanakIc, zo = Olcu.YanakDis;
        for (int s = 0; s < 2; s++)
        {
            double a0 = s == 0 ? zi : -zo, a1 = s == 0 ? zo : -zi;
            p.Sk(p.On);
            if (dikey) p.Dikdortgen(cx - Olcu.YanakR, geriUc, cx + Olcu.YanakR, cy);
            else p.Dikdortgen(geriUc, cy - Olcu.YanakR, cx, cy + Olcu.YanakR);
            p.Ek(a0, a1, false, "Yanak_Govde_" + s);
            p.Sk(p.On); p.Daire(cx, cy, Olcu.YanakR); p.Ek(a0, a1, false, "Yanak_Disk_" + s);
        }
        if (!dikey)
        {
            // boyunduruk (iki yanagi birlestiren blok)
            p.Sk(p.On); p.Dikdortgen(geriUc, cy - Olcu.YanakR, cx - Olcu.BoyunderinlikYoke, cy + Olcu.YanakR);
            p.Ek(-zi - 0.01, zi + 0.01, false, "Boyunduruk");
        }
        p.Sk(p.On); p.Daire(cx, cy, Olcu.DudakDelik / 2); p.Ek(-30, 30, true, "Dudak_Deligi");
        p.Sk(p.On); p.Daire(cx, cy, Olcu.RulmanD / 2); p.Ek(Olcu.DudakDis, zo + 1, true, "Rulman_Yuvasi_A");
        p.Sk(p.On); p.Daire(cx, cy, Olcu.RulmanD / 2); p.Ek(-zo - 1, -Olcu.DudakDis, true, "Rulman_Yuvasi_B");
        // sensor braketi M3 delikleri: eksenden +-16, kol dogrultusuna dik
        double dx = dikey ? Olcu.SensorVidaR : 0, dy = dikey ? 0 : Olcu.SensorVidaR;
        p.Sk(p.On); p.Daire(cx + dx, cy + dy, Olcu.M3Kilavuz / 2); p.Daire(cx - dx, cy - dy, Olcu.M3Kilavuz / 2);
        p.Ek(zo - 9, zo + 1, true, "Sensor_Vidalari_A");
        p.Sk(p.On); p.Daire(cx + dx, cy + dy, Olcu.M3Kilavuz / 2); p.Daire(cx - dx, cy - dy, Olcu.M3Kilavuz / 2);
        p.Ek(-zo - 1, -zo + 9, true, "Sensor_Vidalari_B");
    }

    // Dil (tongue) gobegi orijinde
    static void Dil(Parca p)
    {
        double h = Olcu.Dil / 2;
        p.Sk(p.On); p.Daire(0, 0, Olcu.GobekR); p.Ek(-h, h, false, "Dil_Gobek");
        // Rulman ic bilezigine basan cikintilar ayri parca (11_Ara_Pul): boylece dil catala takilabilir
        // ve kollar yan yatirilarak desteksiz basilabilir.
    }

    // ---------------- 03/04 KOL ----------------
    static void Kol(string ad, double L)
    {
        Parca p = new Parca(ad);
        double h = Olcu.Dil / 2, g = Olcu.GovdeH / 2;
        Dil(p);
        p.Sk(p.On); p.Dikdortgen(0, -g, L - Olcu.BoyunderinlikYoke + 1, g); p.Ek(-h, h, false, "Kol_Govde");
        Catal(p, L, 0, false, L - Olcu.YanakBoy);
        p.Sk(p.On); p.Daire(0, 0, Olcu.MilDelik / 2); p.Ek(-30, 30, true, "Mil_Deligi");
        // R3 kablo kanallari (+Z, sensor tarafi): yanak dis yuzu -> gecis cebi -> govde yan yuzu.
        // Arka uc x=24: ust uzvun catal diski (R20) disinda kalir, kablo buradan servis halkasiyla ust uzva gecer.
        double zo = Olcu.YanakDis;
        // R5: kapali tuneller. Pot portu (yanak dis yuzu) -> yanak tuneli -> gecis bacasi -> govde tuneli -> govde yan portu
        double tw = Olcu.TunelW / 2, z0 = Olcu.TunelYanakZ0, z1 = Olcu.TunelYanakZ1;
        Tunel(p, p.On, L - 22, -tw, L - 13.5, tw, z1 - 1, zo + 1, "Kablo_Portu_Pot");
        Tunel(p, p.On, L - 35, -tw, L - 13.5, tw, z0, z1, "Kablo_Tuneli_Yanak");
        Tunel(p, p.On, L - 35, -tw, L - 25, tw, -tw, z1, "Kablo_Gecis_Bacasi");
        Tunel(p, p.On, 24, -tw, L - 25, tw, -tw, tw, "Kablo_Tuneli_Govde");
        Tunel(p, p.On, 24, -tw, 34, tw, tw - 0.5, h + 1, "Kablo_Portu_Govde");
        p.Eksen(p.Ust, p.Sag, "AX_ARKA");
        Feature dOn = p.Duzlem(p.Sag, L, "DUZ_ON_EKSEN");
        p.Eksen(dOn, p.Ust, "AX_ON");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 05 UC EFEKTOR ----------------
    static void UcEfektor()
    {
        Parca p = new Parca("05_Uc_Efektor");
        double L = Olcu.L4, h = Olcu.Dil / 2, g = Olcu.GovdeH / 2;
        double koniBas = L - 25, koniR = 8;
        double pimR = 3.1 / 2, kesik = L - 25 * (pimR + 1.5) / koniR;   // pim cevresinde 1.5 mm duvarla kesik koni (~80.3)
        Dil(p);
        p.Sk(p.On); p.Dikdortgen(0, -g, koniBas, g); p.Ek(-h, h, false, "Uc_Govde");
        // kesik koni: profil X ekseni etrafinda dondurulur. Olcum ucu = O3 celik pimin ucu, X = L4
        p.Sk(p.On);
        p.Cizgi(koniBas - 0.5, 0, koniBas - 0.5, koniR);
        p.Cizgi(koniBas - 0.5, koniR, kesik, pimR + 1.5);
        p.Cizgi(kesik, pimR + 1.5, kesik, 0);
        p.Cizgi(kesik, 0, koniBas - 0.5, 0);
        p.sm.CreateCenterLine((koniBas - 10) * Parca.MM, 0, 0, (L + 5) * Parca.MM, 0, 0);
        p.sm.AddToDB = false;
        Feature rev = p.fm.FeatureRevolve2(true, true, false, false, false, false, 0, 0, 2 * Math.PI, 0,
            false, false, 0, 0, 0, 0, 0, true, true, true);
        if (rev == null) { p.sm.InsertSketch(true); throw new Exception("Koni dondurulemedi"); }
        rev.Name = "Uc_Koni";
        p.doc.ClearSelection2(true);
        p.Sk(p.On); p.Daire(0, 0, Olcu.MilDelik / 2); p.Ek(-30, 30, true, "Mil_Deligi");
        // uc pimi / kalem ici deligi (X ekseni boyunca)
        p.Sk(p.Sag); p.Daire(0, 0, pimR); p.Ek(L - 32, kesik + 1, true, "Uc_Pim_Deligi");
        // KAYDET butonu: ustte 7.2 delik, alttan 12 mm cep
        p.Sk(p.Ust); p.Daire(40, 0, 7.2 / 2); p.Ek(-g - 1, g + 1, true, "Buton_Deligi");
        p.Sk(p.Ust); p.Daire(40, 0, 6.0); p.Ek(-g - 1, g - 2.5, true, "Buton_Cebi");   // panel 2.5 mm (PBS-110 maks. 3.0)
        // R3: buton kablosu kanali (+Z yan yuz, buton cebine baglanir)
        // R5: buton kablosu tuneli (buton cebinden govde yan portuna)
        Tunel(p, p.On, 24, -Olcu.TunelW / 2, 40, Olcu.TunelW / 2, -Olcu.TunelW / 2, Olcu.TunelW / 2, "Kablo_Tuneli");
        Tunel(p, p.On, 24, -Olcu.TunelW / 2, 32, Olcu.TunelW / 2, Olcu.TunelW / 2 - 0.5, h + 1, "Kablo_Portu");
        p.Eksen(p.Ust, p.Sag, "AX_ARKA");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 06 MIL BURCU (taban rulmanlari arasi) ----------------
    static void MilBurcu()
    {
        Parca p = new Parca("06_Mil_Burcu");
        double boy = (Olcu.UstRulmanUstY - Olcu.RulmanB) - (Olcu.AltRulmanY + Olcu.RulmanB); // 22
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.BossD / 2); p.Ek(0, boy, false, "Burc");
        p.Sk(p.Ust); p.Daire(0, 0, 8.4 / 2); p.Ek(-1, boy + 1, true, "Burc_Deligi");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 11 ARA PUL (dil <-> rulman ic bilezigi, pitch mafsali basina 2) ----------------
    static void Pul(string ad, double kal)
    {
        Parca p = new Parca(ad);
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.BossD / 2); p.Ek(0, kal, false, "Pul");
        p.Sk(p.Ust); p.Daire(0, 0, 8.4 / 2); p.Ek(-1, kal + 1, true, "Pul_Deligi");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    static void UcPimi()
    {
        // O3 x 30 celik pim (gumus celik / matkap ucu sapi); ucu X = L4'te olacak sekilde yapistirilir
        Parca p = new Parca("STD_Uc_Pimi_D3x30");
        p.Sk(p.Ust); p.Daire(0, 0, 1.5); p.Ek(0, 30, false, "Pim");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // ---------------- HAZIR KAPLIN (R3: satin alinir, baski degil) ----------------
    // Yerel Y=0 mil (O8) tarafi, Y=L pot (O6.35) tarafi. Helisel kesim gorsel olarak modellenmedi.
    static void KaplinModel()
    {
        Parca p = new Parca("STD_Kaplin_D19L25_6x8");
        double L = Olcu.KaplinL, u = Olcu.KaplinVidaUc, rv = Olcu.KaplinVidaM / 2;
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.KaplinD / 2); p.Ek(0, L, false, "Kaplin");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.KaplinDelikMil / 2); p.Ek(-1, L / 2, true, "Delik_8");
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.KaplinDelikPot / 2); p.Ek(L / 2 - 0.1, L + 1, true, "Delik_6_35");
        p.Sk(p.On); p.Daire(0, u, rv); p.Daire(0, L - u, rv); p.Ek(0, Olcu.KaplinD, true, "Set_Vidalari_A");
        p.Sk(p.Sag); p.Daire(0, u, rv); p.Daire(0, L - u, rv); p.Ek(0, Olcu.KaplinD, true, "Set_Vidalari_B");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // M8 saplama (DIN 975 tij, 75 mm kesilir): taban (yaw) mili
    static void SaplamaM8()
    {
        Parca p = new Parca("STD_Saplama_M8x75");
        p.Sk(p.Ust); p.Daire(0, 0, 4); p.Ek(0, 75, false, "Saplama");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // ---------------- KABLO TUNELI (R5) ----------------
    // Dikdortgen kesitli kapali tunel/port: plane uzerinde (x0,y0)-(x1,y1), normal boyunca [z0,z1] kesilir.
    static void Tunel(Parca p, Feature plane, double x0, double y0, double x1, double y1, double z0, double z1, string isim)
    {
        p.Sk(plane); p.Dikdortgen(x0, y0, x1, y1); p.Ek(z0, z1, true, isim);
    }

    // ---------------- 08 POT BRAKETI ----------------
    static void PotBraket()
    {
        Parca p = new Parca("08_Pot_Braket");
        Braket(p, Olcu.PotBraketPlakaAlt);
        double yTop = Olcu.PotBraketPlakaAlt + Olcu.PlakaKal;
        p.Sk(p.Ust); p.Daire(0, 0, 7.4 / 2); p.Ek(Olcu.PotBraketPlakaAlt - 1, yTop + 1, true, "Pot_Burc_Deligi");
        // pot tirnak (anti-rotation) deligi: datasheet'e gore merkezden 7.8 mm, O3 (+0.2), bacaklara 90 derece.
        // Tirnak +X'te (ayak dogrultusu) -> bacaklar Z yonunde plakanin kisa kenarindan disari bakar (lehim kolay).
        p.Sk(p.Ust); p.Daire(Olcu.PotTirnakR, 0, Olcu.PotTirnakD / 2); p.Ek(Olcu.PotBraketPlakaAlt - 1, yTop + 1, true, "Pot_Tirnak_Deligi");
        p.Kaydet(PRT, STL);
    }

    static void Braket(Parca p, double plakaAlt)
    {
        double yTop = plakaAlt + Olcu.PlakaKal, r = Olcu.SensorVidaR;
        // ayak Ø7 (ic kenar r=12.5; Ø21 kaplinle 2 mm bosluk), plaka 42x24 (taban boslugu R26'ya kose R24.2)
        p.Sk(p.Ust); p.Daire(r, 0, 3.5); p.Daire(-r, 0, 3.5); p.Ek(0, plakaAlt + 0.5, false, "Ayaklar");
        p.Sk(p.Ust); p.Dikdortgen(-r - 5, -12, r + 5, 12); p.Ek(plakaAlt, yTop, false, "Plaka");
        p.Sk(p.Ust); p.Daire(r, 0, 3.4 / 2); p.Daire(-r, 0, 3.4 / 2); p.Ek(-1, yTop + 1, true, "M3_Delikler");
        p.Sk(p.Ust); p.Daire(r, 0, 3.0); p.Daire(-r, 0, 3.0); p.Ek(yTop - 3.2, yTop + 1, true, "M3_Bas_Havsasi");
        p.Eksen(p.On, p.Sag, "AX");
    }

    // ---------------- 09 MIKNATIS TUTUCU (AS5600) ----------------
    static void MiknatisTutucu()
    {
        // R3: mil dis ucuna O8.2 delik + M3 set vidasi ile oturur (eski altigen lokma kaldirildi)
        Parca p = new Parca("09_Miknatis_Tutucu");
        double H = Olcu.MiknatisTutH;
        p.Sk(p.Ust); p.Daire(0, 0, Olcu.TutucuD / 2); p.Ek(0, H, false, "Tutucu");
        p.Sk(p.Ust); p.Daire(0, 0, 8.2 / 2); p.Ek(-1, Olcu.TutucuDelikDer, true, "Mil_Deligi");
        p.Sk(p.Ust); p.Daire(0, 0, 6.15 / 2); p.Ek(H - Olcu.MiknatisCepH, H + 1, true, "Miknatis_Cebi");
        p.Sk(p.On); p.Daire(0, 6, Olcu.M3Kilavuz / 2); p.Ek(0, Olcu.TutucuD, true, "Mil_Set_Vidasi");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 10 AS5600 BRAKETI ----------------
    static void AsBraket()
    {
        Parca p = new Parca("10_AS5600_Braket");
        Braket(p, Olcu.AsBraketPlakaAlt);
        double yTop = Olcu.AsBraketPlakaAlt + Olcu.PlakaKal;
        // pin header yarigi (kartin bir kenari boyunca 7 pin)
        p.Sk(p.Ust); p.Dikdortgen(-10.5, 7.0, 10.5, 10.5); p.Ek(Olcu.AsBraketPlakaAlt - 1, yTop + 1, true, "Pin_Yarigi");
        // kart merkezleme gozu (cip ustten gorulsun diye)
        p.Sk(p.Ust); p.Daire(0, 0, 2.5); p.Ek(Olcu.AsBraketPlakaAlt - 1, yTop + 1, true, "Hizalama_Deligi");
        p.Kaydet(PRT, STL);
    }

    // ---------------- STANDART PARCALAR (gorsel/girisim icin basitlestirilmis) ----------------
    static void Rulman608()
    {
        Parca p = new Parca("STD_Rulman_608ZZ");
        p.Sk(p.Ust); p.Daire(0, 0, 11); p.Ek(0, 7, false, "Dis");
        p.Sk(p.Ust); p.Daire(0, 0, 4); p.Ek(-1, 8, true, "Ic");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }
    static void CivataM8(string tip, double boy)
    {
        Parca p = new Parca("STD_Civata_" + tip);
        p.Sk(p.Ust); p.AltiKose(0, 0, 13); p.Ek(-5.3, 0, false, "Bas");
        p.Sk(p.Ust); p.Daire(0, 0, 4); p.Ek(0, boy, false, "Govde");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }
    static void SomunM8()
    {
        Parca p = new Parca("STD_Somun_M8_Nyloc");
        p.Sk(p.Ust); p.AltiKose(0, 0, 13); p.Ek(0, 8, false, "Somun");
        p.Sk(p.Ust); p.Daire(0, 0, 4); p.Ek(-1, 9, true, "Dis");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    static void PotModel()
    {
        // WH148 B10K, L15 (piyasada en yaygin). Olculer: KLS4-WH148 ve Alpha RV16AF datasheet cizimleri
        // (docs/piyasa/01_pot_kaplin.md): flans O17, govde derinligi 9.2, burc M7x0.75 x 6.5, mil O6 18T,
        // L = govde on yuzunden burc dahil, tirnak merkezden 7.8 (bacaklara 90 derece), bacaklar radyal, uc ~16.5.
        Parca p = new Parca("STD_Pot_WH148_L15");
        p.Sk(p.Ust); p.Daire(0, 0, 8.5); p.Ek(0, 9.2, false, "Govde");
        p.Sk(p.Ust); p.Daire(0, 0, 3.5); p.Ek(-6.5, 0, false, "Burc");
        p.Sk(p.Ust); p.Daire(0, 0, 3); p.Ek(-15, -6.5, false, "Mil");
        p.Sk(p.Ust); p.Daire(Olcu.PotTirnakR, 0, 1.3); p.Ek(-1.5, 0, false, "Tirnak");
        // bacaklar: 3 adet, 5 mm aralik, -Z yonunde radyal (sketch y + -> model -Z), on yuzden ~3 mm yukarida
        p.Sk(p.Ust); p.Dikdortgen(-6, 8, 6, 16.5); p.Ek(2.6, 3.4, false, "Lehim_Ayaklari");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // ---------------- MONTAJ ----------------
    // 3B vektor yardimcilari
    static double[] V(double x, double y, double z) { return new double[] { x, y, z }; }
    static double[] Cross(double[] a, double[] b) { return V(a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]); }

    // Cerceve: R (satirlar = yerel X,Y,Z eksenlerinin global karsiligi), T (mm)
    class Cerceve
    {
        public double[][] R; public double[] T;
        public Cerceve(double[] ex, double[] ey, double[] t) { R = new double[][] { ex, ey, Cross(ex, ey) }; T = t; }
        public double[] Nokta(double[] p)
        {
            return V(T[0] + p[0] * R[0][0] + p[1] * R[1][0] + p[2] * R[2][0],
                     T[1] + p[0] * R[0][1] + p[1] * R[1][1] + p[2] * R[2][1],
                     T[2] + p[0] * R[0][2] + p[1] * R[1][2] + p[2] * R[2][2]);
        }
        public double[] Vektor(double[] p)
        {
            return V(p[0] * R[0][0] + p[1] * R[1][0] + p[2] * R[2][0],
                     p[0] * R[0][1] + p[1] * R[1][1] + p[2] * R[2][1],
                     p[0] * R[0][2] + p[1] * R[1][2] + p[2] * R[2][2]);
        }
        // bu cercevede tanimli alt cerceve
        public Cerceve Alt(double[] ex, double[] ey, double[] t) { return new Cerceve(Vektor(ex), Vektor(ey), Nokta(t)); }
    }

    static AssemblyDoc asm;
    static ModelDoc2 asmDoc;
    static MathUtility mu;

    static Component2 Ekle(string parca, Cerceve c)
    {
        string yol = Path.Combine(PRT, parca + ".SLDPRT");
        int e = 0, w = 0;
        ModelDoc2 pd = sw.OpenDoc6(yol, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w);
        if (pd == null) throw new Exception("Acilamadi: " + yol + " err=" + e);
        sw.ActivateDoc3(asmDoc.GetTitle(), false, 0, ref e);
        Component2 comp = asm.AddComponent5(yol, 0, "", false, "", c.T[0] * Parca.MM, c.T[1] * Parca.MM, c.T[2] * Parca.MM);
        if (comp == null) throw new Exception("Bilesen eklenemedi: " + parca);
        double[] a = new double[16];
        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) a[i * 3 + j] = c.R[i][j];
        a[9] = c.T[0] * Parca.MM; a[10] = c.T[1] * Parca.MM; a[11] = c.T[2] * Parca.MM; a[12] = 1;
        comp.Transform2 = (MathTransform)mu.CreateTransform((object)a);
        return comp;
    }

    static void Esle(Component2 c1, string f1, Component2 c2, string f2, int tip)
    {
        asmDoc.ClearSelection2(true);
        Feature a = c1.FeatureByName(f1), b = c2.FeatureByName(f2);
        if (a == null || b == null) throw new Exception("Esleme ozelligi yok: " + f1 + "/" + f2);
        a.Select2(false, 1); b.Select2(true, 1);
        int err = 0;
        Mate2 m = (Mate2)asm.AddMate5(tip, (int)swMateAlign_e.swMateAlignCLOSEST, false, 0, 0, 0, 0, 0, 0, 0, 0, false, false, 0, out err);
        if (m == null) Console.WriteLine("  ! esleme basarisiz: " + c1.Name2 + "." + f1 + " <-> " + c2.Name2 + "." + f2 + " err=" + err);
        asmDoc.ClearSelection2(true);
    }

    static int kilitHata = 0;
    static void Kilitle(Component2 tasiyici, Component2 c)
    {
        asmDoc.ClearSelection2(true);
        tasiyici.Select4(false, null, false);
        c.Select4(true, null, false);
        int err = 0;
        object m = asm.AddMate5((int)swMateType_e.swMateLOCK, (int)swMateAlign_e.swMateAlignCLOSEST, false, 0, 0, 0, 0, 0, 0, 0, 0, false, false, 0, out err);
        if (m == null) { kilitHata++; asmDoc.ClearSelection2(true); c.Select4(false, null, false); asm.FixComponent(); }
        asmDoc.ClearSelection2(true);
    }

    static Component2 EkleKilitle(string parca, Cerceve c, Component2 tasiyici)
    {
        Component2 k = Ekle(parca, c);
        Kilitle(tasiyici, k);
        return k;
    }

    // Pitch mafsali donanimi: catal (tasiyici, yerel cerceve f, eksen (Lc,0)) ve donen uzuv (hareketli)
    static void PitchDonanim(Cerceve f, double Lc, Component2 catalComp, Component2 donenComp, bool pot)
    {
        double zo = Olcu.YanakDis, w = Olcu.PulKal;
        double[] X = V(1, 0, 0), Y = V(0, 1, 0), Zp = V(0, 0, 1), Zn = V(0, 0, -1);
        EkleKilitle("STD_Rulman_608ZZ", f.Alt(X, Zp, V(Lc, 0, Olcu.DudakDis)), catalComp);
        EkleKilitle("STD_Rulman_608ZZ", f.Alt(X, Zn, V(Lc, 0, -Olcu.DudakDis)), catalComp);
        EkleKilitle("11_Ara_Pul", f.Alt(X, Zp, V(Lc, 0, Olcu.Dil / 2)), donenComp);
        EkleKilitle("11_Ara_Pul", f.Alt(X, Zp, V(Lc, 0, -Olcu.Dil / 2 - Olcu.AraPulT)), donenComp);
        EkleKilitle("STD_Civata_M8x60", f.Alt(X, Zp, V(Lc, 0, -zo - w)), donenComp);
        EkleKilitle("STD_Somun_M8_Nyloc", f.Alt(X, Zp, V(Lc, 0, zo + w)), donenComp);
        EkleKilitle(pot ? "STD_Kaplin_D19L25_6x8" : "09_Miknatis_Tutucu", f.Alt(X, Zp, V(Lc, 0, zo + Olcu.KaplinAlt)), donenComp);
        Cerceve br = f.Alt(Y, Zp, V(Lc, 0, zo));
        EkleKilitle(pot ? "08_Pot_Braket" : "10_AS5600_Braket", br, catalComp);
        SensorModeli(br, catalComp, pot);
    }

    static void SensorModeli(Cerceve br, Component2 tasiyici, bool pot)
    {
        double[] X = V(1, 0, 0), Y = V(0, 1, 0);
        if (pot) EkleKilitle("STD_Pot_WH148_L15", br.Alt(X, Y, V(0, Olcu.PotBraketPlakaAlt + Olcu.PlakaKal, 0)), tasiyici);
        else EkleKilitle("STD_AS5600_Modul", br.Alt(X, Y, V(0, Olcu.AsBraketPlakaAlt - 1.6, 0)), tasiyici);
    }

    static void AsModulModel()
    {
        // tipik mavi AS5600 modulu: 23x23 kart (1.6 mm), cip kartin alt yuzunde (miknatisa bakar)
        Parca p = new Parca("STD_AS5600_Modul");
        p.Sk(p.Ust); p.Dikdortgen(-11.5, -11.5, 11.5, 11.5); p.Ek(0, 1.6, false, "Kart");
        p.Sk(p.Ust); p.Dikdortgen(-2.5, -2, 2.5, 2); p.Ek(-1.5, 0, false, "Cip_SOIC8");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // Iki govdeyi verilen acida yerlestirip girisim hacmini olcer (hareket siniri dogrulamasi)
    static double GirisimHacmi()
    {
        InterferenceDetectionMgr idm = asm.InterferenceDetectionManager;
        idm.TreatCoincidenceAsInterference = false;
        idm.TreatSubAssembliesAsComponents = true;
        idm.IncludeMultibodyPartInterferences = false;
        object[] ints = (object[])idm.GetInterferences();
        double v = 0;
        if (ints != null) foreach (object o in ints) v += ((IInterference)o).Volume * 1e9;
        idm.Done();
        return v;
    }

    static void SinirTesti()
    {
        mu = (MathUtility)sw.GetMathUtility();
        double r = Math.PI / 180;
        double[] X = V(1, 0, 0), Y = V(0, 1, 0);
        Func<double, double[]> ex = a => V(Math.Cos(a * r), Math.Sin(a * r), 0);
        Func<double, double[]> ey = a => V(-Math.Sin(a * r), Math.Cos(a * r), 0);
        string tpl = Parca.Sablon(false);

        // 1) Yaw: taban + kolon
        foreach (double t1 in new double[] { 0, 135, 139.5, 141, 145, -139.5, -141 })
        {
            asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0); asm = (AssemblyDoc)asmDoc;
            Ekle("01_Taban", new Cerceve(X, Y, V(0, 0, 0)));
            Ekle("02_Govde_Kolon", new Cerceve(V(Math.Cos(t1 * r), 0, -Math.Sin(t1 * r)), Y, V(0, 0, 0)));
            Console.WriteLine(string.Format("  yaw   t1={0,7:0.0}  girisim={1:0.000} mm3", t1, GirisimHacmi()));
            sw.CloseDoc(asmDoc.GetTitle());
        }
        // 2) Pitch: kol1 catali + kol2 dili (dirsek), ayrica omuz: kolon + kol1
        foreach (double t in new double[] { 110, 115, 118, 122, -115, -118, -122 })
        {
            asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0); asm = (AssemblyDoc)asmDoc;
            Cerceve k1 = new Cerceve(X, Y, V(0, 0, 0));
            Ekle("03_Kol1_Omuz_Dirsek", k1);
            Ekle("04_Kol2_Dirsek_Bilek", k1.Alt(ex(t), ey(t), V(Olcu.L2, 0, 0)));
            Console.WriteLine(string.Format("  dirsek t3={0,7:0.0}  girisim={1:0.000} mm3", t, GirisimHacmi()));
            sw.CloseDoc(asmDoc.GetTitle());
        }
        foreach (double t in new double[] { -20, -25, -28, -32, 200, 207, 212 })
        {
            asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0); asm = (AssemblyDoc)asmDoc;
            Cerceve kol = new Cerceve(X, Y, V(0, 0, 0));
            Ekle("02_Govde_Kolon", kol);
            Ekle("03_Kol1_Omuz_Dirsek", kol.Alt(ex(t), ey(t), V(0, Olcu.L1, 0)));
            Console.WriteLine(string.Format("  omuz  t2={0,7:0.0}  girisim={1:0.000} mm3", t, GirisimHacmi()));
            sw.CloseDoc(asmDoc.GetTitle());
        }
    }

    static void Montaj(bool pot)
    {
        Console.WriteLine("=== Montaj: " + (pot ? "Potansiyometre varyanti" : "AS5600 varyanti") + " ===");
        kilitHata = 0;
        mu = (MathUtility)sw.GetMathUtility();
        string tpl = Parca.Sablon(false);
        asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
        asm = (AssemblyDoc)asmDoc;
        asmDoc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS); Parca.RefGizle(asmDoc);

        // Ornek poz (A konumu): derece
        double t1 = 30, t2 = 60, t3 = -100, t4 = -40;
        double r = Math.PI / 180;
        double[] X = V(1, 0, 0), Y = V(0, 1, 0), Z = V(0, 0, 1);
        Cerceve taban = new Cerceve(X, Y, V(0, 0, 0));
        Cerceve kolon = new Cerceve(V(Math.Cos(t1 * r), 0, -Math.Sin(t1 * r)), Y, V(0, 0, 0));
        Func<double, double[]> ex = a => V(Math.Cos(a * r), Math.Sin(a * r), 0);
        Func<double, double[]> ey = a => V(-Math.Sin(a * r), Math.Cos(a * r), 0);
        Cerceve kol1 = kolon.Alt(ex(t2), ey(t2), V(0, Olcu.L1, 0));
        Cerceve kol2 = kol1.Alt(ex(t3), ey(t3), V(Olcu.L2, 0, 0));
        Cerceve uc = kol2.Alt(ex(t4), ey(t4), V(Olcu.L3, 0, 0));

        Component2 cT = Ekle("01_Taban", taban);
        asmDoc.ClearSelection2(true); cT.Select4(false, null, false); asm.FixComponent(); asmDoc.ClearSelection2(true);
        Component2 cK = Ekle("02_Govde_Kolon", kolon);
        Component2 c1 = Ekle("03_Kol1_Omuz_Dirsek", kol1);
        Component2 c2 = Ekle("04_Kol2_Dirsek_Bilek", kol2);
        Component2 c3 = Ekle("05_Uc_Efektor", uc);

        int COIN = (int)swMateType_e.swMateCOINCIDENT;
        Esle(cK, "AX_TABAN", cT, "AX_TABAN", COIN); Esle(cK, "DUZ_UST", cT, "DUZ_UST", COIN);
        Esle(c1, "AX_ARKA", cK, "AX_ON", COIN); Esle(c1, "DUZ_ON", cK, "DUZ_ON", COIN);
        Esle(c2, "AX_ARKA", c1, "AX_ON", COIN); Esle(c2, "DUZ_ON", c1, "DUZ_ON", COIN);
        Esle(c3, "AX_ARKA", c2, "AX_ON", COIN); Esle(c3, "DUZ_ON", c2, "DUZ_ON", COIN);

        // Taban mafsali donanimi (dusey eksen)
        double[] Yn = V(0, -1, 0);
        double yAltYuz = Olcu.AltRulmanY, w = Olcu.PulKal;
        EkleKilitle("STD_Rulman_608ZZ", taban.Alt(X, Y, V(0, Olcu.AltRulmanY, 0)), cT);
        EkleKilitle("STD_Rulman_608ZZ", taban.Alt(X, Y, V(0, Olcu.UstRulmanUstY - Olcu.RulmanB, 0)), cT);
        EkleKilitle("06_Mil_Burcu", taban.Alt(X, Y, V(0, Olcu.AltRulmanY + Olcu.RulmanB, 0)), cT);
        EkleKilitle("12_Taret_Pulu", kolon.Alt(X, Y, V(0, Olcu.UstRulmanUstY, 0)), cK);
        EkleKilitle("STD_Uc_Pimi_D3x30", uc.Alt(V(0, 1, 0), X, V(Olcu.L4 - 30, 0, 0)), c3);
        // R3: taban mili M8x75 saplama; altta pul + nyloc, ustte taretteki yandan somun; alt ucu kaplinin O8 tarafinda
        double ySapAlt = yAltYuz - Olcu.KaplinAlt - Olcu.MilTasma;   // 38.6 -> ust uc 113.6 (taret somunu 102..110.3)
        EkleKilitle("STD_Saplama_M8x75", kolon.Alt(X, Y, V(0, ySapAlt, 0)), cK);
        EkleKilitle("STD_Somun_M8_Nyloc", kolon.Alt(X, Yn, V(0, yAltYuz - w, 0)), cK);
        EkleKilitle("STD_Somun_M8_Nyloc", kolon.Alt(X, Y, V(0, Olcu.SomunY0, 0)), cK);
        EkleKilitle(pot ? "STD_Kaplin_D19L25_6x8" : "09_Miknatis_Tutucu", kolon.Alt(X, Yn, V(0, yAltYuz - Olcu.KaplinAlt, 0)), cK);
        Cerceve brT = taban.Alt(X, Yn, V(0, yAltYuz, 0));
        EkleKilitle(pot ? "08_Pot_Braket" : "10_AS5600_Braket", brT, cT);
        SensorModeli(brT, cT, pot);

        // Pitch mafsallari: omuz (kolon catali), dirsek (kol1 catali), bilek (kol2 catali)
        PitchDonanim(kolon.Alt(Y, V(-1, 0, 0), V(0, 0, 0)), Olcu.L1, cK, c1, pot);
        PitchDonanim(kol1, Olcu.L2, c1, c2, pot);
        PitchDonanim(kol2, Olcu.L3, c2, c3, pot);
        if (kilitHata > 0) Console.WriteLine("  ! " + kilitHata + " kilit eslemesi olusmadi, bilesenler sabitlendi");

        asmDoc.ForceRebuild3(false);
        asmDoc.ShowNamedView2("*Isometric", 7);
        asmDoc.ViewZoomtofit2();

        // Uc noktasi dogrulamasi (montajdan) vs ileri kinematik
        MathTransform tr = c3.Transform2;
        double[] td = (double[])tr.ArrayData;
        double[] p = V(Olcu.L4, 0, 0);
        double gx = (td[9] + p[0] * td[0] * Parca.MM) / Parca.MM, gy = (td[10] + p[0] * td[1] * Parca.MM) / Parca.MM, gz = (td[11] + p[0] * td[2] * Parca.MM) / Parca.MM;
        double s2 = t2 * r, s23 = (t2 + t3) * r, s234 = (t2 + t3 + t4) * r;
        double rr = Olcu.L2 * Math.Cos(s2) + Olcu.L3 * Math.Cos(s23) + Olcu.L4 * Math.Cos(s234);
        double kx = rr * Math.Cos(t1 * r), ky = rr * Math.Sin(t1 * r);
        double kz = Olcu.L1 + Olcu.L2 * Math.Sin(s2) + Olcu.L3 * Math.Sin(s23) + Olcu.L4 * Math.Sin(s234);
        Console.WriteLine(string.Format("Poz t=({0},{1},{2},{3})  montaj uc (kinematik x,y,z) = ({4:0.000}, {5:0.000}, {6:0.000})  FK = ({7:0.000}, {8:0.000}, {9:0.000})",
            t1, t2, t3, t4, gx, -gz, gy, kx, ky, kz));

        // Girisim kontrolu
        try
        {
            InterferenceDetectionMgr idm = asm.InterferenceDetectionManager;
            idm.TreatCoincidenceAsInterference = false;
            idm.TreatSubAssembliesAsComponents = true;
            idm.IncludeMultibodyPartInterferences = false;
            idm.UseTransform = true;
            object[] ints = (object[])idm.GetInterferences();
            int n = ints == null ? 0 : ints.Length;
            Console.WriteLine("Girisim sayisi: " + n);
            if (ints != null) foreach (object o in ints)
            {
                IInterference it = (IInterference)o;
                object[] comps = (object[])it.Components;
                string s = "";
                foreach (object co in comps) s += ((Component2)co).Name2 + " | ";
                Console.WriteLine(string.Format("   {0}  hacim={1:0.000} mm3", s, it.Volume * 1e9));
            }
            idm.Done();
        }
        catch (Exception gex) { Console.WriteLine("Girisim kontrolu calismadi: " + gex.Message); }

        int e2 = 0, w2 = 0;
        string ek = pot ? "Pot" : "AS5600";
        string ay = Path.Combine(ASM, "00_Robot_Kol_Montaj_" + ek + ".SLDASM");
        if (File.Exists(ay)) File.Delete(ay);
        if (!asmDoc.Extension.SaveAs(ay, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, ref e2, ref w2))
            Console.WriteLine("! montaj kaydedilemedi err=" + e2);
        int sil = (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy;
        asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_" + ek + "_izometrik.png"), 0, sil, null, ref e2, ref w2);
        asmDoc.ShowNamedView2("*Front", 1); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_" + ek + "_on.png"), 0, sil, null, ref e2, ref w2);
        asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
        Console.WriteLine("Montaj kaydedildi: " + ay);
    }

    // ================ ELEKTRONIK KUTUSU (docs/KUTU_TASARIM.md R5) ================

    // ---------------- 13 KUTU GOVDE ----------------
    static void KutuGovde()
    {
        Parca p = new Parca("13_Kutu_Govde");
        double IW = KutuOlcu.IW, ID = KutuOlcu.ID, IH = KutuOlcu.IH, T = KutuOlcu.T;
        // Dis kabuk ve ic bosluk
        p.Sk(p.Ust); p.Dikdortgen(-T, -T, IW + T, ID + T); p.Ek(-T, IH, false, "Kabuk");
        p.Sk(p.Ust); p.Dikdortgen(0, 0, IW, ID); p.Ek(0, IH + 1, true, "Ic_Bosluk");

        // R5: Yalniz on iki kose kolonu (8x8, Y 0..IH) ve O6.2 miknatis cepleri (Y 52.8..IH+1)
        double c = KutuOlcu.KoseKolon;
        p.Sk(p.Ust);
        p.Dikdortgen(0, 0, c, c);
        p.Dikdortgen(IW - c, 0, IW, c);
        p.Ek(0, IH, false, "Kose_Kolonlari");
        double mr = KutuOlcu.MiknatisCepD / 2;
        p.Sk(p.Ust);
        p.Daire(KutuOlcu.MiknatisX1, KutuOlcu.MiknatisSy, mr);
        p.Daire(KutuOlcu.MiknatisX2, KutuOlcu.MiknatisSy, mr);
        p.Ek(IH - KutuOlcu.MiknatisGovdeDerin, IH + 1, true, "Miknatis_Cepleri");

        // 4 Uno ayagi (O6, Y 0..6) ve O2.5 kilavuz delikleri (Y 0.5..7, taban kapali kalir)
        p.Sk(p.Ust);
        for (int i = 0; i < KutuOlcu.UnoDelikler.Length; i++)
        {
            double[] d = KutuOlcu.UnoDelikler[i];
            p.Daire(KutuOlcu.UnoX0 + d[0], KutuOlcu.UnoY0 + d[1], KutuOlcu.UnoAyakD / 2);
        }
        p.Ek(0, KutuOlcu.UnoAyakH, false, "Uno_Ayaklari");
        p.Sk(p.Ust);
        for (int i = 0; i < KutuOlcu.UnoDelikler.Length; i++)
        {
            double[] d = KutuOlcu.UnoDelikler[i];
            p.Daire(KutuOlcu.UnoX0 + d[0], KutuOlcu.UnoY0 + d[1], KutuOlcu.UnoKilavuzD / 2);
        }
        p.Ek(KutuOlcu.UnoKilavuzDipY, KutuOlcu.UnoAyakH + 1, true, "Uno_Kilavuz_Delikleri");

        // Sol duvar USB ve DC jack pencereleri (Sag duzlem: sketch x = sy, y = Y, normal +X)
        p.Sk(p.Sag);
        p.Dikdortgen(KutuOlcu.UsbSy0, KutuOlcu.UsbY0, KutuOlcu.UsbSy1, KutuOlcu.UsbY1);
        p.Ek(-T - 1, 1, true, "USB_Penceresi");
        p.Sk(p.Sag);
        p.Dikdortgen(KutuOlcu.DcSy0, KutuOlcu.DcY0, KutuOlcu.DcSy1, KutuOlcu.DcY1);
        p.Ek(-T - 1, 1, true, "DC_Penceresi");

        // Pil yatagi cerceve duvarlari (3 ayri dikdortgen, Y 0..8)
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.PilCercSolX0, 0, KutuOlcu.PilCercSolX1, KutuOlcu.PilCercArkaY1);
        p.Ek(0, KutuOlcu.PilCercH, false, "Pil_Cerceve_Sol");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.PilCercSagX0, 0, KutuOlcu.PilCercSagX1, KutuOlcu.PilCercArkaY1);
        p.Ek(0, KutuOlcu.PilCercH, false, "Pil_Cerceve_Sag");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.PilCercSolX0, KutuOlcu.PilCercArkaY0, KutuOlcu.PilCercSagX1, KutuOlcu.PilCercArkaY1);
        p.Ek(0, KutuOlcu.PilCercH, false, "Pil_Cerceve_Arka");

        // 4 taban pil kelepce yarigi (Y -T-1..1)
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.PilYarikX1a, KutuOlcu.PilYarikY1a, KutuOlcu.PilYarikX1b, KutuOlcu.PilYarikY1b);
        p.Dikdortgen(KutuOlcu.PilYarikX1a, KutuOlcu.PilYarikY2a, KutuOlcu.PilYarikX1b, KutuOlcu.PilYarikY2b);
        p.Dikdortgen(KutuOlcu.PilYarikX2a, KutuOlcu.PilYarikY1a, KutuOlcu.PilYarikX2b, KutuOlcu.PilYarikY1b);
        p.Dikdortgen(KutuOlcu.PilYarikX2a, KutuOlcu.PilYarikY2a, KutuOlcu.PilYarikX2b, KutuOlcu.PilYarikY2b);
        p.Ek(-T - 1, 1, true, "Pil_Kelepce_Yariklari");

        // Breadboard cebi cercevesi (dis ve ic dikdortgen tek sketch'te, Y 0..1.5)
        double bt = KutuOlcu.BbCepKal;
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.BbCepX0 - bt, KutuOlcu.BbCepY0 - bt, KutuOlcu.BbCepX1 + bt, KutuOlcu.BbCepY1 + bt);
        p.Dikdortgen(KutuOlcu.BbCepX0, KutuOlcu.BbCepY0, KutuOlcu.BbCepX1, KutuOlcu.BbCepY1);
        p.Ek(0, KutuOlcu.BbCepH, false, "Breadboard_Cebi");

        // R5: On duvar ust kenarinda parmak tutamagi centigi (20x5, sx 75..95, Y 50..55)
        Tunel(p, p.On, KutuOlcu.TutamakX0, KutuOlcu.TutamakY0, KutuOlcu.TutamakX1, KutuOlcu.TutamakY1 + 1,
            -1, T + 1, "Parmak_Tutamagi");

        // R5: Arka duvarda 2 mentese (A ve B), her birinde 2 govde parmagi + O3.3 pim deligi
        string[] mAd = new string[] { "A", "B" };
        double[][] mX = new double[][]
        {
            new double[] { KutuOlcu.MentAGov1X0, KutuOlcu.MentAGov1X1, KutuOlcu.MentAGov2X0, KutuOlcu.MentAGov2X1 },
            new double[] { KutuOlcu.MentBGov1X0, KutuOlcu.MentBGov1X1, KutuOlcu.MentBGov2X0, KutuOlcu.MentBGov2X1 }
        };
        for (int i = 0; i < 2; i++)
        {
            string adM = mAd[i];
            double[] xs = mX[i];
            // Parmak 1: once arka duvara baglanan govde, sonra O8 silindir
            p.Sk(p.Sag);
            p.Dikdortgen(KutuOlcu.MentWebSy0, KutuOlcu.MentGovdeWebY0, KutuOlcu.MentWebSy1, KutuOlcu.MentGovdeWebY1);
            p.Ek(xs[0], xs[1], false, "Mentese_" + adM + "_Govde1");
            p.Sk(p.Sag);
            p.Daire(KutuOlcu.MentSy, KutuOlcu.MentY, KutuOlcu.MentD / 2);
            p.Ek(xs[0], xs[1], false, "Mentese_" + adM + "_Silindir1");
            // Parmak 2
            p.Sk(p.Sag);
            p.Dikdortgen(KutuOlcu.MentWebSy0, KutuOlcu.MentGovdeWebY0, KutuOlcu.MentWebSy1, KutuOlcu.MentGovdeWebY1);
            p.Ek(xs[2], xs[3], false, "Mentese_" + adM + "_Govde2");
            p.Sk(p.Sag);
            p.Daire(KutuOlcu.MentSy, KutuOlcu.MentY, KutuOlcu.MentD / 2);
            p.Ek(xs[2], xs[3], false, "Mentese_" + adM + "_Silindir2");
            // O3.3 pim deligi (tum mentese X araligi boyunca)
            p.Sk(p.Sag);
            p.Daire(KutuOlcu.MentSy, KutuOlcu.MentY, KutuOlcu.MentPimD / 2);
            p.Ek(xs[0] - 1, xs[3] + 1, true, "Mentese_" + adM + "_Pim_Deligi");
        }

        // R5: Ic kablo kanallari K1 (sag) ve K2 (arka), duvarlar Y 0..9
        double kh = KutuOlcu.KanalH;
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK1SolX0, KutuOlcu.KanalK1SolSy0, KutuOlcu.KanalK1SolX1, KutuOlcu.KanalK1SolSy1);
        p.Ek(0, kh, false, "Kanal_K1_Sol");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK1SagX0, KutuOlcu.KanalK1SagSy0, KutuOlcu.KanalK1SagX1, KutuOlcu.KanalK1SagSy1);
        p.Ek(0, kh, false, "Kanal_K1_Sag");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK2OnX0, KutuOlcu.KanalK2OnSy0, KutuOlcu.KanalK2OnX1, KutuOlcu.KanalK2OnSy1);
        p.Ek(0, kh, false, "Kanal_K2_On");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK2ArkaX0, KutuOlcu.KanalK2ArkaSy0, KutuOlcu.KanalK2ArkaX1, KutuOlcu.KanalK2ArkaSy1);
        p.Ek(0, kh, false, "Kanal_K2_Arka");

        // R5: Tarak cikislari (6 mm bosluklar; tabani kesmeden Y 0..9.5)
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK1SolX0 - 0.5, KutuOlcu.KanalK1Tarak1Sy0, KutuOlcu.KanalK1SolX1 + 0.5, KutuOlcu.KanalK1Tarak1Sy1);
        p.Dikdortgen(KutuOlcu.KanalK1SolX0 - 0.5, KutuOlcu.KanalK1Tarak2Sy0, KutuOlcu.KanalK1SolX1 + 0.5, KutuOlcu.KanalK1Tarak2Sy1);
        p.Ek(0, kh + 0.5, true, "Kanal_K1_Tarak");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KanalK2Tarak1X0, KutuOlcu.KanalK2OnSy0 - 0.5, KutuOlcu.KanalK2Tarak1X1, KutuOlcu.KanalK2OnSy1 + 0.5);
        p.Dikdortgen(KutuOlcu.KanalK2Tarak2X0, KutuOlcu.KanalK2OnSy0 - 0.5, KutuOlcu.KanalK2Tarak2X1, KutuOlcu.KanalK2OnSy1 + 0.5);
        p.Ek(0, kh + 0.5, true, "Kanal_K2_Tarak");

        // R5: Sag duvar kablo giris penceresi (sy 92..103, Y 1..9; hem K1 sag duvarini hem kutu duvarini keser)
        Tunel(p, p.Sag, KutuOlcu.KabloPencSy0, KutuOlcu.KabloPencY0, KutuOlcu.KabloPencSy1, KutuOlcu.KabloPencY1,
            KutuOlcu.KanalK1SagX0 - 1, IW + T + 1, "Kablo_Girisi");

        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 14 KUTU KAPAK ----------------
    static void KutuKapak()
    {
        Parca p = new Parca("14_Kutu_Kapak");
        double IW = KutuOlcu.IW, ID = KutuOlcu.ID, T = KutuOlcu.T, kt = KutuOlcu.KapakT;
        // Kapak plakasi (Y 0..3)
        p.Sk(p.Ust); p.Dikdortgen(-T, -T, IW + T, ID + T); p.Ek(0, kt, false, "Kapak_Plakasi");

        // R5: On iki kosede alt yuzden O6.2 miknatis cepleri (Y 0..2.2, ustte 0.8 et kalir)
        double mr = KutuOlcu.MiknatisCepD / 2;
        p.Sk(p.Ust);
        p.Daire(KutuOlcu.MiknatisX1, KutuOlcu.MiknatisSy, mr);
        p.Daire(KutuOlcu.MiknatisX2, KutuOlcu.MiknatisSy, mr);
        p.Ek(-1, KutuOlcu.MiknatisKapakDerin, true, "Miknatis_Cepleri");

        // R5: Arka kenarda 2 kapak mentese parmagi (A ve B) + O3.3 pim delikleri
        string[] mAd = new string[] { "A", "B" };
        double[][] mX = new double[][]
        {
            new double[] { KutuOlcu.MentAKapX0, KutuOlcu.MentAKapX1 },
            new double[] { KutuOlcu.MentBKapX0, KutuOlcu.MentBKapX1 }
        };
        for (int i = 0; i < 2; i++)
        {
            string adM = mAd[i];
            double x0 = mX[i][0], x1 = mX[i][1];
            p.Sk(p.Sag);
            p.Dikdortgen(KutuOlcu.MentWebSy0, KutuOlcu.MentKapakWebY0, KutuOlcu.MentWebSy1, KutuOlcu.MentKapakWebY1);
            p.Ek(x0, x1, false, "Mentese_" + adM + "_Govde");
            p.Sk(p.Sag);
            p.Daire(KutuOlcu.MentSy, KutuOlcu.MentKapakY, KutuOlcu.MentD / 2);
            p.Ek(x0, x1, false, "Mentese_" + adM + "_Silindir");
            p.Sk(p.Sag);
            p.Daire(KutuOlcu.MentSy, KutuOlcu.MentKapakY, KutuOlcu.MentPimD / 2);
            p.Ek(x0 - 1, x1 + 1, true, "Mentese_" + adM + "_Pim_Deligi");
        }

        // LCD penceresi (82 x 32, merkez (115, 57.5))
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.LcdCx - KutuOlcu.LcdPencW / 2, KutuOlcu.LcdCy - KutuOlcu.LcdPencH / 2,
                     KutuOlcu.LcdCx + KutuOlcu.LcdPencW / 2, KutuOlcu.LcdCy + KutuOlcu.LcdPencH / 2);
        p.Ek(-1, kt + 1, true, "LCD_Penceresi");

        // 4 LCD ayagi (O6, Y -9.5..0) ve O2.1 kilavuz delikleri (Y -10..-1.5)
        double dx = KutuOlcu.LcdDelikAralikX / 2, dy = KutuOlcu.LcdDelikAralikY / 2;
        double ar = KutuOlcu.LcdAyakD / 2, lr = KutuOlcu.LcdKilavuzD / 2;
        p.Sk(p.Ust);
        p.Daire(KutuOlcu.LcdCx - dx, KutuOlcu.LcdCy - dy, ar);
        p.Daire(KutuOlcu.LcdCx + dx, KutuOlcu.LcdCy - dy, ar);
        p.Daire(KutuOlcu.LcdCx - dx, KutuOlcu.LcdCy + dy, ar);
        p.Daire(KutuOlcu.LcdCx + dx, KutuOlcu.LcdCy + dy, ar);
        p.Ek(-KutuOlcu.LcdAyakH, 0, false, "LCD_Ayaklari");
        p.Sk(p.Ust);
        p.Daire(KutuOlcu.LcdCx - dx, KutuOlcu.LcdCy - dy, lr);
        p.Daire(KutuOlcu.LcdCx + dx, KutuOlcu.LcdCy - dy, lr);
        p.Daire(KutuOlcu.LcdCx - dx, KutuOlcu.LcdCy + dy, lr);
        p.Daire(KutuOlcu.LcdCx + dx, KutuOlcu.LcdCy + dy, lr);
        p.Ek(-KutuOlcu.LcdAyakH - 0.5, -(KutuOlcu.LcdAyakH - KutuOlcu.LcdKilavuzDerin), true, "LCD_Kilavuz_Delikleri");

        // SIFIRLA butonu deligi (O7.2, merkez (35, 30))
        p.Sk(p.Ust); p.Daire(KutuOlcu.SifirlaX, KutuOlcu.SifirlaSy, KutuOlcu.SifirlaD / 2);
        p.Ek(-1, kt + 1, true, "Sifirla_Buton_Deligi");

        // R6.1: on-off anahtar dikdortgen kesimi (kapak ustu) ve alttan inceltme cebi (panel 1.5 mm)
        double acx = KutuOlcu.AnahtarCx, acy = KutuOlcu.AnahtarSy;
        p.Sk(p.Ust); p.Dikdortgen(acx - KutuOlcu.AnahtarW / 2, acy - KutuOlcu.AnahtarH / 2, acx + KutuOlcu.AnahtarW / 2, acy + KutuOlcu.AnahtarH / 2);
        p.Ek(-1, kt + 1, true, "Guc_Anahtari_Kesimi");
        p.Sk(p.Ust); p.Dikdortgen(acx - KutuOlcu.AnahtarCepW / 2, acy - KutuOlcu.AnahtarCepH / 2, acx + KutuOlcu.AnahtarCepW / 2, acy + KutuOlcu.AnahtarCepH / 2);
        p.Ek(-1, kt - KutuOlcu.AnahtarPanelT, true, "Guc_Anahtari_Inceltme");

        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 16 KUTU KANAL KAPAGI SAG ----------------
    static void KanalKapagiSag()
    {
        Parca p = new Parca("16_Kutu_Kanal_Kapagi_Sag");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KKapSagX0, KutuOlcu.KKapSagSy0, KutuOlcu.KKapSagX1, KutuOlcu.KKapSagSy1);
        p.Ek(0, KutuOlcu.KanalKapakT, false, "Plaka");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KKapSagDilX0, KutuOlcu.KKapSagDilSy0, KutuOlcu.KKapSagDilX1, KutuOlcu.KKapSagDilSy1);
        p.Ek(-KutuOlcu.KanalDilH, 0, false, "Dil");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 17 KUTU KANAL KAPAGI ARKA ----------------
    static void KanalKapagiArka()
    {
        Parca p = new Parca("17_Kutu_Kanal_Kapagi_Arka");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KKapArkaX0, KutuOlcu.KKapArkaSy0, KutuOlcu.KKapArkaX1, KutuOlcu.KKapArkaSy1);
        p.Ek(0, KutuOlcu.KanalKapakT, false, "Plaka");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.KKapArkaDilX0, KutuOlcu.KKapArkaDilSy0, KutuOlcu.KKapArkaDilX1, KutuOlcu.KKapArkaDilSy1);
        p.Ek(-KutuOlcu.KanalDilH, 0, false, "Dil");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- 15 NANO PLAKASI ----------------
    static void NanoPlakasi()
    {
        Parca p = new Parca("15_Nano_Plakasi");
        double pt = KutuOlcu.NanoPlakaT;
        // Plaka (sx 9..78, sy 50..113, Y 0..3)
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.NanoPlakaX0, KutuOlcu.NanoPlakaSy0, KutuOlcu.NanoPlakaX1, KutuOlcu.NanoPlakaSy1);
        p.Ek(0, pt, false, "Plaka");

        // Uno ayak merkezlerinde O3.4 delikler
        p.Sk(p.Ust);
        for (int i = 0; i < KutuOlcu.UnoDelikler.Length; i++)
        {
            double[] d = KutuOlcu.UnoDelikler[i];
            p.Daire(KutuOlcu.UnoX0 + d[0], KutuOlcu.UnoY0 + d[1], KutuOlcu.NanoVidaD / 2);
        }
        p.Ek(-1, pt + 1, true, "Montaj_Delikleri");

        // Breadboard cebi (sx 10..57.6, sy 76.7..112.3, Y 1.5..4)
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.NanoBbCepX0, KutuOlcu.NanoBbCepSy0, KutuOlcu.NanoBbCepX1, KutuOlcu.NanoBbCepSy1);
        p.Ek(pt - KutuOlcu.NanoBbCepDerin, pt + 1, true, "Breadboard_Cebi");

        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, STL);
    }

    // ---------------- KUTU HAZIR PARCALAR (basitlestirilmis modeller) ----------------
    static void UnoModel()
    {
        Parca p = new Parca("STD_Arduino_Uno");
        double t = KutuOlcu.UnoT;
        p.Sk(p.Ust); p.Dikdortgen(0, 0, KutuOlcu.UnoW, KutuOlcu.UnoD); p.Ek(0, t, false, "Kart");
        p.Sk(p.Ust);
        for (int i = 0; i < KutuOlcu.UnoDelikler.Length; i++)
        {
            double[] d = KutuOlcu.UnoDelikler[i];
            p.Daire(d[0], d[1], KutuOlcu.UnoDelikD / 2);
        }
        p.Ek(-1, t + 1, true, "Montaj_Delikleri");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.UnoUsbX0, KutuOlcu.UnoUsbSy0, KutuOlcu.UnoUsbX1, KutuOlcu.UnoUsbSy1);
        p.Ek(t, t + KutuOlcu.UnoUsbH, false, "USB_B");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.UnoDcX0, KutuOlcu.UnoDcSy0, KutuOlcu.UnoDcX1, KutuOlcu.UnoDcSy1);
        p.Ek(t, t + KutuOlcu.UnoDcH, false, "DC_Jack");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.UnoHdrUstX0, KutuOlcu.UnoHdrUstSy0, KutuOlcu.UnoHdrUstX1, KutuOlcu.UnoHdrUstSy1);
        p.Dikdortgen(KutuOlcu.UnoHdrAltX0, KutuOlcu.UnoHdrAltSy0, KutuOlcu.UnoHdrAltX1, KutuOlcu.UnoHdrAltSy1);
        p.Ek(t, t + KutuOlcu.UnoHdrH, false, "Headerler");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    static void NanoModel()
    {
        Parca p = new Parca("STD_Arduino_Nano");
        double t = KutuOlcu.NanoT;
        p.Sk(p.Ust); p.Dikdortgen(0, 0, KutuOlcu.NanoW, KutuOlcu.NanoD); p.Ek(0, t, false, "Kart");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.NanoUsbX0, KutuOlcu.NanoUsbSy0, KutuOlcu.NanoUsbX1, KutuOlcu.NanoUsbSy1);
        p.Ek(t, t + KutuOlcu.NanoUsbH, false, "Mini_USB");
        p.Sk(p.Ust);
        p.Dikdortgen(0, KutuOlcu.NanoPinAltSy0, KutuOlcu.NanoPinL, KutuOlcu.NanoPinAltSy1);
        p.Dikdortgen(0, KutuOlcu.NanoPinUstSy0, KutuOlcu.NanoPinL, KutuOlcu.NanoPinUstSy1);
        p.Ek(-KutuOlcu.NanoPinH, 0, false, "Pin_Bloklari");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    static void PilYatagiModel()
    {
        Parca p = new Parca("STD_Pil_Yatagi_2x18650");
        p.Sk(p.Ust); p.Dikdortgen(0, 0, KutuOlcu.PilYatakL, KutuOlcu.PilYatakW);
        p.Ek(0, KutuOlcu.PilTabanT, false, "Taban");
        p.Sk(p.Ust);
        p.Dikdortgen(0, 0, KutuOlcu.PilDuvarT, KutuOlcu.PilYatakW);
        p.Dikdortgen(KutuOlcu.PilYatakL - KutuOlcu.PilDuvarT, 0, KutuOlcu.PilYatakL, KutuOlcu.PilYatakW);
        p.Ek(0, KutuOlcu.PilYatakH, false, "Uc_Duvarlar");
        // 2x 18650 hucre (X boyunca, Sag duzlemde merkezler (10.5, 11.5) ve (30.5, 11.5), X 6.5..71.5)
        double x0 = (KutuOlcu.PilYatakL - KutuOlcu.PilHucreL) / 2;
        p.Sk(p.Sag);
        p.Daire(KutuOlcu.PilHucreSy1, KutuOlcu.PilHucreY, KutuOlcu.PilHucreD / 2);
        p.Daire(KutuOlcu.PilHucreSy2, KutuOlcu.PilHucreY, KutuOlcu.PilHucreD / 2);
        p.Ek(x0, x0 + KutuOlcu.PilHucreL, false, "Hucreler_18650");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    static void BreadboardModel()
    {
        Parca p = new Parca("STD_Breadboard_170");
        p.Sk(p.Ust); p.Dikdortgen(0, 0, KutuOlcu.BbW, KutuOlcu.BbD); p.Ek(0, KutuOlcu.BbH, false, "Govde");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    static void LcdModel()
    {
        Parca p = new Parca("STD_LCD2004_I2C");
        double t = KutuOlcu.LcdKartT;
        p.Sk(p.Ust);
        p.Dikdortgen(-KutuOlcu.LcdKartW / 2, -KutuOlcu.LcdKartD / 2, KutuOlcu.LcdKartW / 2, KutuOlcu.LcdKartD / 2);
        p.Ek(0, t, false, "Kart");
        double dx = KutuOlcu.LcdDelikAralikX / 2, dy = KutuOlcu.LcdDelikAralikY / 2, r = KutuOlcu.LcdDelikD / 2;
        p.Sk(p.Ust);
        p.Daire(-dx, -dy, r); p.Daire(dx, -dy, r); p.Daire(-dx, dy, r); p.Daire(dx, dy, r);
        p.Ek(-1, t + 1, true, "Montaj_Delikleri");
        p.Sk(p.Ust);
        p.Dikdortgen(-KutuOlcu.LcdBezelW / 2, -KutuOlcu.LcdBezelD / 2, KutuOlcu.LcdBezelW / 2, KutuOlcu.LcdBezelD / 2);
        p.Ek(t, t + KutuOlcu.LcdBezelH, false, "Bezel");
        p.Sk(p.Ust);
        p.Dikdortgen(KutuOlcu.LcdI2cX0, KutuOlcu.LcdI2cSy0, KutuOlcu.LcdI2cX1, KutuOlcu.LcdI2cSy1);
        p.Ek(-KutuOlcu.LcdI2cH, 0, false, "I2C_Modulu");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // R6.1: IC125B-S (KCD11-101) dikdortgen mini rocker basit modeli: flans kapak ustunde, govde asagi
    static void AnahtarModel()
    {
        Parca p = new Parca("STD_Anahtar_IC125");
        p.Sk(p.Ust); p.Dikdortgen(-KutuOlcu.AnahtarFlansW / 2, -KutuOlcu.AnahtarFlansD / 2, KutuOlcu.AnahtarFlansW / 2, KutuOlcu.AnahtarFlansD / 2);
        p.Ek(0, KutuOlcu.AnahtarFlansH, false, "Flans");
        p.Sk(p.Ust); p.Dikdortgen(-KutuOlcu.AnahtarGovdeW / 2, -KutuOlcu.AnahtarGovdeD / 2, KutuOlcu.AnahtarGovdeW / 2, KutuOlcu.AnahtarGovdeD / 2);
        p.Ek(-KutuOlcu.AnahtarGovdeH, 0, false, "Govde");
        p.Eksen(p.On, p.Sag, "AX");
        p.Kaydet(PRT, null);
    }

    // ---------------- KUTU MONTAJI (Uno / Nano varyanti) ----------------
    static void KutuMontaj(bool uno)
    {
        Console.WriteLine("=== Kutu Montaj: " + (uno ? "Uno varyanti" : "Nano varyanti") + " ===");
        kilitHata = 0;
        mu = (MathUtility)sw.GetMathUtility();
        string tpl = Parca.Sablon(false);
        asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
        asm = (AssemblyDoc)asmDoc;
        asmDoc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS); Parca.RefGizle(asmDoc);

        double[] X = V(1, 0, 0), Y = V(0, 1, 0);
        Component2 cG = Ekle("13_Kutu_Govde", new Cerceve(X, Y, V(0, 0, 0)));
        asmDoc.ClearSelection2(true); cG.Select4(false, null, false); asm.FixComponent(); asmDoc.ClearSelection2(true);

        Component2 cKapak = EkleKilitle("14_Kutu_Kapak", new Cerceve(X, Y, V(0, KutuOlcu.IH, 0)), cG);
        EkleKilitle("16_Kutu_Kanal_Kapagi_Sag", new Cerceve(X, Y, V(0, KutuOlcu.KanalH, 0)), cG);
        EkleKilitle("17_Kutu_Kanal_Kapagi_Arka", new Cerceve(X, Y, V(0, KutuOlcu.KanalH, 0)), cG);
        EkleKilitle("STD_Pil_Yatagi_2x18650", new Cerceve(X, Y, V(KutuOlcu.PilMontajX, 0, -KutuOlcu.PilMontajSy)), cG);
        double lcdY = KutuOlcu.IH - KutuOlcu.LcdBezelH - KutuOlcu.LcdKartT; // 43.9
        Component2 cLcd = EkleKilitle("STD_LCD2004_I2C", new Cerceve(X, Y, V(KutuOlcu.LcdCx, lcdY, -KutuOlcu.LcdCy)), cG);
        EkleKilitle("STD_Anahtar_IC125", new Cerceve(X, Y, V(KutuOlcu.AnahtarCx, KutuOlcu.IH + KutuOlcu.KapakT, -KutuOlcu.AnahtarSy)), cG);

        if (uno)
        {
            EkleKilitle("STD_Arduino_Uno", new Cerceve(X, Y, V(KutuOlcu.UnoX0, KutuOlcu.UnoAyakH, -KutuOlcu.UnoY0)), cG);
            EkleKilitle("STD_Breadboard_170", new Cerceve(X, Y, V(KutuOlcu.BbUnoMontajX, 0, -KutuOlcu.BbUnoMontajSy)), cG);
        }
        else
        {
            EkleKilitle("15_Nano_Plakasi", new Cerceve(X, Y, V(0, KutuOlcu.UnoAyakH, 0)), cG);
            double bbNanoY = KutuOlcu.UnoAyakH + KutuOlcu.NanoPlakaT - KutuOlcu.NanoBbCepDerin; // 7.5
            EkleKilitle("STD_Breadboard_170", new Cerceve(X, Y, V(KutuOlcu.BbNanoMontajX, bbNanoY, -KutuOlcu.BbNanoMontajSy)), cG);
            double nanoY = bbNanoY + KutuOlcu.BbH + KutuOlcu.NanoPinH; // 18.5
            EkleKilitle("STD_Arduino_Nano", new Cerceve(X, Y, V(KutuOlcu.NanoMontajX, nanoY, -KutuOlcu.NanoMontajSy)), cG);
        }
        if (kilitHata > 0) Console.WriteLine("  ! " + kilitHata + " kilit eslemesi olusmadi, bilesenler sabitlendi");

        asmDoc.ForceRebuild3(false);
        asmDoc.ShowNamedView2("*Isometric", 7);
        asmDoc.ViewZoomtofit2();

        // Girisim kontrolu
        try
        {
            InterferenceDetectionMgr idm = asm.InterferenceDetectionManager;
            idm.TreatCoincidenceAsInterference = false;
            idm.TreatSubAssembliesAsComponents = true;
            idm.IncludeMultibodyPartInterferences = false;
            idm.UseTransform = true;
            object[] ints = (object[])idm.GetInterferences();
            int n = ints == null ? 0 : ints.Length;
            Console.WriteLine("Girisim sayisi: " + n);
            if (ints != null) foreach (object o in ints)
            {
                IInterference it = (IInterference)o;
                object[] comps = (object[])it.Components;
                string s = "";
                foreach (object co in comps) s += ((Component2)co).Name2 + " | ";
                Console.WriteLine(string.Format("   {0}  hacim={1:0.000} mm3", s, it.Volume * 1e9));
            }
            idm.Done();
        }
        catch (Exception gex) { Console.WriteLine("Girisim kontrolu calismadi: " + gex.Message); }

        int e2 = 0, w2 = 0;
        string ek = uno ? "Uno" : "Nano";
        string ay = Path.Combine(ASM, "00_Kutu_Montaj_" + ek + ".SLDASM");
        if (File.Exists(ay)) File.Delete(ay);
        if (!asmDoc.Extension.SaveAs(ay, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, ref e2, ref w2))
            Console.WriteLine("! montaj kaydedilemedi err=" + e2);
        int sil = (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy;
        asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_Kutu_" + ek + "_izometrik.png"), 0, sil, null, ref e2, ref w2);
        asmDoc.ShowNamedView2("*Front", 1); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_Kutu_" + ek + "_on.png"), 0, sil, null, ref e2, ref w2);
        // kapak gizli ic gorunum
        cKapak.Visible = (int)swComponentVisibilityState_e.swComponentHidden;
        cLcd.Visible = (int)swComponentVisibilityState_e.swComponentHidden;
        asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_Kutu_" + ek + "_ic.png"), 0, sil, null, ref e2, ref w2);
        asmDoc.ShowNamedView2("*Top", 5); asmDoc.ViewZoomtofit2();
        asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_Kutu_" + ek + "_ust.png"), 0, sil, null, ref e2, ref w2);
        cKapak.Visible = (int)swComponentVisibilityState_e.swComponentVisible;
        cLcd.Visible = (int)swComponentVisibilityState_e.swComponentVisible;
        asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
        Console.WriteLine("Montaj kaydedildi: " + ay);
    }

    // ---------------- R5 MENTESE ACILMA TESTI ----------------
    static void MenteseTesti()
    {
        Console.WriteLine("=== Mentese acilma testi ===");
        mu = (MathUtility)sw.GetMathUtility();
        string tpl = Parca.Sablon(false);
        double[] X = V(1, 0, 0), Y = V(0, 1, 0);
        double py = KutuOlcu.MentY, pz = -KutuOlcu.MentSy;
        double lcdY = KutuOlcu.IH - KutuOlcu.LcdBezelH - KutuOlcu.LcdKartT;
        double[] t0Kapak = V(0, KutuOlcu.IH, 0);
        double[] t0Lcd = V(KutuOlcu.LcdCx, lcdY, -KutuOlcu.LcdCy);

        double[] acilar = new double[] { 0, 30, 60, 90, 110 };
        for (int i = 0; i < acilar.Length; i++)
        {
            double aci = acilar[i];
            asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
            asm = (AssemblyDoc)asmDoc;
            asmDoc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS); Parca.RefGizle(asmDoc);

            Component2 cG = Ekle("13_Kutu_Govde", new Cerceve(X, Y, V(0, 0, 0)));
            asmDoc.ClearSelection2(true); cG.Select4(false, null, false); asm.FixComponent(); asmDoc.ClearSelection2(true);

            double phi = -aci * Math.PI / 180.0;
            double c = Math.Cos(phi), s = Math.Sin(phi);
            double[] ey = V(0, c, s);
            double ky = t0Kapak[1] - py, kz = t0Kapak[2] - pz;
            double[] tKapak = V(t0Kapak[0], py + ky * c - kz * s, pz + ky * s + kz * c);
            double ly = t0Lcd[1] - py, lz = t0Lcd[2] - pz;
            double[] tLcd = V(t0Lcd[0], py + ly * c - lz * s, pz + ly * s + lz * c);

            Ekle("14_Kutu_Kapak", new Cerceve(X, ey, tKapak));
            Ekle("STD_LCD2004_I2C", new Cerceve(X, ey, tLcd));
            double ay = KutuOlcu.IH + KutuOlcu.KapakT - py, az = -KutuOlcu.AnahtarSy - pz;
            Ekle("STD_Anahtar_IC125", new Cerceve(X, ey, V(KutuOlcu.AnahtarCx, py + ay * c - az * s, pz + ay * s + az * c)));
            asmDoc.ForceRebuild3(false);

            try
            {
                InterferenceDetectionMgr idm = asm.InterferenceDetectionManager;
                idm.TreatCoincidenceAsInterference = false;
                idm.TreatSubAssembliesAsComponents = true;
                idm.IncludeMultibodyPartInterferences = false;
                idm.UseTransform = true;
                object[] ints = (object[])idm.GetInterferences();
                int n = ints == null ? 0 : ints.Length;
                double topHacim = 0;
                if (ints != null) foreach (object o in ints) topHacim += ((IInterference)o).Volume * 1e9;
                Console.WriteLine(string.Format("  mentese aci={0}  girisim={1:0.000} ({2})", aci, topHacim, n));
                idm.Done();
            }
            catch (Exception gex) { Console.WriteLine("  mentese aci=" + aci + "  girisim kontrolu calismadi: " + gex.Message); }

            if (aci == 110)
            {
                int e3 = 0, w3 = 0;
                asmDoc.ForceRebuild3(false);
                asmDoc.ShowNamedView2("*Isometric", 7); asmDoc.ViewZoomtofit2();
                asmDoc.Extension.SaveAs(Path.Combine(ASM, "gorsel_Kutu_kapak_acik.png"), 0,
                    (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, ref e3, ref w3);
            }
            sw.CloseDoc(asmDoc.GetTitle());
        }
    }
}
