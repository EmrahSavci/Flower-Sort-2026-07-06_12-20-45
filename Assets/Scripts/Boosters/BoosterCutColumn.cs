using UnityEngine;

public class BoosterCutColumn : BoosterBase, IBooster
{
    [SerializeField] private GameObject infoPanel;

    private void OnEnable()
    {
        if (FlowerClickMoveController.Instance != null)
        {
            FlowerClickMoveController.Instance.OnCutBooster -= GetBoosterData;
            FlowerClickMoveController.Instance.OnCutBooster += GetBoosterData;
        }
    }

    private void OnDisable()
    {
        if (FlowerClickMoveController.Instance != null)
            FlowerClickMoveController.Instance.OnCutBooster -= GetBoosterData;
    }

    private void Start()
    {
        boosterButton = GetComponent<UnityEngine.UI.Button>();

        boosterButton.onClick.AddListener(UseBooster);

        OnEnable();
        base.BoosterData();

        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton)
            return;

        if (FlowerClickMoveController.Instance == null)
            return;
        // Başka booster aktifse burada engelleyebilirsin.
        FlowerClickMoveController.Instance.ActivateCutBooster();

        if (infoPanel != null)
            infoPanel.SetActive(true);

       
        
    }

    public void GetBoosterData()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
        boosterCount--;

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        base.BoosterData();
    }
}