using System;
using UnityEngine;

public class BoosterBackMove : BoosterBase,IBooster
{

    [SerializeField] private bool isClickable = false;
    public void UseBooster()
    {
        if (!isClickable || boosterCount <= 0)
            return;

        boosterCount--;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        FlowerClickMoveController.Instance.BackMoveFlower();

        GetData();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Clickable(false);
        boosterButton.onClick.AddListener(UseBooster);
    }
    public void Clickable(bool enable)
    {
        isClickable = enable;
        boosterButton.interactable = enable;
        if (boosterCount <= 0 || !isClickable)
            buttonImage.sprite = passiveSprite;
        else if (boosterCount >= 1 && isClickable)
            buttonImage.sprite = activeSprite;
    }
    void GetData()
    {
        base.BoosterData();
    }
}
