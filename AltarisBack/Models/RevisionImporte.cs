namespace Altaris.Models;

public class RevisionImporte
{
    public int Id { get; set; }
    public int PagoFijoId { get; set; }
    public PagoFijo PagoFijo { get; set; } = null!;
    public DateOnly FechaEfecto { get; set; }
    public decimal Importe { get; set; }
}