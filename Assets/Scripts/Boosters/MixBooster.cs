using System;
using UnityEngine;
using UnityEngine.UI;

public class MixBooster : BoosterBase,IBooster
{
    [SerializeField] private GameObject infoPanel;
    void OnEnable()
    {
        if (FlowerClickMoveController.Instance != null)
        {
            FlowerClickMoveController.Instance.OnMixBooster -= GetBoosterData;
            FlowerClickMoveController.Instance.OnMixBooster += GetBoosterData;
        }

    }
    void OnDisable()
    {
        if (FlowerClickMoveController.Instance != null)
            FlowerClickMoveController.Instance.OnMixBooster -= GetBoosterData;
    }
    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton) 
            return;

       
        if (FlowerClickMoveController.Instance == null) return;
        if (infoPanel != null) infoPanel.SetActive(true);
        FlowerClickMoveController.Instance.isMixActive = true;
        boosterCount--;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
    }

    void Start()
    {
        

        boosterButton.onClick.AddListener(UseBooster);
        OnEnable();
        GetBoosterData();
    }
    
    public void GetBoosterData()
    {
        
        if (infoPanel != null) infoPanel.SetActive(false);
        base.BoosterData();
    }
    public void CloseMixBooster()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
        FlowerClickMoveController.Instance.isMixActive = false;
    }
}
