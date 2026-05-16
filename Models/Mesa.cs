using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Mesa
{
    public int IdMesa { get; set; }

    public int NumeroMesa { get; set; }

    public int Capacidad { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
