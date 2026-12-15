using System;
using UnityEngine;

public enum EffectValueType
{
    Percentage,
    FixedValue
}

public enum EffectCategory
{
    Bonus,
    Penalty
}

public enum TerrainEffectType
{
    None,
    ScoreModifier,
    RewardModifier,
    ResourceModifier,
    CustomModifier,
    SecondaryResourceModifier,
    CharacterModifier,
    StatusModifier,

    // Nové (vždy až na konec!)
    WoundedModifier,
    DesertionModifier
}

[Serializable]
public class TerrainEffect
{
    public string effectName;

    public TerrainEffectType effectType;

    public EffectCategory category;

    public EffectValueType valueType;

    public float value;
}