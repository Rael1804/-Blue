using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class piedraController : MonoBehaviour
{
    [SerializeField] private GameObject sueloQuitable;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D other)
    {     
        if (other.CompareTag("Suelo") && sueloQuitable!=null)
        {       
            sueloQuitable.SetActive(false);        
            gameObject.SetActive(false);
        }
        else if(other.CompareTag("Boss") && sueloQuitable == null)
        {
            other.GetComponent<Boss>().VidaJefe();
            Destroy(gameObject);
            other.GetComponent<Animator>().SetTrigger("Golpeado");
        }
    }
}
