using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BattleResultUI : MonoBehaviour
{
    [Header("Výsledkový panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Ostatní systémy")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private GameTimeManager gameTimeManager;
    
    [Header("Texty")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text survivedText;
    [SerializeField] private TMP_Text deadText;
    [SerializeField] private TMP_Text woundedText;
    [SerializeField] private TMP_Text desertedText;
    [SerializeField] private TMP_Text experiencedGainedText;
    [SerializeField] private TMP_Text totalSoldiersText;

    [Header("Barvy výsledků")]
    [SerializeField] private Color defeatColor = Color.red;
    [SerializeField] private Color pyrrhicColor = Color.yellow;
    [SerializeField] private Color victoryColor = Color.green;
    [SerializeField] private Color crushingColor = Color.green;

    // Fronta dokončených bitev.
    private Queue<BattleData> pendingResults =
        new Queue<BattleData>();

    private bool isShowingResult = false;

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (battleManager != null)
            battleManager.BattleCompleted += OnBattleCompleted;
    }

    private void OnDisable()
    {
        if (battleManager != null)
            battleManager.BattleCompleted -= OnBattleCompleted;
    }

    // Přijetí výsledku dokončené bitvy.
    private void OnBattleCompleted(BattleData battle)
    {
        if (battle == null || !battle.HasResult)
            return;

        pendingResults.Enqueue(battle);

        if (!isShowingResult)
            ShowNextResult();
    }

    // Zobrazení dalšího výsledku.
    private void ShowNextResult()
    {
        if (pendingResults.Count == 0)
        {
            isShowingResult = false;
            panelRoot.SetActive(false);
            gameTimeManager.ResumeAutomatically();
            return;
        }

        BattleData battle = pendingResults.Dequeue();

        isShowingResult = true;
        
        gameTimeManager.PauseAutomatically();

        // Nastavení nadpisu a barvy.
        switch (battle.Result)
        {
            case BattleResultType.Defeat:
                resultText.text = "PROHRA";
                resultText.color = defeatColor;
                break;

            case BattleResultType.PyrrhicVictory:
                resultText.text = "PYRRHOVO VÍTĚZSTVÍ";
                resultText.color = pyrrhicColor;
                break;

            case BattleResultType.Victory:
                resultText.text = "VÍTĚZSTVÍ";
                resultText.color = victoryColor;
                break;

            case BattleResultType.CrushingVictory:
                resultText.text = "DRTIVÉ VÍTĚZSTVÍ";
                resultText.color = crushingColor;
                break;
        }

        // Součet obyčejných a zkušených vojáků.
        int survived =
            battle.OrdinarySurvivors +
            battle.ExperiencedSurvivors;

        int dead =
            battle.OrdinaryDead +
            battle.ExperiencedDead;

        int wounded =
            battle.OrdinaryWounded +
            battle.ExperiencedWounded;

        int deserted =
            battle.OrdinaryDeserters +
            battle.ExperiencedDeserters;

        // Zobrazení statistik.
        survivedText.text = survived.ToString("N0");
        deadText.text = dead.ToString("N0");
        woundedText.text = wounded.ToString("N0");
        desertedText.text = deserted.ToString("N0");

        totalSoldiersText.text =
            battle.SoldiersSent.ToString("N0");
        experiencedGainedText.text =
            $"+{battle.ExperiencedGained:N0}";


        panelRoot.SetActive(true);
        
    }

    // Zavření výsledku tlačítkem.
    public void ClosePanel()
    {
        ShowNextResult();
    }
}