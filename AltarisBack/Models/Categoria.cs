namespace Altaris.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Icono { get; set; } = string.Empty;
    public string? Color { get; set; }
    public List<PagoFijo> Pagos { get; set; } = [];
    // public int EspacioId { get; set; }
    // public Espacio Espacio { get; set; } = null!;
}