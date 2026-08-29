using UnityEngine;

public class BoosterCutColumn : BoosterBase, IBooster
{
    [SerializeField] private GameObject infoPanel;

    private void OnEnable()
    {
        if (FlowerClickMoveController.Instance != null)
            FlowerClickMoveController.Instance.OnCutBooster += GetBoosterData;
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

        GetBoosterData();

        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    public void UseBooster()
    {
        if (boosterCount <= 0)
            return;

        if (FlowerClickMoveController.Instance == null)
            return;
        FlowerClickMoveController.Instance.OnCutBooster += GetBoosterData;
        // Başka booster aktifse burada engelleyebilirsin.
        FlowerClickMoveController.Instance.ActivateCutBooster();

        if (infoPanel != null)
            infoPanel.SetActive(true);

        // Senin MixBooster sisteminle aynı mantık:
        // booster tıklandığı anda miktarı düşürüyoruz.
        boosterCount--;

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
    }

    public void GetBoosterData()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        base.BoosterData();
    }
}