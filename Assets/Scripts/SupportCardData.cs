using System.Collections.Generic;
using UnityEngine;

// Jedna podpůrná karta jako ScriptableObject.
// Vytváří se v Unity: pravé tlačítko -> Create -> Command & Supply -> Support Card.
// Tento soubor drží jen DATA karty (obrázek, popis, efekty), žádnou logiku
// cooldownu ani výběru. Ta přijde v dalších krocích.
[CreateAssetMenu(
    fileName = "NewSupportCard",
    menuName = "Command & Supply/Support Card")]
public class SupportCardData : ScriptableObject
{
    [Header("Základní informace")]
    [SerializeField] private string cardName;
    [SerializeField] private Sprite cardImage;
    [SerializeField, TextArea(3, 8)] private string lore;
    // Popis pozitiv, který uvidí hráč (stejně jako u terénů).
    [SerializeField, TextArea(2, 5)] private string description;

    [Header("Obnova")]
    // Za kolik herních dní se karta po použití obnoví.
    [SerializeField, Min(1)] private int cooldownDays = 10;

    [Header("Obecné efekty")]
    // Platí VŽDY, na jakémkoli terénu a při útoku i obraně.
    [SerializeField] private TerrainEffects generalEffects =
        new TerrainEffects();

    [Header("Efekty na konkrétních terénech")]
    // Terény, na kterých karta dává bonus navíc.
    // Z těchto terénů se zároveň berou symboly zobrazené na kartě.
    // Prázdný seznam = karta má jen obecné efekty.
    [SerializeField] private List<TerrainData> bonusTerrains =
        new List<TerrainData>();

    // Efekty, které se přidají jen na terénech ze seznamu výše.
    [SerializeField] private TerrainEffects terrainEffects =
        new TerrainEffects();

    // Veřejný přístup (jen čtení) pro UI a další systémy.
    public string CardName => cardName;
    public Sprite CardImage => cardImage;
    public string Lore => lore;
    public string EffectDescription => description;
    public int CooldownDays => cooldownDays;
    public IReadOnlyList<TerrainData> BonusTerrains => bonusTerrains;
    public string Id => name;


    // Říká, jestli karta dává terénní bonus na tomto terénu.
    // Použije se i v UI (např. zvýraznění bonusu při výběru karty).
    public bool HasTerrainBonus(TerrainData terrain)
    {
        return terrain != null && bonusTerrains.Contains(terrain);
    }


    // Vrátí efekty, které se z této karty uplatní v bitvě na daném terénu:
    // obecné efekty vždy + terénní efekty jen když terén sedí.
    public List<TerrainEffect> GetActiveEffects(TerrainData battleTerrain)
    {
        List<TerrainEffect> active = new List<TerrainEffect>();

        AddEffects(active, generalEffects);

        if (HasTerrainBonus(battleTerrain))
            AddEffects(active, terrainEffects);

        return active;
    }


    // Pomocná metoda: přidá efekty ze skupiny do seznamu
    // (přeskočí prázdné záznamy).
    private void AddEffects(
        List<TerrainEffect> target,
        TerrainEffects source)
    {
        if (source == null || source.effects == null)
            return;

        foreach (TerrainEffect effect in source.effects)
        {
            if (effect != null)
                target.Add(effect);
        }
    }
}