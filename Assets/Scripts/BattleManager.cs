
using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [Header("Odkazy na ostatní systémy")]
    [SerializeField] private GameTimeManager gameTimeManager;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private Transform battlePointsParent;
    [SerializeField] private BattlePointButtonSpawner buttonSpawner;
    [SerializeField] private SupplyManager supplyManager;
    [SerializeField] private ArmyManager armyManager;
    [SerializeField] private SupportCardManager supportCardManager;

    [Header("Generování bitev")]
    [Range(0f, 1f)]
    [SerializeField] private float battleChancePerDay = 0.25f;

    [Range(0f, 1f)]
    [SerializeField] private float playerAttackChance = 0.5f;

    [SerializeField] private int battleDurationDays = 7;
    [SerializeField] private int maxActiveBattles = 3;
    
    [Header("Ztráty - Prohra")]
    [SerializeField, Range(0f, 1f)] private float defeatDeadRate = 0.30f;
    [SerializeField, Range(0f, 1f)] private float defeatWoundedRate = 0.35f;
    
    [Header("Ztráty - Pyrrhovo vítězství")]
    [SerializeField, Range(0f, 1f)] private float pyrrhicDeadRate = 0.12f;
    [SerializeField, Range(0f, 1f)] private float pyrrhicWoundedRate = 0.38f;
    
    [Header("Ztráty - Vítězství")]
    [SerializeField, Range(0f, 1f)] private float victoryDeadRate = 0.06f;
    [SerializeField, Range(0f, 1f)] private float victoryWoundedRate = 0.22f;
    
    [Header("Ztráty - Drtivé vítězství")]
    [SerializeField, Range(0f, 1f)] private float crushingDeadRate = 0.02f;
    [SerializeField, Range(0f, 1f)] private float crushingWoundedRate = 0.12f;
    
    [Header("Dezerce")]
    [SerializeField, Range(0f, 1f)] private float maxDesertionRate = 0.20f;
    [SerializeField, Min(0f)] private float humanitarianSuppliesPerSoldier = 0.5f;
    
    [Header("Odměna zkušených vojáků")]
    [SerializeField, Range(0f, 1f)] private float defeatVeteranRate = 0.01f;
    [SerializeField, Range(0f, 1f)] private float pyrrhicVeteranRate = 0.02f;
    [SerializeField, Range(0f, 1f)] private float victoryVeteranRate = 0.04f;
    [SerializeField, Range(0f, 1f)] private float crushingVeteranRate = 0.06f;
    
    private struct TroopOutcome
    {
        public int Survivors;
        public int Wounded;
        public int Deserters;
        public int Dead;
    }
    
