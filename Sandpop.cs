using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

[assembly: System.Reflection.AssemblyTitle("Sandpop")]
[assembly: System.Reflection.AssemblyProduct("Sandpop")]
// Windows kütüphaneleri yalnızca System32'den yüklenir; exe'nin yanına konmuş sahte bir DLL çalışmaz.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

public enum Durum { Hazir, Akiyor, Durdu, Caliyor, Bitti }

public static class Dil
{
    public static bool Ingilizce;
    public static string T(string tr, string en) { return Ingilizce ? en : tr; }
}

public enum Dalga { Sinus, Ucgen, Kare, Darbe }

public class Tema
{
    // Alarm sesi: Ezgi MIDI nota numaralarıdır (0: es), Vuru bir notanın süresi (ms),
    // Kayma nota boyunca kaç yarım ton tizleştiği.
    public Dalga Dalga;
    public int[] Ezgi;
    public int Vuru, Kayma;

    public string Kod, Tr, En;
    public int Dis, HalkaAcik, Halka, HalkaKoyu, Zemin, Uyari, CamIci, CamAcik, CamKoyu;
    public int KapakAcik, KapakKoyu, Kum, KumKoyu, Yazi, YaziSoluk;

    public static readonly Tema[] Hepsi = {
        new Tema { Kod = "klasik", Tr = "Klasik", En = "Classic",
            Dis = 0x2A1810, HalkaAcik = 0xF5CD75, Halka = 0xCF9142, HalkaKoyu = 0x9A5E2A, Zemin = 0x1F2140, Uyari = 0x7A2438,
            CamIci = 0x3A4A70, CamAcik = 0xD6F1FA, CamKoyu = 0x86B9D1, KapakAcik = 0xC9824A, KapakKoyu = 0x7E4526,
            Kum = 0xF6CB5C, KumKoyu = 0xD9963A, Yazi = 0xFFFFFF, YaziSoluk = 0x8E92B8,
            Dalga = Dalga.Ucgen, Vuru = 85, Ezgi = new[] { 84, 0, 84, 0, 84, 0, 84 } },          // çalar saat
        new Tema { Kod = "gece", Tr = "Gece", En = "Night",
            Dis = 0x0B0B12, HalkaAcik = 0xC9CEDC, Halka = 0x8A90A6, HalkaKoyu = 0x525870, Zemin = 0x12131C, Uyari = 0x5A1E3C,
            CamIci = 0x2A2D40, CamAcik = 0xE6E9F5, CamKoyu = 0x9AA0B8, KapakAcik = 0x6E7490, KapakKoyu = 0x3F4459,
            Kum = 0xC7B6FF, KumKoyu = 0x9A83E0, Yazi = 0xFFFFFF, YaziSoluk = 0x7C8098,
            Dalga = Dalga.Sinus, Vuru = 420, Ezgi = new[] { 69, 76 } },                          // yavaş ve yumuşak
        new Tema { Kod = "orman", Tr = "Orman", En = "Forest",
            Dis = 0x14200F, HalkaAcik = 0xB9D47A, Halka = 0x7FA650, HalkaKoyu = 0x4A6B33, Zemin = 0x1B2E22, Uyari = 0x7A3A1E,
            CamIci = 0x2F4D3A, CamAcik = 0xE2F5DC, CamKoyu = 0x9CC7A0, KapakAcik = 0xA8733F, KapakKoyu = 0x6B4423,
            Kum = 0xF2D06B, KumKoyu = 0xCF9C3C, Yazi = 0xFFFFFF, YaziSoluk = 0x84A68C,
            Dalga = Dalga.Ucgen, Vuru = 210, Ezgi = new[] { 79, 76, 0, 79, 76 } },               // guguk kuşu
        new Tema { Kod = "okyanus", Tr = "Okyanus", En = "Ocean",
            Dis = 0x0A1A2B, HalkaAcik = 0x8FE3F0, Halka = 0x3FA7C9, HalkaKoyu = 0x1F6690, Zemin = 0x0E2A47, Uyari = 0x8A2F45,
            CamIci = 0x1D4A6E, CamAcik = 0xDDFBFF, CamKoyu = 0x8CCBE0, KapakAcik = 0xF08A6B, KapakKoyu = 0xB4533F,
            Kum = 0xFFE3A3, KumKoyu = 0xE0B56B, Yazi = 0xFFFFFF, YaziSoluk = 0x7FA6C4,
            Dalga = Dalga.Sinus, Vuru = 130, Kayma = 7, Ezgi = new[] { 72, 79, 0, 76, 83 } },    // su damlaları
        new Tema { Kod = "seker", Tr = "Şeker", En = "Candy",
            Dis = 0x4A1F3D, HalkaAcik = 0xFFC9E3, Halka = 0xF58BBE, HalkaKoyu = 0xB8548C, Zemin = 0x5B2A55, Uyari = 0xC22E5E,
            CamIci = 0x83457C, CamAcik = 0xFFF0FA, CamKoyu = 0xE3A8D6, KapakAcik = 0x9BE8D8, KapakKoyu = 0x55B0A5,
            Kum = 0xFFE27A, KumKoyu = 0xFFAF5C, Yazi = 0xFFFFFF, YaziSoluk = 0xC897C2,
            Dalga = Dalga.Darbe, Vuru = 95, Ezgi = new[] { 72, 76, 79, 84, 79, 84 } },           // neşeli tırmanış
        new Tema { Kod = "retro", Tr = "Retro yeşil", En = "Retro green",
            Dis = 0x0F380F, HalkaAcik = 0x9BBC0F, Halka = 0x8BAC0F, HalkaKoyu = 0x306230, Zemin = 0x0F380F, Uyari = 0x306230,
            CamIci = 0x24501F, CamAcik = 0x9BBC0F, CamKoyu = 0x8BAC0F, KapakAcik = 0x8BAC0F, KapakKoyu = 0x4B7A1E,
            Kum = 0x9BBC0F, KumKoyu = 0x7A9C10, Yazi = 0x9BBC0F, YaziSoluk = 0x6B8F12,
            Dalga = Dalga.Kare, Vuru = 90, Ezgi = new[] { 83, 88, 88, 0, 83, 88, 88 } } };       // el konsolu

    public static Tema Bul(string kod) { return Hepsi.FirstOrDefault(t => t.Kod == kod) ?? Hepsi[0]; }
}

// Pixel art çizimi: her şey N x N'lik küçük bir ızgaraya çizilir, sonra büyütülür.
public static class Cizici
{
    public const int N = 45;
    // Ölçüler, saat hangi açıda olursa olsun çembere en az bir piksel uzak kalacak şekilde seçildi.
    const int CX = 22, CamUst = 10, KapakYari = 8, YaziUst = 32;
    const double DonmeY = 18.5, IcYaricap = 19.4;

    // Üst haznenin satır satır yarı genişliği (alt hazne bunun aynasıdır).
    static readonly int[] Yari = { 6, 6, 6, 5, 4, 3, 2, 1, 0 };
    static readonly int Satir = Yari.Length;
    static readonly List<Point> UstKum = new List<Point>();  // boşalma sırasıyla
    static readonly List<Point> AltKum = new List<Point>();  // dolma sırasıyla

    static readonly string[] Rakam = {
        "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001",
        "111100111001111", "111100111101111", "111001010010010", "111101111101111", "111101111001111" };

    static Cizici()
    {
        for (int i = 0; i < Satir; i++)
            for (int dx = -Yari[i]; dx <= Yari[i]; dx++)
            {
                if (i > 0) UstKum.Add(new Point(CX + dx, CamUst + i));
                AltKum.Add(new Point(CX + dx, CamUst + 2 * Satir - 1 - i));
            }
        UstKum = UstKum.OrderBy(p => p.Y + 0.45 * Math.Abs(p.X - CX)).ToList();
        AltKum = AltKum.OrderBy(p => -p.Y + 0.55 * Math.Abs(p.X - CX)).ToList();
    }

    static int Renk(int rgb) { return unchecked((int)0xFF000000) | rgb; }

    static int KumRengi(Tema t, Point p) { return Renk((p.X * 7 + p.Y * 13) % 5 == 0 ? t.KumKoyu : t.Kum); }

    static int[] SaatCiz(Tema t, double kalan, bool akiyor, int kare)
    {
        var g = new int[N * N];
        int alt = CamUst + 2 * Satir;   // alt kapağın ilk satırı
        for (int i = 0; i < 2 * Satir; i++)
        {
            int y = CamUst + i, w = Yari[i < Satir ? i : 2 * Satir - 1 - i];
            for (int dx = -w; dx <= w; dx++) g[y * N + CX + dx] = Renk(t.CamIci);
            g[y * N + CX - w - 1] = Renk(t.CamAcik);
            g[y * N + CX + w + 1] = Renk(t.CamKoyu);
        }
        for (int dx = -KapakYari; dx <= KapakYari; dx++)
        {
            g[(CamUst - 2) * N + CX + dx] = g[alt * N + CX + dx] = Renk(t.KapakAcik);
            g[(CamUst - 1) * N + CX + dx] = g[(alt + 1) * N + CX + dx] = Renk(t.KapakKoyu);
        }

        int toplam = UstKum.Count;
        int ustte = (int)Math.Ceiling(Math.Max(0, Math.Min(1, kalan)) * toplam);
        for (int i = toplam - ustte; i < toplam; i++)
            g[UstKum[i].Y * N + UstKum[i].X] = KumRengi(t, UstKum[i]);
        int tepe = alt;
        for (int i = 0; i < toplam - ustte; i++)
        {
            g[AltKum[i].Y * N + AltKum[i].X] = KumRengi(t, AltKum[i]);
            if (AltKum[i].X == CX) tepe = Math.Min(tepe, AltKum[i].Y);
        }
        if (akiyor)
            for (int y = CamUst + Satir - 1; y < tepe; y++)
                if (((y - kare) % 4 + 4) % 4 != 0) g[y * N + CX] = Renk(t.Kum);

        // Cam parıltısı
        g[(CamUst + 1) * N + CX - 5] = g[(CamUst + 2) * N + CX - 5] = Renk(t.CamAcik);
        g[(alt - 3) * N + CX - 5] = Renk(t.CamAcik);
        return g;
    }

