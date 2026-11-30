using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreLab.Models;

public class Product
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm."), StringLength(100)]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = "";
    [Column(TypeName = "decimal(18,2)"), Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Giá phải lớn hơn 0.")]
    [Display(Name = "Giá (VNĐ)")]
    public decimal Price { get; set; }
    [StringLength(2000)] public string Description { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [StringLength(300)] public string? ImageUrl { get; set; }
    public List<ProductImage> Images { get; set; } = new();
}
