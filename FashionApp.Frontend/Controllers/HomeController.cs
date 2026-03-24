using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Models;

namespace FashionApp.Frontend.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly FashionApp.Frontend.Repositories.IWebRepository _webRepo;
    private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

    public HomeController(ILogger<HomeController> logger, 
                          FashionApp.Frontend.Repositories.IWebRepository webRepo,
                          Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        _logger = logger;
        _webRepo = webRepo;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
        var newArrivals = await _webRepo.GetNewArrivalsAsync(10);
        var bestSellers = await _webRepo.GetBestSellersAsync(10);

        ViewBag.BackendUrl = _configuration["BackendApiUrl"]?.TrimEnd('/') ?? "http://localhost:5117";
        ViewBag.NewArrivals = newArrivals;
        ViewBag.BestSellers = bestSellers;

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
