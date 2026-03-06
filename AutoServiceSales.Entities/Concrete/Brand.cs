using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace AutoServiceSales.Entities.Concrete;

public class Brand:IEntity
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Marka adı zorunludur.")]
    [StringLength(50,ErrorMessage = "Marka alanı en fazla 50 karakter olabilir.")]
    [Display(Name = "Marka Adı")]
    public string Name { get; set; }

    public ICollection<Car>? Cars { get; set; }

}
