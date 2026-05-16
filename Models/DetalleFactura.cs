using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class DetalleFactura
{
    public int IdDetalle { get; set; }

    public int Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? Subtotal { get; set; }

    public int IdFactura { get; set; }

    public int? IdProducto { get; set; }

    public int? IdCombo { get; set; }

    public virtual Combo? IdComboNavigation { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
