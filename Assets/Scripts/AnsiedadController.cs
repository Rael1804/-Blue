using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnsiedadController : MonoBehaviour
{
    private float TiempoentreAtaque = 5f;
    private Animator animator;
    [SerializeField] private Transform jugador;
    private void Start()
    {
        animator= GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (jugador != null)
        {
            if (TiempoentreAtaque < 0 && !animator.GetBool("Hungry"))
            {
                GetComponent<Animator>().SetTrigger("Tiempo");
                TiempoentreAtaque = 5f;
            }
            else if (!animator.GetBool("Hungry"))
            {
                TiempoentreAtaque -= Time.deltaTime;
            }

            if (jugador.position.x > 720f)
            {
                animator.SetBool("Hungry", true);
            }
        }
       
    }
}
