using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DijitalVeresiye.Models
{
    public class HesapHareketiDetay
    {
        [Key]
        public int HesapHareketiDetayId { get; set; }

        public int HesapHareketiFkId { get; set; }
        [ForeignKey("HesapHareketiFkId")]
        public HesapHareketi HesapHareketi { get; set; }

        public int UrunFkId { get; set; }
        [ForeignKey("UrunFkId")]
        public Urun Urun { get; set; }

        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamFiyat { get; set; }
    }
}