using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class enemigos : MonoBehaviour
{

    [Header("PathFinding")]
    public Transform target;
    public float activateDistance = 20f;
    public float attackDistance = 3f;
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
    public GameObject rango;
    public GameObject Hit;

    public float distanciaAjugador;
    private float tiempoMovimientoAleatorio = 2f;
    private float duracionMovimientoAleatorio = 2f;

    public AstarPath astarPath;
    private Bounds bounds;

    private void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (astarPath != null && astarPath.data != null)
        {
            // Obtener el grafo de cuadrícula (GridGraph)
            GridGraph gridGraph = astarPath.data.gridGraph;

            // Calcular los límites manualmente
            bounds = new Bounds(gridGraph.center, new Vector3(gridGraph.width, 0, gridGraph.depth));
        }

        InvokeRepeating("UpdatePath", 0f, pathUpdateSeconds);
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            if (target.position.x < bounds.max.x && target.position.x > bounds.min.x)
            {
                distanciaAjugador = Mathf.Abs(target.position.x - transform.position.x);
                if (AttackTarget())
                {
                    animator.SetBool("attack", true);
                    // Detener el movimiento cuando atacas
                    rb.velocity = Vector2.zero;
                }
                else if (TargetInDistance() && followEnabled)
                {
                    animator.SetBool("attack", false);
                    PathFollow();
                }
                else
                {
                    animator.SetBool("run", false);
                    rb.velocity = Vector2.zero;
                }
            }
            else
            {
                animator.SetBool("run", false);
                rb.velocity = Vector2.zero;
            }
            
        }
        else
        {
            // Si no hay objetivo, detén el movimiento
            animator.SetBool("walk", false);
            animator.SetBool("run", false);
            animator.SetBool("attack", false);
            rb.velocity = Vector2.zero;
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
            animator.SetBool("walk", false);
            if (rb.velocity.x > 0.05f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                animator.SetBool("run", true);
            }
            else if (rb.velocity.x < -0.05f)
            {
                transform.localScale = new Vector3(-1f * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                animator.SetBool("run", true);
            }
            else
            {
                animator.SetBool("run", false);
            }

        }
    }

    private bool TargetInDistance()
    {
        if (target != null)
        {
            if ((Vector2.Distance(transform.position, target.transform.position) < activateDistance) && !target.GetComponent<IsraelMovement>().estaEscondido())
            {
                return true;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("run", false);
                return false;
            }
        }

        return false;
    }

    private bool AttackTarget()
    {
        if (target != null)
        {
            if ((Vector2.Distance(transform.position, target.transform.position) < attackDistance) && !target.GetComponent<IsraelMovement>().estaEscondido())
            {
                return true;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("run", false);
                return false;
            }
        }
      
            return false;
        

    }

    private void OnPathComplete(Path p)
    {

        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    public void Final_Ani()
    {
        animator.SetBool("attack", false);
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
}
