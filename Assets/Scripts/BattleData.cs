
using System;

public enum BattleType
{
    Attack,
    Defense
}

public enum BattleResultType
{
    Defeat,
    PyrrhicVictory,
    Victory,
    CrushingVictory
}

[System.Serializable]
public class BattleData
{
    public BattlePoint Point { get; private set; }
    public BattleType Type { get; private set; }
    public TerrainData Terrain { get; private set; }
    // Podpůrná karta použitá v této bitvě (může být null = bez karty).
    public SupportCardData SupportCard { get; private set; }

    public DateTime StartDate { get; private set; }
    public DateTime Deadline { get; private set; }

    public int DurationDays { get; private set; }

    // Dodané prostředky.
    public int MilitarySuppliesSent { get; private set; }
    public int HumanitarianSuppliesSent { get; private set; }
    public int OrdinarySoldiersSent { get; private set; }
    public int ExperiencedSoldiersSent { get; private set; }

    public int SuppliesSent =>
        MilitarySuppliesSent + HumanitarianSuppliesSent;

    public int SoldiersSent =>
        OrdinarySoldiersSent + ExperiencedSoldiersSent;

    // Výsledek bitvy.
    public BattleResultType Result { get; private set; }
    public bool HasResult { get; private set; }

    // Přeživší.
    public int OrdinarySurvivors { get; private set; }
    public int ExperiencedSurvivors { get; private set; }

    // Zranění.
    public int OrdinaryWounded { get; private set; }
    public int ExperiencedWounded { get; private set; }

    // Dezertéři.
    public int OrdinaryDeserters { get; private set; }
    public int ExperiencedDeserters { get; private set; }

    // Padlí.
    public int OrdinaryDead { get; private set; }
    public int ExperiencedDead { get; private set; }

    // Nově získaní zkušení vojáci.
    public int ExperiencedGained { get; private set; }

    public bool IsFinished { get; private set; }


    public BattleData(
        BattlePoint point,
        BattleType type,
        DateTime startDate,
        int durationDays)
    {
        if (point == null)
            throw new ArgumentNullException(nameof(point));

        if (durationDays <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationDays));

        Point = point;
        Type = type;
        Terrain = point.Terrain;

        StartDate = startDate;
        DurationDays = durationDays;

        Deadline = StartDate.AddDays(DurationDays);

        MilitarySuppliesSent = 0;
        HumanitarianSuppliesSent = 0;

        OrdinarySoldiersSent = 0;
        ExperiencedSoldiersSent = 0;

        IsFinished = false;
        HasResult = false;
    }


    // Uložení prostředků dodaných do bitvy.
    public bool TryAddResources(
        int militarySupplies,
        int humanitarianSupplies,
        int ordinarySoldiers,
        int experiencedSoldiers)
    {
        if (IsFinished)
            return false;

        if (militarySupplies < 0 ||
            humanitarianSupplies < 0 ||
            ordinarySoldiers < 0 ||
            experiencedSoldiers < 0)
        {
            return false;
        }

        MilitarySuppliesSent += militarySupplies;
        HumanitarianSuppliesSent += humanitarianSupplies;

        OrdinarySoldiersSent += ordinarySoldiers;
        ExperiencedSoldiersSent += experiencedSoldiers;

        return true;
    }
    // Uloží kartu vybranou hráčem. Voláme ji těsně před vyhodnocením.
    public void SetSupportCard(SupportCardData card)
    {
        if (IsFinished)
            return;

        SupportCard = card;
    }

    // Uložení výsledku a ztrát.
    public void RecordResult(
        BattleResultType result,
        int ordinarySurvivors,
        int experiencedSurvivors,
        int ordinaryWounded,
        int experiencedWounded,
        int ordinaryDeserters,
        int experiencedDeserters,
        int ordinaryDead,
        int experiencedDead,
        int experiencedGained)
    {
        if (IsFinished || HasResult)
            return;

        Result = result;

        OrdinarySurvivors = ordinarySurvivors;
        ExperiencedSurvivors = experiencedSurvivors;

        OrdinaryWounded = ordinaryWounded;
        ExperiencedWounded = experiencedWounded;

        OrdinaryDeserters = ordinaryDeserters;
        ExperiencedDeserters = experiencedDeserters;

        OrdinaryDead = ordinaryDead;
        ExperiencedDead = experiencedDead;

        ExperiencedGained = experiencedGained;

        HasResult = true;
    }


    public bool IsDeadlineReached(DateTime currentDate)
    {
        return !IsFinished && currentDate >= Deadline;
    }


    public void FinishBattle()
    {
        IsFinished = true;
    }
}
