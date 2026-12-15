using System.Collections.Generic;

public static class TerrainEffectManager
{
    public static List<TerrainEffect> GetActiveEffects(
        BattleData battle)
    {
        List<TerrainEffect> activeEffects =
            new List<TerrainEffect>();

        if (battle == null || battle.Terrain == null)
            return activeEffects;

        TerrainData terrain = battle.Terrain;

        // Obecné efekty.
        AddEffects(activeEffects, terrain.generalEffects);

        // Efekty podle typu bitvy.
        if (battle.Type == BattleType.Attack)
        {
            AddEffects(activeEffects, terrain.attackEffects);
        }
        else if (battle.Type == BattleType.Defense)
        {
            AddEffects(activeEffects, terrain.defenseEffects);
        }

        return activeEffects;
    }

    private static void AddEffects(
        List<TerrainEffect> target,
        TerrainEffects source)
    {
        if (source == null || source.effects == null)
            return;

        foreach (TerrainEffect effect in source.effects)
        {
            if (effect != null)
            {
                target.Add(effect);
            }
        }
    }
    public static float GetEffectValue(
        List<TerrainEffect> effects,
        TerrainEffectType effectType,
        EffectValueType valueType)
    {
        float totalValue = 0f;

        if (effects == null ||
            effectType == TerrainEffectType.None)
        {
            return totalValue;
        }

        foreach (TerrainEffect effect in effects)
        {
            if (effect == null)
                continue;

            if (effect.effectType == effectType &&
                effect.valueType == valueType)
            {
                totalValue += effect.value;
            }
        }

        return totalValue;
    }
    public static float ApplyFixedValue(
        float baseValue,
        float modifier)
    {
        return baseValue + modifier;
    }
    public static float ApplyPercentage(
        float baseValue,
        float percentage)
    {
        return baseValue * (1f + percentage / 100f);
    }
    public static float GetModifiedValue(
        float baseValue,
        List<TerrainEffect> effects,
        TerrainEffectType effectType)
    {
        float percentage = GetEffectValue(
            effects,
            effectType,
            EffectValueType.Percentage
        );

        float fixedValue = GetEffectValue(
            effects,
            effectType,
            EffectValueType.FixedValue
        );

        float result = ApplyPercentage(
            baseValue,
            percentage
        );

        result = ApplyFixedValue(
            result,
            fixedValue
        );

        return result;
    }
}