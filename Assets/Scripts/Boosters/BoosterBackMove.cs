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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boosterButton = GetComponent<UnityEngine.UI.Button>();
        BoosterData();
        Clickable(false);
        boosterButton.onClick.AddListener(UseBooster);
    }
    public void Clickable(bool enable)
    {
        isClickable = enable;
        if (!isClickableButton)
            buttonImage.sprite = closeSprite;
        else if (boosterCount <= 0 || !isClickable)
            buttonImage.sprite = passiveSprite;
        else if (boosterCount >= 1 && isClickable)
            buttonImage.sprite = activeSprite;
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
