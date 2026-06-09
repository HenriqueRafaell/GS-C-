using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

[Authorize]
public class HomeController(ApiService api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var stats = await api.GetStatsAsync();
        var recentes = await api.GetRecentesAsync(8);
        ViewBag.Stats = stats;
        ViewBag.Recentes = recentes;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
