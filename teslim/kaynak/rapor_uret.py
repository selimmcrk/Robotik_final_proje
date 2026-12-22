"""TESLIM_RAPORU.md -> teslim/Robotik_Final_Raporu.docx ve .pdf

Kullanım:  py -3 teslim/kaynak/rapor_uret.py
Gerekenler: python-docx, Pillow, Microsoft Word (içindekiler, denklemler ve PDF için)

Kaynak metindeki özel yazımlar:
  [[metin]]                     sarı boyalı boş alan (elle doldurulacak)
  {tablo:ad} Başlık             bir sonraki tablonun numaralı başlığı; metin içinde {tablo:ad} atıf olur
  ![Başlık](a.png|b.png){id=ad w=16}   numaralı şekil; w = genişlik, h = yükseklik (cm)
  $$ ... $$                     denklem (Word doğrusal yazımı)
"""
import os
import re
import subprocess
import sys

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX
from docx.opc.constants import RELATIONSHIP_TYPE
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor
from PIL import Image

BURADA = os.path.dirname(os.path.abspath(__file__))
KOK = os.path.dirname(os.path.dirname(BURADA))
KAYNAK = os.path.join(BURADA, "TESLIM_RAPORU.md")
DOCX = os.path.join(os.path.dirname(BURADA), "Robotik_Final_Raporu.docx")
PDF = DOCX[:-5] + ".pdf"
KIRMIZI, SIYAH, GRI = RGBColor(0xA8, 0x14, 0x14), RGBColor(0x1C, 0x1C, 0x1C), RGBColor(0x60, 0x60, 0x60)
METIN_CM = 16.0
EK_ATIF = {"revizyon": "Ek B"}


# --------------------------------------------------------------------------- XML yardımcıları
def oge(ad, **oz):
    e = OxmlElement(ad)
    for k, v in oz.items():
        e.set(qn(k.replace("_", ":")), str(v))
    return e


def alan(par, komut, yer=""):
    """Word alanı (sayfa no, içindekiler)."""
    for tip in ("begin", None, "separate", "metin", "end"):
        r = par.add_run()
        if tip is None:
            t = oge("w:instrText"); t.set(qn("xml:space"), "preserve"); t.text = komut
            r._r.append(t)
        elif tip == "metin":
            r.text = yer
        else:
            r._r.append(oge("w:fldChar", w_fldCharType=tip))


def baglanti(par, metin, url):
    rid = par.part.relate_to(url, RELATIONSHIP_TYPE.HYPERLINK, is_external=True)
    h = oge("w:hyperlink"); h.set(qn("r:id"), rid)
    r = par.add_run(metin); r.font.color.rgb = RGBColor(0x1F, 0x4E, 0x8C); r.font.underline = True
    h.append(r._r); par._p.append(h)


def alt_cizgi(par, renk, kalinlik=8, bosluk=4):
    b = oge("w:pBdr"); b.append(oge("w:bottom", w_val="single", w_sz=kalinlik, w_space=bosluk, w_color=renk))
    par._p.get_or_add_pPr().append(b)


# --------------------------------------------------------------------------- metin
ATIF = {}


def atif_coz(t):
    def f(m):
        if m.group(1) == "ek":
            return EK_ATIF[m.group(2)]
        return ATIF[m.group(1) + ":" + m.group(2)]
    return re.sub(r"\{(tablo|sekil|ek):(\w+)\}", f, t)


PARCA = re.compile(r"(\[\[.+?\]\]|\*\*.+?\*\*|`[^`]+`|(?<![\w*])\*(?!\s)[^*]+?\*|https?://\S+)")


