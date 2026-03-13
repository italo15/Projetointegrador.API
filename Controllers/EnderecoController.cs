using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projetointegrador.API.Data;
using Projetointegrador.API.Models;
using Projetointegrador.API.Models.DTO;

namespace Projetointegrador.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnderecoController : ControllerBase
    {
        private readonly AppDbContext _enderecoDbContext;

        public EnderecoController(AppDbContext context)
        {
            _enderecoDbContext = context;
        }
        [HttpGet("GetAllEnderecos")]

        public async Task<IActionResult> GetAllEnderecos()
        {

            List<Endereco> listaEndereco = await _enderecoDbContext.Enderecos.ToListAsync();

            return Ok(listaEndereco);

        }

        [HttpPost("CriarEndereco")]
        public async Task<IActionResult> CriarEndereco([FromBody] CriarEnderecoDTO dadosEndereco)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }

           ClienteModel? clienteEncontrado = await _enderecoDbContext.Cliente.FirstOrDefaultAsync
                (Cliente => Cliente.Id == dadosEndereco.ClienteId);

            if (clienteEncontrado == null)
            {

                return NotFound($"Cliente com ID {dadosEndereco.ClienteId} não encontrado.");
            
            }

            Endereco novoEndereco = new Endereco
            {
                Logradouro = dadosEndereco.Logradouro,
                Numero = dadosEndereco.Numero,
                Complemento = dadosEndereco.Complemento,
                Bairro = dadosEndereco.Bairro,
                Cidade = dadosEndereco.Cidade,
                Estado = dadosEndereco.Estado,
                CEP = dadosEndereco.CEP,
                TipoEndereco = dadosEndereco.TipoEndereco,
                ClienteId = dadosEndereco.ClienteId

            };

            _enderecoDbContext.Enderecos.Add(novoEndereco);
            int registrosSalvos = await _enderecoDbContext.SaveChangesAsync();

            if (registrosSalvos > 0)
                return Created();

            return BadRequest("Endereço nao foi registrado!");

        }
    }
}
