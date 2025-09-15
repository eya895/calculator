using Microsoft.AspNetCore.Mvc;
using CalculatorSess0809.Models;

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
            switch (action)
            {
                case "Sum":
                    model.Result = model.Number1 + model.Number2;
                    break;
                case "Difference":
                    model.Result = model.Number1 - model.Number2;
                    break;
                case "Multiply":
                    model.Result = model.Number1 * model.Number2;
                    break;
                case "Divide":
                    model.Result = model.Number1 / model.Number2;
                    break;
                case "Power":
                    model.Result = (float)Math.Pow(model.Number1, model.Number2);
                    break;
                case "root":
                    model.Result = (float)Math.Pow(model.Number1, 1.0 / model.Number2);
                    break;
                case "CalculateEquation":
                    int currIndex;
                    if (model.Equation == null)
                    {
                        model.Result = 0;
                    }
                    else
                    {
                        //looking for '^'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == '^')
                            {
                                currIndex--;
                                while (currIndex >= 0 && (model.Equation[currIndex] != 'r' && model.Equation[currIndex] != '*' && model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != '^' && model.Equation[currIndex] != 'r' && model.Equation[currIndex] != 'r' && model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex-1;
                                model.CurrResult = (float)Math.Pow(model.Number1, model.Number2);
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        //looking for 'r'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == 'r')
                            {
                                currIndex--;
                                while (currIndex >= 0 && (model.Equation[currIndex] != '*' && model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != 'r' && model.Equation[currIndex] != '*' && model.Equation[currIndex] != '/' && model.Equation[currIndex] != '*' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex-1;
                                model.CurrResult = (float)Math.Pow(model.Number2, 1.0 / model.Number1);
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        //looking for '*'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == '*')
                            {
                                currIndex--;
                                while (currIndex >= 0 && (model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != '*' && model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex-1;
                                model.CurrResult = model.Number1 * model.Number2;
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        //looking for '/'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == '/')
                            {
                                currIndex--;
                                while (currIndex >= 0 && (model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != '/' && model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex - 1;
                                model.CurrResult = model.Number1 / model.Number2;
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex-2);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        //looking for '+'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == '+')
                            {
                                currIndex--;
                                while (currIndex >= 0 && (model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != '+' && model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex - 1;
                                model.CurrResult = model.Number1 + model.Number2;
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        //looking for '-'
                        for (int i = 0; i < model.Equation.Length; i++)
                        {
                            currIndex = i;
                            if (model.Equation[i] == '-')
                            {
                                currIndex--;
                                while (currIndex >= 0)
                                {
                                    model.TempEquation = model.Equation[currIndex] + model.TempEquation;
                                    currIndex--;
                                }
                                model.Number1 = float.Parse(model.TempEquation);
                                model.TempEquation = string.Empty;
                                model.startingIndex = currIndex + 1;
                                currIndex = i + 1;
                                while (currIndex < model.Equation.Length && (model.Equation[currIndex] != '-'))
                                {
                                    model.TempEquation += model.Equation[currIndex];
                                    currIndex++;
                                }
                                model.Number2 = float.Parse(model.TempEquation);
                                model.endingIndex = currIndex - 1;
                                model.CurrResult = model.Number1 - model.Number2;
                                model.Equation = model.Equation.Remove(model.startingIndex, model.endingIndex);
                                model.Equation = model.Equation.Insert(model.startingIndex, model.CurrResult.ToString());
                                i = model.startingIndex;
                            }
                        }
                        model.Result = float.Parse(model.Equation);
                    }
                    break;
            }
            return View("CalculatorV", model);
        }
    }
}