    // Tam kat olmayan boylarda önce bir üst tam kata büyütüp sonra küçültür;
    // böylece pikseller eşit kalır, yalnızca kenarları hafifçe yumuşar.
    public static void Buyut(Graphics g, Bitmap bmp, int boy)
    {
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        int kaynak = bmp.Width;
        if (boy % kaynak == 0) { g.DrawImage(bmp, new Rectangle(0, 0, boy, boy)); return; }
        int ara = (boy / kaynak + 1) * kaynak;
        using (var b = new Bitmap(ara, ara, PixelFormat.Format32bppPArgb))
        {
            using (var ag = Graphics.FromImage(b))
            {
                ag.PixelOffsetMode = PixelOffsetMode.Half;
                ag.InterpolationMode = InterpolationMode.NearestNeighbor;
                ag.DrawImage(bmp, new Rectangle(0, 0, ara, ara));
            }
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.DrawImage(b, new Rectangle(0, 0, boy, boy));
        }
    }

    // Resmin saydam olmayan yerlerinden pencere biçimi çıkarır (satır satır, dolu parçalarla).
    public static Region Bolge(Bitmap bmp, int boy)
    {
        int n = bmp.Width;
        var bolge = new Region();
        bolge.MakeEmpty();
        for (int y = 0; y < n; y++)
        {
            int ust = y * boy / n, alt = (y + 1) * boy / n;
            for (int x = 0; x < n; x++)
            {
                if (bmp.GetPixel(x, y).A == 0) continue;
                int bas = x;
                while (x < n && bmp.GetPixel(x, y).A != 0) x++;
                // Sağ kenar solun aynası olacak şekilde yuvarlanır.
                int sol = bas * boy / n, sag = boy - (n - x) * boy / n;
                bolge.Union(new Rectangle(sol, ust, sag - sol, alt - ust));
            }
        }
        return bolge;
    }

    public const int CopN = 31, CopAgzi = 15;

    // Çerçevesiz, tek renk bir çöp kutusu.
    // kapak 0: kapalı, 1: aralık (saat üstünde bekliyor), 2: açık ve kırmızı (bırakınca kapanır)
    public static Bitmap CopCiz(Tema t, int kapak)
    {
        const int o = CopN / 2;
        int renk = kapak == 2 ? 0xE05252 : t.CamAcik;
        var p = new int[CopN, CopN];
        for (int y = CopAgzi + 1; y <= 26; y++)
            for (int dx = -5; dx <= 5; dx++)
                p[o + dx, y] = Math.Abs(dx) == 2 && y > CopAgzi + 2 && y < 25 ? t.Dis : renk;
        int k = CopAgzi - 1 - (kapak == 2 ? 7 : kapak);
        for (int dx = -7; dx <= 7; dx++) p[o + dx, k] = renk;
        for (int dx = -2; dx <= 2; dx++) p[o + dx, k - 1] = renk;

        // Her zeminde seçilsin diye çevresine bir piksellik koyu hat çekilir.
        var b = new Bitmap(CopN, CopN, PixelFormat.Format32bppArgb);
        for (int y = 0; y < CopN; y++)
            for (int x = 0; x < CopN; x++)
                if (p[x, y] != 0) b.SetPixel(x, y, Color.FromArgb(Renk(p[x, y])));
                else if ((x > 0 && p[x - 1, y] != 0) || (x < CopN - 1 && p[x + 1, y] != 0) || (y > 0 && p[x, y - 1] != 0) || (y < CopN - 1 && p[x, y + 1] != 0))
                    b.SetPixel(x, y, Color.FromArgb(Renk(t.Dis)));
        return b;
    }

    public static Bitmap Ciz(Tema t, double kalan, int saniye, Durum durum, double aci, int kare)
    {
        var p = new int[N * N];
        bool uyari = durum == Durum.Caliyor && (kare / 3) % 2 == 0;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double r = Math.Sqrt((x - CX) * (x - CX) + (y - CX) * (y - CX));
                if (r > 22.4) continue;
                int c;
                if (r > 21.3) c = t.Dis;
                else if (r > IcYaricap) c = x + y < N - 8 ? t.HalkaAcik : x + y > N + 8 ? t.HalkaKoyu : t.Halka;
                else c = uyari ? t.Uyari : t.Zemin;
                p[y * N + x] = Renk(c);
            }

        var s = SaatCiz(t, kalan, durum == Durum.Akiyor, kare);
        double cos = Math.Cos(aci), sin = Math.Sin(aci);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double dx = x - CX, dy = y - DonmeY;
                int kx = (int)Math.Round(CX + dx * cos + dy * sin);
                int ky = (int)Math.Round(DonmeY - dx * sin + dy * cos);
                if (kx < 0 || ky < 0 || kx >= N || ky >= N) continue;
                if (s[ky * N + kx] != 0) p[y * N + x] = s[ky * N + kx];
            }

        string yazi = (saniye / 60).ToString("00") + ":" + (saniye % 60).ToString("00");
        int gen = yazi.Sum(ch => ch == ':' ? 2 : 4) - 1, px = CX - gen / 2;
        int renk = Renk(durum == Durum.Akiyor || durum == Durum.Caliyor ? t.Yazi : t.YaziSoluk);
        foreach (char ch in yazi)
        {
            if (ch == ':')
            {
                p[(YaziUst + 1) * N + px] = p[(YaziUst + 3) * N + px] = renk;
                px += 2;
                continue;
            }
            for (int i = 0; i < 15; i++)
                if (Rakam[ch - '0'][i] == '1') p[(YaziUst + i / 3) * N + px + i % 3] = renk;
            px += 4;
        }

        var bmp = new Bitmap(N, N, PixelFormat.Format32bppArgb);
        var d = bmp.LockBits(new Rectangle(0, 0, N, N), ImageLockMode.WriteOnly, bmp.PixelFormat);
        Marshal.Copy(p, 0, d.Scan0, p.Length);
        bmp.UnlockBits(d);
        return bmp;
    }
}

public class Ayarlar
{
    public const int Copilot = -1, KisayolYok = 0;

    // Ayarlar exe'nin yanındaki küçük bir dosyada tutulur. Exe yazılamayan bir klasördeyse
    // (ör. Program Files) kullanıcının AppData klasörüne geçilir.
    static readonly string ExeYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sandpop.ini");
    static readonly string Yol = Yazilabilir(ExeYolu) ? ExeYolu
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Sandpop", "Sandpop.ini");

    static bool Yazilabilir(string yol)
    {
        try
        {
            using (new FileStream(yol, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite)) return true;
        }
        catch (UnauthorizedAccessException) { return false; }
        // Dosyayı o an başka bir program tutuyorsa (32) klasör yine de yazılabilirdir.
        catch (IOException e) { return (Marshal.GetHRForException(e) & 0xFFFF) == 32; }
    }

    public const int KademeSayisi = 9;
    public int Sure = 300;
    public bool Ses;                   // kullanıcı açmadıkça sessizdir
    public int Kalan;                  // yarım kalan sayımın saniyesi, 0: yok
    public bool Akiyordu;              // kapanırken sayıyor muydu, duruyor muydu
    public int Kademe;                 // 1 ile KademeSayisi arası; 0: ekrana göre seçilir
    public int EskiBoyut = 2;          // ilk sürümlerin boyut ayarı, Kademe yoksa ondan hesaplanır

    // Her kademe bir öncekinden aynı oranda (yaklaşık %26) büyüktür: 57, 71, 90, 113 ... 360 piksel.
    public static int KademeBoyu(int kademe) { return (int)Math.Round(90 * Math.Pow(2, (kademe - 3) / 3.0)); }

    public static int EnYakinKademe(double boy)
    {
        return Enumerable.Range(1, KademeSayisi).OrderBy(k => Math.Abs(Math.Log(KademeBoyu(k) / boy))).First();
    }
    public bool KisayolDurdurur;
    public int Kisayol = Copilot;      // Copilot, KisayolYok ya da Keys değeri (Ctrl/Alt/Shift dahil)
    public string TemaKodu = "klasik";
    public string DilKodu = "";        // boş: Windows'un dili
    public string Ekran = "";          // boş: ana monitör
    public int X = 5000, Y = 0;        // monitördeki yer, on binde (0 sol/üst, 10000 sağ/alt)

    public Ayarlar()
    {
        try
        {
            foreach (var satir in File.ReadAllLines(File.Exists(Yol) ? Yol : ExeYolu))
            {
                var a = satir.Split(new[] { '=' }, 2);
                if (a.Length != 2) continue;
                int v;
                bool sayi = int.TryParse(a[1], out v);
                switch (a[0])
                {
                    case "tema": TemaKodu = a[1]; break;
                    case "dil": DilKodu = a[1]; break;
                    case "ekran": Ekran = a[1]; break;
                    case "sure": if (sayi) Sure = Math.Max(1, Math.Min(Pencere.EnUzun, v)); break;
                    case "boyut": if (sayi) EskiBoyut = Math.Max(2, Math.Min(4, v)); break;
                    case "olcek": if (v > 0) Kademe = EnYakinKademe(v * Cizici.N); break;   // eski adı
                    case "kademe": if (sayi) Kademe = Math.Max(0, Math.Min(KademeSayisi, v)); break;
                    case "copilotdurdurur":   // ilk sürümdeki adı
                    case "kisayoldurdurur": KisayolDurdurur = v == 1; break;
                    case "kisayol": if (sayi) Kisayol = v; break;
                    case "ses": Ses = v == 1; break;
                    case "kalan": if (sayi) Kalan = Math.Max(0, v); break;
                    case "akiyordu": Akiyordu = v == 1; break;
                    case "x": if (sayi) X = Math.Max(0, Math.Min(10000, v)); break;
                    case "y": if (sayi) Y = Math.Max(0, Math.Min(10000, v)); break;
                }
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        DiliUygula();
    }

    public void DiliUygula()
    {
        string kod = DilKodu != "" ? DilKodu : System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        Dil.Ingilizce = kod != "tr";
    }

    public void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Yol));
            File.WriteAllLines(Yol, new[] {
                "sure=" + Sure, "kalan=" + Kalan, "akiyordu=" + (Akiyordu ? 1 : 0),
                "kademe=" + Kademe, "tema=" + TemaKodu, "ses=" + (Ses ? 1 : 0), "dil=" + DilKodu,
                "kisayol=" + Kisayol, "kisayoldurdurur=" + (KisayolDurdurur ? 1 : 0),
                "ekran=" + Ekran, "x=" + X, "y=" + Y });
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

public class Pencere : Form
{
    public const int EnUzun = 999 * 60 + 59;
    const double DonmeSuresi = 0.55;
    const int SallanmaSuresi = 60;   // saniye; sonra alarm sakinleşir, yalnızca kırmızı bekler
    const string MasaustuAnahtari = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VirtualDesktops";
    // İkinci kez açılan kopya, açık olan saate bu iletiyle haber verir.
    public static readonly uint BurayaGelIletisi = Native.RegisterWindowMessage("Sandpop_BurayaGel");

