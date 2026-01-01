using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class MenuOpciones : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider barrasonido;
    [SerializeField] private TMP_Dropdown menucalidad;
    [SerializeField] private Toggle completa;

    private void Start()
    {
        if (PlayerPrefs.HasKey("Volumen")){
            audioMixer.SetFloat("Volumen", PlayerPrefs.GetFloat("Volumen"));
            barrasonido.value = PlayerPrefs.GetFloat("Volumen");
        }
        if (PlayerPrefs.HasKey("Calidad"))
        {
            menucalidad.value = PlayerPrefs.GetInt("Calidad");
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("Calidad"));
        }
        if (PlayerPrefs.HasKey("PantallaCompleta")){
            if (PlayerPrefs.GetInt("PantallaCompleta") == 1)
            {
                Screen.fullScreen = true;
                completa.isOn = true;
            }
            else
            {
                Screen.fullScreen = false;
                completa.isOn = false;
            }
            
        }

    }
    public void PantallaCompleta(bool pantallacompleta)
    {
        Screen.fullScreen = pantallacompleta;
        if (pantallacompleta)
        {
            PlayerPrefs.SetInt("PantallaCompleta", 1);
        }
        else
        {
            PlayerPrefs.SetInt("PantallaCompleta", 0);
        }
    }

    public void CambiarVolumen(float volumen)
    {
        audioMixer.SetFloat("Volumen",volumen);
        PlayerPrefs.SetFloat("Volumen", volumen);
    }

    public void cambiarCalidad(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt("Calidad", index);
    }

}
