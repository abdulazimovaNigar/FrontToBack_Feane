using Microsoft.AspNetCore.Mvc;

namespace Front_to_Back_Feane.Controllers;

public class AboutController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
