using AutoServiceSales.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServiceSales.Entities.Concrete;

public class Sale:IEntity
{
    public int Id { get; set; }
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Satış Fiyatı")]
    public decimal SalePrice { get; set; }
    [Required]
    [Display(Name = "Satış Tarihi")]
    public DateTime SaleDate { get; set; }
    public int CarId { get; set; }
    public Car? Car { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

}