def yaz(par, t, punto=None, kalin=False):
    t = atif_coz(t).replace("\\*", "\u2217")
    for p in PARCA.split(t):
        if not p:
            continue
        if p.startswith("[["):
            r = par.add_run("[" + p[2:-2] + "]"); r.font.highlight_color = WD_COLOR_INDEX.YELLOW
        elif p.startswith("**"):
            r = par.add_run(p[2:-2]); r.bold = True
        elif p.startswith("`"):
            r = par.add_run(p[1:-1]); r.font.name = "Consolas"; r.font.size = Pt((punto or 11) - 1.5)
            continue
        elif p.startswith("http"):
            baglanti(par, p, p)
            continue
        elif p.startswith("*") and len(p) > 2:
            r = par.add_run(p[1:-1]); r.italic = True
        else:
            r = par.add_run(p)
        if punto:
            r.font.size = Pt(punto)
        if kalin:
            r.bold = True


# --------------------------------------------------------------------------- bloklar
def sayisal(h):
    return bool(re.fullmatch(r"[*≈\s]*[+−-]?[\d.,]+(\s*\+\s*\d+)?[*%\s]*|–|", h))


def tablo(d, satirlar):
    hucre = lambda s: [c.strip().replace("\x00", "|") for c in s.strip().replace("\\|", "\x00").strip("|").split("|")]
    baslik, govde = hucre(satirlar[0]), [hucre(s) for s in satirlar[2:]]
    n = len(baslik)
    sade = lambda s: re.sub(r"[*`]", "", s)
    enuzun = lambda s: max((len(k) for k in sade(s).split()), default=0)
    say = [all(sayisal(g[i]) for g in govde) and i > 0 for i in range(n)]
    ag, taban = [], []
    for i in range(n):
        u = [len(sade(g[i])) for g in govde]
        ag.append(max(6, min(34, 0.5 * max(u) + 0.5 * sum(u) / len(u)), 0.75 * len(baslik[i]) if len(baslik[i]) < 14 else 9))
        taban.append(0.45 + 0.185 * max([enuzun(baslik[i]) * 1.08] + [enuzun(g[i]) for g in govde]))
    top = sum(ag)
    gen = [max(METIN_CM * a / top, b) for a, b in zip(ag, taban)]
    fazla = sum(gen) - METIN_CM                      # tabana takılmayan sütunlardan kıs
    pay = [g - b for g, b in zip(gen, taban)]
    if fazla > 0 and sum(pay) > 0:
        gen = [g - fazla * p / sum(pay) for g, p in zip(gen, pay)]
    butun = sum(len(sade(h)) for g in govde for h in g) < 1000      # kısa tablo sayfada bölünmez
    t = d.add_table(rows=1 + len(govde), cols=n)
    t.alignment = WD_TABLE_ALIGNMENT.CENTER
    t.autofit = False
    pr = t._tbl.tblPr
    k = oge("w:tblBorders")
    for ad, sz, rk in (("top", 8, "1C1C1C"), ("bottom", 8, "1C1C1C"), ("insideH", 4, "C8C8C8")):
        k.append(oge("w:" + ad, w_val="single", w_sz=sz, w_space=0, w_color=rk))
    pr.append(k)
    m = oge("w:tblCellMar")
    for ad, w in (("top", 45), ("left", 85), ("bottom", 45), ("right", 85)):
        m.append(oge("w:" + ad, w_w=w, w_type="dxa"))
    pr.append(m)
    for i, g in enumerate(gen):
        t.columns[i].width = Cm(g)
    for si, satir in enumerate([baslik] + govde):
        r = t.rows[si]
        trp = r._tr.get_or_add_trPr(); trp.append(oge("w:cantSplit"))
        if si == 0:
            trp.append(oge("w:tblHeader"))
        for i, h in enumerate(satir):
            c = r.cells[i]; c.width = Cm(gen[i])
            p = c.paragraphs[0]
            p.paragraph_format.space_after = p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.line_spacing = 1.0
            p.paragraph_format.keep_with_next = si < len(govde) if butun else si == 0
            if say[i]:
                p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
            else:
                p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            yaz(p, h, 9.5, kalin=si == 0)
            if si == 0:
                c._tc.get_or_add_tcPr().append(oge("w:shd", w_val="clear", w_color="auto", w_fill="EDEDED"))
    b = d.add_paragraph(); b.paragraph_format.space_after = Pt(4); b.paragraph_format.line_spacing = Pt(6)


