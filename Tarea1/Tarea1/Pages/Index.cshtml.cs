using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Num1 { get; set; }

    [BindProperty]
    public double Num2 { get; set; }

    [BindProperty]
    public string Operacion { get; set; }

    public double Resultado { get; set; }
    public bool MostrarResultado { get; set; } = false;

    public void OnPost()
    {
        switch (Operacion)
        {
            case "suma":
                Resultado = Num1 + Num2;
                break;
            case "resta":
                Resultado = Num1 - Num2;
                break;
            case "multiplicacion":
                Resultado = Num1 * Num2;
                break;
            case "division":
                Resultado = Num2 != 0 ? Num1 / Num2 : 0;
                break;
        }

        MostrarResultado = true;
    }
}