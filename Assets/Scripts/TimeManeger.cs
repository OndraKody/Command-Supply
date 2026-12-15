
using System;
using TMPro;
using UnityEngine;

public class GameTimeManager : MonoBehaviour
{
    [Header("Datum začátku hry")]
    [SerializeField] private int startDay = 20;
    [SerializeField] private int startMonth = 4;
    [SerializeField] private int startYear = 1943;

    [Header("Zobrazení data")]
    [SerializeField] private TMP_Text dateText;

    [Header("Rychlost času")]
    [SerializeField] private float secondsPerDay = 1f;
    [SerializeField] private float fastSpeedMultiplier = 3f;

    // Aktuální datum ve hře.
    private DateTime currentDate;

    // Aktuální rychlost času.
    private float currentSpeed = 1f;
    
    // Rychlost před automatickým pozastavením.
    private float previousSpeed = 1f;

// Je čas automaticky pozastavený?
    private bool isAutomaticallyPaused = false;

    // Uchovává uplynulý čas pro výpočet dalšího dne.
    private float elapsedTime = 0f;
    
    public event Action<DateTime> OnDayPassed;

// Veřejný přístup k aktuálnímu hernímu datu.
    public DateTime CurrentDate => currentDate;
    
    private void Awake()
    {
        // Nastavení počátečního data.
        currentDate = new DateTime(
            startYear,
            startMonth,
            startDay
        );
    }

    private void Start()
    {
        UpdateDateDisplay();
    }

    private void Update()
    {
        // Pokud je hra pozastavená, čas se neposouvá.
        if (currentSpeed == 0f)
            return;

        // Přičítání času podle nastavené rychlosti.
        elapsedTime += Time.deltaTime * currentSpeed;

        // Kontrola, jestli uplynul celý herní den.
        while (elapsedTime >= secondsPerDay && currentSpeed > 0f)
        {
            elapsedTime -= secondsPerDay;

            // Posunutí data o jeden den.
            currentDate = currentDate.AddDays(1);

            UpdateDateDisplay();
            
            OnDayPassed?.Invoke(currentDate);
        }
    }

    // Zastavení času.
    // Zastavení času.
    public void PauseTime()
    {
        if (isAutomaticallyPaused)
            return;

        currentSpeed = 0f;
    }

// Normální rychlost.
    public void NormalSpeed()
    {
        if (isAutomaticallyPaused)
            return;

        currentSpeed = 1f;
    }

// Zrychlená rychlost.
    public void FastSpeed()
    {
        if (isAutomaticallyPaused)
            return;

        currentSpeed = fastSpeedMultiplier;
    }
    
    // Automatické pozastavení času.
    public void PauseAutomatically()
    {
        if (isAutomaticallyPaused)
            return;

        previousSpeed = currentSpeed;

        isAutomaticallyPaused = true;

        currentSpeed = 0f;
    }

// Obnovení předchozí rychlosti.
    public void ResumeAutomatically()
    {
        if (!isAutomaticallyPaused)
            return;

        currentSpeed = previousSpeed;

        isAutomaticallyPaused = false;
    }
    // Aktualizace textu s datem.
    private void UpdateDateDisplay()
    {
        dateText.text =
            $"{currentDate.Day}. {currentDate.Month}. {currentDate.Year}";
    }
}
