using System.ComponentModel.DataAnnotations;

namespace PortalNoticias.Models;

public class Noticia
{
    public int Id { get; set; }

    [Required, StringLength(250)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Texto { get; set; } = string.Empty;

    [Required]
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<NoticiaTag> NoticiasTags { get; set; } = new List<NoticiaTag>();
}
