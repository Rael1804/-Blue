using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemigosMovement : MonoBehaviour
{
    private int rutina;
    private float cronometro;

    public Animator ani;
    public int direccion;
    public float speed_walk;
    public float speed_run;
    public bool atacando;

    public float rango_vision;
    public float altura;
    public float rango_ataque;
    public GameObject rango;
    public GameObject Hit;

    public float limiteMinimo;
    public float limiteMaximo;

    [Header("PathFinding")]
    public Transform target;
    public float activateDistance = 50f;
    public float pathUpdateSeconds = 0.5f;

    [Header("Physics")]
    public float speed = 3f;
    public float nextWaypointDistance = 3f;
    public float jumpNodeHeightRequirement = 0.8f;
    public float jumpModifier = 0.3f;
    public float jumpCheckOffset = 0.1f;

    [Header("Custom Behaviour")]
    public bool followEnabled = true;
    public bool jumpEnabled = false;
    public bool directionLookEnabled = true;

    private Path path;
    private int currentWayPoint = 0;
    private bool isGrounded = false;
    private Seeker seeker;
    private Rigidbody2D rb;
    private Animator animator;

    private void Start()
    {
        ani = GetComponent<Animator>();
        target = GameObject.Find("Israel").GetComponent<Transform>();
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        InvokeRepeating("UpdatePath", 0f, pathUpdateSeconds);
    }

    public void Comportamientos()
    {
        if (target != null)
        {
            if ((((Mathf.Abs(transform.position.x - target.transform.position.x) > rango_vision) || ((Mathf.Abs(transform.position.x - target.transform.position.x) < rango_vision) && target.GetComponent<IsraelMovement>().estaEscondido())) || target.transform.position.y > altura) && !atacando)
            {
                ani.SetBool("run", false);
                cronometro += 1 * Time.deltaTime;
                if (cronometro >= 2)
                {
                    rutina = Random.Range(0, 2);
                    cronometro = 0;
                }


                switch (rutina)
                {
                    case 0:
                        ani.SetBool("walk", false);
                        break;
                    case 1:
                        direccion = Random.Range(0, 2);
                        rutina++;
                        break;
                    case 2:
                        bool moverDerecha = false;
                        bool moverIzquierda = false;
                        if (transform.position.x > limiteMaximo || moverIzquierda)
                        {
                            transform.rotation = Quaternion.Euler(0, 180, 0);
                            transform.Translate(Vector3.right * speed_walk * Time.deltaTime);
                            moverIzquierda = true;
                            if (transform.position.x > limiteMaximo - 15)
                            {
                                moverIzquierda = false;
                            }
                        }
                        else if (transform.position.x < limiteMinimo || moverDerecha)
                        {
                            transform.rotation = Quaternion.Euler(0, 0, 0);
                            transform.Translate(Vector3.right * speed_walk * Time.deltaTime);
                            moverDerecha = true;
                            if (transform.position.x < limiteMinimo + 15)
                            {
                                moverDerecha = false;
                            }
                        }
                        else
                        {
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
                        }


                        ani.SetBool("walk", true);
                        break;
                }
            }

            else
            {


                bool retroceder = transform.position.x > limiteMaximo || transform.position.x < limiteMinimo;

                if ((!target.GetComponent<IsraelMovement>().estaEscondido() && ((Mathf.Abs(transform.position.x - target.transform.position.x) > rango_ataque) && target.transform.position.y < altura && !atacando)) && !retroceder)
                {
                    ani.SetBool("walk", false);
                    ani.SetBool("run", true);
                    transform.Translate(Vector3.right * speed_run * Time.deltaTime);
                    ani.SetBool("attack", false);
                    if (transform.position.x < target.transform.position.x)
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 180, 0);

                    }
                }
                else if (!retroceder)
                {
                    if (!atacando)
                    {
                        if (transform.position.x < target.transform.position.x)
                        {
                            transform.rotation = Quaternion.Euler(0, 0, 0);
                        }
                        else
                        {
                            transform.rotation = Quaternion.Euler(0, 180, 0);
                        }
                        ani.SetBool("walk", false);
                        ani.SetBool("run", false);
                    }
                }
                else
                {
                    ani.SetBool("walk", false);
                    ani.SetBool("run", false);
                }

            }
        }
           
               

    }

    private void Update()
    {
        Comportamientos();
    }

    public void Final_Ani()
    {
        ani.SetBool("attack", false);
        atacando = false;
        rango.GetComponent<BoxCollider2D>().enabled = true;
    
    }

    public void ColliderWeaponTrue()
    {
        Hit.GetComponent<BoxCollider2D>().enabled = true;

    }

    public void ColliderWeaponFalse()
    {
        Hit.GetComponent<BoxCollider2D>().enabled = false;
    }


    private void FixedUpdate()
    {
        if (TargetInDistance() && followEnabled)
        {
            PathFollow();
        }
    }

    private void UpdatePath()
    {
        if (followEnabled && TargetInDistance() && seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    private void PathFollow()
    {
        if (path == null)
        {
            return;
        }

        if (currentWayPoint >= path.vectorPath.Count)
        {
            return;
        }

        isGrounded = Physics2D.Raycast(transform.position, -Vector3.up, GetComponent<Collider2D>().bounds.extents.y + jumpCheckOffset);

        Vector2 direction = ((Vector2)path.vectorPath[currentWayPoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.deltaTime;

        //jump
        if (jumpEnabled && !isGrounded)
        {
            if (direction.y > jumpNodeHeightRequirement)
            {
                rb.AddForce(Vector2.up * speed * jumpModifier);
            }
        }

        //Movement
        rb.AddForce(force);

        //next waypoint
        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWayPoint]);
        if (distance < nextWaypointDistance)
        {
            currentWayPoint++;
        }

        //Direction Graphics Handling
        if (directionLookEnabled)
        {
            if (rb.velocity.x > 0.05f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                animator.SetBool("isWalking", true);
            }
            else if (rb.velocity.x < -0.05f)
            {
                transform.localScale = new Vector3(-1f * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                animator.SetBool("isWalking", true);
            }
            else
            {
                animator.SetBool("isWalking", false);
            }

        }
    }

    private bool TargetInDistance()
    {
        if ((Vector2.Distance(transform.position, target.transform.position) < activateDistance) && !target.GetComponent<IsraelMovement>().estaEscondido())
        {
            return true;
        }
        else
        {
            animator.SetBool("isWalking", false);
            return false;
        }

    }

    private void OnPathComplete(Path p)
    {

        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }
}
