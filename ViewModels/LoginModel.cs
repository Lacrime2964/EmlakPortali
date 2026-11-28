using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels;

public class LoginModel
{
    [Display(Name = "Kullanıcı adı")]
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    public string UserName { get; set; } = string.Empty;

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
