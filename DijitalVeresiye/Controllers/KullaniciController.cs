using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _context;

        public KullaniciController(AppDbContext context)
        {
            _context = context;
        }

        // Tüm kullanıcıları listele
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol == "Musteri")
                return RedirectToAction("Index", "Home");

            List<Kullanici> kullanicilar;

            if (rol == "Admin")
            {
                // Admin herkesi görür
                kullanicilar = await _context.Kullanici
                    .Include(k => k.KullaniciRolleri)
                        .ThenInclude(kr => kr.Rol)
                    .ToListAsync();
            }
            else
            {
                // Yetkili sadece müşterileri görür
                kullanicilar = await _context.KullaniciRolleri
                .Include(kr => kr.Kullanici)
                .ThenInclude(k => k.KullaniciRolleri)
                .ThenInclude(kr => kr.Rol)
                .Include(kr => kr.Rol)
                .Where(kr => kr.Rol.RolAdi == "Musteri")
                .Select(kr => kr.Kullanici)
                .ToListAsync();
            }

            return View(kullanicilar);
        }

        // Yeni kullanıcı ekleme (GET)
        public async Task<IActionResult> Ekle()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin")
                return RedirectToAction("Index");

            ViewBag.Roller = await _context.Rol.ToListAsync();
            return View();
        }

        // Yeni kullanıcı ekleme (POST)
        [HttpPost]
        public async Task<IActionResult> Ekle(string kullaniciAd, string kullaniciSoyad, string telefon, string sifre, int rolId)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            // Aynı kullanıcı adı var mı 
            var mevcutKullanici = await _context.Kullanici
                .FirstOrDefaultAsync(k => k.KullaniciAd == kullaniciAd);

            if (mevcutKullanici != null)
            {
                ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor.";
                ViewBag.Roller = await _context.Rol.ToListAsync();
                return View();
            }

            var yeniKullanici = new Kullanici
            {
                KullaniciAd = kullaniciAd,
                KullaniciSoyad = kullaniciSoyad,
                KullaniciTelefon = telefon,
                KullaniciSifre = sifre
            };

            _context.Kullanici.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            // Rolü bağla
            var kullaniciRol = new KullaniciRolleri
            {
                KullaniciFkId = yeniKullanici.KullaniciId,
                RolFkId = rolId
            };

            _context.KullaniciRolleri.Add(kullaniciRol);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Kullanıcı düzenleme (GET)
        public async Task<IActionResult> Duzenle(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin")
                return RedirectToAction("Index");

            var kullanici = await _context.Kullanici
                .Include(k => k.KullaniciRolleri)
                .FirstOrDefaultAsync(k => k.KullaniciId == id);

            if (kullanici == null)
                return RedirectToAction("Index");

            ViewBag.Roller = await _context.Rol.ToListAsync();
            ViewBag.MevcutRolId = kullanici.KullaniciRolleri.FirstOrDefault()?.RolFkId;

            return View(kullanici);
        }

        // Kullanıcı düzenleme (POST)
        [HttpPost]
        public async Task<IActionResult> Duzenle(int id, string kullaniciAd, string kullaniciSoyad, string telefon, string sifre, int rolId)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var kullanici = await _context.Kullanici
                .Include(k => k.KullaniciRolleri)
                .FirstOrDefaultAsync(k => k.KullaniciId == id);

            if (kullanici == null)
                return RedirectToAction("Index");

            kullanici.KullaniciAd = kullaniciAd;
            kullanici.KullaniciSoyad = kullaniciSoyad;
            kullanici.KullaniciTelefon = telefon;
            kullanici.KullaniciSifre = sifre;

            // Rolü güncelle
            var mevcutRol = kullanici.KullaniciRolleri.FirstOrDefault();
            if (mevcutRol != null)
                mevcutRol.RolFkId = rolId;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Kullanıcı silme
        public async Task<IActionResult> Sil(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin")
                return RedirectToAction("Index");

            // Kendini silemesin
            var oturumId = HttpContext.Session.GetInt32("KullaniciId");
            if (oturumId == id)
            {
                TempData["Hata"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction("Index");
            }

            var kullanici = await _context.Kullanici
                .Include(k => k.KullaniciRolleri)
                .FirstOrDefaultAsync(k => k.KullaniciId == id);

            if (kullanici == null)
                return RedirectToAction("Index");

            _context.KullaniciRolleri.RemoveRange(kullanici.KullaniciRolleri);
            _context.Kullanici.Remove(kullanici);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}