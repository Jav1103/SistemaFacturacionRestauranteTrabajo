using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Promocion
{
    public int IdPromocion { get; set; }

    public string? NombrePromocion { get; set; }

    public string? Descripcion { get; set; }

    public string? Tipo { get; set; }

    public decimal? Valor { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<DetallePromocion> DetallePromocions { get; set; } = new List<DetallePromocion>();
}
