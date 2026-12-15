using UnityEngine;

public class BattlePoint : MonoBehaviour
{
    [Header("Sousední regiony")]
    [SerializeField] private Region regionA;
    [SerializeField] private Region regionB;

    [Header("Terén")]
    [SerializeField] private TerrainData terrain;
    
    // Veřejný přístup k připojeným regionům.
    public Region RegionA => regionA;
    public Region RegionB => regionB;

    public TerrainData Terrain => terrain;
    // Kontrola, jestli lze na tomto místě zahájit bitvu.
    public bool CanStartBattle
    {
        get
        {
            if (regionA == null || regionB == null)
                return false;

            if (regionA == regionB)
                return false;

            return !regionA.IsInBattle &&
                   !regionB.IsInBattle;
        }
    }


    // Rezervuje oba regiony pro novou bitvu.
    public bool TryReserveRegions()
    {
        if (!CanStartBattle)
        {
            Debug.LogWarning(
                "Na tomto BattlePointu nelze zahájit bitvu: " +
                gameObject.name
            );

            return false;
        }

        // Rezervace prvního regionu.
        if (!regionA.TryStartBattle())
            return false;

        // Rezervace druhého regionu.
        if (!regionB.TryStartBattle())
        {
            // Pokud druhá rezervace selže,
            // první region opět uvolníme.
            regionA.EndBattle();

            return false;
        }

        return true;
    }


    // Uvolní oba regiony po skončení bitvy.
    public void ReleaseRegions()
    {
        if (regionA != null)
            regionA.EndBattle();

        if (regionB != null)
            regionB.EndBattle();
    }
}