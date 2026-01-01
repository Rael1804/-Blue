using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPalo : MonoBehaviour
{
    public Transform puntoDeReferencia;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject Panel;

    private float radio = 5f;

    public void Start()
    {
        if (Player.GetComponent<IsraelMovement>().getTienePalo() || Player.GetComponent<IsraelMovement>().getPaloPuesto()) 
        {
            gameObject.SetActive(false);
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
                    playerMovement.tengoPalo(true);
                    gameObject.SetActive(false);
                }
            }
            
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Panel.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(puntoDeReferencia.position, radio);
    }

}