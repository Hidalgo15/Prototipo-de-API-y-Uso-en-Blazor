using Asignacion_3.Modelos;

namespace Asignacion_3.Interfaces
{
    public interface IUsuarios
    {
       public List<Usuario> GetUsuarios();
       string SetUsuario(Usuario model);
       string UpdateUsuario(Usuario model);
       string DeleteUsuario(int Id);
       public List<Usuario> GetUsuarioUnico(string Nombre);
       public Usuario Login(string correo, string clave);
    }
}