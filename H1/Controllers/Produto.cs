using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class Produto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MinLength(3, ErrorMessage = "A descrição deve ter pelo menos 3 caracteres.")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "O estoque é obrigatório.")]
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    public int Estoque { get; set; }

    [Required(ErrorMessage = "O código do produto é obrigatório.")]
    [CustomValidation(typeof(Produto), nameof(ValidarCodigoProduto))]
    public string CodigoProduto { get; set; }

    // ✅ Validação customizada do código do produto
    public static ValidationResult ValidarCodigoProduto(string codigo, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return new ValidationResult("O código do produto é obrigatório.");

        var regex = new Regex(@"^[A-Z]{3}-\d{4}$");
        if (!regex.IsMatch(codigo))
            return new ValidationResult("O código deve seguir o formato 'AAA-1234' (3 letras maiúsculas, hífen e 4 números).");

        if (codigo.Length != 8)
            return new ValidationResult("O código do produto deve ter exatamente 8 caracteres.");

        return ValidationResult.Success;
    }
}
