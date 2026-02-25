using Asignacion_3.Contexto;
using Asignacion_3.Interfaces;
using Asignacion_3.Modelos;
using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;

namespace Asignacion_3.Services
{
    public class PaisesService : IPaises
    {
        private readonly db_Api_Asignacion_3_Context PContext;
        public PaisesService(db_Api_Asignacion_3_Context pContext)
        {
           this.PContext = pContext;
        }
        public List<Paises> GetPaises()
        {
             return PContext.Paises.ToList();
        }
        public string SetPais(Paises model)
        {
            PContext.Add(model);
            PContext.SaveChanges();
            return "Pais insertado correctamente";
        }

        public string UpdatePais(Paises model)
        {
            PContext.Entry(model).State= EntityState.Modified;
            PContext.SaveChanges();
            return "Pais actualizado corectamente";
        }

        public string DeletePais(int Id)
        {
            var registro = PContext.Paises.Find(Id);
            PContext.Paises.Remove(registro);
            PContext.SaveChanges() ;
            return "Pais eliminado correctamente";
        }
        public List<Paises> GetPaisUnico(string Nombre)
        {
            return PContext.Paises
                   .Where(p => p.Nombre.ToLower() == Nombre.ToLower())
                   .ToList();
        }

      
    }
}