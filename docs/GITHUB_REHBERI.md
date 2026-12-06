# GitHub'a Elle Commit ve Push Rehberi

Bu rehber, projede bir değişiklik yaptığınızda bunu kendi bilgisayarınızdan GitHub'a nasıl göndereceğinizi anlatır. Komutlar **PowerShell**'de çalıştırılır. Repo: https://github.com/selimmcrk/Robotik_final_proje

## 0. Bir kez yapılacak hazırlık

1. **Git kurulu mu?** `git --version` komutu bir sürüm numarası yazmalı. Yazmıyorsa https://git-scm.com adresinden kurun.
2. **Kimliğinizi tanıtın.** Commit'lerde görünecek adı ve e-postayı ayarlayın. E-posta yerine GitHub'ın gizli "noreply" adresini kullanabilirsiniz: GitHub → Settings → Emails sayfasında yazar.
   ```powershell
   git config --global user.name "Adınız"
   git config --global user.email "kullaniciadi@users.noreply.github.com"
   ```
3. **Repoyu bilgisayara indirin.** Arkadaşlarınız için gerekli; bu bilgisayarda klasör zaten bağlı.
   ```powershell
   cd $HOME\Desktop
   git clone https://github.com/selimmcrk/Robotik_final_proje.git
   ```
   İlk push'ta tarayıcıda GitHub girişi açılır ve onaylarsınız. Repoya yazabilmek için repo sahibinin sizi **Settings → Collaborators** sayfasından davet etmiş olması gerekir.

## 1. Her değişiklikte: 5 adım

```powershell
cd "C:\Users\cirak\Desktop\Robotik_final_proje"   # 1) proje klasörüne gir
git pull                                           # 2) önce arkadaşlarının değişikliklerini al
git status                                         # 3) neyin değiştiğine bak
git add "siparis/Siparis_Takip.xlsx" RAPOR.md      # 4a) commitlenecek dosyaları seç
git commit -m "Parça listesi: LCD fiyatı güncellendi" # 4b) anlamlı bir mesajla kaydet
git push                                           # 5) GitHub'a gönder
```

- **`git pull`:** Çalışmaya başlamadan önce mutlaka çalıştırın. Arkadaşınızın gönderdiği değişiklikleri sizin klasörünüze indirir.
- **`git status`:** Değişen dosyaları gösterir. Kırmızı olanlar henüz seçilmemiş, yeşil olanlar seçilmiş dosyalardır.
- **`git add <dosya>`:** Dosyayı commit'e ekler. `git add -A` her şeyi ekler; ama önce `git status` ile neyin ekleneceğine bakın.
- **`git commit -m "..."`:** Değişikliği bir mesajla kaydeder. Bu adım yalnızca kendi bilgisayarınızda kayıt oluşturur.
- **`git push`:** Kaydı GitHub'a gönderir.

İsterseniz sonucu kontrol edin: `git log --oneline -5` son 5 commit'i listeler. GitHub sayfasında da en üstte son commit mesajınız görünmelidir.

## 2. İyi commit mesajı
- Mesaj neyin ve neden değiştiğini söylesin. Örnekler: `Kutu: LCD ayak yüksekliği 9.5 → 10 mm (ölçüldü)`, `Firmware: LCD'ye AB mesafesi yazdırma eklendi`.
- "güncelleme", "düzeltme", "asdf" gibi mesajlardan kaçının.
- Bir commit'te tek bir konu olsun. Kutuyu ve firmware'i değiştirdiyseniz iki ayrı commit yapın.

## 3. Sürüm (versiyon) yükseltme
Kayda değer bir değişiklikten sonra sürümü yükseltin:
1. `VERSION` dosyasındaki numarayı artırın (ör. `1.1.0` → `1.2.0`).
2. `CHANGELOG.md` dosyasının en üstüne yeni sürümün başlığını ve maddelerini yazın.
3. Commit'leyip etiketleyin ve gönderin:
   ```powershell
   git add VERSION CHANGELOG.md
   git commit -m "Sürüm 1.2.0: <kısa özet>"
   git tag -a v1.2.0 -m "v1.2.0 - <kısa özet>"
   git push --follow-tags
   ```
4. GitHub'da **Releases → Draft a new release** sayfasına gidin, etiketi (`v1.2.0`) seçin, CHANGELOG'daki maddeleri yapıştırıp yayınlayın.

Numara şöyle yükseltilir:
- **1.1.0 → 2.0.0:** Kolun yapısı ya da kinematiği değişti.
- **1.1.0 → 1.2.0:** Yeni parça ya da özellik eklendi.
- **1.1.0 → 1.1.1:** Küçük düzeltme ya da belge güncellemesi.

## 4. Sık karşılaşılan durumlar

| Durum | Ne yapmalı |
|---|---|
| `git push` "rejected … fetch first" diyor | Arkadaşınız sizden önce göndermiş. `git pull` yapın, sonra tekrar `git push`. |
| `git pull` "CONFLICT" diyor | İkiniz aynı dosyanın aynı yerini değiştirmişsiniz. Dosyayı açın; `<<<<<<<`, `=======` ve `>>>>>>>` arasındaki iki sürümden doğrusunu bırakıp işaretleri silin. Sonra `git add <dosya>` ve `git commit` yapın. |
| SolidWorks dosyaları (.SLDPRT/.SLDASM) çakıştı | Bu dosyalar birleştirilemez. Hangisinin doğru olduğuna karar verin: `git checkout --theirs <dosya>` arkadaşınızınkini, `git checkout --ours <dosya>` sizinkini alır. En iyisi modeli `RobotKolUretec.exe` ile yeniden üretmektir. |
| Yanlış dosyayı `git add` ile ekledim | `git restore --staged <dosya>` (dosyadaki değişiklik silinmez) |
| Son commit mesajını yanlış yazdım (henüz push etmedim) | `git commit --amend -m "doğru mesaj"` |
| Bir dosyadaki değişikliği tamamen geri almak istiyorum | `git restore <dosya>`. **Dikkat:** kaydedilmemiş değişiklik kalıcı olarak silinir. |

## 5. Dikkat
- **SolidWorks dosyaları:** Bir parçayı SolidWorks'te açıp kapatmak bile dosyayı "değişmiş" gösterebilir. Gerçekten değiştirmediyseniz commit'e eklemeyin; değişikliği `git restore <dosya>` ile geri alın.
- **Model değişiklikleri:** Modeli değiştirmenin doğru yolu `cad/uretec/RobotKolUretec.cs` dosyasındaki `Olcu` / `KutuOlcu` değerleri ve `RobotKolUretec.exe` komutudur. Böylece kod ve çizim birbiriyle uyumlu kalır.
- **Repo herkese açık:** Şifre, kişisel bilgi, adres ya da telefon gibi bilgileri dosyalara yazıp göndermeyin.
- **Görsel arayüz isteyenler için:** GitHub Desktop (https://desktop.github.com) aynı işlemleri düğmelerle yapar. Pull, commit ve push burada da aynı mantıkla çalışır.