def sekil(d, baslik, yollar, oz):
    p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.keep_with_next = True
    p.paragraph_format.space_before = Pt(6); p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.line_spacing = 1.0
    for i, y in enumerate(yollar):
        yol = os.path.join(BURADA, y)
        r = p.add_run()
        s = r.add_picture(yol, height=Cm(float(oz["h"]))) if "h" in oz else r.add_picture(yol, width=Cm(float(oz["w"])))
        s._inline.docPr.set("descr", baslik)
        if i < len(yollar) - 1:
            p.add_run("  ")
    c = d.add_paragraph(style="Caption"); c.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = c.add_run(ATIF["sekil:" + oz["id"]] + ". "); r.bold = True
    yaz(c, baslik)
    c.paragraph_format.space_after = Pt(10)


def denklem(d, t):
    p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(2); p.paragraph_format.space_after = Pt(8)
    dis, ic = oge("m:oMathPara"), oge("m:oMath")
    r, m = oge("m:r"), oge("m:t")
    f = oge("w:rPr"); f.append(oge("w:rFonts", w_ascii="Cambria Math", w_hAnsi="Cambria Math")); r.append(f)
    m.set(qn("xml:space"), "preserve"); m.text = t
    r.append(m); ic.append(r); dis.append(ic); p._p.append(dis)


def liste_no(d):
    """Her numaralı liste 1'den başlasın diye yeni bir numaralandırma örneği açar."""
    num = d.part.numbering_part.element
    abs_id = None
    sid = d.styles["List Number"].element.pPr.numPr.numId.val
    for n in num.findall(qn("w:num")):
        if n.get(qn("w:numId")) == str(sid):
            abs_id = n.find(qn("w:abstractNumId")).get(qn("w:val"))
    yeni = num.add_num(int(abs_id))
    o = yeni.add_lvlOverride(0); o.add_startOverride(1)
    return yeni.numId


def kapak(d, baslik, satirlar):
    for _ in range(1):
        d.add_paragraph().paragraph_format.space_after = Pt(30)
    bilgi = [s.split(":", 1) for s in satirlar if ":" in s]
    b = {k.strip(): v.strip() for k, v in bilgi}
    for anahtar, punto in (("Üniversite", 16), ("Fakülte / Bölüm", 12)):
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(4)
        yaz(p, b.pop(anahtar), punto, kalin=punto > 12)
    p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(44); p.paragraph_format.space_after = Pt(8)
    r = p.add_run("ROBOTİK DERSİ FİNAL PROJESİ RAPORU"); r.font.size = Pt(12); r.font.color.rgb = KIRMIZI; r.bold = True
    p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.line_spacing = 1.05
    r = p.add_run(baslik); r.font.size = Pt(23); r.bold = True; r.font.color.rgb = SIYAH
    p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(18); p.paragraph_format.space_after = Pt(18)
    p.add_run().add_picture(os.path.join(KOK, "docs", "fotograflar", "kol_genel.jpg"), height=Cm(9.4))
    t = d.add_table(rows=len(b), cols=2); t.alignment = WD_TABLE_ALIGNMENT.CENTER; t.autofit = False
    for i, (k, v) in enumerate(b.items()):
        for j, (m, w) in enumerate(((k, 4.2), (v, 10.6))):
            c = t.rows[i].cells[j]; c.width = Cm(w)
            q = c.paragraphs[0]; q.paragraph_format.space_after = Pt(5); q.paragraph_format.line_spacing = 1.0
            q.alignment = WD_ALIGN_PARAGRAPH.LEFT
            yaz(q, m, 11, kalin=j == 0)


