using System.ComponentModel.DataAnnotations;

namespace labapp.Models;

public class RegisterViewModel
{
    [Required, EmailAddress, Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password), Display(Name = "Hasło")]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Hasła muszą być identyczne.")]
    [Display(Name = "Powtórz hasło")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress, Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password), Display(Name = "Hasło")]
    public string Password { get; set; } = "";

    [Display(Name = "Zapamiętaj mnie")]
    public bool RememberMe { get; set; }
}