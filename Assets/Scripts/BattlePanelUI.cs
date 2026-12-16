
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattlePanelUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Texty")]
    [SerializeField] private TMP_Text battleTypeText;
    [SerializeField] private TMP_Text daysRemainingText;

    [SerializeField] private TMP_Text militarySuppliesText;
    [SerializeField] private TMP_Text humanitarianSuppliesText;

    [SerializeField] private TMP_Text ordinarySoldiersText;
    [SerializeField] private TMP_Text experiencedSoldiersText;

    [Header("Slidery zásob")]
    [SerializeField] private Slider militarySuppliesSlider;
    [SerializeField] private Slider humanitarianSuppliesSlider;

    [Header("Slidery vojáků")]
    [SerializeField] private Slider ordinarySoldiersSlider;
    [SerializeField] private Slider experiencedSoldiersSlider;

    [Header("Ostatní systémy")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private GameTimeManager gameTimeManager;
    [SerializeField] private SupplyManager supplyManager;
    [SerializeField] private ArmyManager armyManager;
    [Header("Terén")]
    [SerializeField] private TerrainTooltipUI terrainTooltipUI;
    [Header("Podpůrná karta")]
    [SerializeField] private SupportCardPanelUI supportCardPanelUI;
    [SerializeField] private Button cardSlotButton;      // celé políčko (+ / karta)
    [SerializeField] private GameObject cardSlotPlus;    // "+" v prázdném slotu
    [SerializeField] private Image cardSlotImage;        // obrázek vybrané karty
    [SerializeField] private Button removeCardButton;    // křížek pro zrušení karty

    // Karta vybraná pro tuto bitvu (null = bez karty).
    private SupportCardData selectedCard;
    // Právě otevřená bitva.
    private BattleData activeBattle;


    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        SetupSlider(militarySuppliesSlider);
        SetupSlider(humanitarianSuppliesSlider);
        SetupSlider(ordinarySoldiersSlider);
        SetupSlider(experiencedSoldiersSlider);

        if (militarySuppliesSlider != null)
            militarySuppliesSlider.onValueChanged.AddListener(
                UpdateMilitarySuppliesText);

        if (humanitarianSuppliesSlider != null)
            humanitarianSuppliesSlider.onValueChanged.AddListener(
                UpdateHumanitarianSuppliesText);

        if (ordinarySoldiersSlider != null)
            ordinarySoldiersSlider.onValueChanged.AddListener(
                UpdateOrdinarySoldiersText);

        if (experiencedSoldiersSlider != null)
            experiencedSoldiersSlider.onValueChanged.AddListener(
                UpdateExperiencedSoldiersText);
        if (cardSlotButton != null)
            cardSlotButton.onClick.AddListener(OnCardSlotClicked);

        if (removeCardButton != null)
            removeCardButton.onClick.AddListener(OnRemoveCardClicked);
    }


    private void SetupSlider(Slider slider)
    {
        if (slider == null)
            return;

        slider.minValue = 0;
        slider.wholeNumbers = true;
    }


    private void OnEnable()
    {
        if (gameTimeManager != null)
            gameTimeManager.OnDayPassed += OnNewDay;

        if (supplyManager != null)
        {
            supplyManager.MilitarySuppliesChanged += OnSupplyChanged;
            supplyManager.HumanitarianSuppliesChanged += OnSupplyChanged;
        }

        if (armyManager != null)
            armyManager.ArmyChanged += OnArmyChanged;

        if (battleManager != null)
            battleManager.BattleCompleted += OnBattleCompleted;
    }


    private void OnDisable()
    {
        if (gameTimeManager != null)
            gameTimeManager.OnDayPassed -= OnNewDay;

        if (supplyManager != null)
        {
            supplyManager.MilitarySuppliesChanged -= OnSupplyChanged;
            supplyManager.HumanitarianSuppliesChanged -= OnSupplyChanged;
        }

        if (armyManager != null)
            armyManager.ArmyChanged -= OnArmyChanged;

        if (battleManager != null)
            battleManager.BattleCompleted -= OnBattleCompleted;
    }


    // Otevření konkrétní bitvy.
    public void OpenPanel(BattleData battle)
    {
        if (battle == null || battle.IsFinished)
            return;

        if (supplyManager == null ||
            armyManager == null ||
            gameTimeManager == null ||
            battleManager == null)
        {
            Debug.LogWarning(
                "BattlePanelUI nemá přiřazené všechny systémy."
            );

            return;
        }

        activeBattle = battle;

        panelRoot.SetActive(true);
        if (terrainTooltipUI != null)
        {
            terrainTooltipUI.SetTerrain(battle.Terrain);
            // Nová bitva začíná bez karty.
            selectedCard = null;
            RefreshCardSlot();
        }
        // Nastavení nadpisu.
        if (battleTypeText != null)
        {
            battleTypeText.text =
                battle.Type == BattleType.Attack ? "ÚTOK" : "OBRANA";
        }

        // Při otevření začínáme s nulovým výběrem.
        SetSliderValue(militarySuppliesSlider, 0);
        SetSliderValue(humanitarianSuppliesSlider, 0);
        SetSliderValue(ordinarySoldiersSlider, 0);
        SetSliderValue(experiencedSoldiersSlider, 0);

        RefreshResourceLimits(false);
        UpdateAllAmountTexts();
        UpdateDaysRemaining();
    }


    // Zavření panelu bez ukončení bitvy.
    public void ClosePanel()
    {
        // Pokud je zrovna otevřený výběr karty, zavřeme i ten.
        if (supportCardPanelUI != null)
            supportCardPanelUI.CloseIfSelecting();

        selectedCard = null;
        if (terrainTooltipUI != null)
            terrainTooltipUI.HideTooltip();
        
        if (panelRoot != null)
            panelRoot.SetActive(false);

        activeBattle = null;
    }


    // Potvrzení prostředků a vyhodnocení bitvy.
    public void ConfirmBattle()
    {
        if (activeBattle == null)
        {
            Debug.LogWarning("Není vybraná žádná aktivní bitva.");
            return;
        }

        int militarySupplies =
            Mathf.RoundToInt(militarySuppliesSlider.value);

        int humanitarianSupplies =
            Mathf.RoundToInt(humanitarianSuppliesSlider.value);

        int ordinarySoldiers =
            Mathf.RoundToInt(ordinarySoldiersSlider.value);

        int experiencedSoldiers =
            Mathf.RoundToInt(experiencedSoldiersSlider.value);

        bool success = battleManager.ConfirmBattle(
            activeBattle,
            militarySupplies,
            humanitarianSupplies,
            ordinarySoldiers,
            experiencedSoldiers,
            selectedCard
        );

        if (success)
            ClosePanel();
    }


    // Nastavení hodnoty slideru bez vyvolání události.
    private void SetSliderValue(Slider slider, int value)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(value);
    }


    // Aktualizace maximálních hodnot podle dostupných prostředků.
    private void RefreshResourceLimits(bool preserveSelection = true)
    {
        if (supplyManager == null || armyManager == null)
            return;

        UpdateSliderLimit(
            militarySuppliesSlider,
            supplyManager.CurrentMilitarySupplies,
            preserveSelection
        );

        UpdateSliderLimit(
            humanitarianSuppliesSlider,
            supplyManager.CurrentHumanitarianSupplies,
            preserveSelection
        );

        UpdateSliderLimit(
            ordinarySoldiersSlider,
            armyManager.OrdinarySoldiers,
            preserveSelection
        );

        UpdateSliderLimit(
            experiencedSoldiersSlider,
            armyManager.ExperiencedSoldiers,
            preserveSelection
        );
    }


    private void UpdateSliderLimit(
        Slider slider,
        int maximum,
        bool preserveSelection)
    {
        if (slider == null)
            return;

        float oldValue = preserveSelection ? slider.value : 0;

        slider.maxValue = Mathf.Max(0, maximum);

        slider.SetValueWithoutNotify(
            Mathf.Clamp(oldValue, 0, slider.maxValue)
        );
    }


    // Aktualizace textů jednotlivých sliderů.
    private void UpdateMilitarySuppliesText(float value)
    {
        if (militarySuppliesText != null && supplyManager != null)
        {
            militarySuppliesText.text =
                $"{Mathf.RoundToInt(value):N0} / " +
                $"{supplyManager.CurrentMilitarySupplies:N0}";
        }
    }


    private void UpdateHumanitarianSuppliesText(float value)
    {
        if (humanitarianSuppliesText != null && supplyManager != null)
        {
            humanitarianSuppliesText.text =
                $"{Mathf.RoundToInt(value):N0} / " +
                $"{supplyManager.CurrentHumanitarianSupplies:N0}";
        }
    }


    private void UpdateOrdinarySoldiersText(float value)
    {
        if (ordinarySoldiersText != null && armyManager != null)
        {
            ordinarySoldiersText.text =
                $"{Mathf.RoundToInt(value):N0} / " +
                $"{armyManager.OrdinarySoldiers:N0}";
        }
    }


    private void UpdateExperiencedSoldiersText(float value)
    {
        if (experiencedSoldiersText != null && armyManager != null)
        {
            experiencedSoldiersText.text =
                $"{Mathf.RoundToInt(value):N0} / " +
                $"{armyManager.ExperiencedSoldiers:N0}";
        }
    }


    // Aktualizace všech textů.
    private void UpdateAllAmountTexts()
    {
        if (militarySuppliesSlider != null)
            UpdateMilitarySuppliesText(militarySuppliesSlider.value);

        if (humanitarianSuppliesSlider != null)
            UpdateHumanitarianSuppliesText(humanitarianSuppliesSlider.value);

        if (ordinarySoldiersSlider != null)
            UpdateOrdinarySoldiersText(ordinarySoldiersSlider.value);

        if (experiencedSoldiersSlider != null)
            UpdateExperiencedSoldiersText(experiencedSoldiersSlider.value);
    }


    // Aktualizace času bitvy.
    private void UpdateDaysRemaining()
    {
        if (activeBattle == null ||
            gameTimeManager == null ||
            daysRemainingText == null)
            return;

        int daysRemaining = Mathf.Max(
            0,
            (activeBattle.Deadline.Date -
             gameTimeManager.CurrentDate.Date).Days
        );

        daysRemainingText.text = $"Zbývá {daysRemaining} dní";
    }


    // Reakce na nový herní den.
    private void OnNewDay(System.DateTime newDate)
    {
        if (activeBattle == null)
            return;

        RefreshResourceLimits();
        UpdateAllAmountTexts();
        UpdateDaysRemaining();
    }


    // Reakce na změnu zásob.
    private void OnSupplyChanged(int amount)
    {
        if (activeBattle == null)
            return;

        RefreshResourceLimits();
        UpdateAllAmountTexts();
    }


    // Reakce na změnu armády.
    private void OnArmyChanged()
    {
        if (activeBattle == null)
            return;

        RefreshResourceLimits();
        UpdateAllAmountTexts();
    }


    // Zavření panelu při automatickém ukončení bitvy.
    private void OnBattleCompleted(BattleData battle)
    {
        if (activeBattle == battle)
            ClosePanel();
    }


    private void OnDestroy()
    {
        if (militarySuppliesSlider != null)
            militarySuppliesSlider.onValueChanged.RemoveListener(
                UpdateMilitarySuppliesText);

        if (humanitarianSuppliesSlider != null)
            humanitarianSuppliesSlider.onValueChanged.RemoveListener(
                UpdateHumanitarianSuppliesText);

        if (ordinarySoldiersSlider != null)
            ordinarySoldiersSlider.onValueChanged.RemoveListener(
                UpdateOrdinarySoldiersText);

        if (experiencedSoldiersSlider != null)
            experiencedSoldiersSlider.onValueChanged.RemoveListener(
                UpdateExperiencedSoldiersText);
        if (cardSlotButton != null)
            cardSlotButton.onClick.RemoveListener(OnCardSlotClicked);

        if (removeCardButton != null)
            removeCardButton.onClick.RemoveListener(OnRemoveCardClicked);
    }
    // Klik na slot: otevře panel výběru karty.
    private void OnCardSlotClicked()
    {
        if (activeBattle == null || supportCardPanelUI == null)
            return;

        supportCardPanelUI.OpenForSelection(
            activeBattle.Terrain,
            selectedCard,
            OnCardChosen
        );
    }


    // Panel výběru vrátil kartu.
    private void OnCardChosen(SupportCardData card)
    {
        selectedCard = card;
        RefreshCardSlot();
    }


    // Zrušení karty: bitva bude bez podpory.
    private void OnRemoveCardClicked()
    {
        selectedCard = null;
        RefreshCardSlot();
    }


    // Slot ukazuje "+" (bez karty), nebo obrázek vybrané karty.
    private void RefreshCardSlot()
    {
        bool hasCard = selectedCard != null;

        if (cardSlotPlus != null)
            cardSlotPlus.SetActive(!hasCard);

        if (cardSlotImage != null)
        {
            cardSlotImage.gameObject.SetActive(hasCard);

            if (hasCard)
                cardSlotImage.sprite = selectedCard.CardImage;
        }

        if (removeCardButton != null)
            removeCardButton.gameObject.SetActive(hasCard);
    }
}
