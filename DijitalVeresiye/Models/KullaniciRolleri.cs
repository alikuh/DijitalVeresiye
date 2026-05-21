using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class KullaniciRolleri
    {
        [Key]
        public int KullaniciRollerId { get; set; }
        public int KullaniciFkId { get; set; }
        [ForeignKey("KullaniciFkId")]
        public Kullanici Kullanici { get; set; }
        public int RolFkId { get; set; }
        [ForeignKey("RolFkId")]
        public Rol Rol { get; set; }
    }
}
