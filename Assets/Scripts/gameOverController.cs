using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class gameOverController : MonoBehaviour
{
    [SerializeField] private GameObject menuGameOver;
    private IsraelMovement jugador;

    private void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<IsraelMovement>();
        jugador.MuerteJugador += ActivarMenu;
    }

    private void ActivarMenu(object sender, EventArgs e)
    {
        menuGameOver.SetActive(true);
    }
    
}
