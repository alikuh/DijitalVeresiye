using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class UrunController : Controller
    {
        private readonly AppDbContext _context;

        public UrunController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin" && rol != "Yetkili")
                return RedirectToAction("Index", "Home");

            var urunler = await _context.Urun
                .Include(u => u.Kategori)
                .ToListAsync();

            return View(urunler);
        }

        public async Task<IActionResult> Ekle()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin" && rol != "Yetkili")
                return RedirectToAction("Index", "Home");

            ViewBag.Kategoriler = await _context.Kategori.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(string urunAdi, decimal birimFiyat, int kategoriId)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var urun = new Urun
            {
                UrunAdi = urunAdi,
                UrunBirimFiyati = birimFiyat,
                KategoriFkId = kategoriId
            };

            _context.Urun.Add(urun);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin" && rol != "Yetkili")
                return RedirectToAction("Index", "Home");

            var urun = await _context.Urun.FindAsync(id);
            if (urun == null)
                return RedirectToAction("Index");

            ViewBag.Kategoriler = await _context.Kategori.ToListAsync();
            return View(urun);
        }

        [HttpPost]
        public async Task<IActionResult> Duzenle(int id, string urunAdi, decimal birimFiyat, int kategoriId)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var urun = await _context.Urun.FindAsync(id);
            if (urun == null)
                return RedirectToAction("Index");

            urun.UrunAdi = urunAdi;
            urun.UrunBirimFiyati = birimFiyat;
            urun.KategoriFkId = kategoriId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Sil(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin" && rol != "Yetkili")
                return RedirectToAction("Index", "Home");

            var urun = await _context.Urun.FindAsync(id);
            if (urun == null)
                return RedirectToAction("Index");

            _context.Urun.Remove(urun);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}