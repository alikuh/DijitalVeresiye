using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DijitalVeresiye.Models
{
    public class HesapHareketi
    {
        [Key]
        public int HesapHareketId { get; set; }
        public int MusteriKullaniciFkId { get; set; }
        public Kullanici Musteri { get; set; }
        public int KasiyerKullaniciFkId { get; set; }
        public Kullanici Kasiyer { get; set; }
        public decimal IslemTutari { get; set; }
        public string? Aciklama { get; set; }
        public DateTime IslemTarihi { get; set; }
        public int IslemTipiFkId { get; set; }
        [ForeignKey("IslemTipiFkId")]
        public IslemTipi IslemTipi { get; set; }

        public ICollection<HesapHareketiDetay> Detaylar { get; set; }
    }
}