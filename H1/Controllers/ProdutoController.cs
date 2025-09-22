using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    [HttpPost]
    public IActionResult CriarProduto([FromBody] Produto produto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // retorna os erros de validação
        }

        // Aqui você salvaria o produto no banco
        return Ok(new { mensagem = "Produto cadastrado com sucesso!", produto });
    }
}
