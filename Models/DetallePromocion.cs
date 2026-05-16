using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class DetallePromocion
{
    public int IdDetallePromocion { get; set; }

    public int IdPromocion { get; set; }

    public int? IdProducto { get; set; }

    public int? IdCombo { get; set; }

    public virtual Combo? IdComboNavigation { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Promocion IdPromocionNavigation { get; set; } = null!;
}