// Vypočítá výsledek jedné skupiny vojáků.
    private TroopOutcome CalculateTroopOutcome(
        int sent,
        float deadRate,
        float woundedRate,
        float desertionRate)
    {
        TroopOutcome outcome = new TroopOutcome();

        if (sent <= 0)
            return outcome;

        // Padlí vojáci.
        outcome.Dead = Mathf.RoundToInt(sent * deadRate);
        outcome.Dead = Mathf.Clamp(outcome.Dead, 0, sent);

        // Zranění vojáci.
        int remainingAfterDead = sent - outcome.Dead;

        outcome.Wounded = Mathf.RoundToInt(sent * woundedRate);

        outcome.Wounded = Mathf.Clamp(
            outcome.Wounded,
            0,
            remainingAfterDead
        );

        // Vojáci, kteří zůstali po ztrátách.
        int remaining =
            sent - outcome.Dead - outcome.Wounded;

        // Dezerce podle nedostatečného zásobování.
        outcome.Deserters = Mathf.RoundToInt(
            remaining * desertionRate
        );

        outcome.Deserters = Mathf.Clamp(
            outcome.Deserters,
            0,
            remaining
        );

        // Konečný počet přeživších.
        outcome.Survivors = remaining - outcome.Deserters;

        return outcome;
    }
    
    private void GetCasualtyRates(
        BattleResultType result,
        out float deadRate,
        out float woundedRate,
        out float veteranRate)
    {
        switch (result)
        {
            case BattleResultType.Defeat:
                deadRate = defeatDeadRate;
                woundedRate = defeatWoundedRate;
                veteranRate = defeatVeteranRate;
                break;

            case BattleResultType.PyrrhicVictory:
                deadRate = pyrrhicDeadRate;
                woundedRate = pyrrhicWoundedRate;
                veteranRate = pyrrhicVeteranRate;
                break;

            case BattleResultType.Victory:
                deadRate = victoryDeadRate;
                woundedRate = victoryWoundedRate;
                veteranRate = victoryVeteranRate;
                break;

            default:
                deadRate = crushingDeadRate;
                woundedRate = crushingWoundedRate;
                veteranRate = crushingVeteranRate;
                break;
        }
    }

    // Všechny aktuálně probíhající bitvy.
    private List<BattleData> activeBattles = new List<BattleData>();
    public event Action<BattleData> BattleCompleted;

    // Evidence bitev, kterým již vypršel termín.
    private HashSet<BattleData> deadlineNotified =
        new HashSet<BattleData>();

    private BattlePoint[] battlePoints;

    // Veřejný přístup k seznamu bitev.
    public IReadOnlyList<BattleData> ActiveBattles => activeBattles;

    // Události pro další systémy.
    public event Action<BattleData> BattleStarted;
    public event Action<BattleData> BattleDeadlineReached;


    private void Awake()
    {
        // Načtení všech BattlePointů z mapy.
        if (battlePointsParent != null)
        {
            battlePoints =
                battlePointsParent.GetComponentsInChildren<BattlePoint>(true);
        }
        else
        {
            Debug.LogWarning(
                "BattleManager nemá přiřazený BattlePoints Parent."
            );
        }
    }


    private void OnEnable()
    {
        // Napojení na herní čas.
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed += OnNewDay;
        }
    }


    private void OnDisable()
    {
        // Odpojení od herního času.
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed -= OnNewDay;
        }
    }


    // Zavolá se při začátku každého nového herního dne.
    private void OnNewDay(DateTime currentDate)
    {
        // Kontrola termínů existujících bitev.
        CheckBattleDeadlines(currentDate);

        // Kontrola maximálního počtu současných bitev.
        if (activeBattles.Count >= maxActiveBattles)
        {
            return;
        }

        // Náhodné rozhodnutí, zda vznikne nová bitva.
        if (UnityEngine.Random.value > battleChancePerDay)
        {
            return;
        }

        // Pokus o vytvoření nové bitvy.
        CreateRandomBattle(currentDate);
    }


    // Vybere náhodný volný BattlePoint a vytvoří bitvu.
    private void CreateRandomBattle(DateTime currentDate)
    {
        if (battlePoints == null || mapManager == null)
        {
            Debug.LogWarning(
                "BattleManager nemá připravenou mapu nebo BattlePointy."
            );

            return;
        }

        List<BattlePoint> availablePoints =
            new List<BattlePoint>();

        // Najdeme všechny vhodné frontové body.
        foreach (BattlePoint point in battlePoints)
        {
            if (point == null)
                continue;

            if (!point.CanStartBattle)
                continue;

            if (!mapManager.AreOpposingRegions(
                point.RegionA,
                point.RegionB))
            {
                continue;
            }

            availablePoints.Add(point);
        }

        // Pokud neexistuje žádná vhodná fronta, bitva nevznikne.
        if (availablePoints.Count == 0)
        {
            Debug.Log("Momentálně není žádná volná fronta pro bitvu.");
            return;
        }

        // Náhodný výběr místa bitvy.
        int randomIndex =
            UnityEngine.Random.Range(0, availablePoints.Count);

        BattlePoint selectedPoint = availablePoints[randomIndex];

        // Rozhodnutí, kdo bude útočit.
        BattleType battleType =
            UnityEngine.Random.value < playerAttackChance
            ? BattleType.Attack
            : BattleType.Defense;

        // Rezervace obou regionů.
        if (!selectedPoint.TryReserveRegions())
        {
            Debug.LogWarning("Nepodařilo se rezervovat regiony.");
            return;
        }

        // Vytvoření dat nové bitvy.
        BattleData newBattle = new BattleData(
            selectedPoint,
            battleType,
            currentDate,
            battleDurationDays
        );

        // Přidání do seznamu aktivních bitev.
        activeBattles.Add(newBattle);

        // Zobrazení tlačítka na mapě.
        if (buttonSpawner != null)
        {
            buttonSpawner.ShowButton(newBattle);
        }

        // Informování dalších systémů.
        BattleStarted?.Invoke(newBattle);

        Debug.Log(
            $"Vznikla nová bitva! Typ: {battleType}, " +
            $"Místo: {selectedPoint.name}, " +
            $"Konec: {newBattle.Deadline:dd.MM.yyyy}"
        );
    }


    // Kontroluje, zda některé bitvě nevypršel termín.
    
    private void CheckBattleDeadlines(DateTime currentDate)
    {
        List<BattleData> expiredBattles =
            new List<BattleData>();

        foreach (BattleData battle in activeBattles)
        {
            if (battle.IsDeadlineReached(currentDate))
            {
                expiredBattles.Add(battle);
            }
        }

        foreach (BattleData battle in expiredBattles)
        {
            Debug.Log("Vypršel termín bitvy: " + battle.Point.name);

            // Vyhodnocení bez dodatečných prostředků.
            ResolveBattle(battle);
        }
    }



    // Najde bitvu podle jejího BattlePointu.
    public BattleData GetBattleAt(BattlePoint point)
    {
        return activeBattles.Find(
            battle => battle.Point == point
        );
    }


    // Ukončení bitvy po jejím vyhodnocení.
    public void CompleteBattle(BattleData battle)
    {
        if (battle == null || !activeBattles.Contains(battle))
            return;

        battle.FinishBattle();

        // Uvolnění obou regionů.
        battle.Point.ReleaseRegions();

        // Skrytí tlačítka na mapě.
        if (buttonSpawner != null)
        {
            buttonSpawner.HideButton(battle.Point);
        }

        // Odstranění z aktivních bitev.
        activeBattles.Remove(battle);
        deadlineNotified.Remove(battle);
        BattleCompleted?.Invoke(battle);

        Debug.Log("Bitva byla ukončena.");
    }
    
