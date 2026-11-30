using System.ComponentModel.DataAnnotations;
namespace StoreLab.Models;
public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Required, StringLength(300)] public string Url { get; set; } = "";
}
