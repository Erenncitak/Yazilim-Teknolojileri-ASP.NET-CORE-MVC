using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebUygulamaProje1.Models
{
    public class Kitap
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Kitap Adı boş bırakılamaz!")]
        [DisplayName("Kitap Adı")]
        [MaxLength(100)]
        public string KitapAdi { get; set; }

        [DisplayName("Tanım")]
        public string Tanim { get; set; }

        [Required(ErrorMessage ="Yazar alanı boş bırakılamaz!")]
        [MaxLength(40)]
        public string Yazar { get; set; }

        [Required(ErrorMessage ="Fiyat alanı boş bırakılamaz!")]
        [Range(10,5000 , ErrorMessage ="Fiyat Minimum 10 maksimum 5000 olabilir!")]
        public double? Fiyat { get; set; }

        [ValidateNever]
        [DisplayName("Kitap Türü")]
        public int KitapTuruId { get; set; }

        [ForeignKey("KitapTuruId")]
        [ValidateNever]
        public KitapTuru KitapTuru { get; set;}

        [ValidateNever]
        public string? ResimUrl { get; set; }
    }
}
