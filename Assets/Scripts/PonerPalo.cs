using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PonerPalo : MonoBehaviour
{
    public Transform puntoDeReferencia;
    [SerializeField] private GameObject palo;
    [SerializeField] private GameObject rocaInicial;
    [SerializeField] private GameObject rocaFinal;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject Panel;
    private float radio = 5f;

    private void Start()
    {
        if (Player.GetComponent<IsraelMovement>().getPaloActivado())
        {
            palo.SetActive(true);
            palo.transform.rotation = Quaternion.Euler(0, 0, 11);
            rocaInicial.SetActive(false);
            rocaFinal.SetActive(true);
        }
        else if(Player.GetComponent<IsraelMovement>().getPaloPuesto())
        {
            palo.SetActive(true);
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
               var playerMovement = collider.gameObject.GetComponent<IsraelMovement>();

                if (playerMovement.getTienePalo()){
                    Panel.SetActive(true);
                }

                if (playerMovement.getPaloPuesto())
                {
                    
                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        palo.transform.rotation = Quaternion.Euler(0, 0, 11);
                        rocaInicial.SetActive(false);
                        rocaFinal.SetActive(true);
                        playerMovement.PaloActivado(true);
                        Panel.SetActive(false);
                        enabled = false;
                    }
                    else
                    {
                        Panel.SetActive(true);
                    }
                   
                }

                if (Input.GetKeyDown(KeyCode.Z) && playerMovement.getTienePalo())
                {                  
                    playerMovement.tengoPalo(false);
                    palo.SetActive(true);
                    playerMovement.PaloPuesto(true);
                    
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