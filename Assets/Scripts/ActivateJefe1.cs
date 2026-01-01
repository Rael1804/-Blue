using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateJefe1 : MonoBehaviour
{
    [SerializeField] private GameObject Jefe;
    [SerializeField] private GameObject Muro;
    [SerializeField] private Transform jugador;
   
    // Update is called once per frame
    void Update()
    {
        if (jugador.position.x > 167f && !jugador.GetComponent<IsraelMovement>().getJefeDerrotado())
        {
            Jefe.SetActive(true);
            Muro.SetActive(true);
            enabled = false;
        }else if (jugador.GetComponent<IsraelMovement>().getJefeDerrotado())
        {
            enabled = false;
        }
        
    }
}
