using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AlunoController : ControllerBase
{
    [HttpPost]
    public IActionResult CriarAluno([FromBody] Aluno aluno)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // Retorna erros de validação
        }

        // Aqui você salvaria o aluno no banco
        return Ok(new { mensagem = "Aluno cadastrado com sucesso!", aluno });
    }
}
