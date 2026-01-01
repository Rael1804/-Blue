using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Escondites : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<IsraelMovement>().siestaEscondido();       
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<IsraelMovement>().noestaEscondido();       
        }
        
    }
}