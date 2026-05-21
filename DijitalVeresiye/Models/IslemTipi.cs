using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class IslemTipi
    {
        [Key]
        public int IslemTipiId { get; set; }
        public string IslemTipiAdi { get; set; } 
        public ICollection<HesapHareketi> HesapHareketleri { get; set; }
    }
}
