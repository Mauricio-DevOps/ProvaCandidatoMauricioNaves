using System.ComponentModel.DataAnnotations;

namespace PortalNoticias.ViewModels;

public class NoticiaFormVm
{
    public int? Id { get; set; }

    [Required, StringLength(250)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Texto { get; set; } = string.Empty;

    [Required]
    public int UsuarioId { get; set; }

    // Tags selecionadas.
    public List<int> TagIds { get; set; } = new();

    // Lista usada para montar o checklist no formulário.
    public List<TagOptionVm> TagsDisponiveis { get; set; } = new();
}

public class TagOptionVm
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public bool Marcada { get; set; }
}
