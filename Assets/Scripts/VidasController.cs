using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VidasController : MonoBehaviour
{
    [SerializeField] private GameObject[] vidas;
   public void DesactivarVida(int indice)
    {
        vidas[indice].SetActive(false);
        Debug.Log("Vida " + indice + " desactivada");
    }
}
