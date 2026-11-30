using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StoreLab.Models;
public class Order
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    [Column(TypeName="decimal(18,2)")] public decimal TotalPrice { get; set; }
    [Required, StringLength(250)] public string ShippingAddress { get; set; } = "";
    [StringLength(1000)] public string? Notes { get; set; }
    [Required, StringLength(20)] public string Status { get; set; } = "Mới";
    public List<OrderDetail> OrderDetails { get; set; } = new();
}
