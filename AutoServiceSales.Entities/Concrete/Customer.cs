using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace AutoServiceSales.Entities.Concrete;

public class Customer:IEntity
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Ad alanı zorunludur.")]
    [StringLength(50,ErrorMessage = "Ad alanı en fazla 50 karakter olabilir.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Soyad alanı zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad alanı en fazla 50 karakter olabilir.")]
    public string Surname { get; set; }
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    [Display(Name = "TC Kimlik No")]
    public string? TcNo { get; set; }
    [Required]
    [EmailAddress]
    [StringLength(100, ErrorMessage = "Email alanı en fazla 100 karakter olabilir.")]
    public string Email { get; set; }
    [StringLength(250, ErrorMessage = "Adres alanı en fazla 250 karakter olabilir.")]
    [Display(Name = "Adres")]
    public string? Address { get; set; }
    [Required]
    [Phone]
    [StringLength(15)]
    [Display(Name = "Telefon Numarası")]
    public string PhoneNumber { get; set; }
    [StringLength(500,ErrorMessage = "Not alanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string Notes { get; set; }
    public int? CarId { get; set; }
    public Car? Car { get; set; }



}
