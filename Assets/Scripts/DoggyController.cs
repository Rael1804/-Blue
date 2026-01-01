using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class DoggyController : MonoBehaviour
{
    private int rutina;
    private float cronometro;

    public Animator ani;
    public int direccion;
    public float speed_walk;
    public float speed_run;
    public Transform target;
    public float rango_vision;

    public GameObject rango;
    private bool parar = false;
    private BoxCollider2D bc;
    private Rigidbody2D rb;

    private void Start()
    {
        ani = GetComponent<Animator>();
        target = GameObject.Find("Israel").GetComponent<Transform>();
        bc = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
}

    public void Comportamientos()
    {
      
            if ((((Mathf.Abs(transform.position.x - target.transform.position.x) > rango_vision) || ((Mathf.Abs(transform.position.x - target.transform.position.x) < rango_vision) && target.GetComponent<IsraelMovement>().estaEscondido()))))
            {
                ani.SetBool("isWalking", false);
                cronometro += 1 * Time.deltaTime;
                if (cronometro >= 2)
                {
                    rutina = Random.Range(0, 2);
                    cronometro = 0;
                }


                switch (rutina)
                {
                    case 0:
                        ani.SetBool("isWalking", false);
                        break;
                    case 1:
                        direccion = Random.Range(0, 2);
                        rutina++;
                        break;
                    case 2:
                   
                            switch (direccion)
                            {
                                case 0:
                                    transform.rotation = Quaternion.Euler(0, 0, 0);
                                    transform.Translate(Vector3.right * speed_walk * Time.deltaTime);
                                    break;
                                case 1:
                                    transform.rotation = Quaternion.Euler(0, 180, 0);
                                    transform.Translate(Vector3.right * speed_walk * Time.deltaTime);
                                    break;
                           }
                        


                        ani.SetBool("isWalking", true);
                        break;
                }
            }

            else
            {
            
                if (!target.GetComponent<IsraelMovement>().estaEscondido() && !parar)
                {
                    ani.SetBool("isWalking", true);
                    transform.Translate(Vector3.right * speed_run * Time.deltaTime);
                    if (transform.position.x < target.transform.position.x)
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 180, 0);

                    }
                }
           
                else
                {
                    ani.SetBool("isWalking", false);
                }

           }
    }

    private void Update()
    {
        Comportamientos();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parar = true;
        }
        else if (other.CompareTag("muros"))
        {
            rb.gravityScale = 1;
            bc.isTrigger = false;
            Debug.Log("Me tocan");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parar = false;
        }
        else
        {           
            rb.gravityScale = 0;
            bc.isTrigger = true;
            Debug.Log("Ya no me tocan");
        }
    }

}