    readonly Ayarlar ayar = new Ayarlar();
    readonly Stopwatch gecen = new Stopwatch();
    readonly Stopwatch kayitYasi = Stopwatch.StartNew();
    double oncekiGecen;     // saat kapanmadan önce akmış olan saniyeler
    bool sakin, atildi;
    string ilkEkran;        // sürüklemeden önceki yer
    int ilkX, ilkY;
    readonly Stopwatch durumSaati = Stopwatch.StartNew();
    readonly Stopwatch donme = new Stopwatch();
    readonly Stopwatch kancaYasi = Stopwatch.StartNew();
    readonly Timer timer = new Timer { Interval = 1000 };
    readonly Native.HookProc kancaProc;   // çöp toplayıcı silmesin diye alan olarak tutulur
    IntPtr kanca;
    Native.IVirtualDesktopManager masaustleri;
    Durum durum = Durum.Hazir;
    double donmeKalan;
    int kare, olcek, gecisDenemesi;
    bool copilotBasili, kisayolCalisiyor;
    Form yakalama;          // açıkken yeni kısayol bekleniyor
    bool basili, surukleniyor;
    Point basilanNokta, tutmaFarki, sonImlec, ilkOrta;
    CopKutusu cop;                      // yalnızca sürüklerken var
    readonly Stopwatch copUstunde = new Stopwatch();
    readonly Stopwatch kapanma = new Stopwatch();
    Point yer;
    IntPtr hedef;               // saatin sabitlendiği pencere, yoksa sıfır
    Rectangle hedefAlani;       // o pencerenin son bilinen yeri; simge durumundayken değişmez
    int hedefX, hedefY;         // pencere içindeki yer, ayar.X ve ayar.Y gibi on binde
    readonly List<IntPtr> izleyiciler = new List<IntPtr>();
    readonly Native.OlayProc olayProc;    // çöp toplayıcı silmesin diye alan olarak tutulur

    public Pencere()
    {
        kancaProc = Kanca;
        olayProc = PencereOlayi;
        Text = "Sandpop";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        DoubleBuffered = true;
        KeyPreview = true;
        // Görev çubuğunda görünmeyen pencereler bütün sanal masaüstlerinde çıkar;
        // saatin tek masaüstünde kalması için bu açık olmalı.
        ShowInTaskbar = true;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (ArgumentException) { }
        try { masaustleri = (Native.IVirtualDesktopManager)new Native.VirtualDesktopManager(); }
        catch (COMException) { }

        ContextMenuStrip = new ContextMenuStrip();
        ContextMenuStrip.Opening += (s, e) => { MenuDoldur(); e.Cancel = false; };
        Yerlestir();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += EkranDegisti;

        timer.Tick += (s, e) => Adim();
        timer.Start();

        // Geçen sefer yarım kalan sayım kaldığı yerden sürer.
        if (ayar.Kalan > 0 && ayar.Kalan <= ayar.Sure)
        {
            oncekiGecen = ayar.Sure - ayar.Kalan;
            DurumaGec(ayar.Akiyordu ? Durum.Akiyor : Durum.Durdu);
        }
    }

    void Kaydet()
    {
        bool yarim = !atildi && (durum == Durum.Akiyor || durum == Durum.Durdu);
        ayar.Kalan = yarim ? (int)Math.Ceiling(KalanSaniye) : 0;
        ayar.Akiyordu = yarim && durum == Durum.Akiyor;
        ayar.Kaydet();
        kayitYasi.Restart();
    }

