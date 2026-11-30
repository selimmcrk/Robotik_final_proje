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

    // --- Kablo kanallari (R3): agiz 3 mm (kablolar tek tek bastirilarak girer), ic 6.5 x 6 ---
    public const double KanalIcW = 6.5, KanalAgizW = 3.0, KanalDerin = 6.0, KanalDudak = 1.5;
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

    public Parca(string ad)
    {
        this.ad = ad;
        string tpl = sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplatePart);
        doc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
        if (doc == null) throw new Exception("Yeni parca acilamadi: " + tpl);
        part = (PartDoc)doc;
        sm = doc.SketchManager;
        fm = doc.FeatureManager;
        doc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS);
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

    public void Kaydet(string klasor, string stlKlasor)
    {
        try { part.SetMaterialPropertyName2("", "SOLIDWORKS Materials", "PLA"); } catch { }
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
        Kanal(p, p.Sag, false, 19, Olcu.UstRulmanUstY + 1, 0, -Olcu.GovdeR, -1, "Kablo_Kanali_Taban", 4.5);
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
        Kanal(p, p.On, false, Olcu.TaretUstY - 5, yA - 13.5, 0, hz, +1, "Kablo_Kanali_Kolon");
        Kanal(p, p.Ust, false, -Olcu.TaretR - 1, -(hz - Olcu.KanalDerin), 0, Olcu.TaretUstY, +1, "Kablo_Kanali_Taret", 5);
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
        Kanal(p, p.On, true, L - Olcu.YanakBoy - 1, L - 13.5, 0, zo, +1, "Kablo_Kanali_Yanak");
        Kanal(p, p.On, true, 24, L - 30, 0, h, +1, "Kablo_Kanali_Govde");
        p.Sk(p.On); p.Dikdortgen(L - Olcu.YanakBoy - 1, -Olcu.KanalIcW / 2, L - 30, Olcu.KanalIcW / 2);
        p.Ek(h - Olcu.KanalDerin, zo + 1, true, "Kablo_Gecis_Cebi");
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
        Kanal(p, p.On, true, 24, 40, 0, h, +1, "Kablo_Kanali");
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

    // ---------------- KABLO KANALI ----------------
    // Duz kanal: 'plane' uzerinde kanal boyunca [a0,a1], genislik ekseni merkez c; yuzey 'yuz', derinlik 'yon' (+1: normal yonunde yuzey).
    // boyX=true: kanal sketch x boyunca uzanir (genislik sketch y'de), aksi halde sketch y boyunca.
    static void Kanal(Parca p, Feature plane, bool boyX, double a0, double a1, double c, double yuz, int yon, string isim, double derin = Olcu.KanalDerin)
    {
        double wi = Olcu.KanalIcW / 2, wa = Olcu.KanalAgizW / 2;
        double dib = yuz - yon * derin, dudak = yuz - yon * Olcu.KanalDudak;
        Action<double> dik = (w) =>
        {
            if (boyX) p.Dikdortgen(a0, c - w, a1, c + w); else p.Dikdortgen(c - w, a0, c + w, a1);
        };
        p.Sk(plane); dik(wi); p.Ek(Math.Min(dib, dudak), Math.Max(dib, dudak), true, isim + "_Ic");
        p.Sk(plane); dik(wa); p.Ek(Math.Min(dudak, yuz + yon * 1.0) - (yon > 0 ? 0.1 : 0), Math.Max(dudak, yuz + yon * 1.0) + (yon < 0 ? 0.1 : 0), true, isim + "_Agiz");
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
        string tpl = sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);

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
        string tpl = sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
        asmDoc = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
        asm = (AssemblyDoc)asmDoc;
        asmDoc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, (int)swUnitSystem_e.swUnitSystem_MMGS);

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
}
