using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarEscalera : MonoBehaviour
{
    public Transform puntoDeReferencia;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject Escalera;
    [SerializeField] private GameObject Panel;
    private float radio = 3f;

    public void Start()
    {
        foreach(string ladder in Player.GetComponent<IsraelMovement>().getEscalera())
        {
            if (ladder == Escalera.name)
            {
                Escalera.SetActive(true);
            }        
        }
    }

    private void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(puntoDeReferencia.position, radio);

        // Iterar a través de los colliders detectados
     
            foreach (Collider2D collider in colliders)
            {
                // Verificar si el collider detectado es el objeto que estamos buscando
                if (collider.CompareTag("Player"))
                {
                    Panel.SetActive(true);
                    var playerMovement = collider.gameObject.GetComponent<IsraelMovement>();
                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        playerMovement.añadirEscalera(Escalera.name);
                        Panel.SetActive(false);
                        Escalera.SetActive(true);
                        enabled = false;
                       
                    }
                }
            }
        
     
        
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(puntoDeReferencia.position, radio);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Panel.SetActive(false);
        }
    }
}
