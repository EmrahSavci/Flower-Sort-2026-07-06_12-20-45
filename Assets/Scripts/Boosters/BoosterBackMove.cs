using System;
using UnityEngine;

public class BoosterBackMove : BoosterBase,IBooster
{

    [SerializeField] private bool isClickable = false;
    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton) return;
        if (!isClickable)
            return;

        boosterCount--;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        FlowerClickMoveController.Instance.BackMoveFlower();
      
        GetData();

        buttonImage.sprite = closeSprite;
        isPurchased = false;
        if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
        if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
        if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        BoosterData();
        Clickable(false);
        boosterButton.onClick.AddListener(UseBooster);
    }
    public void Clickable(bool enable)
    {
        isClickable = enable;
        if (boosterOpenLevelIndex > GameData.LevelIndex) return;
        if (!isClickable)
        {
            buttonImage.sprite = closeSprite;
           isPurchased = false;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
        }
            
        else if (boosterCount <= 0 || !isClickable)
        {
            buttonImage.sprite = passiveSprite;
            isPurchased = true;
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(true);
        }
           
        else if (boosterCount >= 1 && isClickable)
        {
            buttonImage.sprite = activeSprite;
            isPurchased = false;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(true);
        }
           
    }
    public override void BoosterData()
    {
        base.BoosterData();
        
    }

    void GetData()
    {
        BoosterData();
    }
}
