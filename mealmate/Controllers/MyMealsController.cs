using Microsoft.AspNetCore.Mvc;

namespace mealmate.Controllers;

public class MyMealsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}