def stiller(d):
    st = d.styles
    n = st["Normal"]; n.font.name = "Calibri"; n.font.size = Pt(11); n.font.color.rgb = SIYAH
    rp = n.element.get_or_add_rPr()
    rp.rFonts.set(qn("w:eastAsia"), "Calibri")
    rp.append(oge("w:lang", w_val="tr-TR"))
    n.paragraph_format.space_after = Pt(7); n.paragraph_format.line_spacing = 1.12
    for ad, punto, once, sonra, renk in (("Heading 1", 17, 20, 8, SIYAH), ("Heading 2", 13, 12, 5, KIRMIZI)):
        s = st[ad]; s.font.name = "Calibri"; s.font.size = Pt(punto); s.font.bold = True; s.font.color.rgb = renk
        f = s.element.get_or_add_rPr().rFonts
        for a in ("asciiTheme", "hAnsiTheme", "eastAsiaTheme", "cstheme"):
            f.attrib.pop(qn("w:" + a), None)
        f.set(qn("w:hAnsi"), "Calibri"); f.set(qn("w:cs"), "Calibri")
        s.paragraph_format.space_before = Pt(once); s.paragraph_format.space_after = Pt(sonra)
        s.paragraph_format.keep_with_next = True
    c = st["Caption"]; c.font.name = "Calibri"; c.font.size = Pt(10); c.font.bold = False; c.font.color.rgb = SIYAH
    c.paragraph_format.space_after = Pt(4); c.paragraph_format.space_before = Pt(4); c.paragraph_format.line_spacing = 1.0
    for ad in ("List Bullet", "List Number"):
        st[ad].paragraph_format.space_after = Pt(4)


def uret():
    with open(KAYNAK, encoding="utf-8") as f:
        md = f.read()
    kap = re.search(r"<!-- KAPAK\n(.*?)-->", md, re.S)
    satirlar = kap.group(1).strip().split("\n")
    md = md.replace(kap.group(0), "")
    for tur, etiket, desen in (("tablo", "Tablo", r"^\{tablo:(\w+)\} "), ("sekil", "Şekil", r"^!\[.*?\{id=(\w+)")):
        for i, ad in enumerate(re.findall(desen, md, re.M), 1):
            ATIF[f"{tur}:{ad}"] = f"{etiket} {i}"
    L = md.split("\n")
    d = Document(); stiller(d)
    s = d.sections[0]
    s.page_width, s.page_height = Cm(21), Cm(29.7)
    s.left_margin = s.right_margin = Cm(2.5); s.top_margin = Cm(2.3); s.bottom_margin = Cm(2.2)
    baslik = re.match(r"# (.+)", L[0]).group(1)
    kapak(d, baslik, satirlar)
    s2 = d.add_section(WD_SECTION.NEW_PAGE)
    s2.header.is_linked_to_previous = s2.footer.is_linked_to_previous = False
    h = s2.header.paragraphs[0]; r = h.add_run("Robotik dersi final projesi: 4 eksenli pasif robot kol")
    r.font.size = Pt(9); r.font.color.rgb = GRI; alt_cizgi(h, "C8C8C8", 4)
    p = s2.footer.paragraphs[0]; p.alignment = WD_ALIGN_PARAGRAPH.CENTER; alan(p, "PAGE", "2")
    for r in p.runs:
        r.font.size = Pt(9); r.font.color.rgb = GRI
    p = d.add_paragraph(); r = p.add_run("İçindekiler"); r.bold = True; r.font.size = Pt(17)
    alan(d.add_paragraph(), 'TOC \\o "1-2" \\h \\z \\u', "İçindekiler Word'de güncellenir.")
    ilk, i, num = True, 1, None
    while i < len(L):
        x = L[i]
        if not x.strip():
            i += 1; num = None if i < len(L) and not re.match(r"\d+\. ", L[i]) else num
            continue
        if x.startswith("```"):
            j = L.index("```", i + 1)
            for k, z in enumerate(L[i + 1:j]):
                p = d.add_paragraph(); p.paragraph_format.space_after = Pt(0 if k < j - i - 2 else 8)
                p.paragraph_format.line_spacing = 1.0; p.paragraph_format.keep_with_next = k < j - i - 2
                r = p.add_run(z); r.font.name = "Consolas"; r.font.size = Pt(8.5); r.bold = k == 0
                p._p.get_or_add_pPr().append(oge("w:shd", w_val="clear", w_color="auto", w_fill="F3F3F3"))
            i = j + 1; continue
        m = re.match(r"(#{2,3}) (.+)", x)
        if m:
            h = d.add_heading(m.group(2), len(m.group(1)) - 1)
            if ilk:
                h.paragraph_format.page_break_before = True; ilk = False
            i += 1; continue
        m = re.match(r"\{tablo:(\w+)\} (.+)", x)
        if m:
            c = d.add_paragraph(style="Caption"); c.paragraph_format.keep_with_next = True
            r = c.add_run(ATIF["tablo:" + m.group(1)] + ". "); r.bold = True
            yaz(c, m.group(2)); i += 1; continue
        m = re.match(r"!\[(.+)\]\((.+?)\)\{(.+)\}", x)
        if m:
            sekil(d, m.group(1), m.group(2).split("|"), dict(k.split("=") for k in m.group(3).split()))
            i += 1; continue
        if x.startswith("$$"):
            denklem(d, x.strip()[2:-2]); i += 1; continue
        if x.startswith("|"):
            j = i
            while j < len(L) and L[j].startswith("|"):
                j += 1
            tablo(d, L[i:j]); i = j; continue
        m = re.match(r"(- |\d+\. )(.+)", x)
        if m:
            no = m.group(1) != "- "
            p = d.add_paragraph(style="List Number" if no else "List Bullet")
            if no:
                if num is None:
                    num = liste_no(d)
                np = p._p.get_or_add_pPr().get_or_add_numPr()
                np.get_or_add_ilvl().val = 0; np.get_or_add_numId().val = num
            yaz(p, m.group(2)); i += 1; continue
        p = d.add_paragraph(); yaz(p, x)
        if x.rstrip().endswith(":") or x.rstrip().endswith(":**"):
            p.paragraph_format.keep_with_next = True
        if x.startswith("\\*"):
            for r in p.runs:
                r.font.size = Pt(9)
        i += 1
    kunye(d, baslik)
    d.save(DOCX)


