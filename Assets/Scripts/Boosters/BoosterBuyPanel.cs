using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBuyPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private TextMeshProUGUI price;
    [SerializeField] private int boosterBuyPrice = 100;
    [SerializeField] private Image boosterIcon;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button watchAdButton;
    [SerializeField] private TextMeshProUGUI watchAdLabel;
    [SerializeField] private AdMobRewarded rewardedAds;
    private BoosterBase selectedBooster;
    private bool rewardPending;
    private int presentation;

    private void OnEnable()
    {
        buyButton.onClick.AddListener(BuySelected);
        closeButton.onClick.AddListener(Close);
        if (watchAdButton != null) watchAdButton.onClick.AddListener(WatchAdForSelected);
        if (rewardedAds != null) rewardedAds.AvailabilityChanged += RefreshButtons;
        GameData.Changed += RefreshButtons;
        RefreshButtons();
    }
    private void OnDisable()
    {
        buyButton.onClick.RemoveListener(BuySelected);
        closeButton.onClick.RemoveListener(Close);
        if (watchAdButton != null) watchAdButton.onClick.RemoveListener(WatchAdForSelected);
        if (rewardedAds != null) rewardedAds.AvailabilityChanged -= RefreshButtons;
        GameData.Changed -= RefreshButtons;
        selectedBooster = null;
    }
    public void Show(BoosterBase booster)
    {
        if (booster == null || rewardPending) return;
        presentation++;
        selectedBooster = booster;
        title.text = booster.purchaseTitle;
        description.text = booster.purchaseDescription;
        price.text = booster.boosterBuyMoneyAmount.ToString();
        boosterBuyPrice = booster.boosterBuyMoneyAmount;
        boosterIcon.sprite = booster.activeSprite;
        boosterIcon.preserveAspect = true;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        RefreshButtons();
    }
    private void RefreshButtons()
    {
        buyButton.interactable = selectedBooster != null && !rewardPending && GameData.Coin >= boosterBuyPrice;
        closeButton.interactable = !rewardPending;
        bool ready = rewardedAds != null && rewardedAds.IsReady;
        if (watchAdButton != null) watchAdButton.interactable = selectedBooster != null && !rewardPending && ready;
        if (watchAdLabel != null) watchAdLabel.text = rewardPending ? "Please Wait" : (ready ? "Watch Ads" : "Ad Unavailable");
    }
    public void BuySelected()
    {
        if (rewardPending || selectedBooster == null || !gameObject.activeInHierarchy || GameData.Coin < boosterBuyPrice) return;
        GameData.SpendCoins(boosterBuyPrice);
        selectedBooster.AddPurchasedBooster();
        Close();
    }
    public void WatchAdForSelected()
    {
        if (rewardPending || selectedBooster == null || !gameObject.activeInHierarchy || rewardedAds == null || !rewardedAds.IsReady) return;
        var target = selectedBooster;
        var key = target.boosterDataKey;
        int stockBefore = target.boosterCount;
        int request = presentation;
        bool granted = false;
        rewardPending = true;
        bool started = rewardedAds.TryShow(() =>
        {
            if (granted) return;
            granted = true;
            if (target != null) target.AddPurchasedBooster();
            else
            {
                PlayerPrefs.SetInt(key, Mathf.Max(0, PlayerPrefs.GetInt(key, stockBefore)) + 1);
                PlayerPrefs.Save();
            }
            if (this != null && presentation == request)
            {
                rewardPending = false;
                Close();
            }
        }, () =>
        {
            if (this == null || presentation != request) return;
            rewardPending = false;
            RefreshButtons();
        });
        if (!started) rewardPending = false;
        RefreshButtons();
    }
    public void Close()
    {
        if (rewardPending) return;
        selectedBooster = null;
        gameObject.SetActive(false);
    }
}
