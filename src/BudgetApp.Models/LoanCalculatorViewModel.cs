using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class LoanCalculatorViewModel
{
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Enter a positive loan amount.")]
    public decimal Amount { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired]
    [Range(0, double.MaxValue, ErrorMessage = "Enter a non-negative annual interest rate.")]
    public decimal Rate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Enter a positive number of years.")]
    public int Term { get; set; }

    public double? MonthlyPayment { get; private set; }

    public void Calculate()
    {
        double months = Term * 12d;
        double rate = (double)Rate / 1200;
        MonthlyPayment = rate == 0
            ? (double)Amount / months
            : (double)Amount * rate / -double.ExpM1(-months * double.LogP1(rate));
    }
}