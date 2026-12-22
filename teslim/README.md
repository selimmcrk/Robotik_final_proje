# Teslim dosyaları

| Dosya | Ne işe yarar |
|---|---|
| [Robotik_Final_Raporu.pdf](Robotik_Final_Raporu.pdf) / [.docx](Robotik_Final_Raporu.docx) | Hocaya sunulacak final raporu |
| [Puan_Tablosu_BOS.xlsx](Puan_Tablosu_BOS.xlsx) | Tek sayfalık A4 puan tablosu, **boş şablon** |
| `kaynak/` | Raporun metni, şekilleri ve dosyaları üreten Python betikleri |

**Doldurulacak yerler:** Raporun kapağında ve puan tablosunun üst kısmında sarı alanlar vardır (üniversite, fakülte, ders kodu, dönem, öğretim elemanı; raporda ayrıca teslim tarihi).

> **Kişisel veri uyarısı:** Bu repo herkese açıktır. Öğrenci adı, numarası ya da puanı yazılmış tabloyu buraya yüklemeyin.
> Boş şablonu değil, bilgisayarınızdaki `Puan_Tablosu_DOLU.xlsx` kopyasını doldurun. Adı `Puan_Tablosu_BOS.xlsx` dışında olan
> puan tabloları `.gitignore` ile dışarıda tutulur.

**Yeniden üretmek:** Metin `kaynak/TESLIM_RAPORU.md` dosyasındadır. Değiştirdikten sonra:

```powershell
py -3 teslim\kaynak\rapor_uret.py
```

Bu komut Word ve PDF dosyalarının üzerine yazar. Word dosyasında elle yaptığınız değişiklikler kaybolur; kalıcı değişiklikleri kaynak metinde yapın.
