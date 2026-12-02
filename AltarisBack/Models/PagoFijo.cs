namespace Altaris.Models;

public class PagoFijo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Icono { get; set; }
    public string? Notas { get; set; }
    public int DiaCobro { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public bool Activo { get; set; } = true;
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
    public int? CuentaId { get; set; }
    public Cuenta? Cuenta { get; set; }
    public List<RevisionImporte> Revisiones { get; set; } = [];
    // public int EspacioId { get; set; }
    // public Espacio Espacio { get; set; } = null!;
    public DateOnly FechaCobroEn(int anio, int mes)
    {
        var dia = Math.Min(DiaCobro, DateTime.DaysInMonth(anio, mes));
        return new DateOnly(anio, mes, dia);
    }
    public bool CobraEn(int anio, int mes)
    {
        var fecha = FechaCobroEn(anio, mes);
        return Activo && fecha >= FechaInicio && (FechaFin is null || fecha <= FechaFin);
    }

    public decimal? ImporteEn(DateOnly fecha) =>
     Revisiones
         .Where(r => r.FechaEfecto <= fecha)
         .OrderByDescending(r => r.FechaEfecto)
         .Select(r => (decimal?)r.Importe)
         .FirstOrDefault();
}