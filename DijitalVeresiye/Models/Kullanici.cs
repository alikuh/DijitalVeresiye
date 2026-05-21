using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class Kullanici
    {
        [Key]
        public int KullaniciId { get; set; }
        public string KullaniciAd { get; set; }
        public string KullaniciSoyad { get; set; }
        public string KullaniciTelefon { get; set; }
        public string KullaniciSifre { get; set; }
        public ICollection<KullaniciRolleri> KullaniciRolleri { get; set; }
        public ICollection<HesapHareketi> MusteriHareketleri { get; set; }
        public ICollection<HesapHareketi> KasiyerHareketleri { get; set; }
    }
}
