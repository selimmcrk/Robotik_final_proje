"""RAPOR.md -> RAPOR.docx (harici kutuphane yok: basit Markdown->HTML + Word COM).

Kullanim:  python md2docx.py <RAPOR.md> <RAPOR.docx>
"""
import html
import os
import re
import subprocess
import sys
import tempfile


def satir_ici(t: str) -> str:
    t = html.escape(t, quote=False)
    t = re.sub(r"`([^`]+)`", r'<code>\1</code>', t)
    t = re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", t)
    t = re.sub(r"(?<![\w*])\*(?!\s)(.+?)(?<!\s)\*(?![\w*])", r"<i>\1</i>", t)
    t = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r'<a href="\2">\1</a>', t)
    return t


def tablo(satirlar):
    hucre = lambda s: [c.strip() for c in s.strip().strip("|").split("|")]
    bas = hucre(satirlar[0])
    o = ['<table class="t"><thead><tr>' + "".join(f"<th>{satir_ici(c)}</th>" for c in bas) + "</tr></thead><tbody>"]
    for s in satirlar[2:]:
        o.append("<tr>" + "".join(f"<td>{satir_ici(c)}</td>" for c in hucre(s)) + "</tr>")
    o.append("</tbody></table>")
    return "\n".join(o)


def donustur(md: str, kok: str) -> str:
    L = md.replace("\r\n", "\n").split("\n")
    o, i = [], 0
    while i < len(L):
        s = L[i]
        if s.startswith("```"):
            j = i + 1
            while j < len(L) and not L[j].startswith("```"):
                j += 1
            o.append("<pre>" + html.escape("\n".join(L[i + 1:j])) + "</pre>")
            i = j + 1
            continue
        m = re.match(r"^(#{1,6})\s+(.*)", s)
        if m:
            n = len(m.group(1))
            if n == 2 and not any(x.startswith("<h2") for x in o):
                # ilk H2'den (Ozet) once: Icindekiler sayfasi, isaretci Word'de TOC ile degistirilir
                o.append('<p style="page-break-before:always"><b style="font-size:15pt;color:#1F3864">İçindekiler</b></p>')
                o.append("<p>[[ICINDEKILER]]</p>")
                o.append(f'<h2 style="page-break-before:always">{satir_ici(m.group(2))}</h2>')
                i += 1
                continue
            o.append(f"<h{n}>{satir_ici(m.group(2))}</h{n}>")
            i += 1
            continue
        m = re.match(r"^!\[([^\]]*)\]\(([^)]+)\)", s.strip())
        if m:
            yol = os.path.abspath(os.path.join(kok, m.group(2)))
            with open(yol, "rb") as g:   # PNG IHDR: genislik/yukseklik -> en-boy orani korunur
                b = g.read(24)
            gw, gh = int.from_bytes(b[16:20], "big"), int.from_bytes(b[20:24], "big")
            w = 620
            hh = round(w * gh / gw)
            o.append(f'<p class="img"><img src="file:///{yol.replace(os.sep, "/")}" width="{w}" height="{hh}" '
                     f'style="width:{w}px;height:{hh}px"><br><i>{html.escape(m.group(1))}</i></p>')
            i += 1
            continue
        if s.strip().startswith("|") and i + 1 < len(L) and re.match(r"^\s*\|?\s*:?-{2,}", L[i + 1]):
            j = i
            while j < len(L) and L[j].strip().startswith("|"):
                j += 1
            o.append(tablo(L[i:j]))
            i = j
            continue
        m = re.match(r"^(\s*)([-*]|\d+\.)\s+(.*)", s)
        if m:
            # liste blogu (girinti ile ic ice)
            yigin = []
            while i < len(L):
                m = re.match(r"^(\s*)([-*]|\d+\.)\s+(.*)", L[i])
                if not m:
                    if L[i].startswith("  ") and L[i].strip() and o and yigin:
                        o[-1] = o[-1][:-5] + " " + satir_ici(L[i].strip()) + "</li>"
                        i += 1
                        continue
                    break
                seviye = len(m.group(1)) // 2
                tip = "ol" if m.group(2)[0].isdigit() else "ul"
                while len(yigin) > seviye + 1 or (len(yigin) == seviye + 1 and yigin[-1] != tip):
                    o.append(f"</{yigin.pop()}>")
                while len(yigin) < seviye + 1:
                    yigin.append(tip)
                    o.append(f"<{tip}>")
                o.append(f"<li>{satir_ici(m.group(3))}</li>")
                i += 1
            while yigin:
                o.append(f"</{yigin.pop()}>")
            continue
        if s.strip() in ("---", "***"):
            i += 1
            continue
        if not s.strip():
            i += 1
            continue
        p = [s.strip()]
        i += 1
        while i < len(L) and L[i].strip() and not re.match(r"^(#|\||```|!\[|\s*([-*]|\d+\.)\s)", L[i]):
            p.append(L[i].strip())
            i += 1
        o.append("<p>" + satir_ici(" ".join(p)) + "</p>")
    css = """
    body{font-family:Calibri,sans-serif;font-size:11pt;}
    h1{font-size:20pt;color:#1F3864;} h2{font-size:15pt;color:#1F3864;margin-top:18pt;}
    h3{font-size:12.5pt;color:#2F5496;} h4{font-size:11.5pt;color:#2F5496;}
    table.t{border-collapse:collapse;margin:6pt 0;width:100%;}
    table.t th,table.t td{border:1px solid #8EA9DB;padding:2pt 4pt;font-size:9.5pt;vertical-align:top;}
    table.t th{background:#D9E2F3;font-weight:bold;}
    pre{font-family:Consolas,monospace;font-size:7pt;line-height:1.05;background:#F2F2F2;border:1px solid #BFBFBF;padding:4pt;}
    code{font-family:Consolas,monospace;font-size:9.5pt;}
    p.img{text-align:center;}
    """
    return f'<html><head><meta charset="utf-8"><style>{css}</style></head><body>\n' + "\n".join(o) + "\n</body></html>"