    void EkranDegisti(object s, EventArgs e) { BeginInvoke((Action)Yerlestir); }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        KisayolKur();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        IzlemeyiBirak();
        Ses.Sus();
        Kaydet();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= EkranDegisti;
        KisayolBirak();
        base.OnFormClosed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312) KisayolaBasildi();   // WM_HOTKEY
        else if (m.Msg == BurayaGelIletisi) { SabitlemeyiKaldir(); BuMasaustuneTasi(); OneGetir(); }
        base.WndProc(ref m);
        // WM_WINDOWPOSCHANGED: Windows etkinleşen saati öne alınca saat penceresinin sırasına döner.
        // Bayrakta 4 (SWP_NOZORDER) varsa sırası değişmemiştir.
        if (m.Msg == 0x47 && Sabitli && (Marshal.ReadInt32(m.LParam, 2 * IntPtr.Size + 16) & 4) == 0) BeginInvoke((Action)HedefeUy);
    }

    // ---- Görünüm ----

    Tema Gorunum { get { return Tema.Bul(ayar.TemaKodu); } }

    void Yerlestir()
    {
        if (ayar.Kademe == 0)
            using (var g = CreateGraphics())
                ayar.Kademe = Ayarlar.EnYakinKademe(Cizici.N * Math.Round(ayar.EskiBoyut * g.DpiX / 96.0));
        int boy = Ayarlar.KademeBoyu(ayar.Kademe);
        olcek = Math.Max(1, (int)Math.Round(boy / (double)Cizici.N));
        // Kayıtlı monitör takılı değilse ana monitör kullanılır; kayıt silinmez, geri takılınca oraya döner.
        yer = Sabitli ? AlandakiYer(hedefAlani, hedefX, hedefY)
            : AlandakiYer((Screen.AllScreens.FirstOrDefault(s => s.DeviceName == ayar.Ekran) ?? Screen.PrimaryScreen).WorkingArea, ayar.X, ayar.Y);
        Boyutla(new Rectangle(yer, new Size(boy, boy)));
    }

    Point AlandakiYer(Rectangle alan, int x, int y)
    {
        int boy = Ayarlar.KademeBoyu(ayar.Kademe);
        return new Point(alan.Left + (int)Math.Round((alan.Width - boy) * x / 10000.0),
                         alan.Top + (int)Math.Round((alan.Height - boy) * y / 10000.0));
    }

    void Boyutla(Rectangle r)
    {
        // Eski boydaki görüntü yeni pencereye kopyalanmasın (0x100), yoksa saat kesik görünür.
        Native.SetWindowPos(Handle, IntPtr.Zero, r.X, r.Y, r.Width, r.Height, 0x100 | 0x10 | 0x4);
        using (var bmp = Cizici.Ciz(Gorunum, 1, 0, Durum.Hazir, 0, 0)) Region = Cizici.Bolge(bmp, r.Width);
        Refresh();   // sırasını beklemeden hemen çiz
    }

    double KalanSaniye { get { return Math.Max(0, ayar.Sure - oncekiGecen - gecen.Elapsed.TotalSeconds); } }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        double kalan = KalanSaniye, oran = kalan / ayar.Sure, aci = 0;
        if (donme.IsRunning)
        {
            double t = Math.Min(1, donme.Elapsed.TotalSeconds / DonmeSuresi);
            aci = Math.PI * t * t * (3 - 2 * t);
            oran = donmeKalan;
        }
        else if (durum == Durum.Caliyor && !sakin)
            aci =0.32 * Math.Sin(durumSaati.Elapsed.TotalSeconds * 22);

        // Çalarken 0. kare kırmızıdır; sakinleşen saat hep o karede kalır.
        using (var bmp = Cizici.Ciz(Gorunum, oran, (int)Math.Ceiling(kalan), durum, aci, sakin ? 0 : kare))
        {
            e.Graphics.Clear(C(Gorunum.Dis));
            Cizici.Buyut(e.Graphics, bmp, ClientSize.Width);
        }
    }

    // ---- Çalışma ----

    void DurumaGec(Durum d)
    {
        durum = d;
        sakin = false;
        durumSaati.Restart();
        if (d == Durum.Akiyor) gecen.Start(); else gecen.Stop();
        HiziAyarla();
        AlarmSesi();
        Location = yer;
        Invalidate();
        Kaydet();
        HedefeUy();   // çalan saat öne çıkar, susturulan saat penceresine döner
    }

    void AlarmSesi()
    {
        if (ayar.Ses && durum == Durum.Caliyor && !sakin && !atildi) Ses.Cal(Gorunum, true);
        else Ses.Sus();
    }

    // Ses açılınca ya da ses açıkken tema değişince o temanın sesi bir kez duyulur.
    void SesiTanit()
    {
        AlarmSesi();
        if (ayar.Ses && (durum != Durum.Caliyor || sakin)) Ses.Cal(Gorunum, false);
    }

    void Sifirla()
    {
        gecen.Reset();
        oncekiGecen = 0;
    }

    // Yalnızca gerektiği kadar sık uyanır: boşta saniyede 1, akarken 10, hareket varken 20 kez.
    void HiziAyarla()
    {
        int ms = cop != null || kapanma.IsRunning || donme.IsRunning || (durum == Durum.Caliyor && !sakin) ? 50 : durum == Durum.Akiyor ? 100 : 1000;
        if (timer.Interval != ms) timer.Interval = ms;
    }

    void YenidenBaslat()
    {
        donmeKalan = KalanSaniye / ayar.Sure;
        if (donmeKalan < 1) donme.Restart();
        Sifirla();
        DurumaGec(Durum.Akiyor);
    }

    void DurdurDevamEt()
    {
        switch (durum)
        {
            case Durum.Akiyor: DurumaGec(Durum.Durdu); break;
            case Durum.Caliyor: DurumaGec(Durum.Bitti); break;
            case Durum.Bitti: YenidenBaslat(); break;
            default: DurumaGec(Durum.Akiyor); break;
        }
    }

    void SureAyarla(int saniye)
    {
        ayar.Sure = Math.Max(1, Math.Min(EnUzun, saniye));
        Sifirla();
        donme.Reset();
        DurumaGec(Durum.Hazir);
    }

    void Adim()
    {
        kare++;
        if (kapanma.IsRunning) { KapanmaAdimi(); return; }
        if (cop != null) CopuDenetle();
        // Olaylar kaçarsa diye saniyede bir de bakılır.
        if (kare % 10 == 0 || timer.Interval == 1000) HedefeUy();
        // Elektrik kesilirse en çok yarım dakika kaybolsun.
        if (durum == Durum.Akiyor && kayitYasi.ElapsedMilliseconds > 30000 && !basili) Kaydet();
        // Windows yavaşlayan klavye kancalarını sessizce kaldırabilir; dakikada bir tazele.
        if (kancaYasi.ElapsedMilliseconds > 60000 && kanca != IntPtr.Zero) KisayolKur();
        bool donmeBitti = donme.IsRunning && donme.Elapsed.TotalSeconds >= DonmeSuresi;
        if (donmeBitti)
        {
            donme.Reset();
            HiziAyarla();
        }

        if (durum == Durum.Akiyor && KalanSaniye <= 0)
        {
            // Küçültülmüş pencere bir kez geri açılır; çalarken yeniden küçültülürse öyle kalır.
            if (Sabitli && Native.IsIconic(hedef))
            {
                Native.BosTus();
                Native.ShowWindowAsync(hedef, 9);   // SW_RESTORE; yanıt vermeyen pencere saati bekletmesin
            }
            DurumaGec(Durum.Caliyor);
            gecisDenemesi = 10;
        }
        if (durum == Durum.Caliyor)
        {
            if (gecisDenemesi > 0 && kare % 4 == 0)
            {
                gecisDenemesi--;
                if (BuMasaustunde()) gecisDenemesi = 0; else OneGetir();
            }
            if (!sakin && durumSaati.Elapsed.TotalSeconds >= SallanmaSuresi)
            {
                sakin = true;
                AlarmSesi();
                HiziAyarla();
                if (!basili) Location = yer;
            }
            if (!basili && !sakin)
                Location = new Point(yer.X + (int)Math.Round(2 * olcek * Math.Sin(durumSaati.Elapsed.TotalSeconds * 40)), yer.Y);
        }
        // Kum akarken çember değişmez; saniyede bir tam, arada yalnızca orta kısım çizilir.
        if (durum == Durum.Akiyor && !donme.IsRunning && !donmeBitti && kare % 10 != 0)
            Invalidate(new Rectangle(Width * 10 / Cizici.N, Height * 7 / Cizici.N, Width * 25 / Cizici.N, Height * 31 / Cizici.N));
        else
            Invalidate();
    }

    // ---- Pencereye sabitleme ----

    bool Sabitli { get { return hedef != IntPtr.Zero; } }

    // Sabitli saat penceresiyle geri gelirken klavyeyi o pencereden almasın.
    protected override bool ShowWithoutActivation { get { return Sabitli; } }

    void Sabitle(IntPtr pencere)
    {
        IzlemeyiBirak();
        // Menü açıkken kapanmış ya da küçültülmüş olabilir.
        if (!Native.IsWindowVisible(pencere) || Native.IsIconic(pencere)) { SabitlemeyiKaldir(); return; }
        hedef = pencere;
        hedefAlani = Native.PencereAlani(pencere);
        // Saat penceredeyse yerinde kalır, dışındaysa en yakın kenarına gelir.
        int boy = Ayarlar.KademeBoyu(ayar.Kademe);
        hedefX = Yapistir(yer.X - hedefAlani.Left, hedefAlani.Width - boy);
        hedefY = Yapistir(yer.Y - hedefAlani.Top, hedefAlani.Height - boy);

        uint pid;
        Native.GetWindowThreadProcessId(pencere, out pid);
        Izle(0x3, 0x3, 0);             // öndeki pencere değişti
        Izle(0x16, 0x17, pid);         // simge durumuna küçültüldü, geri açıldı
        Izle(0x8001, 0x800B, pid);     // kapandı, gizlendi, taşındı
        Izle(0x8017, 0x8018, pid);     // sanal masaüstü değişti
        Yerlestir();
        HedefeUy();
    }

    void Izle(uint ilk, uint son, uint pid)
    {
        var h = Native.SetWinEventHook(ilk, son, IntPtr.Zero, olayProc, pid, 0, 0);
        if (h != IntPtr.Zero) izleyiciler.Add(h);
    }

    void IzlemeyiBirak()
    {
        foreach (var h in izleyiciler) Native.UnhookWinEvent(h);
        izleyiciler.Clear();
    }

    // Saat ekrandaki eski yerine ve bütün pencerelerin üstüne döner.
    void SabitlemeyiKaldir()
    {
        IzlemeyiBirak();
        if (!Sabitli) return;
        if (!Visible) Show();
        hedef = IntPtr.Zero;
        UsteAl(true);
        Yerlestir();
    }

    // TopMost özelliği değişirken saati etkinleştirir ve yazı yazılan pencereden klavyeyi alırdı.
    void UsteAl(bool ustte)
    {
        if (Native.HepUstte(Handle) != ustte)
            Native.SetWindowPos(Handle, (IntPtr)(ustte ? -1 : -2), 0, 0, 0, 0, 0x1 | 0x2 | 0x10);
    }

    void PencereOlayi(IntPtr kanca, uint olay, IntPtr h, int nesne, int cocuk, uint thread, uint zaman)
    {
        if (olay == 0x3 || (h == hedef && nesne == 0 && cocuk == 0)) HedefeUy();
    }

    // Saati penceresinin yerine, sırasına, masaüstüne ve görünürlüğüne uydurur.
    void HedefeUy()
    {
        if (!Sabitli || basili || atildi || kapanma.IsRunning) return;
        if (!Native.IsWindowVisible(hedef)) { SabitlemeyiKaldir(); return; }

        bool caliyor = durum == Durum.Caliyor, kucuk = Native.IsIconic(hedef);
        if (kucuk && !caliyor) { if (Visible) Hide(); return; }
        if (!kucuk)
        {
            hedefAlani = Native.PencereAlani(hedef);
            var yeni = AlandakiYer(hedefAlani, hedefX, hedefY);
            if (yeni != yer)
            {
                yer = yeni;
                if (WindowState == FormWindowState.Normal) Location = yer;
            }
        }
        if (!Visible) Show();

        Guid masa = Guid.Empty;
        if (masaustleri != null) masaustleri.GetWindowDesktopId(hedef, out masa);
        if (masa != Guid.Empty) MasaustuneTasi(masa);

        // Çalan saat her şeyin üstündedir, yoksa arkada kalıp fark edilmeyebilir.
        UsteAl(caliyor || Native.HepUstte(hedef));
        if (caliyor) return;
        // Pencerenin hemen önüne girer: onun önüne geçen her şey saatin de önüne geçer.
        var ondeki = Native.GetWindow(hedef, 3);
        if (ondeki != Handle) Native.SetWindowPos(Handle, ondeki, 0, 0, 0, 0, 0x1 | 0x2 | 0x10);
    }

    // Bu masaüstünde açık duran, sabitlenebilecek pencereler; en öndeki başta.
    static List<KeyValuePair<IntPtr, string>> AcikPencereler()
    {
        var liste = new List<KeyValuePair<IntPtr, string>>();
        uint ben = (uint)Process.GetCurrentProcess().Id;
        Native.EnumWindows((h, l) =>
        {
            uint pid;
            Native.GetWindowThreadProcessId(h, out pid);
            // Araç pencereleri (0x80) ve etkinleşmeyen katmanlar (0x08000000) gerçek pencere değildir.
            if (pid == ben || !Native.IsWindowVisible(h) || Native.IsIconic(h) || h == Native.GetShellWindow()
                || Native.GetWindow(h, 4) != IntPtr.Zero || (Native.GetWindowLong(h, -20) & 0x08000080) != 0 || Native.Ortulu(h)) return true;
            var ad = new System.Text.StringBuilder(256);
            Native.GetWindowText(h, ad, ad.Capacity);
            string yazi = ad.ToString().Trim();
            if (yazi != "") liste.Add(new KeyValuePair<IntPtr, string>(h, yazi.Length > 40 ? yazi.Substring(0, 39).TrimEnd() + "…" : yazi));
            return true;
        }, IntPtr.Zero);
        return liste;
    }

    // ---- Sanal masaüstleri ----

    // Saat açıldığı masaüstünde kalır.
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        BuMasaustuneTasi();
    }

    static List<Guid> MasaustuListesi(string deger)
    {
        var b = Microsoft.Win32.Registry.GetValue(MasaustuAnahtari, deger, null) as byte[] ?? new byte[0];
        return Enumerable.Range(0, b.Length / 16).Select(i => new Guid(b.Skip(i * 16).Take(16).ToArray())).ToList();
    }

    void BuMasaustuneTasi()
    {
        var simdiki = MasaustuListesi("CurrentVirtualDesktop");
        if (simdiki.Count == 1) MasaustuneTasi(simdiki[0]);
    }

    void MasaustuneTasi(Guid hedef)
    {
        if (masaustleri != null && SaatinMasaustu() != hedef) masaustleri.MoveWindowToDesktop(Handle, ref hedef);
    }

    Guid SaatinMasaustu()
    {
        Guid id = Guid.Empty;
        if (masaustleri != null) masaustleri.GetWindowDesktopId(Handle, out id);
        return id;
    }

    bool BuMasaustunde()
    {
        if (masaustleri == null) return false;
        bool sonuc;
        return masaustleri.IsWindowOnCurrentVirtualDesktop(Handle, out sonuc) == 0 && sonuc;
    }

    // Başka masaüstündeki bir pencere öne getirilince Windows o masaüstüne geçer.
    // Sabitli saatin penceresi öne gelir, saat zaten onun üstündedir; pencere geri açılamadıysa saat tek başına gelir.
    void OneGetir()
    {
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        var one = Sabitli && !Native.IsIconic(hedef) ? hedef : Handle;
        Native.BosTus();   // arka plandaki uygulamanın öne geçmesine izin verdirir
        // Pencere bazen masaüstü değişmeden etkinleşir. Zaten etkin olanı yeniden öne almak bir şey yapmaz;
        // önce görev çubuğu etkinleştirilir ki Windows sonraki istekte masaüstünü değiştirsin.
        if (Native.GetForegroundWindow() == one && !BuMasaustunde()) Native.SetForegroundWindow(Native.FindWindow("Shell_TrayWnd", null));
        uint pid, ben = Native.GetCurrentThreadId();
        uint on = Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out pid);
        bool bagli = on != 0 && on != ben && Native.AttachThreadInput(ben, on, true);
        Native.SetForegroundWindow(one);
        if (bagli) Native.AttachThreadInput(ben, on, false);
    }

    // ---- Girdi ----

    void KisayolBirak()
    {
        if (kanca != IntPtr.Zero) Native.UnhookWindowsHookEx(kanca);
        kanca = IntPtr.Zero;
        Native.UnregisterHotKey(Handle, 1);
    }

    void KisayolKur()
    {
        KisayolBirak();
        kancaYasi.Restart();
        if (yakalama != null || ayar.Kisayol == Ayarlar.Copilot)
        {
            kanca = Native.SetWindowsHookEx(13, kancaProc, Native.GetModuleHandle(null), 0);
            kisayolCalisiyor = kanca != IntPtr.Zero;
        }
        else if (ayar.Kisayol != Ayarlar.KisayolYok)
        {
            var k = (Keys)ayar.Kisayol;
            uint ek = 0x4000;   // basılı tutunca tekrarlama
            if ((k & Keys.Alt) != 0) ek |= 1;
            if ((k & Keys.Control) != 0) ek |= 2;
            if ((k & Keys.Shift) != 0) ek |= 4;
            kisayolCalisiyor = Native.RegisterHotKey(Handle, 1, ek, (uint)(k & Keys.KeyCode));
        }
        else kisayolCalisiyor = true;
    }

    // Tuşu başka bir uygulama kullanıyorsa eski kısayola döner ve false verir.
    bool KisayolSec(int yeni)
    {
        int eski = ayar.Kisayol;
        var form = yakalama;
        ayar.Kisayol = yeni;
        yakalama = null;
        KisayolKur();
        if (kisayolCalisiyor) { Kaydet(); return true; }
        ayar.Kisayol = eski;
        yakalama = form;
        KisayolKur();
        return false;
    }

    // Copilot tuşu Windows'a Win+Shift+F23 olarak gelir. Copilot açılmasın diye F23 yutulur.
    IntPtr Kanca(int kod, IntPtr w, IntPtr l)
    {
        if (kod >= 0 && Marshal.ReadInt32(l) == 0x86)
        {
            bool basildi = (int)w == 0x100 || (int)w == 0x104;
            if (basildi && !copilotBasili)
            {
                Native.BosTus();   // Win tuşu bırakılınca Başlat menüsü açılmasın
                BeginInvoke((Action)CopilotaBasildi);
            }
            copilotBasili = basildi;
            return (IntPtr)1;
        }
        return Native.CallNextHookEx(kanca, kod, w, l);
    }

    void CopilotaBasildi()
    {
        if (yakalama == null) { KisayolaBasildi(); return; }
        var form = yakalama;
        if (KisayolSec(Ayarlar.Copilot)) form.Close();
    }

    void KisayolaBasildi()
    {
        if (ayar.KisayolDurdurur && durum == Durum.Akiyor) DurumaGec(Durum.Durdu);
        else YenidenBaslat();
    }

    // Kısa tıklama durdurur ya da devam ettirir, basılı tutup çekmek saati taşır.
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && !kapanma.IsRunning)
        {
            basili = true;
            ilkOrta = new Point(yer.X + Width / 2, yer.Y + Height / 2);
            ilkEkran = ayar.Ekran;
            ilkX = ayar.X;
            ilkY = ayar.Y;
            surukleniyor = false;
            basilanNokta = Cursor.Position;
            tutmaFarki = new Point(basilanNokta.X - yer.X, basilanNokta.Y - yer.Y);
        }
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (basili && (e.Button & MouseButtons.Left) != 0)
        {
            var p = Cursor.Position;
            if (Math.Abs(p.X - basilanNokta.X) > 4 || Math.Abs(p.Y - basilanNokta.Y) > 4) surukleniyor = true;
            if (surukleniyor) Surukle(p);
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && basili)
        {
            atildi = cop != null && cop.Kapak == 2;
            if (atildi) KapanmayaBasla();
            else if (!surukleniyor) DurdurDevamEt();
            SuruklemeyiBitir();
        }
        base.OnMouseUp(e);
    }

    // Sürüklerken fareyi başka bir pencere kaparsa saat olduğu yerde kalır.
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        if (basili && !Capture && (MouseButtons & MouseButtons.Left) != 0) SuruklemeyiBitir();
        base.OnMouseCaptureChanged(e);
    }

    void SuruklemeyiBitir()
    {
        bool tasindi = surukleniyor;
        basili = surukleniyor = false;
        if (atildi) return;
        if (cop != null)
        {
            cop.Dispose();
            cop = null;
            copUstunde.Reset();
            HiziAyarla();
        }
        if (tasindi) { Kaydet(); Yerlestir(); }
        HedefeUy();   // tıklanan saat öne çıkmıştır, sırasına döner
    }

    // ---- Çöpe atarak kapatma ----

    // Çöp, saatin ilk yerinden biraz ötede; kenarlardan, köşelerden ve ekranın tam ortasından
    // uzak bir noktada çıkar, çünkü saat genellikle oralara konur.
    Point CopunYeri()
    {
        var alan = Screen.FromPoint(ilkOrta).WorkingArea;
        int boy = Ayarlar.KademeBoyu(ayar.Kademe), uzak = Math.Max(150, (boy + CopKutusu.Boy) / 2 + 40), yeterli = boy / 2 + CopKutusu.Boy;
        var orta = new Point(alan.Left + alan.Width / 2, alan.Top + alan.Height / 2);
        double[,] yonler = { { 0, 1 }, { 0, -1 }, { -1, 0 }, { 1, 0 }, { -0.8, 0.8 }, { 0.8, 0.8 }, { -0.8, -0.8 }, { 0.8, -0.8 } };
        var enIyi = Point.Empty;
        int enIyiPuan = int.MinValue;
        for (int i = 0; i < yonler.GetLength(0); i++)
        {
            var p = new Point(ilkOrta.X + (int)(yonler[i, 0] * uzak), ilkOrta.Y + (int)(yonler[i, 1] * uzak));
            int kenar = Math.Min(Math.Min(p.X - alan.Left, alan.Right - p.X), Math.Min(p.Y - alan.Top, alan.Bottom - p.Y));
            int ortaya = Math.Max(Math.Abs(p.X - orta.X), Math.Abs(p.Y - orta.Y));
            int puan = Math.Min(yeterli, Math.Min(kenar, ortaya));
            if (puan > enIyiPuan) { enIyiPuan = puan; enIyi = p; }
        }
        return enIyi;
    }

    void CopuDenetle()
    {
        if (cop == null)
        {
            // Küçük yer düzeltmelerinde çıkmaz; çalan saat ise hemen atılabilsin.
            int gerekli = durum == Durum.Caliyor ? 0 : 40;
            if (Math.Abs(sonImlec.X - basilanNokta.X) < gerekli && Math.Abs(sonImlec.Y - basilanNokta.Y) < gerekli) return;
            cop = new CopKutusu(Gorunum, CopunYeri());
            cop.Show(this);
            HiziAyarla();
        }

        int eski = cop.Kapak;
        if (!cop.Icinde(sonImlec)) { copUstunde.Reset(); cop.Kapak = 0; }
        else
        {
            copUstunde.Start();
            // Oradan geçerken ya da saati oraya koyarken kapanmasın diye biraz bekler.
            cop.Kapak = durum == Durum.Caliyor || copUstunde.ElapsedMilliseconds >= 500 ? 2 : 1;
        }
        if (cop.Kapak == eski) return;
        if (cop.Kapak == 2) CopeGir(0);
        else if (eski == 2) Boyutla(new Rectangle(yer, new Size(Ayarlar.KademeBoyu(ayar.Kademe), Ayarlar.KademeBoyu(ayar.Kademe))));
    }

    // Küçülen saat açık kutunun ağzında durur; t 0'dan 1'e giderken kutunun arkasına düşer.
    void CopeGir(double t)
    {
        int boy = Cizici.CopN + 5 - (int)(16 * t);
        int y = cop.Top + (int)((Cizici.CopAgzi - 1 + 8 * t) * CopKutusu.Boy / Cizici.CopN);
        Boyutla(new Rectangle(cop.Orta.X - boy / 2, y - boy / 2, boy, boy));
    }

    // Atılan saat yarım sayımını unutur ve sonraki açılışta sürüklenmeden önceki yerinde çıkar.
    void KapanmayaBasla()
    {
        ayar.Ekran = ilkEkran;
        ayar.X = ilkX;
        ayar.Y = ilkY;
        AlarmSesi();
        kapanma.Restart();
        HiziAyarla();
    }

    void KapanmaAdimi()
    {
        double t = kapanma.ElapsedMilliseconds / 200.0;
        if (t < 1) CopeGir(t);
        else
        {
            kapanma.Reset();
            Close();
        }
    }

    void Surukle(Point imlec)
    {
        sonImlec = imlec;
        CopuDenetle();
        if (cop != null && cop.Kapak == 2) return;   // saat çöpün içinde bekliyor
        int en = Ayarlar.KademeBoyu(ayar.Kademe);
        var ekran = Screen.FromPoint(imlec);
        var alan = Sabitli ? hedefAlani : ekran.WorkingArea;
        int x = Yapistir(imlec.X - tutmaFarki.X - alan.Left, alan.Width - en);
        int y = Yapistir(imlec.Y - tutmaFarki.Y - alan.Top, alan.Height - en);
        // Sabitliyken yalnızca penceredeki yeri değişir, ekrandaki eski yeri saklı kalır.
        if (Sabitli) { hedefX = x; hedefY = y; }
        else { ayar.Ekran = ekran.DeviceName; ayar.X = x; ayar.Y = y; }
        yer = AlandakiYer(alan, x, y);
        Location = yer;
    }

    // Kenarlara ve ortaya yaklaşınca tam oraya oturtur.
    int Yapistir(int deger, int aralik)
    {
        int esik = 8 * olcek;
        if (aralik <= 0 || deger < esik) return 0;
        if (deger > aralik - esik) return 10000;
        if (Math.Abs(deger - aralik / 2) < esik) return 5000;
        return (int)Math.Round(deger * 10000.0 / aralik);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Masaüstü yeni değiştiyse, o sırada yazılan boşluk alarmı kapatmasın.
        bool yeniCaldi = durum == Durum.Caliyor && durumSaati.Elapsed.TotalSeconds < 1.5;
        if (e.KeyCode == Keys.Space && !yeniCaldi) DurdurDevamEt();
        base.OnKeyDown(e);
    }

    // ---- Menü ----

    ToolStripMenuItem Oge(string ad, Action is_, bool secili = false)
    {
        return new ToolStripMenuItem(ad, null, (s, e) => is_()) { Checked = secili };
    }

    void Degistir(Action degisiklik)
    {
        degisiklik();
        Kaydet();
        ayar.DiliUygula();
        Text = "Sandpop";
        Yerlestir();
    }

    static string TusAdi(int kisayol)
    {
        var k = (Keys)kisayol;
        string ad = (k & Keys.KeyCode).ToString();
        if (ad.Length == 2 && ad[0] == 'D') ad = ad.Substring(1);
        return ((k & Keys.Control) != 0 ? "Ctrl+" : "") + ((k & Keys.Alt) != 0 ? "Alt+" : "") + ((k & Keys.Shift) != 0 ? "Shift+" : "") + ad;
    }

    void MenuDoldur()
    {
        var m = ContextMenuStrip.Items;
        var eskiler = m.Cast<ToolStripItem>().ToArray();
        m.Clear();
        foreach (var e in eskiler) e.Dispose();
        m.Add(Oge(durum == Durum.Akiyor || durum == Durum.Caliyor ? Dil.T("Durdur", "Pause")
            : durum == Durum.Durdu ? Dil.T("Devam et", "Resume") : Dil.T("Başlat", "Start"), DurdurDevamEt));
        m.Add(Oge(Dil.T("Baştan başlat", "Restart"), YenidenBaslat));
        m.Add(Oge(Dil.T("Süre", "Time"), OzelSure));
        var sabit = AltMenu(m, Dil.T("Pencereye sabitle", "Pin to window"));
        if (Sabitli)
        {
            sabit.Add(Oge(Dil.T("Sabitlemeyi kaldır", "Unpin"), SabitlemeyiKaldir));
            sabit.Add(new ToolStripSeparator());
        }
        var pencereler = AcikPencereler();
        foreach (var p in pencereler)
        {
            IntPtr h = p.Key;
            sabit.Add(Oge(p.Value.Replace("&", "&&"), () => Sabitle(h), h == hedef));
        }
        if (pencereler.Count == 0) sabit.Add(Oge(Dil.T("Açık pencere yok", "No open windows"), () => { }));
        m.Add(new ToolStripSeparator());

        var gorunum = AltMenu(m, Dil.T("Görünüm", "Look"));
        // Seçimler anında uygulanır, menü açık kaldığı için denemek kolaydır.
        gorunum.Add(Yerlesik(new TemaSecici(() => Gorunum, t =>
        {
            if (t.Kod == ayar.TemaKodu) return;
            Degistir(() => ayar.TemaKodu = t.Kod);
            SesiTanit();
            ContextMenuStrip.Invalidate(true);
        })));
        gorunum.Add(new ToolStripSeparator());
        gorunum.Add(Yerlesik(new BoyutSurgusu(() => Gorunum, ayar.Kademe, v => { ayar.Kademe = v; Yerlestir(); }, Kaydet)));
        var ayarlar = AltMenu(m, Dil.T("Ayarlar", "Settings"));

        var tus = AltMenu(ayarlar, Dil.T("Kısayol", "Shortcut"));
        tus.Add(Oge(Dil.T("Copilot tuşu", "Copilot key"), () => KisayolSec(Ayarlar.Copilot), ayar.Kisayol == Ayarlar.Copilot));
        if (ayar.Kisayol != Ayarlar.Copilot && ayar.Kisayol != Ayarlar.KisayolYok)
            tus.Add(Oge(TusAdi(ayar.Kisayol) + (kisayolCalisiyor ? "" : Dil.T(" (kullanımda)", " (in use)")), () => { }, true));
        tus.Add(Oge(Dil.T("Başka tuş...", "Other key..."), KisayolYakala));
        tus.Add(Oge(Dil.T("Yok", "None"), () => KisayolSec(Ayarlar.KisayolYok), ayar.Kisayol == Ayarlar.KisayolYok));
        tus.Add(new ToolStripSeparator());
        tus.Add(Oge(Dil.T("Baştan başlatır", "Restarts"), () => Degistir(() => ayar.KisayolDurdurur = false), !ayar.KisayolDurdurur));
        tus.Add(Oge(Dil.T("Durdurur / başlatır", "Pauses / restarts"), () => Degistir(() => ayar.KisayolDurdurur = true), ayar.KisayolDurdurur));

        ayarlar.Add(Oge(Dil.T("Alarm sesi", "Alarm sound"), () => { Degistir(() => ayar.Ses = !ayar.Ses); SesiTanit(); }, ayar.Ses));

        var liste = MasaustuListesi("VirtualDesktopIDs");
        if (liste.Count > 1 && !Sabitli)   // sabitli saat penceresinin masaüstünde kalır
        {
            var masa = AltMenu(ayarlar, Dil.T("Masaüstü", "Desktop"));
            Guid burasi = SaatinMasaustu();
            for (int i = 0; i < liste.Count; i++)
            {
                Guid id = liste[i];
                string ad = Microsoft.Win32.Registry.GetValue(MasaustuAnahtari + @"\Desktops\" + id.ToString("B").ToUpperInvariant(), "Name", null) as string;
                if (string.IsNullOrEmpty(ad)) ad = Dil.T("Masaüstü ", "Desktop ") + (i + 1);
                masa.Add(Oge(ad.Replace("&", "&&"), () => MasaustuneTasi(id), id == burasi));
            }
        }

        var dil = AltMenu(ayarlar, "Dil / Language");
        dil.Add(Oge("Türkçe", () => Degistir(() => ayar.DilKodu = "tr"), !Dil.Ingilizce));
        dil.Add(Oge("English", () => Degistir(() => ayar.DilKodu = "en"), Dil.Ingilizce));
        ayarlar.Add(Oge(Dil.T("Üst ortaya al", "Top center"), () => Degistir(() =>
        {
            if (Sabitli) { hedefX = 5000; hedefY = 0; }
            else { ayar.Ekran = ""; ayar.X = 5000; ayar.Y = 0; }
        })));

        m.Add(Oge(Dil.T("Çıkış", "Exit"), Close));
        MenuyuGiydir(ContextMenuStrip, new MenuCizici(() => Gorunum));
    }

    static ToolStripControlHost Yerlesik(Control k)
    {
        return new ToolStripControlHost(k) { AutoSize = false, Size = k.Size, Margin = new Padding(8, 0, 0, 0), Padding = Padding.Empty };
    }

    static ToolStripItemCollection AltMenu(ToolStripItemCollection ust, string ad)
    {
        var oge = new ToolStripMenuItem(ad);
        ust.Add(oge);
        return oge.DropDownItems;
    }

    static readonly Font MenuYazisi = new Font("Consolas", 11, FontStyle.Bold);

    // Alt menüler görünümü kendiliğinden devralmaz, hepsine tek tek uygulanır.
    static void MenuyuGiydir(ToolStripDropDownMenu menu, MenuCizici cizici)
    {
        menu.Renderer = cizici;
        menu.Font = MenuYazisi;
        menu.ShowImageMargin = menu.ShowCheckMargin = false;
        menu.DropShadowEnabled = false;
        menu.Items[0].Margin = new Padding(0, 4, 0, 0);
        menu.Items[menu.Items.Count - 1].Margin = new Padding(0, 0, 0, 4);
        foreach (ToolStripItem oge in menu.Items)
        {
            var alt = oge as ToolStripMenuItem;
            if (alt == null) continue;
            alt.Padding = new Padding(0, 3, 0, 3);
            if (alt.HasDropDownItems) MenuyuGiydir((ToolStripDropDownMenu)alt.DropDown, cizici);
        }
    }

    // ---- Saatin yanında açılan küçük kutular ----

    static Color C(int rgb) { return Color.FromArgb(rgb >> 16, (rgb >> 8) & 255, rgb & 255); }

    // Esc ya da dışarı tıklamak kutuyu kapatır.
    Form KucukKutu(params Control[] icerik)
    {
        var f = new Form
        {
            Font = new Font("Consolas", 12, FontStyle.Bold),
            BackColor = C(Gorunum.Halka),   // kenarlık rengi
            ForeColor = C(Gorunum.Yazi),
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            ShowInTaskbar = false,
            TopMost = true,
            KeyPreview = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(2)
        };
        var kutu = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            BackColor = C(Gorunum.Zemin),
            Margin = new Padding(0),
            Padding = new Padding(4),
            Location = new Point(2, 2)
        };
        kutu.Controls.AddRange(icerik);
        f.Controls.Add(kutu);
        f.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) f.Close(); };
        f.Deactivate += (s, e) => { if (f.IsHandleCreated && !f.Disposing) f.BeginInvoke((Action)f.Close); };
        // Sağda yer varsa sağa, yoksa sola açılır.
        f.SizeChanged += (s, e) => KutuyuYerlestir(f);
        KutuyuYerlestir(f);
        return f;
    }

    void KutuyuYerlestir(Form f)
    {
        var alan = Screen.FromRectangle(new Rectangle(yer, Size)).WorkingArea;
        var boy = f.PreferredSize;
        int x = yer.X + Width + 2 * olcek;
        if (x + boy.Width > alan.Right) x = yer.X - 2 * olcek - boy.Width;
        int y = yer.Y + (Height - boy.Height) / 2;
        f.Location = new Point(x, Math.Max(alan.Top, Math.Min(alan.Bottom - boy.Height, y)));
    }

    void OzelSure()
    {
        var dk = SureKutusu(ayar.Sure / 60, 3);
        var sn = SureKutusu(ayar.Sure % 60, 2);
        var tamam = new Button { Text = Dil.T("Tamam", "OK"), AutoSize = true, FlatStyle = FlatStyle.Flat, BackColor = C(Gorunum.Halka), ForeColor = C(Gorunum.Zemin) };
        tamam.FlatAppearance.BorderSize = 0;
        var f = KucukKutu(dk, Etiket(Dil.T("dk", "min")), sn, Etiket(Dil.T("sn", "sec")), tamam);
        f.AcceptButton = tamam;
        tamam.Click += (s, e) =>
        {
            int d, n;
            int.TryParse(dk.Text, out d);
            int.TryParse(sn.Text, out n);
            if (d * 60 + n > 0) SureAyarla(d * 60 + n);
            f.Close();
        };
        f.Shown += (s, e) => { f.Activate(); dk.Focus(); dk.SelectAll(); };
        f.Show(this);
    }

    void KisayolYakala()
    {
        var yazi = Etiket(Dil.T("Yeni kısayola basın (Esc: vazgeç)", "Press the new shortcut (Esc: cancel)"));
        yazi.Margin = new Padding(4);
        var f = KucukKutu(yazi);
        f.KeyDown += (s, e) =>
        {
            e.Handled = e.SuppressKeyPress = true;
            var k = e.KeyCode;
            if (k == Keys.Escape || k == Keys.ControlKey || k == Keys.ShiftKey || k == Keys.Menu || k == Keys.LWin || k == Keys.RWin) return;
            // Tek başına bir harf seçilirse o harf hiçbir yerde yazılamaz olurdu.
            bool tekBasina = (k >= Keys.F1 && k <= Keys.F24) || k == Keys.Pause || k == Keys.Scroll;
            if (!tekBasina && !e.Control && !e.Alt)
                yazi.Text = Dil.T("Ctrl ya da Alt ile birlikte basın", "Combine it with Ctrl or Alt");
            else if (KisayolSec((int)e.KeyData)) f.Close();
            else yazi.Text = TusAdi((int)e.KeyData) + Dil.T(" kullanımda, başka tuş deneyin", " is in use, try another");
        };
        f.FormClosed += (s, e) => { yakalama = null; KisayolKur(); };
        f.Shown += (s, e) => f.Activate();
        yakalama = f;
        KisayolKur();
        f.Show(this);
    }

    TextBox SureKutusu(int deger, int hane)
    {
        var t = new TextBox
        {
            Text = deger.ToString(),
            MaxLength = hane,
            TextAlign = HorizontalAlignment.Center,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = C(Gorunum.CamIci),
            ForeColor = C(Gorunum.Yazi),
            Width = TextRenderer.MeasureText("0000", new Font("Consolas", 12, FontStyle.Bold)).Width
        };
        t.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9')) e.Handled = true; };
        t.Enter += (s, e) => t.SelectAll();
        return t;
    }

    static Label Etiket(string yazi)
    {
        return new Label { Text = yazi, AutoSize = true, Margin = new Padding(0, 6, 6, 0) };
    }
}

