using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class derrumbeController : MonoBehaviour
{

    private float velocidad = 10.75f;
    private Rigidbody2D Rigidbody;

    private void Start()
    {    
            Rigidbody = GetComponent<Rigidbody2D>();        
    }
    // Update is called once per frame
    void Update()
    {

            Rigidbody.velocity = new Vector2(velocidad, Rigidbody.velocity.y);
        
      
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<IsraelMovement>().Muerte();
            velocidad = 0f;
        }
    }
}
