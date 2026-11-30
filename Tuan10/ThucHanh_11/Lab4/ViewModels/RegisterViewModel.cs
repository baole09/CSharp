using System.ComponentModel.DataAnnotations;
namespace StoreLab.ViewModels;
public class RegisterViewModel
{
    [Required(ErrorMessage="Nhập tên."), StringLength(50)] public string FirstName { get; set; } = "";
    [Required(ErrorMessage="Nhập họ."), StringLength(50)] public string LastName { get; set; } = "";
    [Required(ErrorMessage="Nhập email."), EmailAddress] public string Email { get; set; } = "";
    [Range(16,120,ErrorMessage="Tuổi từ 16 đến 120.")] public int Age { get; set; }
    [StringLength(200)] public string? Address { get; set; }
    [Required, StringLength(100, MinimumLength=8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Compare(nameof(Password), ErrorMessage="Hai mật khẩu chưa khớp."), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
}
