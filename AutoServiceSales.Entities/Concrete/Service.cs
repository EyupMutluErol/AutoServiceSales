using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServiceSales.Entities.Concrete;

public class Service : IEntity
{
    public int Id { get; set; }
    [Required]
    [StringLength(250,ErrorMessage = "Araç sorunu alanı en fazla 250 karakter olabilir.")]
    [Display(Name = "Araç Sorunu")]
    public string CarIssue { get; set; }

    [StringLength(500,ErrorMessage = "Not alanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string Notes { get; set; }
    [StringLength(1000,ErrorMessage = "Yapılan işlemler alanı en fazla 1000 karakter olabilir.")]
    [Display(Name = "Yapılan İşlemler")]
    public string? Transactions { get; set; } // Yapılan işlemler
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Servis Ücreti")]
    public decimal ServicePrice { get; set; }
    [Required]
    [Display(Name = "Servise Geliş Tarihi")]
    public DateTime ArrivalDateToService { get; set; }
    [Display(Name = "Servisten Çıkış Tarihi")]
    public DateTime ExitDateFromService { get; set; }
    public bool IsUnderGuarantee { get; set; } // Garanti kapsamında mı

    public int CarId { get; set; }
    public Car? Car { get; set; }

}
