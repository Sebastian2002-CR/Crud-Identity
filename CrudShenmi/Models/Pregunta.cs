using System;
using System.Collections.Generic;

namespace CrudShenmi.Models;

public partial class Pregunta
{
    public int IdPreguntas { get; set; }

    public string TextoPregunta { get; set; } = null!;

    public string? OpcionesRespuesta { get; set; }

    public string RespuestaCorrecta { get; set; } = null!;

    public string Explicacion { get; set; } = null!;

    public int Puntos { get; set; }

    public int RespuestasJugadorIdRespuestasJugador { get; set; }

    public int NivelesIdNiveles { get; set; }
}