def kunye(d, baslik=None):
    """Belge özelliklerine kişisel ad yazılmasın."""
    c = d.core_properties
    if baslik:
        c.title = baslik
    c.author = c.last_modified_by = "Proje grubu"; c.comments = ""; c.subject = "Robotik dersi final projesi"
    c.language = "tr-TR"


def word_ile_bitir():
    ps = rf"""
$ErrorActionPreference='Stop'
$w = New-Object -ComObject Word.Application; $w.Visible=$false; $w.DisplayAlerts=0
try {{
  $d = $w.Documents.Open('{DOCX}', $false, $false, $false)
  for($i=1; $i -le $d.OMaths.Count; $i++) {{ $d.OMaths.Item($i).BuildUp() }}
  foreach($k in -20,-21) {{ $s=$d.Styles.Item($k); $s.Font.Name='Calibri'; $s.Font.Size=10.5; $s.ParagraphFormat.SpaceAfter=2 }}
  $d.Repaginate(); $d.TablesOfContents.Item(1).Update()
  $d.Save()
  $d.ExportAsFixedFormat('{PDF}', 17, $false, 0, 0, 1, 1, 0, $true, $true, 1)
  'sayfa=' + $d.ComputeStatistics(2) + ' tablo=' + $d.Tables.Count + ' sekil=' + $d.InlineShapes.Count + ' denklem=' + $d.OMaths.Count
  $d.Close($false)
}} finally {{ $w.Quit() }}
"""
    r = subprocess.run(["powershell", "-NoProfile", "-Command", ps], capture_output=True, text=True)
    print(r.stdout.strip())
    if r.returncode:
        sys.exit(r.stderr)
    d = Document(DOCX); kunye(d); d.save(DOCX)      # Word kaydederken eklediği adı sil


if __name__ == "__main__":
    uret()
    word_ile_bitir()
