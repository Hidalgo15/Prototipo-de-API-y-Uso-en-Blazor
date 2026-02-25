using Asignacion_3.Modelos;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace Asignacion_3.Contexto
{
    public class db_Api_Asignacion_3_Context : DbContext
    {
        public db_Api_Asignacion_3_Context(DbContextOptions<db_Api_Asignacion_3_Context> BD):base(BD) 
        {

        }
        public Microsoft.EntityFrameworkCore.DbSet<Usuario> Usuario { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Paises> Paises { get; set; }
    }
}