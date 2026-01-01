using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MuerteController : MonoBehaviour
{

    [SerializeField] private GameObject puntuaciones;
    public void SetInputText(string nombreJugador)
    {
        SaveManager.SavePuntuacionData(nombreJugador, GameObject.FindWithTag("MainCamera").GetComponent<metroController>().metrosRecorridos);
        GameObject.FindWithTag("MainCamera").GetComponent<metroController>().vaciarPlayerPref();
        gameObject.SetActive(false);
        puntuaciones.SetActive(true);
    }

}
