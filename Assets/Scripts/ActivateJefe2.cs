using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateJefe2 : MonoBehaviour
{
    [SerializeField] private GameObject Ansiedad;
    [SerializeField] private Transform jugador;

    // Update is called once per frame
    void Update()
    {
        if (jugador.position.x > 315f )
        {
            Ansiedad.SetActive(true);
            enabled = false;
        }  
    }
}
