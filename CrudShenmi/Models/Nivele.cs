using System;
using System.Collections.Generic;

namespace CrudShenmi.Models;

public partial class Nivele
{
    public int IdNiveles { get; set; }

    public string NombreNivel { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int PuntajeMinimo { get; set; }

    public int PuntajeMaximo { get; set; }

    public sbyte Completado { get; set; }

    public int MundosIdMundos { get; set; }

    public int PreguntasIdPreguntas { get; set; }
}
