using ApiUsuarios.DAO;
using ApiUsuarios.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ApiUsuarios.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        [HttpGet] //Define o tipo do método HTTP, no caso é o GET
        [Route("listar")] //Define a rota HTTP
        public IActionResult Listar()
        {
            var dao = new UsuarioDAO();
            var usuarios = dao.ListarUsuarios();
            return Ok(); //Define o StatusCode retornado pelo endpoint
        }
    

        [HttpPost]
        [Route("cadastrar")]
        public IActionResult Cadastrar(UsuarioDTO usuario)
        {
            var dao = new UsuarioDAO();
            dao.CadastrarUsuario(usuario);

            return Ok("Usuário cadastrado com sucesso!");
        }

        [HttpPut]
        [Route("atualizar/{id}")]
        public IActionResult Atualizar([FromRoute] int id, [FromBody] UsuarioDTO usuario)
        {
            var dao = new UsuarioDAO();
            var linhasAfetadas = dao.AtualizarUsuario(id, usuario);

            if (linhasAfetadas == 0)
                return NotFound("Usuário não encontrado.");

            return Ok("Usuário atualizado com sucesso!");
        }

        [HttpDelete]
        [Route("deletar/{id}")]
        public IActionResult Deletar([FromRoute] int id)
        {
            var dao = new UsuarioDAO();
            var linhasAfetadas = dao.DeletarUsuario(id);

            if (linhasAfetadas == 0)
                return NotFound("Usuário não encontrado.");

            return Ok("Usuário excluído com sucesso!");
        }
    }
}
