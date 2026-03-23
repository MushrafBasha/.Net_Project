using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CalculatorModel : PageModel
{
    [BindProperty]
    public double Num1 { get; set; }

    [BindProperty]
    public double Num2 { get; set; }

    [BindProperty]
    public string Operation { get; set; }

    public double Result { get; set; }

    public void OnPost()
    {
        switch (Operation)
    {
        case "+":
            Result = Num1 + Num2;
            break;

        case "-":
            Result = Num1 - Num2;
            break;

        case "*":
            Result = Num1 * Num2;
            break;

        case "/":
            Result = Num2 != 0 ? Num1 / Num2 : 0;
            break;

        case "%":
            Result = Num1 % Num2;
            break;

        case "square":
            Result = Num1 * Num1; // x²
            break;
    }
    }
}