using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public string? TipoPago { get; set; }

    public decimal? Monto { get; set; }

    public int IdDetalle { get; set; }

    public virtual DetalleFactura IdDetalleNavigation { get; set; } = null!;
}
