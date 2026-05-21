using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class KategoriController : Controller
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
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

            var kategoriler = await _context.Kategori.ToListAsync();
            return View(kategoriler);
        }

        public IActionResult Ekle()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin" && rol != "Yetkili")
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(string kategoriAdi, string aciklama)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var kategori = new Kategori
            {
                KategoriAdi = kategoriAdi,
                KategoriAciklama = aciklama
            };

            _context.Kategori.Add(kategori);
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

            var kategori = await _context.Kategori.FindAsync(id);
            if (kategori == null)
                return RedirectToAction("Index");

            return View(kategori);
        }

        [HttpPost]
        public async Task<IActionResult> Duzenle(int id, string kategoriAdi, string aciklama)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var kategori = await _context.Kategori.FindAsync(id);
            if (kategori == null)
                return RedirectToAction("Index");

            kategori.KategoriAdi = kategoriAdi;
            kategori.KategoriAciklama = aciklama;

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

            var kategori = await _context.Kategori.FindAsync(id);
            if (kategori == null)
                return RedirectToAction("Index");

            _context.Kategori.Remove(kategori);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}