using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ArmyTooltipUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Ostatní systémy")]
    [SerializeField] private ArmyManager armyManager;

    [Header("Informační panel")]
    [SerializeField] private GameObject tooltipPanel;

    [Header("Texty")]
    [SerializeField] private TMP_Text ordinarySoldiersText;
    [SerializeField] private TMP_Text experiencedSoldiersText;
    [SerializeField] private TMP_Text woundedSoldiersText;
    [SerializeField] private TMP_Text availableSoldiersText;
    [SerializeField] private TMP_Text totalSoldiersText;

    private void Awake()
    {
        tooltipPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (armyManager != null)
            armyManager.ArmyChanged += UpdateTooltip;
    }

    private void OnDisable()
    {
        if (armyManager != null)
            armyManager.ArmyChanged -= UpdateTooltip;

        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    // Najetí kurzoru na text.
    public void OnPointerEnter(PointerEventData eventData)
    {
        UpdateTooltip();
        tooltipPanel.SetActive(true);
    }

    // Odjetí kurzoru z textu.
    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipPanel.SetActive(false);
    }

    // Aktualizace údajů v panelu.
    private void UpdateTooltip()
    {
        ordinarySoldiersText.text =
            $"{armyManager.OrdinarySoldiers:N0}";

        experiencedSoldiersText.text =
            $"{armyManager.ExperiencedSoldiers:N0}";

        woundedSoldiersText.text =
            $"{armyManager.WoundedSoldiers:N0}";

        availableSoldiersText.text =
            $"{armyManager.AvailableSoldiers:N0}";

        totalSoldiersText.text =
            $"{armyManager.TotalSoldiers:N0}";
    }
}