// Sağ tık menüsünü saatin temasıyla, düz ve pixel art çizer.
class MenuCizici : ToolStripRenderer
{
    const int p = 2;   // bir pixel art pikselinin boyu
    readonly Func<Tema> gorunum;
    Tema tema { get { return gorunum(); } }

    public MenuCizici(Func<Tema> gorunum) { this.gorunum = gorunum; }

    public static void Doldur(Graphics g, int rgb, int x, int y, int w, int h)
    {
        using (var f = new SolidBrush(Color.FromArgb(rgb >> 16, (rgb >> 8) & 255, rgb & 255))) g.FillRectangle(f, x, y, w, h);
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        Doldur(e.Graphics, tema.Halka, 0, 0, e.ToolStrip.Width, e.ToolStrip.Height);
        Doldur(e.Graphics, tema.Zemin, 2, 2, e.ToolStrip.Width - 4, e.ToolStrip.Height - 4);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var oge = (ToolStripMenuItem)e.Item;
        if (oge.Selected || oge.DropDown.Visible) Doldur(e.Graphics, tema.CamIci, 5, 1, oge.Width - 10, oge.Height - 2);
        // Seçili olanın yanında küçük bir kum tanesi durur.
        if (oge.Checked) Doldur(e.Graphics, tema.Kum, oge.Width - 6 - 6 * p, oge.Height / 2 - 2 * p, 4 * p, 4 * p);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        var oge = e.Item as ToolStripMenuItem;
        int c = oge != null && oge.Checked ? tema.Kum : tema.Yazi;
        e.TextColor = Color.FromArgb(c >> 16, (c >> 8) & 255, c & 255);
        e.TextRectangle = new Rectangle(e.TextRectangle.X + 2, 1, e.TextRectangle.Width, e.Item.Height);
        e.TextFormat |= TextFormatFlags.VerticalCenter;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        int x = e.Item.Width - 6 - 5 * p, y = e.Item.Height / 2;
        for (int i = 0; i < 3; i++) Doldur(e.Graphics, tema.YaziSoluk, x + i * p, y - (3 - i) * p, p, 2 * (3 - i) * p);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        Doldur(e.Graphics, tema.CamIci, 4, e.Item.Height / 2, e.Item.Width - 8, p);
    }
}

