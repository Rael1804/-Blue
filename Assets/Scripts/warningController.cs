using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class warningController : MonoBehaviour
{
    private float tiempodeVida = 1.75f;
    private float Tiempo=1f;
    private Transform jugador;
    private int direccion;
    [SerializeField] private Vector2 dimensionesCaja;
    [SerializeField] private Transform posicionCaja;
    private void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        direccion = Random.Range(0, 4);    
        Destroy(gameObject, tiempodeVida);
    }

    private void Update()
    {
        if (jugador != null)
        {
            Vector3 posicion = jugador.GetComponent<Transform>().position;

            if (Tiempo > -0.25f)
            {
                switch (direccion)
                {
                    case 0:
                        transform.position = new Vector3(posicion.x - 10f, posicion.y + 23, posicion.z);
                        transform.eulerAngles = new Vector3(0, 0, 0);
                        Debug.Log("Izquierda");
                        break;
                    case 1:
                        transform.position = new Vector3(posicion.x + 10f, posicion.y + 23, posicion.z);
                        transform.eulerAngles = new Vector3(0, 0, 180f);
                        transform.localScale = new Vector3(1, -1, 1);
                        Debug.Log("Derecha");
                        break;
                    case 2:
                        transform.position = new Vector3(posicion.x + 0.35f, posicion.y + 11f, posicion.z);
                        transform.eulerAngles = new Vector3(0, 0, 270);
                        Debug.Log("Arriba");
                        break;
                    case 3:
                        transform.position = new Vector3(posicion.x - 2.27f, posicion.y - 10.5f, posicion.z);
                        transform.eulerAngles = new Vector3(0, 0, 90);
                        Debug.Log("Abajo");
                        break;
                }
                Tiempo -= Time.deltaTime;
            }
            else
            {
                switch (direccion)
                {
                    case 0:
                        posicionCaja.position = new Vector3(posicionCaja.position.x, posicionCaja.position.y - 0.5f, posicionCaja.position.z);
                        break;
                    case 1:
                        posicionCaja.position = new Vector3(posicionCaja.position.x, posicionCaja.position.y - 0.5f, posicionCaja.position.z);
                        break;
                    case 2:
                        posicionCaja.position = new Vector3(posicionCaja.position.x - 0.45f, posicionCaja.position.y, posicionCaja.position.z);
                        break;
                    case 3:
                        posicionCaja.position = new Vector3(posicionCaja.position.x + 0.45f, posicionCaja.position.y, posicionCaja.position.z);
                        break;
                }
            }
        }
   
    }
    void Golpe()
    {
        Collider2D[] objetos = Physics2D.OverlapBoxAll(posicionCaja.position, dimensionesCaja, 0f);
        foreach (Collider2D colisiones in objetos)
        {
            if (colisiones.CompareTag("Player"))
            {
                colisiones.GetComponent<IsraelMovement>().Muerte();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(posicionCaja.position, dimensionesCaja);
    }

}
