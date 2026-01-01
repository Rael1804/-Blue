using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject Target;
    public float limiteIzq;
    public float limiteDrch;
    [SerializeField] private float offsetY;
    [SerializeField] public bool bloquearEjeY;

    // Update is called once per frame
   

    void Update()
    {
        Vector3 position = transform.position;
        if (Target != null)
        {
            if (Target.transform.position.x > limiteIzq && Target.transform.position.x < limiteDrch)
            {
                position.x = Target.transform.position.x;
            }
            else if (Target.transform.position.x < limiteIzq)
            {
                position.x = limiteIzq;
            }
            else
            {
                position.x = limiteDrch;
            }

            if (bloquearEjeY)
            {
                position.y = offsetY;
            }
            else
            {
                position.y = Target.transform.position.y + offsetY;
            }

            transform.position = position;
        }
      
    }

    public void cambiarTarget(GameObject t)
    {
        Target = t;
    }
}
