using System.ComponentModel.DataAnnotations;
namespace StoreLab.ViewModels;
public class ProductFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage="Nhập tên sản phẩm."), StringLength(100)] public string Name { get; set; } = "";
    [Range(typeof(decimal),"0.01","1000000000",ErrorMessage="Giá phải lớn hơn 0.")] public decimal Price { get; set; }
    [StringLength(2000)] public string Description { get; set; } = "";
    [Range(1,int.MaxValue,ErrorMessage="Chọn danh mục.")] public int CategoryId { get; set; }
    public IFormFile? Image { get; set; }
    public List<IFormFile>? MoreImages { get; set; }
    public string? CurrentImage { get; set; }
    public List<string> CurrentImages { get; set; } = new();
}
