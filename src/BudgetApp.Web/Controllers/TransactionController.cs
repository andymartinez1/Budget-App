using BudgetApp.Models;
using BudgetApp.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Controllers;

[Authorize]
public class TransactionController : ToastController
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<TransactionController> _logger;
    private readonly ITransactionService _transactionService;

    public TransactionController(
        ITransactionService transactionService,
        ICategoryService categoryService,
        ILogger<TransactionController> logger
    )
    {
        _transactionService = transactionService;
        _categoryService = categoryService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string filterCategory,
        string searchString,
        string startDate,
        string endDate,
        int? pageNumber = 1
    )
    {
        var transactions = await _transactionService.GetAllAsync();
        var categories = await _categoryService.GetAllAsync();

        // Apply filters
        if (!string.IsNullOrEmpty(filterCategory))
            transactions = transactions
                .Where(t =>
                    t.CategoryId.ToString() == filterCategory
                    || (t.Category != null && t.Category.Name == filterCategory)
                )
                .ToList();

        if (!string.IsNullOrEmpty(searchString))
            transactions = transactions
                .Where(t =>
                    t.Name != null
                    && t.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                )
                .ToList();

        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
            transactions = transactions.Where(t => t.Date.Date >= start.Date).ToList();

        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
        {
            var endOfDay = end.Date.AddDays(1).AddTicks(-1);
            transactions = transactions.Where(t => t.Date <= endOfDay).ToList();
        }

        var transactionVm = new TransactionCategoryViewModel
        {
            FilterCategory = filterCategory,
            Transactions = transactions,
            SearchName = searchString,
            SearchStartDate = startDate,
            SearchEndDate = endDate,
        };
        transactionVm.SetCategories(categories);

        var pageSize = 7;
        var currentPage = pageNumber ?? 1;
        var totalCount = transactions.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Set paged items
        transactionVm.Transactions = transactions
            .OrderByDescending(t => t.Date)
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Expose paging info to the view
        ViewBag.CurrentPage = currentPage;
        ViewBag.TotalPages = totalPages;

        return View(transactionVm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var transaction = await _transactionService.GetByIdAsync(id);
        var category = await _categoryService.GetByIdAsync(transaction.CategoryId);

        var transactionVm = new TransactionViewModel
        {
            Amount = transaction.Amount,
            CategoryType = category.Name,
            Date = transaction.Date,
            Name = transaction.Name,
        };

        return PartialView("_DetailsModalPartial", transactionVm);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await _categoryService.GetAllAsync();

        var transactionVm = new TransactionViewModel(categories);

        return PartialView("_CreateModalPartial", transactionVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TransactionId, Name, Date, Amount, CategoryId")] TransactionViewModel transactionVm
    )
    {
        if (!ModelState.IsValid)
        {
            transactionVm.SetCategories(await _categoryService.GetAllAsync());
            return PartialView("_CreateModalPartial", transactionVm);
        }

        var saved = await _transactionService.AddAsync(transactionVm);
        return saved is null
            ? SaveFailed("Unable to create the transaction. Please try again.")
            : Saved("Transaction created successfully.");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var transactionToUpdate = await _transactionService.GetByIdAsync(id);
        var categories = await _categoryService.GetAllAsync();

        var transactionVm = new TransactionViewModel(transactionToUpdate);
        transactionVm.SetCategories(categories);

        return PartialView("_EditModalPartial", transactionVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("TransactionId,Name,Date,Amount,CategoryId,Category")]
            TransactionViewModel transactionVm
    )
    {
        if (!ModelState.IsValid)
        {
            transactionVm.SetCategories(await _categoryService.GetAllAsync());
            return PartialView("_EditModalPartial", transactionVm);
        }

        var saved = await _transactionService.UpdateAsync(id, transactionVm);
        return saved is null
            ? SaveFailed("Unable to update the transaction. Please try again.")
            : Saved("Transaction updated successfully.");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _transactionService.GetByIdAsync(id);
        var category = await _categoryService.GetByIdAsync(transaction.CategoryId);

        var transactionVm = new TransactionViewModel
        {
            Amount = transaction.Amount,
            CategoryType = category.Name,
            Date = transaction.Date,
            Name = transaction.Name,
        };

        return PartialView("_DeleteModalPartial", transactionVm);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _transactionService.DeleteAsync(id);
        if (result.Succeeded)
            TempData["Success"] = "Transaction deleted successfully.";
        else
            TempData["Error"] = result.ErrorMessage ?? "Unable to delete the transaction.";

        return RedirectToAction(nameof(Index));
    }
}
