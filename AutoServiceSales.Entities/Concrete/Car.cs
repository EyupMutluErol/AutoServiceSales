using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServiceSales.Entities.Concrete;

public class Car:IEntity
{
    public int Id { get; set; }
    [Required]
    [Display(Name = "Model Yılı")]
    public int MarqueYear { get; set; } // Model yılı
    [Required]
    [StringLength(30,ErrorMessage = "Renk alanı en fazla 30 karakter olabilir.")]
    [Display(Name = "Renk")]
    public string Color { get; set; }
    [Required]
    [StringLength(50,ErrorMessage = "Model alanı en fazla 50 karakter olabilir.")]
    [Display(Name = "Model")]
    public string Marque { get; set; } // Model
    [Required]
    [StringLength(30,ErrorMessage = "Kasa tipi alanı en fazla 30 karakter olabilir.")]
    [Display(Name = "Kasa Tipi")]
    public string BodyType { get; set; } // Kasa tipi
    [StringLength(20, ErrorMessage = "Plaka alanı en fazla 20 karakter olabilir.")]
    [Display(Name = "Plaka")]
    public string? LicenseNumber { get; set; }
    [Required]
    [StringLength(50)]
    [Display(Name = "Şasi No")]
    public string ChassisNo { get; set; }
    [StringLength(500, ErrorMessage = "Not alanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string Notes { get; set; }
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Fiyat")]
    public decimal Price { get; set; }
    [Display(Name = "Satışta mı?")]
    public bool IsOnSale { get; set; } // Satışta mı
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

}
