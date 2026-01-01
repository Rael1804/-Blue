using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossHability : MonoBehaviour
{

    [SerializeField] private Vector2 dimensionesCaja;
    [SerializeField] private Transform posicionCaja;
    [SerializeField] private float tiempodeVida;

    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, tiempodeVida);
    }

    void Golpe()
    {
        Collider2D[] objetos = Physics2D.OverlapBoxAll(posicionCaja.position, dimensionesCaja, 0f);
        foreach (Collider2D colisiones in objetos)
        {
            if (colisiones.CompareTag("Player"))
            {
                if (colisiones.GetComponent<IsraelMovement>().getVidas() == 1)
                {
                    GameObject.FindGameObjectWithTag("Boss").GetComponent<Animator>().SetBool("jugadorMuerto", true);
                }
                colisiones.GetComponent<IsraelMovement>().PerderVida();
               
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(posicionCaja.position,dimensionesCaja);
    }
}
