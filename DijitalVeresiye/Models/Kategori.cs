using System.ComponentModel.DataAnnotations;

namespace DijitalVeresiye.Models
{
    public class Kategori
    {
        [Key]
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; }
        public string? KategoriAciklama { get; set; }
        public ICollection<Urun> Urunler { get; set; }
    }
}
