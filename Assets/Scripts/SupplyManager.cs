
using System;
using TMPro;
using UnityEngine;

public class SupplyManager : MonoBehaviour
{
    [Header("Odkazy na ostatní systémy")]
    [SerializeField] private GameTimeManager gameTimeManager;
    [SerializeField] private MapManager mapManager;

    [Header("Vojenské zásoby")]
    [SerializeField] private int startingMilitarySupplies = 100;
    [SerializeField] private int militarySuppliesPerRegion = 10;

    [Header("Humanitní zásoby")]
    [SerializeField] private int startingHumanitarianSupplies = 100;
    [SerializeField] private int humanitarianSuppliesPerRegion = 10;

    [Header("Texty zásob")]
    [SerializeField] private TMP_Text militarySuppliesText;
    [SerializeField] private TMP_Text humanitarianSuppliesText;

    [Header("Aktuální zásoby")]
    [SerializeField] private int currentMilitarySupplies;
    [SerializeField] private int currentHumanitarianSupplies;
    
    [Header("Texty denní produkce")]
    [SerializeField] private TMP_Text dailyMilitaryProductionText;
    [SerializeField] private TMP_Text dailyHumanitarianProductionText;

    // Aktuální množství vojenských zásob.
    public int CurrentMilitarySupplies => currentMilitarySupplies;

    // Aktuální množství humanitních zásob.
    public int CurrentHumanitarianSupplies => currentHumanitarianSupplies;

    // Kompatibilita se starším BattleManagerem.
    public int CurrentSupplies => CurrentMilitarySupplies;

    // Denní produkce podle počtu regionů.
    public int DailyMilitaryProduction =>
        mapManager != null
        ? mapManager.PlayerRegionCount * militarySuppliesPerRegion
        : 0;

    public int DailyHumanitarianProduction =>
        mapManager != null
        ? mapManager.PlayerRegionCount * humanitarianSuppliesPerRegion
        : 0;

    // Události pro aktualizaci ostatních systémů.
    public event Action<int> SuppliesChanged;
    public event Action<int> MilitarySuppliesChanged;
    public event Action<int> HumanitarianSuppliesChanged;


    private void Awake()
    {
        currentMilitarySupplies = startingMilitarySupplies;
        currentHumanitarianSupplies = startingHumanitarianSupplies;
    }


    private void Start()
    {
        UpdateSupplyUI();
    }


    private void OnEnable()
    {
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed += GenerateSupplies;
        }

        if (mapManager != null)
        {
            mapManager.PlayerRegionCountChanged += OnPlayerRegionCountChanged;
        }
    }


    private void OnDisable()
    {
        if (gameTimeManager != null)
        {
            gameTimeManager.OnDayPassed -= GenerateSupplies;
        }

        if (mapManager != null)
        {
            mapManager.PlayerRegionCountChanged -= OnPlayerRegionCountChanged;
        }
    }


    // Generování obou druhů zásob každý herní den.
    private void GenerateSupplies(DateTime newDate)
    {
        int generatedMilitary = DailyMilitaryProduction;
        int generatedHumanitarian = DailyHumanitarianProduction;

        currentMilitarySupplies += generatedMilitary;
        currentHumanitarianSupplies += generatedHumanitarian;

        UpdateSupplyUI();

        NotifySupplyChanges();

        Debug.Log(
            $"[{newDate:dd.MM.yyyy}] " +
            $"Vojenské zásoby: +{generatedMilitary}, " +
            $"humanitní zásoby: +{generatedHumanitarian}."
        );
    }


    // Aktualizace textů v UI.
    private void UpdateSupplyUI()
    {
        // Aktuální vojenské zásoby.
        if (militarySuppliesText != null)
        {
            militarySuppliesText.text =
                currentMilitarySupplies.ToString("N0");
        }

        // Aktuální humanitní zásoby.
        if (humanitarianSuppliesText != null)
        {
            humanitarianSuppliesText.text =
                currentHumanitarianSupplies.ToString("N0");
        }

        // Denní produkce vojenských zásob.
        if (dailyMilitaryProductionText != null)
        {
            dailyMilitaryProductionText.text =
                $"+{DailyMilitaryProduction:N0} / den";
        }

        // Denní produkce humanitních zásob.
        if (dailyHumanitarianProductionText != null)
        {
            dailyHumanitarianProductionText.text =
                $"+{DailyHumanitarianProduction:N0} / den";
        }
    }


    // Aktualizace po změně vlastnictví regionů.
    private void OnPlayerRegionCountChanged(int newCount)
    {
        UpdateSupplyUI();
    }


    // Informování ostatních systémů o změně zásob.
    private void NotifySupplyChanges()
    {
        SuppliesChanged?.Invoke(currentMilitarySupplies);

        MilitarySuppliesChanged?.Invoke(currentMilitarySupplies);

        HumanitarianSuppliesChanged?.Invoke(currentHumanitarianSupplies);
    }


    // Odebrání vojenských zásob.
    public bool TrySpendMilitarySupplies(int amount)
    {
        if (amount < 0 || currentMilitarySupplies < amount)
        {
            return false;
        }

        currentMilitarySupplies -= amount;

        UpdateSupplyUI();
        NotifySupplyChanges();

        return true;
    }


    // Odebrání humanitních zásob.
    public bool TrySpendHumanitarianSupplies(int amount)
    {
        if (amount < 0 || currentHumanitarianSupplies < amount)
        {
            return false;
        }

        currentHumanitarianSupplies -= amount;

        UpdateSupplyUI();
        NotifySupplyChanges();

        return true;
    }


    // Současné odebrání obou druhů zásob.
    // Nejdříve ověříme dostupné množství, aby se
    // nestalo, že odebereme pouze jeden druh zásob.
    public bool TrySpendSupplies(int militaryAmount, int humanitarianAmount)
    {
        if (militaryAmount < 0 || humanitarianAmount < 0)
        {
            return false;
        }

        if (currentMilitarySupplies < militaryAmount ||
            currentHumanitarianSupplies < humanitarianAmount)
        {
            return false;
        }

        currentMilitarySupplies -= militaryAmount;
        currentHumanitarianSupplies -= humanitarianAmount;

        UpdateSupplyUI();
        NotifySupplyChanges();

        return true;
    }


    // Starší metoda pro kompatibilitu se současným BattleManagerem.
    // Odečítá pouze vojenské zásoby.
    public bool TrySpendSupplies(int amount)
    {
        return TrySpendMilitarySupplies(amount);
    }


    // Přidání vojenských zásob.
    public void AddMilitarySupplies(int amount)
    {
        if (amount <= 0)
            return;

        currentMilitarySupplies += amount;

        UpdateSupplyUI();
        NotifySupplyChanges();
    }


    // Přidání humanitních zásob.
    public void AddHumanitarianSupplies(int amount)
    {
        if (amount <= 0)
            return;

        currentHumanitarianSupplies += amount;

        UpdateSupplyUI();
        NotifySupplyChanges();
    }
}