// Potvrzení prostředků a vyhodnocení bitvy.

// Potvrzení prostředků a vyhodnocení bitvy.
public bool ConfirmBattle(
    BattleData battle,
    int militarySupplies,
    int humanitarianSupplies,
    int ordinarySoldiers,
    int experiencedSoldiers,
    SupportCardData supportCard = null)
{
    if (battle == null ||
        battle.IsFinished ||
        !activeBattles.Contains(battle))
    {
        Debug.LogWarning("Tato bitva již není aktivní.");
        return false;
    }

    if (supplyManager == null || armyManager == null)
    {
        Debug.LogWarning("Chybí SupplyManager nebo ArmyManager.");
        return false;
    }

    // Kontrola záporných hodnot a nulového výběru.
    if (militarySupplies < 0 ||
        humanitarianSupplies < 0 ||
        ordinarySoldiers < 0 ||
        experiencedSoldiers < 0)
    {
        return false;
    }

    if (militarySupplies == 0 &&
        humanitarianSupplies == 0 &&
        ordinarySoldiers == 0 &&
        experiencedSoldiers == 0)
    {
        Debug.LogWarning("Neodeslal jsi žádné prostředky.");
        return false;
    }

    // Kontrola dostupných zásob.
    if (militarySupplies > supplyManager.CurrentMilitarySupplies ||
        humanitarianSupplies > supplyManager.CurrentHumanitarianSupplies)
    {
        Debug.LogWarning("Nemáš dostatek zásob.");
        return false;
    }

    // Kontrola dostupných vojáků.
    if (ordinarySoldiers > armyManager.OrdinarySoldiers ||
        experiencedSoldiers > armyManager.ExperiencedSoldiers)
    {
        Debug.LogWarning("Nemáš dostatek vojáků.");
        return false;
    }
    // Karta použitá v bitvě (z panelu, jinak dočasná testovací).
    SupportCardData cardToUse = supportCard;

    // Karta musí být hráčova a nesmí se obnovovat.
    if (cardToUse != null &&
        supportCardManager != null &&
        !supportCardManager.IsAvailable(cardToUse))
    {
        Debug.LogWarning(
            "Tuto kartu nelze použít (nevlastníš ji, nebo se obnovuje)."
        );

        return false;
    }
    // Odečtení obou druhů zásob.
    if (!supplyManager.TrySpendSupplies(
        militarySupplies,
        humanitarianSupplies))
    {
        return false;
    }

    // Odečtení obyčejných a zkušených vojáků.
    if (!armyManager.TryDeployArmy(
        ordinarySoldiers,
        experiencedSoldiers))
    {
        // Vrácení zásob, pokud se odečtení vojáků nezdařilo.
        supplyManager.AddMilitarySupplies(militarySupplies);
        supplyManager.AddHumanitarianSupplies(humanitarianSupplies);

        return false;
    }

    // Uložení všech dodaných prostředků do bitvy.
    battle.TryAddResources(
        militarySupplies,
        humanitarianSupplies,
        ordinarySoldiers,
        experiencedSoldiers
    );

    Debug.Log(
        $"Do bitvy odesláno: " +
        $"vojenské zásoby {militarySupplies}, " +
        $"humanitní zásoby {humanitarianSupplies}, " +
        $"obyčejní vojáci {ordinarySoldiers}, " +
        $"zkušení vojáci {experiencedSoldiers}."
    );
    // Uložení karty do bitvy a spuštění její obnovy.
    // Cooldown se spustí až teď, po potvrzení bitvy. Když hráč bitvu
    // nepotvrdí, nebo vyprší termín, karta se nespotřebuje.
    battle.SetSupportCard(cardToUse);

    if (cardToUse != null && supportCardManager != null)
        supportCardManager.StartCooldown(cardToUse);
    // Vyhodnocení bitvy.
    ResolveBattle(battle);

    return true;
}



