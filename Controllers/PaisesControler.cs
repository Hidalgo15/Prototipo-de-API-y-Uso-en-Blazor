using Asignacion_3.Interfaces;
using Asignacion_3.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Asignacion_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaisesControler : ControllerBase
    {
        private readonly IPaises PServcices;
        public PaisesControler(IPaises PServcices)
        {
            this.PServcices = PServcices;
        }

        [HttpGet("Get-Paises")]
        public List<Paises> GetPaises()
        {
            return PServcices.GetPaises();
        }

        [HttpPost]
        public string SetPais(Paises model)
        {
            return PServcices.SetPais(model);
        }

        [HttpPut]
        public string PutPais(Paises model)
        {
            return PServcices.UpdatePais(model);
        }

        [HttpDelete]
        public string DeletePais(int Id)
        {
            return PServcices.DeletePais(Id);
        }

        [HttpGet("BuscarPaise")]
        public List<Paises> GetPaisUnico(string Nombre)
        {
           return PServcices.GetPaisUnico(Nombre);
        }
    }
}