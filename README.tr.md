# Sandpop

[English](README.md) · Türkçe

Sandpop, Windows'ta diğer pencerelerin üstünde duran, pixel art küçük bir kum saati.

<p align="center"><img src="docs/kum-saati.gif" width="270" alt="Kum saati ters döner, sekiz saniye akar, sonra sallanıp kırmızı yanıp söner"></p>

Bilgisayarda çalışırken belli aralıklarla bir işi kontrol etmem gerekiyordu. Vakti gelince beni o işin başına ışınlayacak bir şey lazımdı, ben de bunu yaptım.

Süreyi kurup saate tıklıyorsun, kum akmaya başlıyor. Süre bitince saat sallanıyor ve kırmızıya dönüyor. O sırada başka bir sanal masaüstündeysen seni kendi masaüstüne geri getiriyor, tam ekran video izliyor olsan bile:

<p align="center"><img src="docs/masaustu.gif" alt="Çizim animasyon: 1. masaüstünde süre kurulur, 2. masaüstünde tam ekran video açılır, süre bitince görüntü sallanan saatin olduğu 1. masaüstüne döner"></p>

İstersen saati bir pencereye de sabitleyebiliyorsun. O zaman pencereyle birlikte taşınıyor, önüne başka bir pencere gelince onunla birlikte arkada kalıyor. Süre bitince yine öne çıkıyor. O sırada başka bir masaüstündeysen pencere de onunla birlikte öne geliyor:

<p align="center"><img src="docs/sabitle.gif" alt="Çizim animasyon: saat Notlar penceresine sabitlenir, onunla birlikte taşınır, tarayıcının arkasında kalır, süre bitince sallanarak öne çıkar"></p>

Alarm sesini sen açmadıkça hiç ses çıkarmıyor. Sayım bitmeden çıkarsan bir dahaki açışında aynı saniyeden devam ediyor.

Altı teması var, her birinin alarm sesi farklı. Boyutunu da dokuz kademede değiştirebiliyorsun. Menüler Türkçe ve İngilizce.

![Altı tema: Klasik, Gece, Orman, Okyanus, Şeker ve Retro yeşil](docs/temalar.png)

## İndir

[Son sürümden](../../releases/latest) `Sandpop.exe` dosyasını indir, istediğin klasöre koy ve çift tıkla. Kurulum yok, dosya da zaten 60 KB.

İlk açışında Windows "Windows kişisel bilgisayarınızı korudu" diyebilir. Dosyayı imzalamadığım için böyle oluyor. **Ek bilgi**'ye, sonra **Yine de çalıştır**'a tıkla. İçin rahat etmezse [kendin de derleyebilirsin](#kaynak-koddan-derleme).

Ben Windows 11'de kullanıyorum. Daha eski sürümlerde de çalışabilir ama söz veremem.

## Kullanım

| Ne yapmak istiyorsun? | Nasıl? |
|---|---|
| Başlatmak, durdurmak, devam ettirmek | Saate tıkla ya da saati seçip Boşluk tuşuna bas |
| Baştan başlatmak | Copilot tuşuna bas |
| Süreyi değiştirmek | Sağ tık → **Süre** (en çok 999 dk 59 sn) |
| Temayı ya da boyutu değiştirmek | Sağ tık → **Görünüm** |
| Taşımak | Sürükle. Ekranın kenarlarına ve ortasına kendiliğinden oturur |
| Bir pencereye sabitlemek | Sağ tık → **Pencereye sabitle**, sonra pencereyi seç. Geri almak için aynı menüde **Sabitlemeyi kaldır** |
| Kapatmak | Sürüklerken çıkan çöp kutusuna bırak ya da sağ tık → **Çıkış** |

Klavyende Copilot tuşu yoksa **Ayarlar → Kısayol** kısmından başka bir tuş seç.

İki kapatma yolu arasında küçük bir fark var: Çöp kutusuna atarsan yarım kalan sayımı unutur, **Çıkış** dersen hatırlar.

## Bilmekte fayda var

**Sabitlediğin pencereyi küçültürsen** saat de gizleniyor ama saymayı sürdürüyor, süre bitince pencereyi geri açıp onun üstünde ortaya çıkıyor. Daha önce geri getirmek istersen `Sandpop.exe` dosyasını yeniden aç. Pencereyi ya da uygulamayı kapatınca sabitleme unutuluyor.

**Ayarların** exe'nin yanındaki `Sandpop.ini` dosyasında duruyor. Windows oraya yazmaya izin vermezse `%APPDATA%\Sandpop` klasörüne kaydediliyor.

**Copilot tuşu** bir klavye kancasıyla yakalanıyor, böylece bastığında Copilot açılmıyor. Kanca yalnızca o tuşa tepki veriyor, yazdıklarını kaydetmiyor. Başka bir kısayol ya da "Yok" seçersen kapanıyor, yalnızca yeni kısayol seçerken kısa süre açılıyor.

**Antivirüsün uyarı verebilir.** Exe imzasız ve klavye kancası kullanabiliyor, bazı antivirüsler bu ikisini bir arada görünce şüpheleniyor. Çalıştırmadan önce bakmak istersen kodun tamamı burada.

Uygulama internete hiç bağlanmıyor.

## Kaynak koddan derleme

Bunun için de bir şey kurman gerekmiyor, C# derleyicisi Windows'la birlikte geliyor. Proje klasöründe şunu çalıştır:

```powershell
powershell -ExecutionPolicy Bypass -File derle.ps1
```

Kodun tamamı tek dosyada: [Sandpop.cs](Sandpop.cs). Saatin çizimi, simgesi ve alarm sesleri de kodla üretiliyor.

## Nasıl yapıldı

Fikir ve kararlar benim. Kodu ve bu sayfayı Anthropic'in yapay zekâsı Claude ile birlikte hazırladım. Deneyip kontrol eden de benim.

## Lisans

[MIT](LICENSE). İstediğin gibi kullan, değiştir, paylaş. Yalnızca lisans metnini yanında tut.
