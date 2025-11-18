using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReGan.Models;

namespace ReGan.Controllers
{
    [Authorize]
    public class CalculatorController : Controller
    {
        // GET: CalculatorController
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CalculatorViewModel model)
        {
            if (model != null)
            {
                model.Answer = Calculator.Calculate(model.Expression ?? string.Empty);
            }
            return View(model);
        }
    }
}
