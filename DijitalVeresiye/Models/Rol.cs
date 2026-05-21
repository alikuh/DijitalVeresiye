using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; }
        public string RolAdi { get; set; }
        public ICollection<KullaniciRolleri> KullaniciRolleri { get; set; }
    }
}
