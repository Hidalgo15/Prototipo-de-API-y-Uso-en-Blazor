using Asignacion_3.Modelos;

namespace Asignacion_3.Interfaces
{
    public interface IPaises
    {
       public List<Paises> GetPaises();
       string SetPais(Paises model);
       string UpdatePais(Paises model);
       string DeletePais(int Id);
       public List<Paises> GetPaisUnico(string Nombre);

    }
}
