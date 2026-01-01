using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;

public class Puntuaciones : MonoBehaviour
{
    [SerializeField] private Transform Nombre;
    [SerializeField] private Transform Escena;
    [SerializeField] private Transform Metros;

    [SerializeField] private GameObject prefabTexto;
    [SerializeField] private GameObject corona;
    public Canvas canvas;

    private List<string> jugador = new List<string>(); 
    private List<float> metros = new List<float>();
    private List<int> escena = new List<int>();

    private Color Primero;
    private Color Segundo;
    private Color Tercero;

    private Dictionary<string, int> prioridad = new Dictionary<string, int>()
        {
            { "Acantilado", 0 },
            { "Bosque 2", 1 },
            { "Ciudad", 2 },
            { "Bosque 1", 3 }
        };
    private List<DatosJugador> datosJugadores;
    // Start is called before the first frame update
    void Start()
    {
        ColorUtility.TryParseHtmlString("#EABE3F", out Primero);
        ColorUtility.TryParseHtmlString("#BEBEBE", out Segundo);
        ColorUtility.TryParseHtmlString("#CD7F32", out Tercero);
        
        Cargar();
    }

    public void Cargar()
    {
        SavePuntuacion puntuacion = SaveManager.LoadDataPuntuacion();
        Debug.Log("Datos: " + puntuacion);
        if (puntuacion != null)
        {
            jugador = puntuacion.jugador;
            escena = puntuacion.escena;
            metros = puntuacion.tiempo;
            datosJugadores = UnirListas(jugador, metros, escena);
            datosJugadores = datosJugadores
     .OrderByDescending(jugador => jugador.Escena)
     .ThenByDescending(jugador => jugador.Metros)
     .ToList();
            CargarDatosPartidasGuardadas();
        }
    }

    private void CargarDatosPartidasGuardadas()
    {
        int i = 0;

        Debug.Log("Hay " + jugador.Count + " jugadores");
         while (i< Mathf.Min(jugador.Count, 5))
         {
             // Cargar datos de la partida actual


            Vector3 posicion = new Vector3(Escena.position.x,Escena.position.y,Escena.position.z);
            GameObject TextoEscena = Instantiate(prefabTexto, canvas.transform);
            posicion = new Vector3(Nombre.position.x, Nombre.position.y, Nombre.position.z);
            GameObject TextoNombre = Instantiate(prefabTexto, canvas.transform);
            posicion = new Vector3(Metros.position.x, Metros.position.y, Metros.position.z);
            GameObject TextoMetro = Instantiate(prefabTexto, canvas.transform);
            // Personalizar el texto si es necesario
           
            TextoEscena.GetComponent<TextMeshProUGUI>().text = cambiaANombreEscena(datosJugadores[i].Escena);
            TextoNombre.GetComponent<TextMeshProUGUI>().text = datosJugadores[i].Jugador;
            TextoMetro.GetComponent<TextMeshProUGUI>().text = datosJugadores[i].Metros + "m";
            
            

            TextoEscena.transform.position = new Vector3(Escena.position.x, Escena.position.y - 100 - i * 100, 0); // Cambiar la posición vertical
            TextoEscena.transform.localScale = new Vector3(1.388649f, 1.388649f, 1.388649f);

            TextoNombre.transform.position = new Vector3(Nombre.position.x, Nombre.position.y - 100 - i * 100, 0); // Cambiar la posición vertical
            TextoNombre.transform.localScale = new Vector3(1.388649f, 1.388649f, 1.388649f);

            TextoMetro.transform.position = new Vector3(Metros.position.x, Metros.position.y- 100 - i * 100, 0); // Cambiar la posición vertical
            TextoMetro.transform.localScale = new Vector3(1.388649f, 1.388649f, 1.388649f);

            if (datosJugadores[i].Escena == 5)
            {
                GameObject crown = Instantiate(corona, canvas.transform);
                crown.transform.position = new Vector3(Nombre.position.x-285, Escena.position.y - 118 - i * 100, 0); // Cambiar la posición vertical


            }
            switch (i)
            {
                case 0:
                    TextoEscena.GetComponent<TextMeshProUGUI>().color = Primero;
                    TextoMetro.GetComponent<TextMeshProUGUI>().color = Primero;
                    TextoNombre.GetComponent<TextMeshProUGUI>().color = Primero; 
                    break;
                case 1:
                    TextoEscena.GetComponent<TextMeshProUGUI>().color = Segundo;
                    TextoMetro.GetComponent<TextMeshProUGUI>().color = Segundo;
                    TextoNombre.GetComponent<TextMeshProUGUI>().color = Segundo;
                    break;
                case 2:
                    TextoEscena.GetComponent<TextMeshProUGUI>().color = Tercero;
                    TextoMetro.GetComponent<TextMeshProUGUI>().color = Tercero;
                    TextoNombre.GetComponent<TextMeshProUGUI>().color = Tercero;
                    break;
                default:
                    TextoEscena.GetComponent<TextMeshProUGUI>().color = Color.gray;
                    TextoMetro.GetComponent<TextMeshProUGUI>().color = Color.gray;
                    TextoNombre.GetComponent<TextMeshProUGUI>().color = Color.gray;
                    break;
            }
                

            i++;
         }
    }

    static List<DatosJugador> UnirListas(List<string> nombres, List<float> tiempos, List<int> escenas)
    {
        List<DatosJugador> datosJugadores = new List<DatosJugador>();

        // Verificar que todas las listas tengan la misma longitud
        if (nombres.Count == tiempos.Count && nombres.Count == escenas.Count)
        {
            // Crear un objeto DatosJugador para cada conjunto de datos y agregarlo a la lista
            for (int i = 0; i < nombres.Count; i++)
            {
                datosJugadores.Add(new DatosJugador(nombres[i], tiempos[i], escenas[i]));
            }
        }
        return datosJugadores;
    }

    private string cambiaANombreEscena(int e)
    {
        string escena = "";

        switch (e)
        {
            case 1: escena = "Pueblo"; break;
            case 2: escena = "Bosque Susurrante"; break;
            case 3: escena = "Ciudad"; break;
            case 4: escena = "Bosque Umbral"; break;
            case 5: escena = "Libertad";break;
        }

        return escena;
    }

    public void volvermenu()
    {
        SceneManager.LoadScene(0);
    }
}
