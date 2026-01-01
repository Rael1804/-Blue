using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class plataformeController : MonoBehaviour
{
    [SerializeField] private bool Arriba;
     private bool Dentro = false;
    [SerializeField] private BoxCollider2D collider;


    private void Update()
    {
        if (Dentro)
        {
            collider.enabled = Arriba;
        } 
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Dentro = true;
        }
       
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Dentro = false;
        }
    }

}
