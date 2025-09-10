using CalculatorSess0809.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace MvcCalculatorApp.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult CalculatorV()
        {
            return View("CalculatorV");
        }

        
        [HttpPost]
        public IActionResult Calculate(Calculator model, string action)
        {
            if (action == "Sum")
            {
                model.Result = model.Number1 + model.Number2;
            }
            else if (action == "Difference")
            {
                model.Result = model.Number1 - model.Number2;
            }
            else if (action == "multiply")
            {
                model.Result = model.Number1 * model.Number2;
            }
            else if (action == "divide")
            {
                model.Result = model.Number1 / model.Number2;
            }
            else if(action == "power")
            {
                model.Result = (float)Math.Pow(model.Number1, model.Number2);
            }
            else if(action == "root")
            {
                model.Result = (float)Math.Pow(model.Number1, 1.0 / model.Number2);
            }
            else if (action == "Equation")
            {

            }
                return View("CalculatorV", model);
        }
    }
}