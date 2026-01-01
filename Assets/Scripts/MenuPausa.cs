using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject israel;
    [SerializeField] private GameObject menuPause;
    private bool juegoPausado = false;

    public void Start()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        menuPause.SetActive(false);

    }
    public void Update()
    {
        if (israel != null)
        {
            if (!israel.GetComponent<IsraelMovement>().isTalking)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (juegoPausado)
                    {
                        Reanudar();
                    }
                    else
                    {
                        Pausa();
                    }
                }
            }
            
        }
       
    }

    public void Pausa()
    {
        juegoPausado = true;
        Time.timeScale = 0f;
        menuPause.SetActive(true);
        Debug.Log("Pausado");
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        menuPause.SetActive(false);
        Debug.Log("Reanudado");
    }

    public void Cerrar()
    {
        israel.GetComponent<IsraelMovement>().limpiarVida();
        SceneManager.LoadScene(0);
    }

}
