using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class Aluno
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O RA é obrigatório.")]
    [CustomValidation(typeof(Aluno), nameof(ValidarRa))]
    public string Ra { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve conter 11 dígitos numéricos.")]
    public string Cpf { get; set; }

    [Required(ErrorMessage = "O campo Ativo é obrigatório.")]
    public bool Ativo { get; set; }

    // ✅ Validação customizada do RA
    public static ValidationResult ValidarRa(string ra, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(ra))
            return new ValidationResult("O RA é obrigatório.");

        var regex = new Regex(@"^RA\d{6}$");
        if (!regex.IsMatch(ra))
            return new ValidationResult("O RA deve começar com 'RA' seguido de 6 números.");

        return ValidationResult.Success;
    }
}
