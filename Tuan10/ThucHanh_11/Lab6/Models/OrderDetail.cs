using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StoreLab.Models;
public class OrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [Required, StringLength(100)] public string ProductName { get; set; } = "";
    [Range(1, 100)] public int Quantity { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal Price { get; set; }
}
