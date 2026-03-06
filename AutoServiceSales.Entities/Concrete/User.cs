using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace AutoServiceSales.Entities.Concrete;

public class User:IEntity
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Ad alanı zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Soyad alanı zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string Surname { get; set; }
    [Required(ErrorMessage = "Email alanı zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
    [StringLength(100, ErrorMessage = "Email en fazla 100 karakter olabilir.")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone]
    [StringLength(15)]
    [Display(Name = "Telefon Numarası")]
    public string PhoneNumber { get; set; }
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; }
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, ErrorMessage = "Şifre alanı için karakter sınırına ulaşıldı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; }
    [Display(Name = "Aktif mi?")]
    public bool IsActive { get; set; }
    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime? CreatedTime { get; set; } = DateTime.Now;
    public int RoleId { get; set; }
    public Role? Role { get; set; }
}