// Menünün içine yerleşen, kendini temanın renkleriyle çizen denetimlerin ortak yanı.
abstract class MenuDenetimi : Control
{
    protected const int En = 300;
    protected readonly Func<Tema> Gorunum;

    protected MenuDenetimi(Func<Tema> gorunum, int boy, string ad)
    {
        Gorunum = gorunum;
        Size = new Size(En, boy);
        AccessibleName = ad;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
    }

    protected abstract void Kaydir(int yon);

    protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) Kaydir(-1);
        if (e.KeyCode == Keys.Right) Kaydir(1);
        base.OnKeyDown(e);
    }
}

// Her temayı küçük bir kum saati olarak gösterir.
class TemaSecici : MenuDenetimi
{
    const int Sutun = 3, Hucre = En / Sutun, Resim = Cizici.N * 2, Bosluk = (Hucre - Resim) / 2;
    readonly Action<Tema> sec;
    int ustunde = -1;

    public TemaSecici(Func<Tema> gorunum, Action<Tema> sec)
        : base(gorunum, (Tema.Hepsi.Length + Sutun - 1) / Sutun * Hucre, Dil.T("Tema", "Theme"))
    {
        this.sec = sec;
        Cursor = Cursors.Hand;
    }

    void Sec(int i)
    {
        if (i < 0 || i >= Tema.Hepsi.Length) return;
        sec(Tema.Hepsi[i]);
        if (Parent != null) Parent.Invalidate(true); else Invalidate();
    }

