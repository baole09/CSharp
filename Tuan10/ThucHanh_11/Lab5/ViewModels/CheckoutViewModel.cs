using System.ComponentModel.DataAnnotations;
namespace StoreLab.ViewModels;
public class CheckoutViewModel
{
    [Required(ErrorMessage="Nhập địa chỉ giao hàng."),StringLength(250)]
    [Display(Name="Địa chỉ giao hàng")]
    public string ShippingAddress { get; set; } = "";
    [StringLength(1000)] public string? Notes { get; set; }
}
