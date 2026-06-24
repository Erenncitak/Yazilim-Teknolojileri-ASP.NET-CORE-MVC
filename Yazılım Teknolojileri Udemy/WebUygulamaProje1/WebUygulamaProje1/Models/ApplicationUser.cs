using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebUygulamaProje1.Models
{
    public class ApplicationUser : IdentityUser // Miras aldığımız mevcut tabloya ekstradan eklediğimiz propler sütun olarak yenileniyor. Ayrı bir tablo oluşturulmuyor
    {
        [Required]
        public int Ogrencino { get; set; }

        public string? Adres { get; set; }

        public string? Fakulte { get; set; }
        public string? Bolum { get; set; }


    }
}
