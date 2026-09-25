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
    public void CloseCutBooster()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        FlowerClickMoveController.Instance.isCutActive = false;
    }
    public void GetBoosterData()
    {

        CloseCutBooster();
        if (infoPanel != null)
            infoPanel.SetActive(false);
        boosterCount--;

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        base.BoosterData();
    }

    public void ActiveCutBooster()
    {
        base.BoosterData();

        if (boosterOpenLevelIndex > GameData.LevelIndex) return;

            if (FlowerClickMoveController.Instance.isHaveEmptyColumn && boosterCount > 0)
        {
            isClickableButton = true;
            if (buttonImage != null) buttonImage.sprite = activeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(true);
        }
        else
        {
            isClickableButton = false;
            if (buttonImage != null) buttonImage.sprite = closeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
        }
    }
}