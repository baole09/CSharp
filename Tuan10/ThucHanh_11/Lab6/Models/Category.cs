using System.ComponentModel.DataAnnotations;
namespace StoreLab.Models;
public class Category
{
    public int Id { get; set; }
    [Required(ErrorMessage="Nhập tên danh mục."), StringLength(50)]
    public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = new();
}
