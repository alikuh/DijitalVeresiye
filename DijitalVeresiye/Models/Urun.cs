using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class Urun
    {
        [Key]
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public decimal UrunBirimFiyati { get; set; }
        public int KategoriFkId { get; set; }
        [ForeignKey("KategoriFkId")]
        public Kategori Kategori { get; set; }
    }
}
