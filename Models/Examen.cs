namespace McmApi.Models;

public class Examen
{
    public int ExamenesId { get; set; }
    public string Nombre { get; set; } = null!;
    public int CreadoPor { get; set; }
    public DateTime FechaCreacion { get; set; }
}
