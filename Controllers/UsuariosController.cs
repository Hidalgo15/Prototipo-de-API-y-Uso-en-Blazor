using Asignacion_3.Interfaces;
using Asignacion_3.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Asignacion_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarios UService;
        public UsuariosController(IUsuarios Uservice)
        {
            this.UService = Uservice;
        }

        [HttpGet("Get-Usuario")]
        public List<Usuario> GetUsuarios() 
        {
            return UService.GetUsuarios();
        }

        [HttpPost]
        public string SetUsuario(Usuario model) 
        {
            return UService.SetUsuario(model);   
        }

        [HttpPut]
        public string PutUsuario(Usuario model)
        {
            return UService.UpdateUsuario(model);
        }

        [HttpDelete]
        public string DeleteUsuario(int Id)
        {
            return UService.DeleteUsuario(Id);   
        }

        [HttpGet("BuscarUsuario")]
        public List<Usuario> GetUsuarioUnico(string Nombre)
        {
            return UService.GetUsuarioUnico(Nombre);
        }

        [HttpPost("Login")]
        public IActionResult Login(string correo, string clave)
        {
            var usuario = UService.Login(correo, clave);
            if (usuario != null)
            {
                return Ok(usuario);
            }
            else
            {
                return Unauthorized();
            }
        }
    }
}