using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Code1Line.Domain;

public class Usuarios
{
    [Key]
    public int id_usuario { get; set; }
    public string nome { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string senha { get; set; } = string.Empty;
    public string cargo { get; set; } = string.Empty; // e.g., "Gestor", "Funcionario", "Gerente"
}
