"""Tek sayfalık A4 puan tablosunu üretir.

Kullanım:  py -3 teslim/kaynak/puan_tablosu_uret.py
Çıktı   :  teslim/Puan_Tablosu_BOS.xlsx    boş şablon (repoda durur)
           teslim/Puan_Tablosu_DOLU.xlsx   doldurulacak kopya (yoksa oluşturulur; git'e girmez)
Doldurulmuş kopya kişisel veri içerir, herkese açık repoya yüklenmemelidir.
"""
import os
import shutil

from openpyxl import Workbook
from openpyxl.styles import Alignment, Border, Font, PatternFill, Side

KLASOR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BOS = os.path.join(KLASOR, "Puan_Tablosu_BOS.xlsx")
DOLU = os.path.join(KLASOR, "Puan_Tablosu_DOLU.xlsx")

PROJE = "4 Eksenli Pasif Robot Kol ile Koordinat Tablasında Mesafe ve Eksen Açısı Ölçümü"
ACIKLAMA = (
    "Motoru olmayan, elle hareket ettirilen dört eksenli bir ölçüm kolu tasarlandı, 3D yazıcıyla üretildi ve "
    "monte edildi. Kolun ucu A noktasından B noktasına götürülür; her eksendeki potansiyometre açıyı ölçer. "
    "Arduino Uno, ileri kinematikle uç konumunu hesaplar ve A–B mesafesini, Δx, Δy, Δz bileşenlerini ve eksen "
    "dönüşlerini LCD ekranda gösterir. Dört eksen kalibre edilmiştir; mesafe doğrulaması sürüyor."
)
YAZI = "Calibri"
SARI = PatternFill("solid", fgColor="FFF2A8")
GRI = PatternFill("solid", fgColor="EDEDED")
INCE = Side(style="thin", color="8C8C8C")
KUTU = Border(left=INCE, right=INCE, top=INCE, bottom=INCE)

wb = Workbook()
s = wb.active
s.title = "Puan Tablosu"
for sutun, g in zip("ABCDE", (7, 19, 25, 25, 13)):
    s.column_dimensions[sutun].width = g


def hucre(alan, metin, punto=11, kalin=False, yatay="left", dikey="center", dolgu=None, cerceve=False, sar=False, renk="1C1C1C"):
    ilk = alan.split(":")[0]
    if ":" in alan:
        s.merge_cells(alan)
    c = s[ilk]
    c.value = metin
    c.font = Font(name=YAZI, size=punto, bold=kalin, color=renk)
    c.alignment = Alignment(horizontal=yatay, vertical=dikey, wrap_text=sar, shrink_to_fit=not sar,
                            indent=1 if yatay == "left" else 0)
    for satir in s[alan] if ":" in alan else ((c,),):
        for h in satir:
            if dolgu:
                h.fill = dolgu
            if cerceve:
                h.border = KUTU


def yukseklik(satir, punto):
    s.row_dimensions[satir].height = punto


hucre("A1:E1", "[Üniversite adı]", 15, True, "center", dolgu=SARI); yukseklik(1, 24)
hucre("A2:E2", "[Fakülte adı], Elektrik-Elektronik Mühendisliği Bölümü", 11, False, "center", dolgu=SARI); yukseklik(2, 19)
yukseklik(3, 8)
hucre("A4:E4", "ROBOTİK DERSİ FİNAL PROJESİ PUAN TABLOSU", 14, True, "center", renk="A81414"); yukseklik(4, 26)
yukseklik(5, 6)

bilgi = (("Ders", "Robotik [(ders kodu)], 4. sınıf", True), ("Dönem", "[Akademik yıl ve dönem]", True),
         ("Öğretim elemanı", "[Unvanı, adı ve soyadı]", True), ("Proje adı", PROJE, False), ("Proje açıklaması", ACIKLAMA, False))
for i, (ad, deger, bos) in enumerate(bilgi):
    r = 6 + i
    hucre(f"A{r}:B{r}", ad, 11, True, cerceve=True, dolgu=GRI, dikey="center")
    hucre(f"C{r}:E{r}", deger, 10 if i == 4 else 11, i == 3, cerceve=True, dolgu=SARI if bos else None, sar=i >= 3)
    yukseklik(r, {3: 33, 4: 86}.get(i, 20))
yukseklik(11, 12)

for sutun, ad in zip("ABCDE", ("Sıra", "Öğrenci no", "Ad", "Soyad", "Puan")):
    hucre(f"{sutun}12", ad, 11, True, "center", dolgu=GRI, cerceve=True)
yukseklik(12, 22)
for n in range(1, 13):
    r = 12 + n
    hucre(f"A{r}", n, 11, False, "center", cerceve=True)
    for sutun in "BCDE":
        hucre(f"{sutun}{r}", None, 11, False, "left" if sutun in "CD" else "center", cerceve=True)
    s[f"B{r}"].number_format = "@"          # baştaki sıfırlar kaybolmasın
    yukseklik(r, 27)
yukseklik(25, 16)

hucre("A26:B26", "Tarih", 11, True, cerceve=True, dolgu=GRI)
hucre("C26", None, 11, cerceve=True)
hucre("D26:E26", "Öğretim elemanının imzası", 11, True, "center", cerceve=True, dolgu=GRI)
hucre("A27:B27", "Öğretim elemanı", 11, True, cerceve=True, dolgu=GRI)
hucre("C27", None, 11, cerceve=True)
hucre("D27:E27", None, 11, cerceve=True)
yukseklik(26, 22); yukseklik(27, 66)

# Yazdırma alanının dışındaki kullanım notu
s.column_dimensions["G"].width = 46
hucre("G1:G4", "NOT (yazdırılmaz): Sarı alanlar ile öğrenci no, ad, soyad doldurulacaktır. Yazdırmadan önce sarı "
      "dolguyu kaldırabilirsiniz. Doldurulmuş dosyayı GitHub'a yüklemeyin.", 10, sar=True, dikey="top", renk="606060")

s.sheet_view.showGridLines = False
s.print_area = "A1:E27"
s.page_setup.paperSize = s.PAPERSIZE_A4
s.page_setup.orientation = "portrait"
s.sheet_properties.pageSetUpPr.fitToPage = True
s.page_setup.fitToWidth = s.page_setup.fitToHeight = 1
s.print_options.horizontalCentered = True
m = s.page_margins
m.left = m.right = 0.6; m.top = m.bottom = 0.6; m.header = m.footer = 0.3
wb.properties.creator = wb.properties.lastModifiedBy = "Proje grubu"
wb.properties.title = "Robotik final projesi puan tablosu"
wb.save(BOS)
print("yazıldı:", BOS)
if not os.path.exists(DOLU):
    shutil.copy(BOS, DOLU)
    print("doldurulacak kopya:", DOLU)
