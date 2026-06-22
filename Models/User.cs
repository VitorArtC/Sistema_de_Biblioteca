using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Nome Completo")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User"; // "Admin" ou "User"
}
