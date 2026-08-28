using System;
using UnityEngine;
using UnityEngine.UI;

public class MixBooster : BoosterBase,IBooster
{
    [SerializeField] private GameObject infoPanel;
    void OnEnable()
    {
        FlowerClickMoveController.Instance.OnMixBooster += GetBoosterData;

    }
    void OnDisable()
    {
        FlowerClickMoveController.Instance.OnMixBooster -= GetBoosterData;
    }
    public void UseBooster()
    {
        if(boosterCount <=0) 
            return;

       
        infoPanel.SetActive(true);
        FlowerClickMoveController.Instance.isMixActive = true;
        boosterCount--;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
    }

    void Start()
    {
        boosterButton = GetComponent<Button>();

        boosterButton.onClick.AddListener(UseBooster);
        GetBoosterData();
    }
    
    public void GetBoosterData()
    {
        
        infoPanel.SetActive(false);
        base.BoosterData();
    }
}
