using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public string NumeroFactura { get; set; } = null!;

    public DateOnly Fecha { get; set; }

    public TimeOnly Hora { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Impuesto { get; set; }

    public decimal? Total { get; set; }

    public int IdCliente { get; set; }

    public int IdEmpleadoMesero { get; set; }

    public int IdUsuario { get; set; }

    public int IdMesa { get; set; }

    public int? IdDelivery { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Delivery? IdDeliveryNavigation { get; set; }

    public virtual Empleado IdEmpleadoMeseroNavigation { get; set; } = null!;

    public virtual Mesa IdMesaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
