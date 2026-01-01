using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DatosJugador
{
    public string Jugador { get; set; }
    public float Metros { get; set; }
    public int Escena { get; set; }

    public DatosJugador(string nombre, float metros, int escena)
    {
        Jugador = nombre;
        Metros = metros;
        Escena = escena;
    }
}