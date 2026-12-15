using TMPro;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TerrainTooltipUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Ikonka terénu")]
    [SerializeField] private Image terrainIcon;

    [Header("Informační panel")]
    [SerializeField] private GameObject tooltipPanel;

    [Header("Texty")]
    [SerializeField] private TMP_Text terrainNameText;
    [SerializeField] private TMP_Text bonusesText;
    [SerializeField] private TMP_Text penaltiesText;

    // Aktuálně zobrazený terén.
    private TerrainData currentTerrain;

    private void Awake()
    {
        HideTooltip();
    }

    // Nastavení terénu aktuální bitvy.
    public void SetTerrain(TerrainData terrain)
    {
        currentTerrain = terrain;

        HideTooltip();

        if (currentTerrain == null)
        {
            terrainIcon.sprite = null;
            terrainIcon.enabled = false;
            return;
        }

        terrainIcon.enabled = true;
        terrainIcon.sprite = currentTerrain.terrainIcon;

        terrainNameText.text = currentTerrain.terrainName;
        

        UpdateEffectsText();
    }

    // Najetí kurzorem na ikonku.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentTerrain == null)
            return;

        tooltipPanel.SetActive(true);
    }

    // Odjetí kurzorem z ikonky.
    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }

    private void OnDisable()
    {
        HideTooltip();
    }
    private void UpdateEffectsText()
    {
        StringBuilder bonuses = new StringBuilder();
        StringBuilder penalties = new StringBuilder();

        AppendEffects(
            currentTerrain.generalEffects,
            "Obecně",
            bonuses,
            penalties
        );

        AppendEffects(
            currentTerrain.attackEffects,
            "Při útoku",
            bonuses,
            penalties
        );

        AppendEffects(
            currentTerrain.defenseEffects,
            "Při obraně",
            bonuses,
            penalties
        );

        bonusesText.text = bonuses.Length > 0
            ? bonuses.ToString().TrimEnd()
            : "Žádné bonusy";

        penaltiesText.text = penalties.Length > 0
            ? penalties.ToString().TrimEnd()
            : "Žádné postihy";
    }
    private void AppendEffects(
        TerrainEffects group,
        string groupName,
        StringBuilder bonuses,
        StringBuilder penalties)
    {
        if (group == null || group.effects == null)
            return;

        foreach (TerrainEffect effect in group.effects)
        {
            if (effect == null || effect.value == 0)
                continue;

            string suffix =
                effect.valueType == EffectValueType.Percentage
                    ? "%"
                    : "";

            string prefix = groupName == "Obecně"
                ? ""
                : $"{groupName}: ";

            string effectText =
                $"{prefix}{effect.effectName} " +
                $"{effect.value:+0.##;-0.##;0}{suffix}";

            if (effect.category == EffectCategory.Bonus)
            {
                bonuses.AppendLine(effectText);
            }
            else
            {
                penalties.AppendLine(effectText);
            }
        }
    }
}