    static int Hangisi(Point p)
    {
        if (p.X < 0 || p.X >= Sutun * Hucre || p.Y < 0) return -1;
        int i = p.Y / Hucre * Sutun + p.X / Hucre;
        return i < Tema.Hepsi.Length ? i : -1;
    }

    protected override void Kaydir(int yon) { Sec(Array.IndexOf(Tema.Hepsi, Gorunum()) + yon); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) Sec(Hangisi(e.Location));
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = Hangisi(e.Location);
        if (i != ustunde) { ustunde = i; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        ustunde = -1;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var t = Gorunum();
        var g = e.Graphics;
        MenuCizici.Doldur(g, t.Zemin, 0, 0, Width, Height);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        for (int i = 0; i < Tema.Hepsi.Length; i++)
        {
            int x = i % Sutun * Hucre, y = i / Sutun * Hucre;
            bool secili = Tema.Hepsi[i] == t;
            if (secili) MenuCizici.Doldur(g, t.Kum, x + 1, y + 1, Hucre - 2, Hucre - 2);
            if (secili || i == ustunde) MenuCizici.Doldur(g, t.CamIci, x + 3, y + 3, Hucre - 6, Hucre - 6);
            using (var b = Cizici.Ciz(Tema.Hepsi[i], 0.6, 300, Durum.Akiyor, 0, 1))
                g.DrawImage(b, new Rectangle(x + Bosluk, y + Bosluk, Resim, Resim));
        }
    }
}

// Sağa çekince saati büyüten, sola çekince küçülten gösterge.
class BoyutSurgusu : MenuDenetimi
{
    const int Sol = 34, Uzunluk = En - 80, Adim = Uzunluk / (Ayarlar.KademeSayisi - 1);
    readonly Action<int> degisti;
    readonly Action bitti;
    int deger;

    public BoyutSurgusu(Func<Tema> gorunum, int deger, Action<int> degisti, Action bitti)
        : base(gorunum, 44, Dil.T("Boyut", "Size"))
    {
        this.deger = deger;
        this.degisti = degisti;
        this.bitti = bitti;
        Cursor = Cursors.Hand;
    }

    void Ayarla(int yeni)
    {
        yeni = Math.Max(1, Math.Min(Ayarlar.KademeSayisi, yeni));
        if (yeni == deger) return;
        deger = yeni;
        degisti(yeni);
        Invalidate();
    }

    protected override void Kaydir(int yon) { Ayarla(deger + yon); bitti(); }

