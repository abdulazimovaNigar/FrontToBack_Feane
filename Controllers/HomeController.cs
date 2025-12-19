using Microsoft.AspNetCore.Mvc;
namespace Front_to_Back_Feane.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() 
    {
        return View();
    }
}
