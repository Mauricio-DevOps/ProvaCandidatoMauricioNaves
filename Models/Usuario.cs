using System.ComponentModel.DataAnnotations;

namespace PortalNoticias.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(250)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Senha { get; set; } = string.Empty;

    [Required, StringLength(250), EmailAddress]
    public string Email { get; set; } = string.Empty;

    public ICollection<Noticia> Noticias { get; set; } = new List<Noticia>();
}
