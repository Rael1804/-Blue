
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] 


public class SavePuntuacion 
{
    public List<string> jugador = new List<string>(); // Inicializa la lista
    public  List<float> tiempo= new List<float>();
    public  List<int> escena = new List<int>();


    public  SavePuntuacion(string j, float t, int e)
    {

        SavePuntuacion data = SaveManager.LoadDataPuntuacion();
        if (data != null)
        {
            this.jugador = data.jugador;
            this.tiempo = data.tiempo;
            this.escena = data.escena;
        }
       

        jugador.Add(j);
        tiempo.Add(t);
        escena.Add(e);
    }

    
    
}
