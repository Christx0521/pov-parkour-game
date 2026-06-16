using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    public Button PlayButton;
    public Button ExitButton;
    public Button OptionsButton;
    public Button CreditsButton;
    public Button RegresarButton;
    public Button RegresarCreditosButton; // Nuevo botón de regreso desde créditos

    public GameObject InicioVentana;
    public GameObject OpcionesVentana;
    public GameObject CreditosVentana; // Nueva ventana de créditos

    void Awake()
    {
        PlayButton.onClick.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        });

        ExitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });

        OptionsButton.onClick.AddListener(() =>
        {
            InicioVentana.SetActive(false);
            OpcionesVentana.SetActive(true);
        });

        RegresarButton.onClick.AddListener(() =>
        {
            OpcionesVentana.SetActive(false);
            InicioVentana.SetActive(true);
        });

        CreditsButton.onClick.AddListener(() =>
        {
            InicioVentana.SetActive(false);
            CreditosVentana.SetActive(true);
        });

        RegresarCreditosButton.onClick.AddListener(() =>
        {
            CreditosVentana.SetActive(false);
            InicioVentana.SetActive(true);
        });
    }
}
