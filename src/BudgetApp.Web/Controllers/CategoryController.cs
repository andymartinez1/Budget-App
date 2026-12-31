using BudgetApp.Models;
using BudgetApp.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Controllers;

[Authorize]
public class CategoryController : ToastController
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoryController> _logger;

    public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    // GET: Category
    public async Task<IActionResult> Index(int? pageNumber = 1)
    {
        var categories = await _categoryService.GetAllAsync();
        var categoryVm = new TransactionCategoryViewModel { Categories = categories };
        categoryVm.SetCategories(categories);

        var pageSize = 7;
        var currentPage = pageNumber ?? 1;
        var totalCount = categories.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Set paged items
        categoryVm.Categories = categories
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Expose paging info to the view
        ViewBag.CurrentPage = currentPage;
        ViewBag.TotalPages = totalPages;

        return View(categoryVm);
    }

    // GET: Category/Create
    public async Task<IActionResult> Create()
    {
        var categoryVm = new CategoryViewModel();

        return PartialView("_CreateCategoryModalPartial", categoryVm);
    }

    // POST: Category/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoryId,Name")] CategoryViewModel categoryVm)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_CreateCategoryModalPartial", categoryVm);
        }

        var saved = await _categoryService.AddAsync(categoryVm);
        return saved is null
            ? SaveFailed("Unable to create the category. Please try again.")
            : Saved("Category created successfully.");
    }

    // GET: Category/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var categoryToUpdate = await _categoryService.GetByIdAsync(id);

        var categoryVm = new CategoryViewModel(categoryToUpdate);

        return PartialView("_EditCategoryModalPartial", categoryVm);
    }

    // POST: Category/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("CategoryId,Name")] CategoryViewModel categoryVm
    )
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_EditCategoryModalPartial", categoryVm);
        }

        var saved = await _categoryService.UpdateAsync(id, categoryVm);
        return saved is null
            ? SaveFailed("Unable to update the category. Please try again.")
            : Saved("Category updated successfully.");
    }

    // GET: Category/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        var categoryVm = new CategoryViewModel { Name = category.Name };

        return PartialView("_DeleteCategoryModalPartial", categoryVm);
    }

    // POST: Category/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (result.Succeeded)
            TempData["Success"] = "Category deleted successfully.";
        else
            TempData["Error"] = result.ErrorMessage ?? "Unable to delete the category.";

        return RedirectToAction(nameof(Index));
    }
}
