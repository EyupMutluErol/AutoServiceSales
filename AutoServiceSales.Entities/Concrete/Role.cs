using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace AutoServiceSales.Entities.Concrete;

public class Role:IEntity
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Role adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Role adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Role Adı")]
    public string Name { get; set; }
    public ICollection<User>? Users { get; set; }

}
