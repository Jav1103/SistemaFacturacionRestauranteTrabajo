using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? PrecioVenta { get; set; }

    public int? StockActual { get; set; }

    public bool? Activo { get; set; }

    public int IdCategoria { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual ICollection<DetallePromocion> DetallePromocions { get; set; } = new List<DetallePromocion>();

    public virtual Categorium IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();
}
