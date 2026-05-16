using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class MovimientoCaja
{
    public int IdMovimiento { get; set; }

    public string? TipoMovimiento { get; set; }

    public string? Concepto { get; set; }

    public decimal? Monto { get; set; }

    public DateTime? FechaHora { get; set; }

    public int IdCaja { get; set; }

    public virtual Caja IdCajaNavigation { get; set; } = null!;
}
