using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class HesapHareketiController : Controller
    {
        private readonly AppDbContext _context;

        public HesapHareketiController(AppDbContext context)
        {
            _context = context;
        }

        // Admin ve Yetkili > tüm hareketleri görür
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol == "Musteri")
                return RedirectToAction("BorcGecmisim");

            var hareketler = await _context.HesapHareketi
                .Include(h => h.Musteri)
                .Include(h => h.Kasiyer)
                .Include(h => h.IslemTipi)
                .OrderByDescending(h => h.IslemTarihi)
                .ToListAsync();

            return View(hareketler);
        }

        // Yeni hareket ekleme
        // SADECE YETKİLİ 
        public async Task<IActionResult> Ekle()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Yetkili")
                return RedirectToAction("Index");

            var musteriler = await _context.KullaniciRolleri
                .Include(kr => kr.Kullanici)
                .Include(kr => kr.Rol)
                .Where(kr => kr.Rol.RolAdi == "Musteri")
                .Select(kr => kr.Kullanici)
                .ToListAsync();

            var islemTipleri = await _context.IslemTipi.ToListAsync();
            var urunler = await _context.Urun.Include(u => u.Kategori).ToListAsync();

            ViewBag.Musteriler = musteriler;
            ViewBag.IslemTipleri = islemTipleri;
            ViewBag.Urunler = urunler;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(
            int musteriId,
            int islemTipiId,
            string? aciklama,
            List<int>? urunIdler,
            List<int>? adetler)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Yetkili")
                return RedirectToAction("Index");

            var kasiyerId = HttpContext.Session.GetInt32("KullaniciId").Value;

            // İşlem tipini kontrol et
            var islemTipi = await _context.IslemTipi.FindAsync(islemTipiId);

            decimal toplamTutar = 0;
            var detaylar = new List<HesapHareketiDetay>();

            // Borç ise ürünlerden hesapla
            if (islemTipi?.IslemTipiAdi == "Borç" && urunIdler != null && adetler != null)
            {
                for (int i = 0; i < urunIdler.Count; i++)
                {
                    var urun = await _context.Urun.FindAsync(urunIdler[i]);
                    if (urun == null) continue;

                    var adet = adetler[i];
                    var toplam = urun.UrunBirimFiyati * adet;
                    toplamTutar += toplam;

                    detaylar.Add(new HesapHareketiDetay
                    {
                        UrunFkId = urun.UrunId,
                        Adet = adet,
                        BirimFiyat = urun.UrunBirimFiyati,
                        ToplamFiyat = toplam
                    });
                }
            }

            // Ödeme ise formdan gelen tutarı al
            if (islemTipi?.IslemTipiAdi == "Ödeme")
            {
                var tutarStr = Request.Form["manuelTutar"];
                decimal.TryParse(tutarStr, out toplamTutar);
            }

            var hareket = new HesapHareketi
            {
                MusteriKullaniciFkId = musteriId,
                KasiyerKullaniciFkId = kasiyerId,
                IslemTipiFkId = islemTipiId,
                IslemTutari = toplamTutar,
                Aciklama = aciklama,
                IslemTarihi = DateTime.Now,
                Detaylar = detaylar
            };

            _context.HesapHareketi.Add(hareket);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Müşteri için
        public async Task<IActionResult> BorcGecmisim()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId").Value;

            var hareketler = await _context.HesapHareketi
                .Include(h => h.Kasiyer)
                .Include(h => h.IslemTipi)
                .Include(h => h.Detaylar)
                    .ThenInclude(d => d.Urun)
                .Where(h => h.MusteriKullaniciFkId == kullaniciId)
                .OrderByDescending(h => h.IslemTarihi)
                .ToListAsync();

            var toplamBorc = hareketler
                .Where(h => h.IslemTipi.IslemTipiAdi == "Borç")
                .Sum(h => h.IslemTutari);

            var toplamOdeme = hareketler
                .Where(h => h.IslemTipi.IslemTipiAdi == "Ödeme")
                .Sum(h => h.IslemTutari);

            ViewBag.ToplamBorc = toplamBorc;
            ViewBag.ToplamOdeme = toplamOdeme;
            ViewBag.KalanBorc = toplamBorc - toplamOdeme;

            return View(hareketler);
        }
        public async Task<IActionResult> Detay(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var hareket = await _context.HesapHareketi
                .Include(h => h.Musteri)
                .Include(h => h.Kasiyer)
                .Include(h => h.IslemTipi)
                .Include(h => h.Detaylar)
                    .ThenInclude(d => d.Urun)
                .FirstOrDefaultAsync(h => h.HesapHareketId == id);

            if (hareket == null)
                return RedirectToAction("Index");

            return View(hareket);
        }
    }
}