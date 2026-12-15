
using System;
using TMPro;
using UnityEngine;

public class ArmyManager : MonoBehaviour
{
    [Header("Odkaz na herní čas")]
    [SerializeField] private GameTimeManager gameTimeManager;

    [Header("Počáteční armáda")]
    [SerializeField] private int startingOrdinarySoldiers = 1000;
    [SerializeField] private int startingExperiencedSoldiers = 0;
    [SerializeField] private int startingWoundedOrdinary = 0;
    [SerializeField] private int startingWoundedExperienced = 0;

    [Header("Nábor obyčejných vojáků")]
    [SerializeField] private int recruitmentIntervalDays = 30;
    [SerializeField] private int ordinaryRecruitsPerPeriod = 100;

    [Header("Léčení zraněných")]
    [SerializeField] private int woundedHealedPerDay = 10;

    [Header("Zobrazení armády")]
    [SerializeField] private TMP_Text totalSoldiersText;
    [Header("Text náboru")]
    [SerializeField] private TMP_Text monthlyRecruitmentText;

    [Header("Aktuální armáda")]
    [SerializeField] private int ordinarySoldiers;
    [SerializeField] private int experiencedSoldiers;
    [SerializeField] private int woundedOrdinary;
    [SerializeField] private int woundedExperienced;

    // Aktuální počet obyčejných vojáků.
    public int OrdinarySoldiers => ordinarySoldiers;

    // Aktuální počet zkušených vojáků.
    public int ExperiencedSoldiers => experiencedSoldiers;

    // Počet zraněných obyčejných vojáků.
    public int WoundedOrdinary => woundedOrdinary;

    // Počet zraněných zkušených vojáků.
    public int WoundedExperienced => woundedExperienced;

    // Všichni zranění vojáci dohromady.
    public int WoundedSoldiers =>
        woundedOrdinary + woundedExperienced;

    // Dostupní vojáci, které lze poslat do bitvy.
    public int AvailableSoldiers =>
        ordinarySoldiers + experiencedSoldiers;

    // Celkový počet všech vojáků včetně zraněných.
    public int TotalSoldiers =>
        ordinarySoldiers +
        experiencedSoldiers +
        woundedOrdinary +
        woundedExperienced;

    // Zachování kompatibility se starším BattleManagerem.
    // Tento údaj znamená pouze dostupné vojáky.
    public int CurrentSoldiers => AvailableSoldiers;

    // Počítadlo dní od posledního náboru.
    private int daysSinceLastRecruitment = 0;

    // Událost pro aktualizaci ostatních systémů.
    public event Action<int> SoldiersChanged;
    public event Action ArmyChanged;


    private void Awake()
    {
        // Nastavení počátečního stavu armády.
        ordinarySoldiers = startingOrdinarySoldiers;
        experiencedSoldiers = startingExperiencedSoldiers;

        woundedOrdinary = startingWoundedOrdinary;
        woundedExperienced = startingWoundedExperienced;

        daysSinceLastRecruitment = 0;
    }


    private void Start()
    {
        UpdateArmyUI();
    }


