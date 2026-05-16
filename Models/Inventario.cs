using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public int? Cantidad { get; set; }

    public decimal? CostoUnitario { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public int IdProducto { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
