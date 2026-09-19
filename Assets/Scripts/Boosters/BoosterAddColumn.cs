using UnityEngine;
using UnityEngine.UI;

public class BoosterAddColumn : BoosterBase,IBooster
{
    
    public void UseBooster()
    {
        if(boosterCount<=0 || !isClickableButton) return;

        
        boosterCount--;
        
        
        LevelLoader.Instance.AddExtraColumn();

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);

        GetBoosterData();
    }

    void Start()
    {
        

        boosterButton.onClick.AddListener(UseBooster);

        GetBoosterData();
    }
   public  void GetBoosterData()
    {
       base.BoosterData();


    }
}
