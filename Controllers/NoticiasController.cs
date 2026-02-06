using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalNoticias.Data;
using PortalNoticias.Models;
using PortalNoticias.ViewModels;

namespace PortalNoticias.Controllers;

public class NoticiasController : Controller
{
    private readonly AppDbContext _db;
    public NoticiasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var lista = await _db.Noticias
            .AsNoTracking()
            .Include(n => n.Usuario)
            .Include(n => n.NoticiasTags).ThenInclude(nt => nt.Tag)
            .OrderByDescending(n => n.Id)
            .ToListAsync();

        return View(lista);
    }

    // Página com container; o form vem via Ajax (Partial)
    [Authorize]
    public IActionResult Create() => View();

    // Carrega o formulário de forma assíncrona (Ajax)
    [HttpGet, Authorize]
    public async Task<IActionResult> CreateForm()
    {
        var usuarioId = ObterUsuarioAtualId();
        if (usuarioId is null)
            return PartialView("_SemUsuario");

        var tags = await _db.Tags.AsNoTracking().OrderBy(t => t.Descricao).ToListAsync();

        var vm = new NoticiaFormVm
        {
            // Você pode escolher um usuário fixo só pra teste, já que CRUD de usuário não é critério
            UsuarioId = usuarioId.Value,
            TagsDisponiveis = tags.Select(t => new TagOptionVm { Id = t.Id, Descricao = t.Descricao }).ToList()
        };

        return PartialView("_NoticiaForm", vm);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> CreateAjax([FromBody] NoticiaFormVm vm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var usuarioId = ObterUsuarioAtualId();
        if (usuarioId is null)
            return Unauthorized();

        var noticia = new Noticia
        {
            Titulo = vm.Titulo,
            Texto = vm.Texto,
            UsuarioId = usuarioId.Value
        };

        foreach (var tagId in vm.TagIds.Distinct())
            noticia.NoticiasTags.Add(new NoticiaTag { TagId = tagId });

        _db.Noticias.Add(noticia);
        await _db.SaveChangesAsync();

        return Ok(new { id = noticia.Id });
    }

    public IActionResult Edit(int id) => View(id); // View só com container

    [HttpGet]
    public async Task<IActionResult> EditForm(int id)
    {
        var noticia = await _db.Noticias
            .Include(n => n.NoticiasTags)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (noticia is null) return NotFound();

        var tags = await _db.Tags.AsNoTracking().OrderBy(t => t.Descricao).ToListAsync();
        var selecionadas = noticia.NoticiasTags.Select(nt => nt.TagId).ToHashSet();

        var vm = new NoticiaFormVm
        {
            Id = noticia.Id,
            Titulo = noticia.Titulo,
            Texto = noticia.Texto,
            UsuarioId = noticia.UsuarioId,
            TagIds = selecionadas.ToList(),
            TagsDisponiveis = tags.Select(t => new TagOptionVm
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Marcada = selecionadas.Contains(t.Id)
            }).ToList()
        };

        return PartialView("_NoticiaForm", vm);
    }

    [HttpPost]
    public async Task<IActionResult> EditAjax([FromBody] NoticiaFormVm vm)
    {
        if (!ModelState.IsValid || vm.Id is null)
            return BadRequest(ModelState);

        var noticia = await _db.Noticias
            .Include(n => n.NoticiasTags)
            .FirstOrDefaultAsync(n => n.Id == vm.Id.Value);

        if (noticia is null) return NotFound();

        noticia.Titulo = vm.Titulo;
        noticia.Texto = vm.Texto;
        noticia.UsuarioId = vm.UsuarioId;

        // Atualiza N:N
        noticia.NoticiasTags.Clear();
        foreach (var tagId in vm.TagIds.Distinct())
            noticia.NoticiasTags.Add(new NoticiaTag { TagId = tagId });

        await _db.SaveChangesAsync();

        return Ok(new { id = noticia.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var noticia = await _db.Noticias
            .Include(n => n.NoticiasTags)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (noticia is null) return NotFound();
        return View(noticia);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var noticia = await _db.Noticias
            .Include(n => n.NoticiasTags)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (noticia is null) return NotFound();

        _db.Noticias.Remove(noticia);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private int? ObterUsuarioAtualId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim is null || !int.TryParse(claim.Value, out var id))
            return null;
        return id;
    }
}
