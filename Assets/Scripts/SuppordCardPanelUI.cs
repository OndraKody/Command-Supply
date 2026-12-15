using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panel s přehledem podpůrných karet (mřížka vlevo, detail vpravo).
// Tento skript patří na objekt, který je VŽDY aktivní (SupportCardUI).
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

    // Právě vytvořené dlaždice a vybraná karta.
    private readonly List<SupportCardTileUI> tiles =
        new List<SupportCardTileUI>();

    private SupportCardData selectedCard;


    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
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


    // Otevření přehledu (volá tlačítko v horní liště).
    public void OpenOverview()
    {
        if (supportCardManager == null)
        {
            Debug.LogWarning(
                "SupportCardPanelUI nemá přiřazený SupportCardManager."
            );

            return;
        }

        selectedCard = null;

        panelRoot.SetActive(true);

        RebuildTiles();
        RefreshDetails();
    }


    public void ClosePanel()
    {
        panelRoot.SetActive(false);
        selectedCard = null;
    }


    // Tlačítko v liště: otevře, nebo zavře.
    public void ToggleOverview()
    {
        if (panelRoot.activeSelf)
            ClosePanel();
        else
            OpenOverview();
    }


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
}