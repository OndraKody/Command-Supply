using System;
using System.Collections.Generic;
using UnityEngine;

// Správce podpůrných karet hráče:
//  - které karty hráč vlastní,
//  - jak dlouho se ještě obnovuje (cooldown v herních dnech),
//  - kolik karet může hráč dát do jedné bitvy (sloty).
// Neřeší vzhled (UI) ani vyhodnocení bitvy.
public class SupportCardManager : MonoBehaviour
{
    [Header("Odkazy na ostatní systémy")]
    [SerializeField] private GameTimeManager gameTimeManager;

    [Header("Karty")]
    // Všechny karty, které ve hře existují. Slouží k tomu, aby šla
    // karta po načtení savu najít podle ID.
    [SerializeField] private List<SupportCardData> allCards =
        new List<SupportCardData>();

    // Karty, se kterými hráč začíná novou hru (na začátku 3).
    [SerializeField] private List<SupportCardData> startingCards =
        new List<SupportCardData>();

    [Header("Sloty")]
    // Kolik podpůrných karet lze dát k jedné bitvě
    // (později se zvyšuje výzkumem).
    [SerializeField, Min(1)] private int battleSlots = 1;

    // Karty, které hráč vlastní.
    private readonly List<SupportCardData> ownedCards =
        new List<SupportCardData>();

    // Kolik dní zbývá do obnovy karty (jen karty, které se obnovují).
    // Karta, která v seznamu není, je připravená k použití.
    private readonly Dictionary<SupportCardData, int> cooldowns =
        new Dictionary<SupportCardData, int>();

    // Událost pro UI: změnil se seznam karet nebo cooldowny.
    public event Action CardsChanged;

    // Veřejný přístup jen pro čtení.
    public IReadOnlyList<SupportCardData> OwnedCards => ownedCards;
    public int BattleSlots => battleSlots;


    private void Awake()
    {
        // Nová hra: hráč dostane startovní karty.
        // Při načtení savu se seznam přepíše v LoadSaveData.
        foreach (SupportCardData card in startingCards)
            AddCardInternal(card);
    }


    private void OnEnable()
    {
        if (gameTimeManager != null)
            gameTimeManager.OnDayPassed += OnNewDay;
    }


    private void OnDisable()
    {
        if (gameTimeManager != null)
            gameTimeManager.OnDayPassed -= OnNewDay;
    }


    // Každý herní den ubere všem kartám jeden den cooldownu.
    // Při pauze hry den neplyne, takže cooldown stojí.
    private void OnNewDay(DateTime newDate)
    {
        if (cooldowns.Count == 0)
            return;

        // Kopie klíčů, protože v cyklu upravujeme slovník.
        List<SupportCardData> cards =
            new List<SupportCardData>(cooldowns.Keys);

        foreach (SupportCardData card in cards)
        {
            cooldowns[card]--;

            if (cooldowns[card] <= 0)
            {
                cooldowns.Remove(card);

                Debug.Log($"Karta '{card.CardName}' je znovu připravená.");
            }
        }

        CardsChanged?.Invoke();
    }


    // ---------- Dotazy (pro UI a BattleManager) ----------

    public bool OwnsCard(SupportCardData card)
    {
        return card != null && ownedCards.Contains(card);
    }


    // Karta je použitelná, když ji hráč vlastní a neobnovuje se.
    public bool IsAvailable(SupportCardData card)
    {
        return OwnsCard(card) && !cooldowns.ContainsKey(card);
    }


    // Kolik dní zbývá do obnovy (0 = připravená).
    public int GetCooldownDaysRemaining(SupportCardData card)
    {
        if (card != null && cooldowns.TryGetValue(card, out int days))
            return days;

        return 0;
    }


    // ---------- Změny (volá BattleManager a výzkum) ----------

    // Spustí obnovu karty. BattleManager to volá po potvrzení bitvy.
    public void StartCooldown(SupportCardData card)
    {
        if (!OwnsCard(card))
            return;

        cooldowns[card] = card.CooldownDays;

        Debug.Log(
            $"Karta '{card.CardName}' použita, " +
            $"obnoví se za {card.CooldownDays} dní."
        );

        CardsChanged?.Invoke();
    }


    // Přidá hráči novou kartu (např. po dokončení výzkumu).
    public void AddCard(SupportCardData card)
    {
        if (AddCardInternal(card))
            CardsChanged?.Invoke();
    }


    // Odemkne další slot pro karty v bitvě (výzkum).
    public void UnlockBattleSlot()
    {
        battleSlots++;
        CardsChanged?.Invoke();
    }


    // Přidání karty bez události, aby ji šlo volat z Awake.
    private bool AddCardInternal(SupportCardData card)
    {
        if (card == null || ownedCards.Contains(card))
            return false;

        ownedCards.Add(card);
        return true;
    }


    // ---------- Ukládání a načítání ----------

    [Serializable]
    public class CooldownSave
    {
        public string cardId;
        public int daysRemaining;
    }

    [Serializable]
    public class SaveData
    {
        public List<string> ownedCardIds = new List<string>();
        public List<CooldownSave> cooldowns = new List<CooldownSave>();
        public int battleSlots = 1;
    }


    // Vytvoří data k uložení. Vložíš je do svého Save/Load systému.
    public SaveData GetSaveData()
    {
        SaveData data = new SaveData();
        data.battleSlots = battleSlots;

        foreach (SupportCardData card in ownedCards)
            data.ownedCardIds.Add(card.Id);

        foreach (KeyValuePair<SupportCardData, int> pair in cooldowns)
        {
            data.cooldowns.Add(new CooldownSave
            {
                cardId = pair.Key.Id,
                daysRemaining = pair.Value
            });
        }

        return data;
    }


    // Obnoví stav ze savu.
    public void LoadSaveData(SaveData data)
    {
        if (data == null)
            return;

        ownedCards.Clear();
        cooldowns.Clear();

        battleSlots = Mathf.Max(1, data.battleSlots);

        foreach (string id in data.ownedCardIds)
        {
            SupportCardData card = FindCardById(id);

            if (card != null)
                AddCardInternal(card);
        }

        foreach (CooldownSave saved in data.cooldowns)
        {
            SupportCardData card = FindCardById(saved.cardId);

            if (card != null && saved.daysRemaining > 0)
                cooldowns[card] = saved.daysRemaining;
        }

        CardsChanged?.Invoke();
    }


    private SupportCardData FindCardById(string id)
    {
        foreach (SupportCardData card in allCards)
        {
            if (card != null && card.Id == id)
                return card;
        }

        Debug.LogWarning($"Karta s ID '{id}' není v seznamu allCards.");
        return null;
    }
}