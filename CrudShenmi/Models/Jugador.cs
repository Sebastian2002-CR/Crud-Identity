using System;
using System.Collections.Generic;

namespace CrudShenmi.Models;

public partial class Jugador
{
    public int IdJugador { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly FechaRegistro { get; set; }

    public DateOnly UltimaConexion { get; set; }

    public int ProgresoJugadorIdProgresoJugador { get; set; }

    public int UsuarioIdUsuario { get; set; }

    public string Estado { get; set; } = null!;

    public int Progreso { get; set; }
}
