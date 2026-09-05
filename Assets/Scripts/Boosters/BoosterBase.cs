using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBase : MonoBehaviour
{
    [Header("Referances")]
    public Button boosterButton;
    public Image buttonImage;
    public Sprite passiveSprite;
    public Sprite activeSprite;
    public Sprite closeSprite;
    public TextMeshProUGUI boosterCountText;

    public GameObject boosterCountTextArea;
    public GameObject boosterMoneyarea;
    public GameObject boosterOpenLevelArea;
    [Space(10)]
    [Header("Settings")]
    public int boosterCount;
    public int boosterBuyMoneyAmount = 100;
    public int boosterOpenLevelIndex = 1;
    
    public string boosterDataKey;

   
    public void BoosterData()
    {
        boosterCount = PlayerPrefs.GetInt(boosterDataKey, 1);
        boosterCountText.text = boosterCount.ToString();
        if(boosterOpenLevelIndex<PlayerPrefs.GetInt("LevelIndex",0))
        {
            buttonImage.sprite = closeSprite;
            boosterCountTextArea.SetActive(false);
            boosterMoneyarea.SetActive(false);
            boosterOpenLevelArea.SetActive(true);
            return;
        }
        
        if (boosterCount <= 0)
        {
            buttonImage.sprite = passiveSprite;
            boosterCountTextArea.SetActive(false);
            boosterMoneyarea.SetActive(true);
            boosterOpenLevelArea.SetActive(false);
        }
            
        else
        {
            buttonImage.sprite = activeSprite;
            boosterCountTextArea.SetActive(true);
            boosterMoneyarea.SetActive(false);
            boosterOpenLevelArea.SetActive(false);
        }
           
    }
}
