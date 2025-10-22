using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Health_Feedback : MonoBehaviour
{
    public HealthManager player;
    public TextMeshProUGUI healthText;
    public Button BotonHerir;
    public Button BotonCura;
    public Button BotonMuerte;
    public Button BotonRevivir;

    private int lastHealth = -1;

    private GameObject lastSelected;

    void Start()
    {
        // Selecciona el botón por defecto al iniciar
        EventSystem.current.SetSelectedGameObject(BotonHerir.gameObject);
        lastSelected = BotonHerir.gameObject;
    }


    void Update()
    {
        // Actualiza el texto de vida solo si ha cambiado
        if (player.GetHealth() != lastHealth)
        {
            lastHealth = player.GetHealth();
            healthText.text = "Vida: " + lastHealth;
        }

        // Activar/desactivar botones según estado del jugador
        bool alive = player.IsAlive();
        BotonMuerte.interactable = alive;
        BotonRevivir.interactable = !alive;

        // Control de selección del EventSystem
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
        }
        else
        {
            lastSelected = EventSystem.current.currentSelectedGameObject;
        }
    }

}
