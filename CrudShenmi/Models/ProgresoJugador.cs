using System;
using System.Collections.Generic;

namespace CrudShenmi.Models;

public partial class ProgresoJugador
{
    public int IdProgresoJugador { get; set; }

    public int PuntajeNivel { get; set; }

    public sbyte NivelCompletado { get; set; }

    public int TiempoJugado { get; set; }

    public DateTime FechaCompletado { get; set; }

    public int NivelesIdNiveles { get; set; }
}
