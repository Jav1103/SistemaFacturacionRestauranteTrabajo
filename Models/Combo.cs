using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Combo
{
    public int IdCombo { get; set; }

    public string NombreCombo { get; set; } = null!;

    public decimal? PrecioCombo { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual ICollection<DetallePromocion> DetallePromocions { get; set; } = new List<DetallePromocion>();
}
