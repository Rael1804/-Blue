
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] 


public class SaveData 
{
    public float[] position = new float[3];
    public bool doggyAmistoso;
    public bool doggyAsustado;
    public int escena;
    public bool doggyEsta;
    public bool tienePalo;
    public bool paloPuesto;
    public bool paloActivado;
    public List<string> escaleras;
    public bool jefeDerrotado;
    public float tiempo;

    public SaveData(IsraelMovement player, int scene)
    {
        doggyAmistoso = player.getDoggyAmistoso();
        doggyAmistoso = player.getDoggyisAsustado();
        doggyEsta = player.getDoggyEsta();
        position[0] = player.transform.position.x;
        position[1] = player.transform.position.y;
        position[2] = player.transform.position.z;
        tienePalo = player.getTienePalo();
        paloPuesto = player.getPaloPuesto();
        paloActivado = player.getPaloActivado();
        escena = scene;
        escaleras = player.getEscalera();
        jefeDerrotado = player.getJefeDerrotado();
        tiempo = GameObject.FindWithTag("MainCamera").GetComponent<metroController>().metrosRecorridos;
    }

    
    
}
