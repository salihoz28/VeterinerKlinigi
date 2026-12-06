using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

public class HizmetlerController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        Hizmet[] hizmetler =
        [
            new("Genel muayene", 30, 600m),
            new("Aşı uygulaması", 20, 450m),
            new("Tırnak bakımı", 15, 250m)
        ];

        return View(hizmetler);
    }
}
