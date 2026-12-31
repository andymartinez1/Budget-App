using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Controllers;

public abstract class ToastController : Controller
{
    private bool IsAjax => Request.Headers.XRequestedWith == "XMLHttpRequest";

    protected IActionResult Saved(string message)
    {
        TempData["Success"] = message;
        // AJAX reloads the page itself. A redirect would consume the toast early.
        return IsAjax ? NoContent() : RedirectToAction("Index");
    }

    protected IActionResult SaveFailed(string message)
    {
        TempData["Error"] = message;
        return IsAjax ? PartialView("_ToastPartial") : RedirectToAction("Index");
    }
}
