using System;
using System.Collections.Generic;

namespace CrudShenmi.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string ApellidoUsuario { get; set; } = null!;

    public string TelUsuario { get; set; } = null!;

    public string CorreoUsuario { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string EstadoUsuario { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public int RolIdRol { get; set; }

    public string? ResetToken { get; set; }

    public DateTime? ResetTokenExpiration { get; set; }
}
