using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class metroController : MonoBehaviour
{
    public float metrosRecorridos;
    public float posicionJugadorInicial;
    public float posicionActual;
    private void Start()
    {
        metrosRecorridos =(PlayerPrefs.HasKey("Metros")) ? PlayerPrefs.GetFloat("Metros") : 0;
        Debug.Log("Metros guardados " + PlayerPrefs.GetFloat("Metros"));
        posicionJugadorInicial = GameObject.FindWithTag("Player").GetComponent<Transform>().position.x;
        posicionActual = GameObject.FindWithTag("Player").GetComponent<Transform>().position.x;
    }
    void Update()
    {
        if(GameObject.FindWithTag("Player")== null)
        {
            
            metrosRecorridos += posicionActual;
            PlayerPrefs.DeleteKey("Metros");
            Debug.Log("Borrados");
            enabled = false;
        }
        else
        {
            posicionActual = GameObject.FindWithTag("Player").GetComponent<Transform>().position.x - posicionJugadorInicial;
        }
    }

    public void vaciarPlayerPref()
    {
        PlayerPrefs.DeleteKey("Metros");
    }

    public void cambioEscena()
    {
        metrosRecorridos += GameObject.FindWithTag("Player").GetComponent<Transform>().position.x - posicionJugadorInicial;
        PlayerPrefs.SetFloat("Metros", metrosRecorridos);
    }
}



