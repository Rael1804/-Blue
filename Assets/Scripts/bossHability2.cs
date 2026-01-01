using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossHability2 : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private GameObject piedra;
    private GameObject Boss;
 
    private void Start()
    {
        Boss=GameObject.FindGameObjectWithTag("Boss");
        if (!Boss.GetComponent<Boss>().mirandoDerecha)
        {
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
        }
    }
    private void Update()
    {    
       transform.Translate(Vector2.right * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
      
        if (other.CompareTag("Player") )
        {
            other.GetComponent<IsraelMovement>().Muerte();
            GameObject.FindGameObjectWithTag("Boss").GetComponent<Animator>().SetBool("jugadorMuerto", true);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Muro"))
        {
            Destroy(gameObject);
            cinemachineMovimientoCamara.Instance.MoverCamara(5, 5, 0.5f);
            Instantiate(piedra, new Vector2(Boss.GetComponent<Transform>().position.x, 25), Quaternion.identity);
            Boss.GetComponent<Animator>().SetTrigger("Daño");
        }
    }

    public void CambiarVelocidad()
    {
        velocidad *= 2f;
    }
}
