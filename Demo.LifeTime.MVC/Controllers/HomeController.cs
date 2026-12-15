using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Demo.LifeTime.MVC.Models;
using Demo.LifeTime.MVC.Tools;

namespace Demo.LifeTime.MVC.Controllers;

public class HomeController(ISingleton singleton, IScoped scoped, ITransient transient, GuidService guidService) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Singleton = singleton.Id.ToString();
        ViewBag.Scoped = scoped.Id.ToString();
        ViewBag.Transient = transient.Id.ToString();

        ViewBag.ServiceSingleton = guidService.Singleton.Id.ToString();
        ViewBag.ServiceScoped = guidService.Scoped.Id.ToString();
        ViewBag.ServiceTransient = guidService.Transient.Id.ToString();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
