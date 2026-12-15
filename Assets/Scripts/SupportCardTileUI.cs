using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Jedna dlaždice karty v mřížce. Vzhled a kliknutí, žádná herní logika.
public class SupportCardTileUI : MonoBehaviour
{
    [Header("Odkazy v prefabu")]
    [SerializeField] private Button button;
    [SerializeField] private Image cardImage;
    [SerializeField] private TMP_Text cardNameText;

    [Header("Symboly terénů")]
    [SerializeField] private Transform symbolsRow;
    // Prefab jednoho symbolu terénu (TerrainSymbolIcon), musí mít Image.
    [SerializeField] private Image symbolPrefab;

    [Header("Stavy")]
    [SerializeField] private GameObject selectionHighlight;
    [SerializeField] private GameObject cooldownOverlay;
    [SerializeField] private TMP_Text cooldownText;

    // Karta, kterou tato dlaždice zobrazuje.
    public SupportCardData Card { get; private set; }

    // Co se stane po kliknutí (nastavuje panel).
    private Action<SupportCardData> onClicked;


    // Naplní dlaždici daty karty.
    public void Setup(
        SupportCardData card,
        int cooldownDaysRemaining,
        Action<SupportCardData> clickCallback)
    {
        Card = card;
        onClicked = clickCallback;

        cardImage.sprite = card.CardImage;
        cardNameText.text = card.CardName;

        BuildSymbols(card);
        SetCooldown(cooldownDaysRemaining);
        SetSelected(false);

        // Vyčistíme staré listenery, ať se kliknutí nezdvojí.
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }


    // Symboly terénů, na kterých má karta bonus.
    private void BuildSymbols(SupportCardData card)
    {
        // Smazání případných starých symbolů.
        foreach (Transform child in symbolsRow)
            Destroy(child.gameObject);

        foreach (TerrainData terrain in card.BonusTerrains)
        {
            if (terrain == null || terrain.terrainIcon == null)
                continue;

            Image icon = Instantiate(symbolPrefab, symbolsRow);
            icon.sprite = terrain.terrainIcon;
        }
    }


    // Zobrazí nebo skryje ztmavení s počtem dní do obnovy.
    public void SetCooldown(int daysRemaining)
    {
        bool onCooldown = daysRemaining > 0;

        cooldownOverlay.SetActive(onCooldown);

        if (onCooldown)
            cooldownText.text = $"{daysRemaining} d";
    }


    // Zvýraznění vybrané dlaždice.
    public void SetSelected(bool selected)
    {
        selectionHighlight.SetActive(selected);
    }


    private void OnButtonClicked()
    {
        onClicked?.Invoke(Card);
    }
}