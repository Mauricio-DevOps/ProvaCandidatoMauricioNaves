using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalNoticias.Data;
using PortalNoticias.Models;
using PortalNoticias.Services;
using PortalNoticias.ViewModels;

namespace PortalNoticias.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<AccountController> _logger;

    public AccountController(AppDbContext db, ILogger<AccountController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = (vm.Email ?? string.Empty).Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (usuario is null)
        {
            ModelState.AddModelError(string.Empty, "Credenciais inválidas.");
            return View(vm);
        }

        var senhaValida = PasswordHasher.Verify(usuario.Senha, vm.Senha);
        if (!senhaValida && usuario.Senha == vm.Senha)
        {
            usuario.Senha = PasswordHasher.Hash(vm.Senha);
            await _db.SaveChangesAsync();
            senhaValida = true;
        }

        if (!senhaValida)
        {
            ModelState.AddModelError(string.Empty, "Credenciais inválidas.");
            return View(vm);
        }

        await SignInAsync(usuario);
        return RedirectToLocal(vm.ReturnUrl);
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegisterVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = (vm.Email ?? string.Empty).Trim().ToLowerInvariant();
        var exists = await _db.Usuarios.AnyAsync(u => u.Email == email);
        if (exists)
        {
            ModelState.AddModelError(nameof(vm.Email), "Este e-mail já está em uso.");
            return View(vm);
        }

        var usuario = new Usuario
        {
            Nome = vm.Nome?.Trim() ?? string.Empty,
            Email = email,
            Senha = PasswordHasher.Hash(vm.Senha)
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        await SignInAsync(usuario);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignInAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }
}
