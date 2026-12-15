
using System;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public enum RegionOwner
    {
        Player,
        Enemy
    }

    [Header("Hráčova území")]
    [SerializeField] private List<SpriteRenderer> playerRegions;

    [Header("Nepřátelská území")]
    [SerializeField] private List<SpriteRenderer> enemyRegions;

    [Header("Barvy regionů")]
    [SerializeField] private Color playerColor =
        new Color32(141, 170, 80, 255);

    [SerializeField] private Color enemyColor =
        new Color32(184, 92, 85, 255);


    // Událost při změně počtu hráčových regionů.
    public event Action<int> PlayerRegionCountChanged;

    // Aktuální počet hráčových regionů.
    public int PlayerRegionCount =>
        playerRegions != null ? playerRegions.Count : 0;


    private void Start()
    {
        UpdateAllRegionColors();
    }


    // Obarvení všech regionů při spuštění hry.
    private void UpdateAllRegionColors()
    {
        foreach (SpriteRenderer region in playerRegions)
        {
            if (region != null)
                region.color = playerColor;
        }

        foreach (SpriteRenderer region in enemyRegions)
        {
            if (region != null)
                region.color = enemyColor;
        }
    }


    // Změna vlastníka regionu.
    public void ChangeRegionOwner(
        SpriteRenderer region,
        RegionOwner newOwner)
    {
        if (region == null)
        {
            Debug.LogWarning("Region nebyl nalezen.");
            return;
        }

        playerRegions.Remove(region);
        enemyRegions.Remove(region);

        if (newOwner == RegionOwner.Player)
        {
            playerRegions.Add(region);
            region.color = playerColor;
        }
        else
        {
            enemyRegions.Add(region);
            region.color = enemyColor;
        }

        PlayerRegionCountChanged?.Invoke(playerRegions.Count);
    }


    // Zjistí, jestli region patří hráči.
    public bool IsPlayerRegion(Region region)
    {
        return region != null &&
               playerRegions.Contains(region.SpriteRenderer);
    }


    // Zjistí, jestli region patří nepříteli.
    public bool IsEnemyRegion(Region region)
    {
        return region != null &&
               enemyRegions.Contains(region.SpriteRenderer);
    }


    // Zjistí, jestli jsou regiony nepřátelské.
    public bool AreOpposingRegions(
        Region regionA,
        Region regionB)
    {
        bool aIsPlayer = IsPlayerRegion(regionA);
        bool bIsPlayer = IsPlayerRegion(regionB);

        bool aIsEnemy = IsEnemyRegion(regionA);
        bool bIsEnemy = IsEnemyRegion(regionB);

        return (aIsPlayer && bIsEnemy) ||
               (aIsEnemy && bIsPlayer);
    }
}