    void FareyeGore(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) Ayarla(1 + (int)Math.Round((e.X - Sol) / (double)Adim));
    }

    protected override void OnMouseDown(MouseEventArgs e) { FareyeGore(e); base.OnMouseDown(e); }
    protected override void OnMouseMove(MouseEventArgs e) { FareyeGore(e); base.OnMouseMove(e); }
    protected override void OnMouseUp(MouseEventArgs e) { bitti(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var t = Gorunum();
        var g = e.Graphics;
        int orta = Height / 2, x = Sol + (deger - 1) * Adim, son = Sol + (Ayarlar.KademeSayisi - 1) * Adim;
        MenuCizici.Doldur(g, t.Zemin, 0, 0, Width, Height);
        MiniSaat(g, t, 14, orta, 1);
        MiniSaat(g, t, En - 20, orta, 2);
        MenuCizici.Doldur(g, t.CamIci, Sol, orta - 3, son - Sol, 6);
        MenuCizici.Doldur(g, t.Kum, Sol, orta - 3, x - Sol, 6);
        for (int i = 0; i < Ayarlar.KademeSayisi; i++)
            MenuCizici.Doldur(g, i < deger ? t.Kum : t.YaziSoluk, Sol + i * Adim - 1, orta + 11, 2, 4);
        MenuCizici.Doldur(g, t.Dis, x - 7, orta - 11, 14, 20);
        MenuCizici.Doldur(g, t.Halka, x - 5, orta - 9, 10, 16);
        MenuCizici.Doldur(g, t.HalkaAcik, x - 5, orta - 9, 10, 2);
    }

    static void MiniSaat(Graphics g, Tema t, int x, int y, int p)
    {
        int[] en = { 7, 5, 3, 1, 3, 5, 7 };
        for (int i = 0; i < 7; i++)
            MenuCizici.Doldur(g, i == 0 || i == 6 ? t.KapakAcik : t.Kum, x - en[i] * p / 2, y + (2 * i - 7) * p / 2, en[i] * p, p);
    }
}

// Saat sürüklenirken beliren çöp. Sahibi olan saatin üstünde durur, fareyi ve odağı almaz.
class CopKutusu : Form
{
    public const int Boy = Cizici.CopN * 3;
    readonly Tema tema;
    int kapak;

    public CopKutusu(Tema tema, Point orta)
    {
        this.tema = tema;
        Orta = orta;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        Bounds = new Rectangle(orta.X - Boy / 2, orta.Y - Boy / 2, Boy, Boy);
        BicimVer();
    }

    void BicimVer() { using (var b = Cizici.CopCiz(tema, kapak)) Region = Cizici.Bolge(b, Boy); }

    public Point Orta { get; private set; }

    public int Kapak
    {
        get { return kapak; }
        set { if (kapak != value) { kapak = value; BicimVer(); Refresh(); } }
    }

    public bool Icinde(Point p)
    {
        int dx = p.X - Orta.X, dy = p.Y - Orta.Y;
        return dx * dx + dy * dy <= 40 * 40;
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            var c = base.CreateParams;
            c.ExStyle |= 0x08000000 | 0x20;   // WS_EX_NOACTIVATE, WS_EX_TRANSPARENT
            return c;
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        using (var b = Cizici.CopCiz(tema, kapak)) Cizici.Buyut(e.Graphics, b, Boy);
    }
}

// Alarm sesini dosya taşımadan, temanın dalga biçimi ve ezgisiyle bellekte üretir.
public static class Ses
{
    const int Hz = 22050, Dongu = 1600;   // ezgi bu kadar milisaniyede bir yinelenir
    static GCHandle veri;                 // çalarken Windows bu belleği okur, yerinde durmalı

    public static bool Caliyor { get { return veri.IsAllocated; } }

    public static void Cal(Tema t, bool surekli)
    {
        Sus();
        veri = GCHandle.Alloc(Uret(t), GCHandleType.Pinned);
        // 1: beklemeden, 2: çalamazsa Windows sesi çıkarma, 4: bellekten, 8: yinele
        Native.PlaySound(veri.AddrOfPinnedObject(), IntPtr.Zero, 1 | 2 | 4 | (surekli ? 8u : 0));
    }

    public static void Sus()
    {
        if (!veri.IsAllocated) return;
        Native.PlaySound(IntPtr.Zero, IntPtr.Zero, 0);
        veri.Free();
    }

    public static byte[] Uret(Tema t)
    {
        var ses = new short[Hz * Dongu / 1000];
        int boy = Hz * t.Vuru / 1000;
        for (int n = 0; n < t.Ezgi.Length; n++)
        {
            if (t.Ezgi[n] == 0) continue;
            double faz = 0;
            for (int i = 0; i < boy; i++)
            {
                double s = i / (double)boy, d;
                faz += 440 * Math.Pow(2, (t.Ezgi[n] + t.Kayma * s - 69) / 12) / Hz;
                double f = faz % 1;
                switch (t.Dalga)
                {
                    case Dalga.Sinus: d = 0.4 * Math.Sin(2 * Math.PI * f); break;
                    case Dalga.Ucgen: d = 0.4 * (4 * Math.Abs(f - 0.5) - 1); break;
                    case Dalga.Kare: d = f < 0.5 ? 0.14 : -0.14; break;
                    default: d = f < 0.25 ? 0.21 : -0.07; break;
                }
                // Notalar çıtırdamadan başlar ve sönerek biter.
                ses[n * boy + i] = (short)(d * Math.Min(1, i / 100.0) * (1 - s) * short.MaxValue);
            }
        }

        var bellek = new MemoryStream();
        var y = new BinaryWriter(bellek);
        y.Write(0x46464952); y.Write(36 + ses.Length * 2); y.Write(0x45564157);            // RIFF, WAVE
        y.Write(0x20746D66); y.Write(16); y.Write((short)1); y.Write((short)1);            // fmt: PCM, tek kanal
        y.Write(Hz); y.Write(Hz * 2); y.Write((short)2); y.Write((short)16);
        y.Write(0x61746164); y.Write(ses.Length * 2);                                      // data
        foreach (short d in ses) y.Write(d);
        return bellek.ToArray();
    }
}

static class Native
{
    [DllImport("winmm.dll")] public static extern bool PlaySound(IntPtr ses, IntPtr mod, uint bayrak);
    public delegate IntPtr HookProc(int kod, IntPtr w, IntPtr l);
    [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int id, HookProc p, IntPtr mod, uint thread);
    [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr h, int kod, IntPtr w, IntPtr l);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string ad);
    [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string sinif, string ad);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool bagla);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr sonra, int x, int y, int en, int boy, uint bayrak);
    [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h, int id, uint ek, uint vk);
    [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern uint RegisterWindowMessage(string ad);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint ileti, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] public static extern bool AllowSetForegroundWindow(int pid);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte tarama, uint bayrak, UIntPtr ek);

    public delegate void OlayProc(IntPtr kanca, uint olay, IntPtr h, int nesne, int cocuk, uint thread, uint zaman);
    [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint ilk, uint son, IntPtr mod, OlayProc p, uint pid, uint thread, uint bayrak);
    [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr h);
    public delegate bool PencereProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(PencereProc p, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, System.Text.StringBuilder yazi, int boy);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int alan);
    [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, uint yon);
    [DllImport("user32.dll")] public static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindowAsync(IntPtr h, int nasil);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Kenarlar r);
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int ne, out Kenarlar r, int boy);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int ne, out int deger, int boy);

    [StructLayout(LayoutKind.Sequential)]
    struct Kenarlar { public int Sol, Ust, Sag, Alt; }

    public static bool HepUstte(IntPtr h) { return (GetWindowLong(h, -20) & 8) != 0; }

    // Başka masaüstündeki ve askıya alınmış pencereler görünür sayılır ama örtülüdür.
    public static bool Ortulu(IntPtr h)
    {
        int deger;
        return DwmGetWindowAttribute(h, 14, out deger, 4) == 0 && deger != 0;
    }

    // Pencerenin göze görünen alanı. GetWindowRect görünmez kenarlıkları da sayar; DWM saymaz ama
    // ölçeği farklı monitörlerde gerçek piksel verir. Kenarlık payı bu yüzden gerçek pikselde ölçülüp çevrilir.
    public static Rectangle PencereAlani(IntPtr h)
    {
        Kenarlar r, g, d;
        GetWindowRect(h, out r);
        var alan = Rectangle.FromLTRB(r.Sol, r.Ust, r.Sag, r.Alt);
        try
        {
            var eski = SetThreadDpiAwarenessContext((IntPtr)(-3));
            bool tamam = GetWindowRect(h, out g);
            if (eski != IntPtr.Zero) SetThreadDpiAwarenessContext(eski);
            if (tamam && g.Sag > g.Sol && DwmGetWindowAttribute(h, 9, out d, 16) == 0)
            {
                double k = (r.Sag - r.Sol) / (double)(g.Sag - g.Sol);
                alan = Rectangle.FromLTRB(r.Sol + (int)Math.Round((d.Sol - g.Sol) * k), r.Ust + (int)Math.Round((d.Ust - g.Ust) * k),
                                          r.Sag + (int)Math.Round((d.Sag - g.Sag) * k), r.Alt + (int)Math.Round((d.Alt - g.Alt) * k));
            }
        }
        catch (EntryPointNotFoundException) { }   // eski Windows
        // Ekranı kaplayan pencerenin kenarları ekrandan taşar.
        if (IsZoomed(h)) alan.Intersect(Screen.FromHandle(h).Bounds);
        return alan;
    }

    // 0xE8 hiçbir işe atanmamış bir tuş kodudur.
    public static void BosTus()
    {
        keybd_event(0xE8, 0, 0, UIntPtr.Zero);
        keybd_event(0xE8, 0, 2, UIntPtr.Zero);
    }

    [ComImport, Guid("aa509086-5ca9-4c25-8f95-589d3c07b48a")]
    public class VirtualDesktopManager { }

    [ComImport, Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IVirtualDesktopManager
    {
        [PreserveSig] int IsWindowOnCurrentVirtualDesktop(IntPtr h, [MarshalAs(UnmanagedType.Bool)] out bool sonuc);
        [PreserveSig] int GetWindowDesktopId(IntPtr h, out Guid id);
        [PreserveSig] int MoveWindowToDesktop(IntPtr h, ref Guid id);
    }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        bool ilk;
        using (new Mutex(true, "Sandpop_TekKopya", out ilk))
        {
            if (!ilk)
            {
                // Zaten açık: ikinci saat açma, olanı bu masaüstüne çağır.
                Native.AllowSetForegroundWindow(-1);
                Native.PostMessage((IntPtr)0xFFFF, Pencere.BurayaGelIletisi, IntPtr.Zero, IntPtr.Zero);
                return;
            }
            Native.SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Pencere());
        }
    }
}
