using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Caja
{
    public int IdCaja { get; set; }

    public DateTime? FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal? MontoInicial { get; set; }

    public decimal? MontoFinal { get; set; }

    public string? Estado { get; set; }

    public int IdUsuarioApertura { get; set; }

    public int? IdUsuarioCierre { get; set; }

    public virtual Usuario IdUsuarioAperturaNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioCierreNavigation { get; set; }

    public virtual ICollection<MovimientoCaja> MovimientoCajas { get; set; } = new List<MovimientoCaja>();
}
