using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("Panely")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Názvy scén")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";


    private void Start()
    {
        // Po spuštění levelu bude nastavení zavřené.
        settingsPanel.SetActive(false);
    }


    // Otevření nastavení.
    public void OpenSettingsPanel()
    {
        settingsPanel.SetActive(true);
    }


    // Zavření nastavení.
    public void CloseSettingsPanel()
    {
        settingsPanel.SetActive(false);
    }


    // Návrat do hlavního menu.
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}