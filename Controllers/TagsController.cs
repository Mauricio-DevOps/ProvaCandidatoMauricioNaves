using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalNoticias.Data;
using PortalNoticias.Models;

namespace PortalNoticias.Controllers;

public class TagsController : Controller
{
    private readonly AppDbContext _db;
    public TagsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Tags.AsNoTracking().OrderBy(t => t.Descricao).ToListAsync());

    [Authorize]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Create(Tag tag)
    {
        if (!ModelState.IsValid) return View(tag);
        _db.Tags.Add(tag);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tag = await _db.Tags.FindAsync(id);
        if (tag is null) return NotFound();
        return View(tag);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tag tag)
    {
        if (id != tag.Id) return BadRequest();
        if (!ModelState.IsValid) return View(tag);

        _db.Entry(tag).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var tag = await _db.Tags.FindAsync(id);
        if (tag is null) return NotFound();
        return View(tag);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tag = await _db.Tags.FindAsync(id);
        if (tag is null) return NotFound();

        _db.Tags.Remove(tag);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
