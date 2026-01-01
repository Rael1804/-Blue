using UnityEngine;
using UnityEngine.UI;

public class Panelcontroller : MonoBehaviour
{
    public GameObject blackoutPanel;
    public float blackoutDuration; // Duración del blackout en segundos

    private void Start()
    {
        // Asegurarse de que el panel esté desactivado al inicio
        if (blackoutPanel != null)
        {
            blackoutPanel.SetActive(true);
        }

        // Activar el panel por dos segundos
        Invoke("DeactivateBlackout", blackoutDuration);
    }

    private void ActivateBlackout()
    {
        if (blackoutPanel != null)
        {
            // Activar el panel
            blackoutPanel.SetActive(true);

            // Desactivar el panel después de la duración especificada
            Invoke("DeactivateBlackout", blackoutDuration);
        }
    }

    private void DeactivateBlackout()
    {
        if (blackoutPanel != null)
        {
            // Desactivar el panel
            blackoutPanel.SetActive(false);
        }
    }
}
