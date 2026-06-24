using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebUygulamaProje1.Models
{
    public class KitapTuru
    {
        [Key] // Hangi property nin üzerine yazılırsa onu primaryKey yapar
        public int Id { get; set; }
        [Required(ErrorMessage ="Kitap Türü Adı boş bırakılamaz!")] // hangi propery nin üzerine yazılırsa onu 'not null' yapar.
        [MaxLength(25)] // nvarchar(25) işlevi
        [DisplayName("Kitap Türü Adı")] // label etiketi içerisinde asp-for="Ad" yaptığımızda html kısmında 'Ad' yerine gözükecek string ifade 
        public string Ad { get; set; }
    }
}
