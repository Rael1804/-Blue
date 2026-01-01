using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuIncicial : MonoBehaviour
{
    [SerializeField] GameObject puntuaciones;

    public void Jugar()
    {

       SaveManager.DeleteSave();
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
       Time.timeScale = 1f;
        metroController mc = GameObject.FindWithTag("MainCamera").GetComponent<metroController>();
        if (mc != null)
        {
            mc.vaciarPlayerPref();
        }

    }

    public void verPuntuaciones()
    {
        puntuaciones.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Salir() {
        Application.Quit();
    }

}
