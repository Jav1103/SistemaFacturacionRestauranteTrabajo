using System;
using System.Collections.Generic;

namespace SistemaFacturacionRestaurante.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public int? IdEmpleado { get; set; }

    public virtual ICollection<Caja> CajaIdUsuarioAperturaNavigations { get; set; } = new List<Caja>();

    public virtual ICollection<Caja> CajaIdUsuarioCierreNavigations { get; set; } = new List<Caja>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Empleado? IdEmpleadoNavigation { get; set; }
}
