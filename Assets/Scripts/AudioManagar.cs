
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Hudba")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;

    [Header("Názvy scén")]
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Zvuk tlačítka")]
    [SerializeField] private AudioClip clickClip;

    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MusicKey, 0.7f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 0.8f);

        ApplyVolumes();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void Start()
    {
        // Spustí hudbu podle aktuální scény.
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }


    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }


    // Reakce na načtení nové scény.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }


    // Výběr hudby podle aktuální scény.
    private void PlayMusicForScene(string sceneName)
    {
        AudioClip selectedMusic = null;

        if (sceneName == menuSceneName)
        {
            selectedMusic = menuMusic;
        }
        else if (sceneName == gameSceneName)
        {
            selectedMusic = gameMusic;
        }

        if (selectedMusic == null)
        {
            musicSource.Stop();
            return;
        }

        // Pokud už hraje správná hudba, nic neměníme.
        if (musicSource.clip == selectedMusic &&
            musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = selectedMusic;
        musicSource.loop = true;
        musicSource.Play();
    }


    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        musicSource.volume = MusicVolume;

        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
    }


    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);

        sfxSource.volume = SfxVolume;

        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }


    private void ApplyVolumes()
    {
        musicSource.volume = MusicVolume;
        sfxSource.volume = SfxVolume;
    }


    public void PlayClickSound()
    {
        if (clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
    }


    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            PlayerPrefs.Save();
        }
    }


    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
