using System.Diagnostics;
using BudgetApp.Models;
using BudgetApp.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Controllers;

public class HomeController(ITransactionService transactions) : Controller
{
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    [HttpGet("/loan-calculator")]
    public IActionResult LoanCalculator([FromQuery] LoanCalculatorViewModel model)
    {
        if (!Request.Query.ContainsKey(nameof(model.Amount)))
            ModelState.Clear();
        else if (ModelState.IsValid)
            model.Calculate();

        return View(model);
    }

    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return View();

        return View(await transactions.GetMonthlySummaryAsync(DateTime.Today));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
