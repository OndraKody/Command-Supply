
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManeger : MonoBehaviour
{
    [Header("Panely")]
    [SerializeField] private GameObject levelSelectionPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Texty vybraného levelu")]
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text levelYearText;
    [SerializeField] private TMP_Text levelBriefingText;

    [Header("Informace o levelech")]
    [SerializeField] private LevelInfo[] levels;

    // Index právě vybraného levelu.
    private int selectedLevelIndex = -1;

    // Vybraný level zůstane dostupný i po změně scény.
    public static int CurrentLevelIndex { get; private set; } = -1;


    private void Start()
    {
        // Po spuštění hry skryjeme všechny vedlejší panely.
        levelSelectionPanel.SetActive(false);
        settingsPanel.SetActive(false);

        selectedLevelIndex = -1;
        ClearLevelInfo();
    }


    // Otevře výběr levelů.
    public void OpenLevelSelection()
    {
        levelSelectionPanel.SetActive(true);

        selectedLevelIndex = -1;
        ClearLevelInfo();
    }


    // Vrátí hráče do hlavního menu.
    public void ReturnToMainMenu()
    {
        levelSelectionPanel.SetActive(false);

        selectedLevelIndex = -1;
        ClearLevelInfo();
    }


    // Otevře panel nastavení.
    public void OpenSettingsPanel()
    {
        settingsPanel.SetActive(true);
    }


    // Zavře panel nastavení.
    public void CloseSettingsPanel()
    {
        settingsPanel.SetActive(false);
    }


    // Zobrazí informace o vybraném levelu.
    public void SelectLevel(int index)
    {
        if (levels == null || index < 0 || index >= levels.Length)
        {
            Debug.LogWarning("Neplatný index levelu.");
            return;
        }

        selectedLevelIndex = index;

        LevelInfo selectedLevel = levels[index];

        levelNameText.text = selectedLevel.levelName;
        levelYearText.text = selectedLevel.year;
        levelBriefingText.text = selectedLevel.briefing;
    }


    // Spustí vybraný level.
    public void StartSelectedLevel()
    {
        if (selectedLevelIndex < 0)
        {
            Debug.LogWarning("Nejdřív vyber level.");
            return;
        }

        // Zapamatujeme si, který level hráč vybral.
        CurrentLevelIndex = selectedLevelIndex;

        // Načteme společnou herní scénu.
        SceneManager.LoadScene("GameScene");
    }


    // Vymaže informace v pravém panelu.
    private void ClearLevelInfo()
    {
        levelNameText.text = "Vyber level";
        levelYearText.text = "";
        levelBriefingText.text =
            "Klikni na číslo levelu na mapě.";
    }


    // Datová struktura jednoho levelu.
    [System.Serializable]
    public class LevelInfo
    {
        public string levelName;
        public string year;

        [TextArea(3, 8)]
        public string briefing;
    }
}
