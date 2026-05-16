using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Delivery
{
    public int IdDelivery { get; set; }

    public string? Direccion { get; set; }

    public string? Referencia { get; set; }

    public string? Telefono { get; set; }

    public decimal? CostoEnvio { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
