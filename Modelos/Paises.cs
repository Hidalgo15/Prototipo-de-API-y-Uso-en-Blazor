using System.ComponentModel.DataAnnotations;

namespace Asignacion_3.Modelos
{
    public class Paises
    {
    [Key]
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Gentilicio { get; set; }
    public string Capital { get; set; }
    public bool Estatus { get; set; }
    }
}