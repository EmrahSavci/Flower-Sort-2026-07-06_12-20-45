using UnityEngine;

public class BoosterAddMove : BoosterBase, IBooster
{

    public int maxMoveCount;
    

    [SerializeField] private int rewardMoveCount=5;
    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton)
            return;

        if (FlowerClickMoveController.Instance == null)
            return;

        GetBoosterData();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boosterButton.onClick.AddListener(UseBooster);
        
    }

    public void GetBoosterData()
    {

       
        boosterCount--;

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);

        base.BoosterData();

        LevelLoader.Instance.AddMoved(rewardMoveCount);
    }
    public void ControllBooster(int currentMoveCount)
    {
        if (boosterOpenLevelIndex > GameData.LevelIndex) return;

        if (currentMoveCount <= 5)

        {
            isClickableButton = true;
            if (buttonImage != null) buttonImage.sprite = activeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(true);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
        }
        else
        {
            isClickableButton = false;
            if (buttonImage != null) buttonImage.sprite = closeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
        }
        if (boosterCount <= 0)
        {
            isClickableButton = false;
            if (buttonImage != null) buttonImage.sprite = passiveSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(true);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
        }
    }
}
