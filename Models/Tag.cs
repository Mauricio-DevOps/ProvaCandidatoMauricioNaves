using System.ComponentModel.DataAnnotations;

namespace PortalNoticias.Models;

public class Tag
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Descricao { get; set; } = string.Empty;

    public ICollection<NoticiaTag> NoticiasTags { get; set; } = new List<NoticiaTag>();
}
