using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIMANAGER : MonoBehaviour
{
    public static UIMANAGER inst;

    public TextMeshProUGUI TimeCounterGameplay;
    public TextMeshProUGUI TimeCounterWin;
    public TextMeshProUGUI BestTimeText;

    private float TimeSeconds;
    private int TimeMinutes;
    private float BestTime;

    public Button RetryButton;
    public Button MainMenuButton;
    public Button MainMenuButtonPause;
    public Button ContinueButton;

    // Botones de la ventana de opciones
    public Button OpcionesButton; // En PauseScreen
    public Button VolverDeOpcionesButton; // En OpcionesVentana
    public GameObject PauseScreen;
    public GameObject OpcionesVentana;

    private bool Win;
    public bool Pause;

    public GameObject WinScreen;

    void Awake()
    {
        inst = this;

        // SOLO UNA VEZ: Resetea el mejor tiempo guardado (luego comentá esta línea)
        // PlayerPrefs.DeleteKey("BestTime");

        // Cargar mejor tiempo guardado
        BestTime = PlayerPrefs.GetFloat("BestTime", float.MaxValue);

        // Mostrar mejor tiempo al iniciar
        if (BestTimeText != null)
        {
            if (BestTime < float.MaxValue)
            {
                int bestMinutes = (int)(BestTime / 60);
                int bestSeconds = (int)(BestTime % 60);
                BestTimeText.text = $"Mejor Tiempo: {bestMinutes}:{bestSeconds:D2}";
            }
            else
            {
                BestTimeText.text = "Mejor Tiempo: --:--";
            }
        }

        if (RetryButton != null)
            RetryButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
        else
            Debug.LogError("RetryButton no está asignado en el Inspector");

        if (ContinueButton != null)
            ContinueButton.onClick.AddListener(() =>
            {
                Pause = false;
                PauseScreen.SetActive(false);
                TimeCounterGameplay.gameObject.SetActive(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            });
        else
            Debug.LogError("ContinueButton no está asignado en el Inspector");

        if (MainMenuButton != null)
            MainMenuButton.onClick.AddListener(() => SceneManager.LoadScene(0));
        else
            Debug.LogError("MainMenuButton no está asignado en el Inspector");

        if (MainMenuButtonPause != null)
            MainMenuButtonPause.onClick.AddListener(() => SceneManager.LoadScene(0));
        else
            Debug.LogError("MainMenuButtonPause no está asignado en el Inspector");

        // Configuración de botones para la ventana de opciones
        if (OpcionesButton != null)
            OpcionesButton.onClick.AddListener(() =>
            {
                PauseScreen.SetActive(false);
                OpcionesVentana.SetActive(true);
            });

        if (VolverDeOpcionesButton != null)
            VolverDeOpcionesButton.onClick.AddListener(() =>
            {
                OpcionesVentana.SetActive(false);
                PauseScreen.SetActive(true);
            });
    }

    void Update()
    {
        if (!Win && !Pause)
        {
            TimeSeconds += Time.deltaTime;

            if (TimeSeconds >= 60)
            {
                TimeMinutes++;
                TimeSeconds = 0;
            }

            TimeCounterGameplay.text = $"Tiempo: {TimeMinutes}:{Mathf.Floor(TimeSeconds):00}";
        }
    }

    public void ShowWinScreen()
    {
        WinScreen.SetActive(true);
        Win = true;

        float totalSeconds = (TimeMinutes * 60) + TimeSeconds;
        TimeCounterWin.text = $"Tiempo: {TimeMinutes}:{Mathf.Ceil(TimeSeconds):00}";

        // Verificamos si es un nuevo mejor tiempo
        if (totalSeconds < BestTime)
        {
            BestTime = totalSeconds;
            PlayerPrefs.SetFloat("BestTime", BestTime);
            PlayerPrefs.Save();

            if (BestTimeText != null)
            {
                int bestMinutes = (int)(BestTime / 60);
                int bestSeconds = (int)(BestTime % 60);
                BestTimeText.text = $"Mejor Tiempo: {bestMinutes}:{bestSeconds:D2}";
            }
        }

        TimeCounterGameplay.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowPauseScreen()
    {
        PauseScreen.SetActive(true);
        TimeCounterGameplay.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Pause = true;
    }
}