// Základní testovací vyhodnocení bitvy.

// Vyhodnocení bitvy včetně vlivu terénu.
private void ResolveBattle(BattleData battle)
{
    if (battle == null || battle.IsFinished)
        return;

    if (armyManager == null || mapManager == null)
    {
        Debug.LogError(
            "BattleManager nemá přiřazený ArmyManager nebo MapManager."
        );

        return;
    }

    List<TerrainEffect> terrainEffects =
        TerrainEffectManager.GetActiveEffects(battle);
    // Efekty podpůrné karty (obecné + případně terénní).
    List<TerrainEffect> cardEffects =
        battle.SupportCard != null
            ? battle.SupportCard.GetActiveEffects(battle.Terrain)
            : new List<TerrainEffect>();

    // ==================================
    // 1. ÚPRAVA ZÁSOB PODLE TERÉNU
    // (poušť / bažina, před vyhodnocením)
    // ==================================

    float effectiveMilitary = ApplyModifiers(
        battle.MilitarySuppliesSent,
        TerrainEffectType.ResourceModifier,
        terrainEffects, cardEffects);

    // Humanitární zásoby
    float effectiveHumanitarian = ApplyModifiers(
        battle.HumanitarianSuppliesSent,
        TerrainEffectType.SecondaryResourceModifier,
        terrainEffects, cardEffects);

    // ==================================
    // 2. VÝPOČET SÍLY ARMÁD
    // ==================================

    // Síla zkušeného vojáka (základ 3, terén ji může zvýšit).
    float experiencedPower = ApplyModifiers(
        3f,
        TerrainEffectType.CharacterModifier,
        terrainEffects, cardEffects);

    // Síla obyčejného vojáka (základ 1, karta ji může zvýšit).
    float ordinaryPower = ApplyModifiers(
        1f,
        TerrainEffectType.OrdinaryPowerModifier,
        terrainEffects, cardEffects);

    float playerPower =
        battle.OrdinarySoldiersSent * ordinaryPower +
        battle.ExperiencedSoldiersSent * experiencedPower +
        effectiveMilitary * 1.5f;

    // Bonus obránce.
    if (battle.Type == BattleType.Defense)
    {
        playerPower *= 1.1f;
    }

    // Procentuální bonus/postih k celkové síle z terénu.
    playerPower = ApplyModifiers(
        playerPower,
        TerrainEffectType.ScoreModifier,
        terrainEffects, cardEffects);

    // Zatím pevně nastavená síla nepřítele.
    float enemyPower = 1100f;

    float ratio = playerPower / enemyPower;

    // ==================================
    // 3. URČENÍ VÝSLEDKU
    // ==================================

    BattleResultType result;

    if (ratio < 0.8f)
    {
        result = BattleResultType.Defeat;
    }
    else if (ratio < 1.15f)
    {
        result = BattleResultType.PyrrhicVictory;
    }
    else if (ratio < 1.6f)
    {
        result = BattleResultType.Victory;
    }
    else
    {
        result = BattleResultType.CrushingVictory;
    }

    // ==================================
    // 4. ZTRÁTY PODLE VÝSLEDKU A TERÉNU
    // ==================================

    GetCasualtyRates(
        
        result,
        out float deadRate,
        out float woundedRate,
        out float veteranRate
    );
    deadRate = ApplyRateModifiers(
        deadRate,
        TerrainEffectType.DeadModifier,
        terrainEffects, cardEffects);

    woundedRate = ApplyRateModifiers(
        woundedRate,
        TerrainEffectType.WoundedModifier,
        terrainEffects, cardEffects);

    // ==================================
    // 5. VÝPOČET DEZERCE
    // ==================================

    int totalSoldiersSent = battle.SoldiersSent;

    float requiredHumanitarianSupplies =
        totalSoldiersSent * humanitarianSuppliesPerSoldier;

    float humanitarianCoverage =
        requiredHumanitarianSupplies > 0
        ? Mathf.Clamp01(
            effectiveHumanitarian /
            requiredHumanitarianSupplies
          )
        : 1f;

    // Čím méně humanitárních zásob, tím vyšší dezerce.
    float desertionRate =
        maxDesertionRate * (1f - humanitarianCoverage);

    desertionRate = ApplyRateModifiers(
        desertionRate,
        TerrainEffectType.DesertionModifier,
        terrainEffects, cardEffects);

    // ==================================
    // 6. VYHODNOCENÍ OBOU SKUPIN VOJÁKŮ
    // ==================================

    TroopOutcome ordinaryOutcome = CalculateTroopOutcome(
        battle.OrdinarySoldiersSent,
        deadRate,
        woundedRate,
        desertionRate
    );

    TroopOutcome experiencedOutcome = CalculateTroopOutcome(
        battle.ExperiencedSoldiersSent,
        deadRate,
        woundedRate,
        desertionRate
    );

    // ==================================
    // 7. VRÁCENÍ VOJÁKŮ DO ARMÁDY
    // ==================================

    armyManager.ReturnBattleSoldiers(
        ordinaryOutcome.Survivors,
        experiencedOutcome.Survivors,
        ordinaryOutcome.Wounded,
        experiencedOutcome.Wounded
    );

    // ==================================
    // 8. ODMĚNA ZKUŠENÝCH VOJÁKŮ
    // ==================================

    float baseReward = totalSoldiersSent * veteranRate;

    float modifiedReward = ApplyModifiers(
        baseReward,
        TerrainEffectType.RewardModifier,
        terrainEffects, cardEffects);

    int experiencedGained = Mathf.Max(
        0,
        Mathf.RoundToInt(modifiedReward)
    );

    if (experiencedGained > 0)
    {
        experiencedGained = armyManager.PromoteSoldiers(
            Mathf.Min(experiencedGained, ordinaryOutcome.Survivors)
        );
    }

    // ==================================
    // 9. ULOŽENÍ VÝSLEDKU DO BATTLE DATA
    // ==================================

    battle.RecordResult(
        result,

        ordinaryOutcome.Survivors,
        experiencedOutcome.Survivors,

        ordinaryOutcome.Wounded,
        experiencedOutcome.Wounded,

        ordinaryOutcome.Deserters,
        experiencedOutcome.Deserters,

        ordinaryOutcome.Dead,
        experiencedOutcome.Dead,

        experiencedGained
    );

    // ==================================
    // 10. ZMĚNA VLASTNICTVÍ REGIONŮ
    // ==================================

    bool playerWon = result != BattleResultType.Defeat;

    Region regionA = battle.Point.RegionA;
    Region regionB = battle.Point.RegionB;

    Region playerRegion =
        mapManager.IsPlayerRegion(regionA) ? regionA : regionB;

    Region enemyRegion =
        mapManager.IsEnemyRegion(regionA) ? regionA : regionB;

    // Hráč vyhrál útočnou bitvu.
    if (battle.Type == BattleType.Attack && playerWon)
    {
        mapManager.ChangeRegionOwner(
            enemyRegion.SpriteRenderer,
            MapManager.RegionOwner.Player
        );
    }

    // Hráč prohrál obrannou bitvu.
    else if (battle.Type == BattleType.Defense && !playerWon)
    {
        mapManager.ChangeRegionOwner(
            playerRegion.SpriteRenderer,
            MapManager.RegionOwner.Enemy
        );
    }

    // ==================================
    // 11. VÝPIS VÝSLEDKU
    // ==================================

    string terrainName =
        battle.Terrain != null
        ? battle.Terrain.terrainName
        : "žádný";

    Debug.Log(
            $"BITVA UKONČENA: {result} (terén: {terrainName})\n" +
            $"Síla hráče: {playerPower:F0}\n" +
            $"Síla nepřítele: {enemyPower:F0}\n" +
            $"Poměr: {ratio:F2}\n\n" +

            $"Zásoby po vlivu terénu: " +
            $"vojenské {effectiveMilitary:F0}, " +
            $"humanitární {effectiveHumanitarian:F0}\n" +

            $"Míry: zranění {woundedRate:P0}, " +
            $"dezerce {desertionRate:P0}\n\n" +

            $"Obyčejní přeživší: {ordinaryOutcome.Survivors}\n" +
            $"Zkušení přeživší: {experiencedOutcome.Survivors}\n\n" +

            $"Obyčejní zranění: {ordinaryOutcome.Wounded}\n" +
            $"Zkušení zranění: {experiencedOutcome.Wounded}\n\n" +

            $"Dezertéři: " +
            $"{ordinaryOutcome.Deserters + experiencedOutcome.Deserters}\n" +

            $"Padlí: " +
            $"{ordinaryOutcome.Dead + experiencedOutcome.Dead}\n\n" +
            $"Karta: {(battle.SupportCard != null ? battle.SupportCard.CardName : "žádná")}\n" +
        $"Noví zkušení vojáci: {experiencedGained}"
    );

    // ==================================
    // 12. UKONČENÍ BITVY
    // ==================================

    CompleteBattle(battle);
}


// Úprava běžné hodnoty (síla, zásoby, odměna), nikdy pod 0.
    private float ApplyModifiers(
        float baseValue,
        TerrainEffectType effectType,
        List<TerrainEffect> terrainEffects,
        List<TerrainEffect> cardEffects)
    {
        float afterTerrain = TerrainEffectManager.GetModifiedValue(
            baseValue, terrainEffects, effectType);

        float afterCard = TerrainEffectManager.GetModifiedValue(
            afterTerrain, cardEffects, effectType);

        return Mathf.Max(0f, afterCard);
    }


// To samé pro míry (zranění, dezerce): výsledek se drží v rozsahu 0 až 1.
    private float ApplyRateModifiers(
        float baseRate,
        TerrainEffectType effectType,
        List<TerrainEffect> terrainEffects,
        List<TerrainEffect> cardEffects)
    {
        float afterTerrain = TerrainEffectManager.GetModifiedValue(
            baseRate, terrainEffects, effectType);

        float afterCard = TerrainEffectManager.GetModifiedValue(
            afterTerrain, cardEffects, effectType);

        return Mathf.Clamp01(afterCard);
    }

}
