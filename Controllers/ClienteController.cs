using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Projetointegrador.API.Controllers
{
    //Anotação que indica que esta classe é um controlador de API.
    [ApiController] // -> DataAnnotation.

    // Define a rota base para os endpoints deste controlador.
    // O [controller] será substituído pelo nome do controlador, ou seja, "clientes".
    [Route("api/[controller]")] // -> DataAnnotation.

    public class ClienteController : ControllerBase
    {
        //Annotation que referencia o metodo Get.
        [HttpGet("GetAll")]
        public IActionResult GetAllClientes()
        {
            //Ultilizando, por enquanto, dados mockados.
            var clientes = new[] {

            new { Id = 1, Nome = "Ítalo Vinicius Cardoso Freire", Email = "Italovinicius2778@gmail.com" },
            new { Id = 2, Nome = "Lucas Torino Da Cunha", Email = "LucasTorinoDaCunha3889@gmail.com" },
            new { Id = 3, Nome = "Luiz Leite da Silva", Email = "LuizLeitedaSilva49910@gmail.com" },
            };

            //Retorna HTTTP 200 - Sucesso - Retorna dados no body(corpo da reposta) com JSON.

            return Ok("Clientes retornados com sucesso!");


        }
        
        [HttpGet("GetById/{id}")]
        public IActionResult GetById([FromRoute]int id) {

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
                    new { 
                        Erro = true,
                        Mensagem = $"O Cliente com o id {id} não foi encontrado!" }

                    );
            }

            //Retorna o cliente encontrado no formato JSON
            return Ok(cliente);

        }
    }
}
