
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattlePointButtonSpawner : MonoBehaviour
{
    [Header("Battle Points")]
    [SerializeField] private Transform battlePointsParent;

    [Header("UI")]
    [SerializeField] private GameObject battleButtonPrefab;
    [SerializeField] private RectTransform buttonContainer;
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private BattlePanelUI battlePanelUI;

    [Header("Obrázky tlačítek")]
    [SerializeField] private Sprite attackSprite;
    [SerializeField] private Sprite defenseSprite;

    [Header("Camera")]
    [SerializeField] private Camera worldCamera;

    [Header("Settings")]
    [SerializeField] private bool clearPreviousButtons = true;

    private Dictionary<BattlePoint, GameObject> battleButtons =
        new Dictionary<BattlePoint, GameObject>();


    private void Start()
    {
        GenerateButtons();
    }


    // Vytvoří skrytá tlačítka na všech BattlePointech.
    public void GenerateButtons()
    {
        if (battlePointsParent == null ||
            battleButtonPrefab == null ||
            buttonContainer == null ||
            targetCanvas == null)
        {
            Debug.LogWarning(
                "BattlePointButtonSpawner nemá přiřazené všechny objekty."
            );

            return;
        }

        if (worldCamera == null)
            worldCamera = Camera.main;

        if (worldCamera == null)
            return;

        if (clearPreviousButtons)
        {
            for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(buttonContainer.GetChild(i).gameObject);
            }

            battleButtons.Clear();
        }

        Camera uiCamera =
            targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : targetCanvas.worldCamera;

        foreach (Transform pointTransform in battlePointsParent)
        {
            BattlePoint point =
                pointTransform.GetComponent<BattlePoint>();

            if (point == null)
                continue;

            Vector3 screenPosition =
                worldCamera.WorldToScreenPoint(point.transform.position);

            if (screenPosition.z <= 0)
                continue;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                buttonContainer,
                screenPosition,
                uiCamera,
                out Vector2 localPosition))
            {
                continue;
            }

            GameObject newButton = Instantiate(
                battleButtonPrefab,
                buttonContainer
            );

            RectTransform buttonRect =
                newButton.GetComponent<RectTransform>();

            Button button =
                newButton.GetComponent<Button>();

            if (buttonRect == null || button == null)
            {
                Destroy(newButton);
                continue;
            }

            buttonRect.anchoredPosition = localPosition;

            newButton.SetActive(false);

            battleButtons.Add(point, newButton);
        }

        Debug.Log(
            "Připraveno tlačítek BattlePointů: " +
            battleButtons.Count
        );
    }


    // Zobrazí tlačítko a nastaví jeho obrázek.
    public void ShowButton(BattleData battle)
    {
        if (battle == null)
            return;

        BattlePoint point = battle.Point;

        if (!battleButtons.TryGetValue(
            point, out GameObject buttonObject))
        {
            Debug.LogWarning(
                "Pro tento BattlePoint nebylo nalezeno tlačítko."
            );

            return;
        }

        Button button = buttonObject.GetComponent<Button>();
        Image buttonImage = buttonObject.GetComponent<Image>();

        if (buttonImage == null)
        {
            Debug.LogWarning(
                "BattleButton prefab nemá Image komponentu."
            );

            return;
        }

        // Nastavení obrázku podle typu bitvy.
        if (battle.Type == BattleType.Attack)
        {
            buttonImage.sprite = attackSprite;
        }
        else
        {
            buttonImage.sprite = defenseSprite;
        }

        buttonImage.preserveAspect = true;

        // Přiřazení otevření příslušné bitvy.
        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => battlePanelUI.OpenPanel(battle)
        );

        buttonObject.SetActive(true);
    }


    // Skryje tlačítko po skončení bitvy.
    public void HideButton(BattlePoint point)
    {
        if (point != null &&
            battleButtons.TryGetValue(point, out GameObject button))
        {
            button.SetActive(false);
        }
    }
}
