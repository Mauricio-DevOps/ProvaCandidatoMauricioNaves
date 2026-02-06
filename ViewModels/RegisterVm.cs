using System.ComponentModel.DataAnnotations;

namespace PortalNoticias.ViewModels;

public class RegisterVm
{
    [Required, StringLength(250)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(250)]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    public string Senha { get; set; } = string.Empty;
}