def main():
    src, dst = os.path.abspath(sys.argv[1]), os.path.abspath(sys.argv[2])
    with open(src, encoding="utf-8") as f:
        h = donustur(f.read(), os.path.dirname(src))
    tmp = os.path.join(tempfile.gettempdir(), "rapor_gecici.html")
    with open(tmp, "w", encoding="utf-8") as f:
        f.write(h)
    ps = rf"""
$ErrorActionPreference='Stop'
$w = New-Object -ComObject Word.Application; $w.Visible=$false; $w.DisplayAlerts=0
try {{
  $d = $w.Documents.Open('{tmp}', $false, $false, $false)
  $d.ActiveWindow.View.Type = 3
  # gorselleri belgeye gom
  foreach($s in @($d.InlineShapes)) {{ if($s.LinkFormat) {{ $s.LinkFormat.SavePictureWithDocument=$true; $s.LinkFormat.BreakLink() }} }}
  # sayfa: A4, 2 cm kenar
  $d.PageSetup.PaperSize = 7
  foreach($k in 'TopMargin','BottomMargin','LeftMargin','RightMargin'){{ $d.PageSetup.$k = 56.7 }}
  # yazi tipi: Normal ve TOC stilleri Calibri
  $d.Styles.Item(-1).Font.Name = 'Calibri'
  foreach($k in -20,-21,-22) {{ try {{ $d.Styles.Item($k).Font.Name='Calibri'; $d.Styles.Item($k).Font.Size=10.5 }} catch {{}} }}
  # tablolar: sayfaya sigsin, baslik satiri tekrar etsin, hucre paragraf bosluklari sifir
  foreach($t in @($d.Tables)) {{
    $t.AllowAutoFit=$true; $t.AutoFitBehavior(2)
    $t.Range.ParagraphFormat.SpaceBefore=0; $t.Range.ParagraphFormat.SpaceAfter=0; $t.Range.ParagraphFormat.LineSpacingRule=0
    try {{ $t.Rows.Item(1).HeadingFormat = -1 }} catch {{}}
  }}
  # Icindekiler: isaretciyi TOC ile degistir
  $r = $d.Content; $f = $r.Find
  if($f.Execute('[[ICINDEKILER]]')) {{
    $r.Text = ''
    $null = $d.TablesOfContents.Add($r, $true, 2, 3)
    $d.TablesOfContents.Item(1).Update()
  }}
  # alt bilgi: sayfa numarasi
  $ft = $d.Sections.Item(1).Footers.Item(1); $null = $ft.PageNumbers.Add(1, $true)
  $d.SaveAs2('{dst}', 16)
  "sayfa=" + $d.ComputeStatistics(2) + " tablo=" + $d.Tables.Count + " gorsel=" + $d.InlineShapes.Count
  $d.Close()
}} finally {{ $w.Quit() }}
"""
    r = subprocess.run(["powershell", "-NoProfile", "-Command", ps], capture_output=True, text=True)
    print(r.stdout.strip())
    if r.returncode != 0:
        print(r.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
