using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateJefe3 : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private GameObject Derrumbe;
    [SerializeField] private  GameObject panelCorrer;

    // Update is called once per frame
    void Update()
    {
        if (jugador.position.x > 762f )
        {
            Derrumbe.SetActive(true);
            panelCorrer.SetActive(true);
            enabled = false;
        }  
    }
}
