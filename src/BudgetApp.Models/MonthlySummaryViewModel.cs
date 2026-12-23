namespace BudgetApp.Models;

public record MonthlySummaryViewModel(DateTime Month, decimal Income, decimal Expenses)
{
    public decimal Net => Income - Expenses;
}
