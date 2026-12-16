using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panel s podpůrnými kartami (mřížka vlevo, detail vpravo).
// Funguje ve dvou režimech:
//  - PŘEHLED: hráč si karty jen prohlíží.
//  - VÝBĚR: panel se otevřel z bitvy, v detailu se ukáže tlačítko "Vybrat"
//    a po jeho stisku se karta vrátí do panelu bitvy.
// Skript patří na objekt, který je VŽDY aktivní (SupportCard).
// Zapíná a vypíná se jen panelRoot.
public class SupportCardPanelUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Ostatní systémy")]
    [SerializeField] private SupportCardManager supportCardManager;

    [Header("Mřížka karet")]
    // Content ve ScrollView, do kterého se vkládají dlaždice.
    [SerializeField] private Transform tilesParent;
    [SerializeField] private SupportCardTileUI tilePrefab;

    [Header("Detail karty")]
    [SerializeField] private GameObject detailsContent;
    [SerializeField] private GameObject emptyText;
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private Transform detailSymbolsParent;
    [SerializeField] private Image detailSymbolPrefab;
    // Příběhový popis (co karta je).
    [SerializeField] private TMP_Text loreText;
    // Popis pozitivních efektů.
    [SerializeField] private TMP_Text effectText;
    [SerializeField] private TMP_Text cooldownInfoText;

    [Header("Výběr karty do bitvy")]
    // Tlačítko "Vybrat" (zobrazuje se jen v režimu výběru).
    [SerializeField] private Button selectButton;
    // Nepovinné: informace, jestli se v bitvě uplatní terénní bonus karty.
    [SerializeField] private TMP_Text terrainBonusInfoText;

    // Dlaždice a vybraná karta.
    private readonly List<SupportCardTileUI> tiles =
        new List<SupportCardTileUI>();

    private SupportCardData selectedCard;

    // Stav režimu výběru.
    private bool isSelectionMode;
    private TerrainData battleTerrain;
    private Action<SupportCardData> onCardSelected;


    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (selectButton != null)
            selectButton.onClick.AddListener(OnSelectClicked);
    }


    private void OnDestroy()
    {
        if (selectButton != null)
            selectButton.onClick.RemoveListener(OnSelectClicked);
    }


    private void OnEnable()
    {
        if (supportCardManager != null)
            supportCardManager.CardsChanged += OnCardsChanged;
    }


    private void OnDisable()
    {
        if (supportCardManager != null)
            supportCardManager.CardsChanged -= OnCardsChanged;
    }


    // ---------- Otevírání a zavírání ----------

    // Režim PŘEHLED (volá tlačítko v horní liště).
    public void OpenOverview()
    {
        isSelectionMode = false;
        battleTerrain = null;
        onCardSelected = null;

        Open(null);
    }


    // Režim VÝBĚR (volá panel bitvy).
    //  terrain      - terén bitvy (pro informaci o terénním bonusu),
    //  currentCard  - karta, která je teď v bitvě vybraná (může být null),
    //  callback     - zavolá se s vybranou kartou po stisku "Vybrat".
    public void OpenForSelection(
        TerrainData terrain,
        SupportCardData currentCard,
        Action<SupportCardData> callback)
    {
        isSelectionMode = true;
        battleTerrain = terrain;
        onCardSelected = callback;

        Open(currentCard);
    }


    // Společná část otevření obou režimů.
    private void Open(SupportCardData preselected)
    {
        if (supportCardManager == null)
        {
            Debug.LogWarning(
                "SupportCardPanelUI nemá přiřazený SupportCardManager."
            );

            return;
        }

        selectedCard = preselected;

        panelRoot.SetActive(true);

        RebuildTiles();
        RefreshDetails();
    }


    public void ClosePanel()
    {
        panelRoot.SetActive(false);

        selectedCard = null;
        isSelectionMode = false;
        battleTerrain = null;
        onCardSelected = null;
    }


    // Zavře panel jen pokud je v režimu výběru. Volá ho panel bitvy,
    // když se zavře (bitva skončila, nebo ji hráč zavřel křížkem).
    public void CloseIfSelecting()
    {
        if (isSelectionMode)
            ClosePanel();
    }


    // Tlačítko v liště: otevře nebo zavře přehled.
    // Během výběru karty do bitvy ho ignoruje.
    public void ToggleOverview()
    {
        if (panelRoot.activeSelf)
        {
            if (!isSelectionMode)
                ClosePanel();
        }
        else
        {
            OpenOverview();
        }
    }


    // ---------- Mřížka karet ----------

    // Karty nebo cooldowny se změnily (např. uběhl den).
    private void OnCardsChanged()
    {
        if (!panelRoot.activeSelf)
            return;

        RebuildTiles();
        RefreshDetails();
    }


    // Smaže staré dlaždice a vytvoří je znovu podle vlastněných karet.
    private void RebuildTiles()
    {
        foreach (SupportCardTileUI tile in tiles)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }

        tiles.Clear();

        foreach (SupportCardData card in supportCardManager.OwnedCards)
        {
            SupportCardTileUI tile = Instantiate(tilePrefab, tilesParent);

            tile.Setup(
                card,
                supportCardManager.GetCooldownDaysRemaining(card),
                OnTileClicked
            );

            tile.SetSelected(card == selectedCard);

            tiles.Add(tile);
        }
    }


    // Hráč klikl na dlaždici.
    private void OnTileClicked(SupportCardData card)
    {
        selectedCard = card;

        foreach (SupportCardTileUI tile in tiles)
            tile.SetSelected(tile.Card == selectedCard);

        RefreshDetails();
    }


    // ---------- Detail karty ----------

    // Aktualizace pravého sloupce podle vybrané karty.
    private void RefreshDetails()
    {
        bool hasSelection = selectedCard != null;

        detailsContent.SetActive(hasSelection);

        if (emptyText != null)
            emptyText.SetActive(!hasSelection);

        if (!hasSelection)
            return;

        cardNameText.text = selectedCard.CardName;
        loreText.text = selectedCard.Lore;
        effectText.text = selectedCard.EffectDescription;

        int daysRemaining =
            supportCardManager.GetCooldownDaysRemaining(selectedCard);

        cooldownInfoText.text = daysRemaining > 0
            ? $"Obnovuje se, zbývá {daysRemaining} dní"
            : $"Doba obnovení: {selectedCard.CooldownDays} dní";

        BuildDetailSymbols();
        RefreshTerrainInfo();
        RefreshSelectButton(daysRemaining);
    }


    // Tlačítko "Vybrat": jen v režimu výběru a jen pro kartu,
    // která není na cooldownu.
    private void RefreshSelectButton(int daysRemaining)
    {
        if (selectButton == null)
            return;

        bool canSelect = isSelectionMode && daysRemaining <= 0;

        selectButton.gameObject.SetActive(canSelect);
    }


    // Informace o terénním bonusu v této bitvě (jen v režimu výběru
    // a jen u karet, které mají nějaký terénní bonus).
    private void RefreshTerrainInfo()
    {
        if (terrainBonusInfoText == null)
            return;

        bool show =
            isSelectionMode &&
            selectedCard.BonusTerrains.Count > 0;

        terrainBonusInfoText.gameObject.SetActive(show);

        if (!show)
            return;

        terrainBonusInfoText.text =
            selectedCard.HasTerrainBonus(battleTerrain)
            ? "Na tomto terénu platí i terénní bonus karty."
            : "Na tomto terénu platí jen obecné bonusy karty.";
    }


    // Symboly terénů v pravém sloupci.
    private void BuildDetailSymbols()
    {
        foreach (Transform child in detailSymbolsParent)
            Destroy(child.gameObject);

        foreach (TerrainData terrain in selectedCard.BonusTerrains)
        {
            if (terrain == null || terrain.terrainIcon == null)
                continue;

            Image icon = Instantiate(detailSymbolPrefab, detailSymbolsParent);
            icon.sprite = terrain.terrainIcon;
        }
    }


    // ---------- Výběr ----------

    // Hráč stiskl "Vybrat": vrátíme kartu panelu bitvy a zavřeme panel.
    private void OnSelectClicked()
    {
        if (!isSelectionMode || selectedCard == null)
            return;

        // Pojistka: karta na cooldownu se vybrat nedá.
        if (!supportCardManager.IsAvailable(selectedCard))
            return;

        // Callback si uložíme dopředu, protože ClosePanel ho smaže.
        Action<SupportCardData> callback = onCardSelected;
        SupportCardData chosen = selectedCard;

        ClosePanel();

        callback?.Invoke(chosen);
    }
}