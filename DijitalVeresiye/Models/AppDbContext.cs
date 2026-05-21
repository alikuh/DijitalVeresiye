using Microsoft.EntityFrameworkCore;


namespace DijitalVeresiye.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanici { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<KullaniciRolleri> KullaniciRolleri { get; set; }
        public DbSet<Kategori> Kategori { get; set; }
        public DbSet<Urun> Urun { get; set; }
        public DbSet<IslemTipi> IslemTipi { get; set; }
        public DbSet<HesapHareketi> HesapHareketi { get; set; }
        public DbSet<HesapHareketiDetay> HesapHareketiDetay { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HesapHareketi>()
                .HasOne(h => h.Musteri)
                .WithMany(k => k.MusteriHareketleri)
                .HasForeignKey(h => h.MusteriKullaniciFkId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HesapHareketi>()
                .HasOne(h => h.Kasiyer)
                .WithMany(k => k.KasiyerHareketleri)
                .HasForeignKey(h => h.KasiyerKullaniciFkId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}