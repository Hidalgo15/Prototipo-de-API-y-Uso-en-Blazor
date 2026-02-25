using Asignacion_3.Contexto;
using Asignacion_3.Interfaces;
using Asignacion_3.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Asignacion_3.Services
{
    public class UsuariosServices : IUsuarios
    {
        private readonly db_Api_Asignacion_3_Context UContext;
        public UsuariosServices(db_Api_Asignacion_3_Context uContext)
        {
            this.UContext = uContext;
        }

        public List<Usuario> GetUsuarios()
        {
            return UContext.Usuario.ToList();
        }
       
        public string SetUsuario(Usuario model)
        {
            UContext.Usuario.Add(model);
            UContext.SaveChanges();
            return "Usuario creado correctamente";
        }

        public string UpdateUsuario(Usuario model)
        {
            UContext.Entry(model).State = EntityState.Modified;
            UContext.SaveChanges();
            return "Usuario modificado correctamente";
        }

        public string DeleteUsuario(int Id)
        {
            var registro = UContext.Usuario.Find(Id);
            UContext.Usuario.Remove(registro);
            UContext.SaveChanges();
            return "Usuario eliminado correctamente";
        }

        public List<Usuario> GetUsuarioUnico(string Nombre)
        {
            return UContext.Usuario
                    .Where(u => u.Nombre.ToLower() == Nombre.ToLower())
                    .ToList();
        }

        public Usuario Login(string correo, string clave)
        {
            var usuario = UContext.Usuario.FirstOrDefault(u => u.Correo == correo && u.Clave == clave);

            if (usuario != null)
            {
                usuario.Estatus = true;
                UContext.SaveChanges();
            }

            return usuario;
        }
    }
}