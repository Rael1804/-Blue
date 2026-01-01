using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    private Animator animator;
    public Rigidbody2D rb2D;
    public Transform jugador;
    public bool mirandoDerecha = true;

    [SerializeField] private GameObject piedra;

    [Header("Ataque")]
    [SerializeField] private Transform controladorAtaque;
    [SerializeField] private float radioAtaque;

    private int vidaBoss = 5;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    private void Update()
    {
        if (jugador != null)
        {
            float distanciaJugador = Vector2.Distance(transform.position, jugador.position);
            animator.SetFloat("distanciaJugador", distanciaJugador);


            if (transform.rotation.y < 0)
            {
                if (jugador.position.x > transform.position.x)
                {
                    animator.SetBool("detras", true);
                }
                else
                {
                    animator.SetBool("detras", false);
                }
            }
            else
            {
                if (jugador.position.x > transform.position.x)
                {
                    animator.SetBool("detras", false);
                }
                else
                {
                    animator.SetBool("detras", true);
                }
            }
        }
        

    }

    private void Muerte()
    {
        StartCoroutine(EsperarYDestruir());
    }

    IEnumerator EsperarYDestruir()
    {
        if (jugador != null)
        {
            animator.SetTrigger("Muerto");
            jugador.GetComponent<IsraelMovement>().bloquearMovimiento(false);
            piedra.SetActive(true);
            yield return new WaitForSeconds(3f);

            // Destruir el objeto después de dos segundos
            gameObject.SetActive(false);
            jugador.GetComponent<IsraelMovement>().bloquearMovimiento(true);
            jugador.GetComponent<IsraelMovement>().setJefeDerrotado(true);
        }
        
    }

    public void MirarJugador()
    {
        if (jugador != null)
        {
            if ((jugador.position.x > transform.position.x && !mirandoDerecha) || (jugador.position.x < transform.position.x && mirandoDerecha))
            {
                mirandoDerecha = !mirandoDerecha;
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
            }
        }
        
    }

    public void Ataque()
    {
        Collider2D[] objetos = Physics2D.OverlapCircleAll(controladorAtaque.position, radioAtaque);

        foreach(Collider2D colision in objetos)
        {
            if (colision.CompareTag("Player"))
            {
              
                if(colision.GetComponent<IsraelMovement>().getVidas() == 1)
                {
                    animator.SetBool("jugadorMuerto", true);
                }
                colision.GetComponent<IsraelMovement>().PerderVida();

                
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(controladorAtaque.position, radioAtaque);
    }

    public void VidaJefe()
    {
        vidaBoss--;
        if (vidaBoss == 0)
        {
            Muerte();
        }
        Debug.Log("Vida Jefe: " + vidaBoss);
    }
}
