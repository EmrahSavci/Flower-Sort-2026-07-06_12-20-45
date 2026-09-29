using UnityEngine;
using UnityEngine.UI;

public class BoosterAddColumn : BoosterBase,IBooster
{
    [SerializeField] private BoosterCutColumn cutBooster;
    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton)
            return;

        if (boosterCount<=0 || !isClickableButton || LevelLoader.Instance == null || !LevelLoader.Instance.CanAddExtraColumn) return;

        
        boosterCount--;
        
        
        LevelLoader.Instance.AddExtraColumn();

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);

        GetBoosterData();

        cutBooster.ActiveCutBooster();
    }

    void Start()
    {
        

        boosterButton.onClick.AddListener(UseBooster);

        GetBoosterData();
        
    }
   public  void GetBoosterData()
    {
       BoosterData();


    }

    public override void BoosterData()
    {
        base.BoosterData();
        bool hasSpace = LevelLoader.Instance == null || LevelLoader.Instance.CanAddExtraColumn;
        if (boosterButton != null) boosterButton.interactable = hasSpace;
        if (!hasSpace)
        {
            isClickableButton = false;
            if (buttonImage != null) buttonImage.sprite = closeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);

        }
    }
}