    private void OnEnable()
    {
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed += OnNewDay;
        }
    }


    private void OnDisable()
    {
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed -= OnNewDay;
        }
    }


    // Reakce na začátek nového herního dne.
    private void OnNewDay(DateTime newDate)
    {
        // Každý den probíhá léčení.
        HealWoundedSoldiers();

        // Počítáme dny do dalšího náboru.
        daysSinceLastRecruitment++;

        if (daysSinceLastRecruitment >= recruitmentIntervalDays)
        {
            RecruitSoldiers();

            daysSinceLastRecruitment -= recruitmentIntervalDays;
        }

        UpdateArmyUI();

        NotifyArmyChanged();
    }


    // Pravidelný nábor obyčejných vojáků.
    private void RecruitSoldiers()
    {
        ordinarySoldiers += ordinaryRecruitsPerPeriod;

        Debug.Log(
            $"Proběhl nábor. Přibylo {ordinaryRecruitsPerPeriod} obyčejných vojáků."
        );
    }


    // Léčení zraněných vojáků.
    private void HealWoundedSoldiers()
    {
        int totalWounded = WoundedSoldiers;

        if (totalWounded <= 0 || woundedHealedPerDay <= 0)
            return;

        // Počet vojáků, kteří se mohou dnes vyléčit.
        int soldiersToHeal = Mathf.Min(
            woundedHealedPerDay,
            totalWounded
        );

        // Rozdělení léčení poměrně podle počtu zraněných.
        int ordinaryToHeal = Mathf.FloorToInt(
            soldiersToHeal *
            ((float)woundedOrdinary / totalWounded)
        );

        int experiencedToHeal =
            soldiersToHeal - ordinaryToHeal;

        // Pokud je některá skupina menší,
        // přebytečnou kapacitu využije druhá skupina.
        if (experiencedToHeal > woundedExperienced)
        {
            ordinaryToHeal +=
                experiencedToHeal - woundedExperienced;

            experiencedToHeal = woundedExperienced;
        }

        if (ordinaryToHeal > woundedOrdinary)
        {
            experiencedToHeal +=
                ordinaryToHeal - woundedOrdinary;

            ordinaryToHeal = woundedOrdinary;
        }

        // Odečteme zraněné.
        woundedOrdinary -= ordinaryToHeal;
        woundedExperienced -= experiencedToHeal;

        // Vrátíme vyléčené do dostupné armády.
        ordinarySoldiers += ordinaryToHeal;
        experiencedSoldiers += experiencedToHeal;

        if (soldiersToHeal > 0)
        {
            Debug.Log(
                $"Vyléčeno vojáků: {soldiersToHeal}."
            );
        }
    }


    // Přidání zkušených vojáků po bitvě.
    public void AddExperiencedSoldiers(int amount)
    {
        if (amount <= 0)
            return;

        experiencedSoldiers += amount;

        UpdateArmyUI();
        NotifyArmyChanged();

        Debug.Log($"Získáno zkušených vojáků: {amount}.");
    }
    // Povýšení obyčejných vojáků na zkušené.
    public int PromoteSoldiers(int amount)
    {
        if (amount <= 0)
            return 0;

        int promoted = Mathf.Min(amount, ordinarySoldiers);

        ordinarySoldiers -= promoted;
        experiencedSoldiers += promoted;

        UpdateArmyUI();
        NotifyArmyChanged();

        return promoted;
    }

    // Přidání zraněných obyčejných vojáků.
    public void AddWoundedOrdinarySoldiers(int amount)
    {
        if (amount <= 0)
            return;

        woundedOrdinary += amount;

        UpdateArmyUI();
        NotifyArmyChanged();
    }


    // Přidání zraněných zkušených vojáků.
    public void AddWoundedExperiencedSoldiers(int amount)
    {
        if (amount <= 0)
            return;

        woundedExperienced += amount;

        UpdateArmyUI();
        NotifyArmyChanged();
    }


    // Nasazení vybraných obyčejných a zkušených vojáků.
    public bool TryDeployArmy(
        int ordinaryAmount,
        int experiencedAmount)
    {
        if (ordinaryAmount < 0 || experiencedAmount < 0)
            return false;

        if (ordinarySoldiers < ordinaryAmount ||
            experiencedSoldiers < experiencedAmount)
        {
            return false;
        }

        ordinarySoldiers -= ordinaryAmount;
        experiencedSoldiers -= experiencedAmount;

        UpdateArmyUI();
        NotifyArmyChanged();

        return true;
    }


    // Návrat přeživších z bitvy.
    public void ReturnBattleSoldiers(
        int ordinarySurvivors,
        int experiencedSurvivors,
        int ordinaryWounded,
        int experiencedWounded)
    {
        if (ordinarySurvivors < 0 ||
            experiencedSurvivors < 0 ||
            ordinaryWounded < 0 ||
            experiencedWounded < 0)
        {
            return;
        }

        // Přeživší se ihned vrátí do dostupné armády.
        ordinarySoldiers += ordinarySurvivors;
        experiencedSoldiers += experiencedSurvivors;

        // Zranění se přesunou do léčení.
        woundedOrdinary += ordinaryWounded;
        woundedExperienced += experiencedWounded;

        UpdateArmyUI();
        NotifyArmyChanged();
    }


    // Zobrazení celkového počtu vojáků.
    private void UpdateArmyUI()
    {
        // Celkový počet vojáků.
        if (totalSoldiersText != null)
        {
            totalSoldiersText.text = TotalSoldiers.ToString("N0");
        }

        // Množství nových vojáků za 30 dní.
        if (monthlyRecruitmentText != null)
        {
            monthlyRecruitmentText.text =
                $"+{ordinaryRecruitsPerPeriod:N0} / 30 dní";
        }
    }


    // Informování ostatních systémů o změně armády.
    private void NotifyArmyChanged()
    {
        SoldiersChanged?.Invoke(AvailableSoldiers);
        ArmyChanged?.Invoke();
    }


    // Starší metoda pro kompatibilitu se současným BattleManagerem.
    // Dočasně odečítá nejdříve obyčejné, potom zkušené vojáky.
    public bool TryDeploySoldiers(int amount)
    {
        if (amount < 0 || AvailableSoldiers < amount)
            return false;

        int ordinaryToDeploy = Mathf.Min(
            ordinarySoldiers,
            amount
        );

        int experiencedToDeploy =
            amount - ordinaryToDeploy;

        return TryDeployArmy(
            ordinaryToDeploy,
            experiencedToDeploy
        );
    }
}
