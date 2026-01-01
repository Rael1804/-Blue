using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class IsraelMovement : MonoBehaviour
{
    public float velocidad;
    public float fuerzaSalto;
    public LayerMask capaSuelo;
    public LayerMask escondites;

    public event EventHandler MuerteJugador;

    private Vector2 inputMovimiento;
    private Rigidbody2D Rigidbody;
    private BoxCollider2D boxCollider;
    private bool mirandoDerecha = true;
    private Animator animator;
    private bool enSuelo;
    private bool puedeMoverse = true;
    private bool agachado = true;

    private bool tienePalo = false;
    private bool paloPuesto = false;
    private bool paloActivado = false;
    private bool doggyisAmistoso = false;
    private bool doggyisAsustado = false;
    private bool doggyEsta = false;
    private List<string> escaleras = new List<string>();
    private bool jefeDerrotado = false;

    private float TiempoAgachado = 0.3f;

    [SerializeField] private GameObject doggy;

    [Header("Escalar")]
    [SerializeField] private float velocidadEscalar;
    private float gravedadInicial;
    private bool escalando;

    private float UltimoSalto = 0.5f;

    private CameraScript camera;
    private metroController puntuaciones;
    public bool isTalking = false;

    private int vidas = 3;
    [SerializeField] private VidasController vd;
    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        gravedadInicial = Rigidbody.gravityScale;
        camera = GameObject.FindWithTag("MainCamera").GetComponent<CameraScript>();
        puntuaciones = GameObject.FindWithTag("MainCamera").GetComponent<metroController>();
        if (PlayerPrefs.HasKey("vidas"))
        {
            vidas = PlayerPrefs.GetInt("vidas");
            switch (vidas)
            {
                case 2:
                    vd.DesactivarVida(2);
                    break;
                case 1:
                    vd.DesactivarVida(2);
                    vd.DesactivarVida(1); 
                    break;
            }
        }
        else{
            vidas = 3;
        }
    }

    // Update is called once per frame
    private void Update()
    {
       

        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case 1:
                Scene1();
                break;
            case 2:
                Scene2();
                break;
            case 3:
                Scene3();
                break;
            case 4:
                Scene4();
                break;
            case 5:
                Scene5();
                break;   
        }
    }

    private void Scene1()
    {
        

 if (transform.position.x > 156f )
        {
            Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            puntuaciones.cambioEscena();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            if (puedeMoverse)
            {
                procesarMovimiento();
                procesarSalto();
                agacharse();
                Escalar();
            }
            else
            {
                animator.SetBool("running", false);
                animator.SetBool("jumping", false);
                animator.SetBool("agachado", false);
                Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            }
        }
    }

    private void Scene2()
    {
       if (transform.position.x > 566f && transform.position.y > 40f)
        {
           
            Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            puntuaciones.cambioEscena();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            if (puedeMoverse)
            {
                procesarMovimiento();
                procesarSalto();
                agacharse();
                Escalar();
            }
            else
            {
                animator.SetBool("running", false);
                animator.SetBool("jumping", false);
                animator.SetBool("agachado", false);
                Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            }
        }
    }
    private void Scene3()
    {
  if (transform.position.x > 225f )
        {
            Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            puntuaciones.cambioEscena();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            if (puedeMoverse)
            {
                procesarMovimiento();
                procesarSalto();
                agacharse();
                Escalar();
            }
            else
            {
                animator.SetBool("running", false);
                animator.SetBool("jumping", false);
                animator.SetBool("agachado", false);
                Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            }
        }
    }

    private void Scene4()
    {
        if (transform.position.y > -2f)
        {
            camera.bloquearEjeY = true;
        }
        else
        {
            camera.bloquearEjeY = false;
        }
         if (transform.position.x > 986f)
        {
            animator.SetBool("running", true);
            animator.SetBool("enSuelo", true);
            Rigidbody.velocity = new Vector2(5, Rigidbody.velocity.y);
            puntuaciones.cambioEscena();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }     
        else
        {
            if (puedeMoverse)
            {
                procesarMovimiento();
                procesarSalto();
                agacharse();
                Escalar();
            }
            else
            {
                animator.SetBool("running", false);
                animator.SetBool("jumping", false);
                animator.SetBool("agachado", false);
                Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            }
        }
    }

    private void Scene5()
    {
        if (transform.position.x < 10f)
        {
            animator.SetBool("running", true);
            animator.SetBool("enSuelo", true);
            Rigidbody.velocity = new Vector2(5, Rigidbody.velocity.y);
        }
        else if (transform.position.x > 45f && transform.position.x < 52f)
        {
            animator.SetBool("running", true);
            animator.SetBool("enSuelo", true);
            Rigidbody.velocity = new Vector2(2, Rigidbody.velocity.y);
        }
        else if (transform.position.y <-10f)
        {
            Destroy(this);
            Muerte();
        }
        else
        {
            if (puedeMoverse)
            {
                procesarMovimiento();
                procesarSalto();
                agacharse();
                Escalar();
            }
            else
            {
                animator.SetBool("running", false);
                animator.SetBool("jumping", false);
                animator.SetBool("agachado", false);
                Rigidbody.velocity = new Vector2(0, Rigidbody.velocity.y);
            }
        }
    }

    
    void procesarMovimiento()
    {
        if (!agachado)
        {
            inputMovimiento.x = Input.GetAxis("Horizontal");
            inputMovimiento.y = Input.GetAxis("Vertical");

            if (inputMovimiento.x != 0f)
            {
                animator.SetBool("running", true);
                correr();
            }
            else { animator.SetBool("running", false); }


            Rigidbody.velocity = new Vector2(inputMovimiento.x * velocidad, Rigidbody.velocity.y);

            animator.SetFloat("VelocidadX", Mathf.Abs(Rigidbody.velocity.x));


            if (Mathf.Abs(Rigidbody.velocity.y) > Mathf.Epsilon)
            {
                animator.SetFloat("VelocidadY", Mathf.Sign(Rigidbody.velocity.y));

            }
            else
            {
                animator.SetFloat("VelocidadY", 0);
            }
            gestionarOrientacion();
        }
        else if(TiempoAgachado<0f)
        {
            Rigidbody.velocity = new Vector2(0f, Rigidbody.velocity.y);
            TiempoAgachado = 0.3f;
        }
        else
        {
            TiempoAgachado -= Time.deltaTime;         
        }


        if (!EstaEnSuelo())
        {
            animator.SetBool("jumping", true);
        }
        else { animator.SetBool("jumping", false); }

        
    }

    void gestionarOrientacion()
    {
        if ((mirandoDerecha == true && inputMovimiento.x <0) || (mirandoDerecha==false && inputMovimiento.x >0))
        {
            mirandoDerecha = !mirandoDerecha;
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
        }
    }

    void correr()
    {     
        if (Input.GetKey(KeyCode.LeftShift))
        {
            velocidad = 10;
        }
        else
        {
            velocidad = 5;
        }
    }

    void procesarSalto()
    {
        if (UltimoSalto >= 0.5f)
        {
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && EstaEnSuelo())
            {
                Rigidbody.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
                UltimoSalto = 0f;
            }
            
        }
        else
        {
            UltimoSalto += Time.deltaTime;
        }
        
       
    }

    void agacharse()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            animator.SetBool("agachado", true);
            boxCollider.size = new Vector2(boxCollider.size.x,2.47277f);
            boxCollider.offset = new Vector2(boxCollider.offset.x, -0.45f);
            agachado = true;
        }
        else 
        {
            animator.SetBool("agachado", false);
            velocidad = 5f;
            boxCollider.size = new Vector2(boxCollider.size.x, 3.45f);
            boxCollider.offset = new Vector2(boxCollider.offset.x, 0.038f);
            agachado = false;
        }

    }
   public  bool EstaEnSuelo()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, new Vector2(boxCollider.bounds.size.x,boxCollider.bounds.size.y), 0f,Vector2.down, 0.2f,capaSuelo);
        if(raycastHit.collider != null)
        {
            enSuelo = true;
        }
        else
        {
            enSuelo = false;
        }
        animator.SetBool("enSuelo",enSuelo);
        return enSuelo;
    }

    private void Escalar()
    {
        if((inputMovimiento.y!=0 || escalando) && boxCollider.IsTouchingLayers(LayerMask.GetMask("escaleras")))
        {
            Vector2 velocidadsubida = new Vector2(Rigidbody.velocity.x,inputMovimiento.y*velocidadEscalar);
            Rigidbody.velocity = velocidadsubida;
            Rigidbody.gravityScale = 0;
            escalando = true;
            
        }
        else
        {
            Rigidbody.gravityScale = gravedadInicial;
            escalando = false;
          
        }

        if (EstaEnSuelo())
        {
            escalando = false;
            
        }

        animator.SetBool("subiendo", escalando);
    }

    public void siestaEscondido()
    {
        animator.SetBool("escondido", true);
    }
    public void noestaEscondido()
    {
        animator.SetBool("escondido", false);
        
    }

    public bool estaEscondido()
    {
        return animator.GetBool("escondido");

    }
    public void bloquearMovimiento(bool mover)
    {
        puedeMoverse = mover;
    }
    public void tengoPalo(bool tiene)
    {
        tienePalo =tiene;
    }

    public bool getTienePalo()
    {
        return tienePalo;
    }

    public void PaloPuesto(bool puesto)
    {
        paloPuesto = puesto;
    }

    public bool getPaloPuesto()
    {
        return paloPuesto;
    }

    public void PaloActivado(bool activado)
    {
        paloActivado = activado;
    }

    public bool getPaloActivado()
    {
        return paloActivado;
    } 
    public bool getDoggyAmistoso()
    {
        return doggyisAmistoso;
    }

    public void setDoggyAmistoso(bool amistoso)
    {
        doggyisAmistoso = amistoso;

    }

    public bool getDoggyEsta()
    {
        return doggyEsta;
    }

    public void setDoggyEsta(bool es)
    {
        doggyEsta = es;

    }

    public bool getDoggyisAsustado()
    {
        return doggyisAsustado;
    }

    public void setDoggyisAsustado(bool es)
    {
        doggyisAsustado = es;

    }

    public void añadirEscalera(string escalera)
    {
        escaleras.Add(escalera);
    }

    public List<string> getEscalera()
    {
        return escaleras;
    }

    public void setEscalera(List<string> escalera)
    {
         escaleras=escalera;
    }

    public bool getJefeDerrotado()
    {
        return jefeDerrotado;
    }

    public void setJefeDerrotado(bool jd)
    {
        jefeDerrotado = jd;

    }

    public void Muerte()
    {
        if (vidas > 0)
        {
            Debug.Log("Quedan vidas");
            for(int i=vidas; i > 0; i--)
            {
                vd.DesactivarVida(i-1);
                vidas--;
            }
        }
        limpiarVida();
        animator.SetTrigger("Muerte");
        MuerteJugador?.Invoke(this, EventArgs.Empty);
        Destroy(gameObject);
  
    }


    public void PerderVida()
    {
        vidas--;
        vd.DesactivarVida(vidas);
        PlayerPrefs.SetInt("vidas",vidas);
        if (vidas == 0)
        {
            Muerte();
        }
    }

    public void limpiarVida()
    {
        PlayerPrefs.DeleteKey("vidas");
    }

    public int getVidas()
    {
        return vidas;
    }
}
