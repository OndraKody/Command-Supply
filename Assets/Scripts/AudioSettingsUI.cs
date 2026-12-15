
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Slidery")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;

    private AudioManager audioManager;


    private void OnEnable()
    {
        // Pokusíme se najít AudioManager.
        ConnectToAudioManager();
    }


    private void Start()
    {
        // Opakujeme hledání, kdyby AudioManager
        // ještě nebyl inicializovaný při OnEnable.
        if (!ConnectToAudioManager())
        {
            Debug.LogWarning(
                "AudioManager nebyl nalezen. Zkontroluj, zda je ve scéně MainMenu."
            );
        }
    }


    private bool ConnectToAudioManager()
    {
        audioManager = AudioManager.Instance;

        if (audioManager == null)
        {
            return false;
        }

        // Nastavení slideru hudby.
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;

            musicSlider.SetValueWithoutNotify(
                audioManager.MusicVolume
            );

            musicSlider.onValueChanged.RemoveListener(
                audioManager.SetMusicVolume
            );

            musicSlider.onValueChanged.AddListener(
                audioManager.SetMusicVolume
            );
        }

        // Nastavení slideru zvuků.
        if (soundSlider != null)
        {
            soundSlider.minValue = 0f;
            soundSlider.maxValue = 1f;

            soundSlider.SetValueWithoutNotify(
                audioManager.SfxVolume
            );

            soundSlider.onValueChanged.RemoveListener(
                audioManager.SetSfxVolume
            );

            soundSlider.onValueChanged.AddListener(
                audioManager.SetSfxVolume
            );
        }

        return true;
    }


    private void OnDisable()
    {
        // Odebrání posluchačů sliderů.
        if (musicSlider != null && audioManager != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                audioManager.SetMusicVolume
            );
        }

        if (soundSlider != null && audioManager != null)
        {
            soundSlider.onValueChanged.RemoveListener(
                audioManager.SetSfxVolume
            );
        }
    }
}
