using UnityEngine;

public enum TerrainType
{
    Plains,
    Forest,
    Mountains,
    Urban,
    Swamp,
    Desert
}

[CreateAssetMenu(
    fileName = "NewTerrain",
    menuName = "Command & Supply/Terrain")]
public class TerrainData : ScriptableObject
{
    [Header("Základní informace")]
    public TerrainType terrainType;
    public string terrainName;
    public Sprite terrainIcon;

    [TextArea(2, 5)]
    public string description;

    [Header("Informace pro hráče")]
    [TextArea(2, 5)]
    public string bonuses;

    [TextArea(2, 5)]
    public string penalties;

    [Header("Obecné efekty")]
    public TerrainEffects generalEffects =
        new TerrainEffects();

    [Header("Efekty při útoku")]
    public TerrainEffects attackEffects =
        new TerrainEffects();

    [Header("Efekty při obraně")]
    public TerrainEffects defenseEffects =
        new TerrainEffects();
    private void OnValidate()
    {
        ValidateEffects(generalEffects);
        ValidateEffects(attackEffects);
        ValidateEffects(defenseEffects);
    }

    private void ValidateEffects(TerrainEffects group)
    {
        if (group == null || group.effects == null)
            return;

        foreach (TerrainEffect effect in group.effects)
        {
            if (effect == null)
                continue;

            if (effect.effectType == TerrainEffectType.None)
            {
                Debug.LogWarning(
                    $"{terrainName}: Efekt '{effect.effectName}' " +
                    "nemá přiřazený identifikátor.",
                    this
                );
            }
        }
    }
}