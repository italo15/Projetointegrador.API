using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projetointegrador.API.Data;
using Projetointegrador.API.Models;
using Projetointegrador.API.Models.DTO;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Projetointegrador.API.Controllers
{
    //Anotação que indica que esta classe é um controlador de API.
    [ApiController] // -> DataAnnotation.

    // Define a rota base para os endpoints deste controlador.
    // O [controller] será substituído pelo nome do controlador, ou seja, "clientes".
    [Route("api/[controller]")] // -> DataAnnotation.

    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _clienteDbContext;

        public ClienteController(AppDbContext context) {

            _clienteDbContext = context;

        }

        //Annotation que referencia o metodo Get.
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllClientes()
        {

            List<ClienteModel> listaCliente = await _clienteDbContext.Cliente.
                Include(cliente => cliente.Endereco).
                ToListAsync();

            return Ok(listaCliente);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromBody] int id)
        {

            var clientes = new[] {
            new { Id = 1, Nome = "Ítalo Vinicius Cardoso Freire", Email = "Italovinicius2778@gmail.com" },
            new { Id = 2, Nome = "Lucas Torino Da Cunha", Email = "LucasTorinoDaCunha3889@gmail.com" },
            new { Id = 3, Nome = "Luiz Leite da Silva", Email = "LuizLeitedaSilva49910@gmail.com" },
            new { Id = 4, Nome = "Ryan Gomes", Email = "RyanGomes5101011@gmail.com" },
            new { Id = 5, Nome = "Nicolay Neves", Email = "NicolayNeves6111112@gmail.com" },
            new { Id = 6, Nome = "Bianca Castanha", Email = "BiancaCastanha7121213@gmail.com"}
            };

            var cliente = clientes.FirstOrDefault(cliente => cliente.Id == id);

            if (cliente == null)
            {
                return BadRequest(

                    //Retorna em formato JSON
                    new
                    {
                        Erro = true,
                        Mensagem = $"O Cliente com o id {id} não foi encontrado!"
                    }

                );
            }
            //Retorna o cliente encontrado no formato JSON
            return Ok(cliente);
        }

          public async Task<IActionResult> CreateCliente([FromBody] CriarClienteDTO dadosCliente)
          {

            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }

            ClienteModel? clienteEncontrado = await _clienteDbContext.Cliente.FirstOrDefaultAsync( cliente => cliente.CPF == dadosCliente.CPF);

            if (clienteEncontrado != null)
            {
                return BadRequest($"Já existe um cliente cadastrado com esse CPF{dadosCliente}");
            }

            ClienteModel cliente = new ClienteModel
            {
                Nome = dadosCliente.Nome,
                Email = dadosCliente.Email,
                CPF = dadosCliente.CPF
            };

            _clienteDbContext.Cliente.Add(cliente);
            int resultadoGravacao = await _clienteDbContext.SaveChangesAsync();

            if (resultadoGravacao > 0)
                return Created();

            return BadRequest("erro ao criar cliente");
            

        }

    }
}


