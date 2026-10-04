using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBase : MonoBehaviour
{
    [Header("Referances")]

    public bool isClickableButton = false;
    public Button boosterButton;
    public Image buttonImage;
    public Sprite passiveSprite;
    public Sprite activeSprite;
    public Sprite closeSprite;
    public TextMeshProUGUI boosterCountText;

    public GameObject boosterCountTextArea;
    public GameObject boosterMoneyarea;
    public GameObject boosterOpenLevelArea;

    public TextMeshProUGUI boosterOpenLevelText;
    [Space(10)]
    [Header("Settings")]
    public int boosterCount;
    public int boosterBuyMoneyAmount = 100;
    public int boosterOpenLevelIndex = 1;
    public bool isBoosterOpen = false;
    public string boosterDataKey;

   
    [Header("Purchase Panel")]
    public BoosterBuyPanel purchasePanel;
    public string purchaseTitle;
    [TextArea] public string purchaseDescription;
    public bool isPurchased;
    // Returns true when this click is handled by the purchase flow.
    protected bool OpenPurchaseIfEmpty()
    {
        if (boosterCount > 0) return false;
        if (purchasePanel != null && isPurchased) purchasePanel.Show(this);
        return true;
    }

    public void AddPurchasedBooster()
    {
        boosterCount = Mathf.Max(0, PlayerPrefs.GetInt(boosterDataKey, boosterCount)) + 1;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        PlayerPrefs.Save();
        BoosterData();
    }

    public virtual void BoosterData()
    {
        boosterCount = PlayerPrefs.GetInt(boosterDataKey, boosterCount);
        if (boosterCountText != null) boosterCountText.text = boosterCount.ToString();
        if(boosterOpenLevelIndex>GameData.LevelIndex)
        {
            if (boosterOpenLevelText != null) boosterOpenLevelText.text = $"Lvl {boosterOpenLevelIndex}";
            if (buttonImage != null) buttonImage.sprite = passiveSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(true);
            isClickableButton = false;
            isPurchased = false;
            return;
        }
        
        if (boosterCount <= 0)
        {
            if (buttonImage != null) buttonImage.sprite = passiveSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(true);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
            isClickableButton = false;
            isPurchased = true;
        }
            
        else
        {
            if (buttonImage != null) buttonImage.sprite = activeSprite;
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(true);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
            isClickableButton = true;
            isPurchased = false;
        }
         if(boosterOpenLevelIndex==GameData.LevelIndex && !isBoosterOpen)
        {
            isBoosterOpen = true;
            LevelLoader.Instance.ShowNewBooster(activeSprite, purchaseTitle);
        }
            
    }
}
