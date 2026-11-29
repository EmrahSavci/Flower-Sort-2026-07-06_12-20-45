using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelFlow : MonoBehaviour
{
    [SerializeField] private LevelLoader loader;
    [SerializeField] private FirstGameTutorial firstGameTutorial;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameIn;
    [SerializeField] private GameObject[] legacyMenu;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject failedPanel;
    [SerializeField] private GameObject confettiRoot;
    [SerializeField] private CanvasGroup gameInput;

    [SerializeField] private CanvasGroup loadingPanel;
    [SerializeField] private LoadingText loadingPanelText;
    [SerializeField] private TextMeshProUGUI menuCoinText;
    [SerializeField] private TextMeshProUGUI gameInCoinText;
    [SerializeField] private TextMeshProUGUI menuLevelText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private CoinEarnAnimation coinEarnAnimation;
    [SerializeField] private RectTransform coinAnimationStartPos;
    [SerializeField] private Button nextButton;
    [SerializeField] private TextMeshProUGUI levelEarnCoinText;
    [SerializeField] private settings settingsPanel;
    [SerializeField] private BoosterBuyPanel boosterPanel;
    [SerializeField] private float confettiDelay = 2f;
    [Header("Ads")]
    [SerializeField] private AdMobController adController;
    [SerializeField] private AdMobBanner bannerAds;
    [SerializeField] private AdMobInterstitial interstitialAds;
    [SerializeField] private AdMobRewarded rewardedAds;
    [SerializeField] private Button doubleRewardButton;
    [SerializeField] private TextMeshProUGUI doubleRewardLabel;
    [SerializeField] private int levelRewardCoins = 100;

    [Header("Earn Coin Panel")]
    [SerializeField] private GameObject earnCoinPanel;
    [SerializeField] private TextMeshProUGUI earnCoinText;
    [SerializeField] private RectTransform rewardCoinSpawnPos; 
    [SerializeField] private Button earnCoinButton;
    [SerializeField] private int earnCoinAmount;
    [Header("Loading Screen")]
    [SerializeField] private CanvasGroup loadingSceneCanvas;
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private float loadingSceneDuration = 2f;
    [SerializeField] private LoadingText loadingText;
    [SerializeField] private GameObject levelInfoArea;
    [SerializeField] private GameObject topPanel;
    [SerializeField] private int rewardCoin;
    private sealed class RewardClaim { public int amount; public bool claimed; public bool pending; }
    private RewardClaim rewardClaim;
    public bool startingLevel;
    private int startRequest;
    private bool running;
    private bool isLoading;
    private bool completed;
    private Coroutine celebration;
    private void OnEnable()
    {
        loader.LevelCompleted += OnLevelCompleted;
        loader.LevelFailed += OnLevelFailed;
        GameData.Changed += RefreshMenu;
        if (rewardedAds != null) rewardedAds.AvailabilityChanged += RefreshRewardButton;
        if (doubleRewardButton != null) doubleRewardButton.onClick.AddListener(WatchAdForDoubleReward);
        if(earnCoinButton != null) earnCoinButton.onClick.AddListener(WacthEarnCoinReward);
    }

   
    private void OnDisable()
    {
        loader.LevelCompleted -= OnLevelCompleted;
        loader.LevelFailed -= OnLevelFailed;
        GameData.Changed -= RefreshMenu;
        if (rewardedAds != null) rewardedAds.AvailabilityChanged -= RefreshRewardButton;
        if (doubleRewardButton != null) doubleRewardButton.onClick.RemoveListener(WatchAdForDoubleReward);
        if (earnCoinButton != null) earnCoinButton.onClick.RemoveListener(WacthEarnCoinReward);
    }
    private void Start() { 
       
       LoadingScene();
        levelEarnCoinText.text =levelRewardCoins.ToString();
    }
    async void LoadingScene()
    {
        loadingText.AnimateLoadingText();
        if (loadingSceneCanvas != null)
        {
            loadingSceneCanvas.alpha = 1f;
            loadingSceneCanvas.interactable = true;
            loadingSceneCanvas.blocksRaycasts = true;
        }
        if (loadingSlider != null) loadingSlider.value = 0f;
        LeanTween.value(0f, 1f, loadingSceneDuration).setOnUpdate((float value) =>
        {
            loadingSlider.value = value;
        });
        await UniTask.WaitUntil(() => loadingSlider.value >= 1f);
        if (loadingSceneCanvas != null)
        {
            LeanTween.value(1f, 0f, 1f).setOnUpdate((float value) =>
            {
                loadingSceneCanvas.alpha =value;
            }).setOnComplete(() =>
            {
                loadingSceneCanvas.interactable = false;
                loadingSceneCanvas.blocksRaycasts = false;
            });
        }
        ShowMenu();
        if (firstGameTutorial != null && firstGameTutorial.ShouldStart)
            PlaySavedLevel();
    }
    public void RefreshMenu()
    {
        menuCoinText.text = GameData.Coin.ToString();
        if (gameInCoinText != null) gameInCoinText.text = GameData.Coin.ToString();
        menuLevelText.text = "Level " + GameData.LevelIndex;
    }
    private void ClearOverlays()
    {
        if (celebration != null) { StopCoroutine(celebration); celebration = null; }
        completePanel.SetActive(false);
        failedPanel.SetActive(false);
        foreach (var p in confettiRoot.GetComponentsInChildren<ParticleSystem>(true))
            p.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        confettiRoot.SetActive(false);
        if (settingsPanel != null) settingsPanel.Close();
        if (boosterPanel != null) boosterPanel.Close();
    }
    public void ShowMenu()
    {
        if (adController != null && adController.FullScreenBusy) return;
        // Menüye dönmek başarısızlık değildir; yalnızca analitik denemesini kapat.
        LevelProgressionAnalytics.Abandon();
        if (firstGameTutorial != null) firstGameTutorial.Cancel();
        startRequest++;
        startingLevel = false;
        // YENI: Ana menuye donuldugunde banner gizlenir.
        if (bannerAds != null) bannerAds.Hide();
        running = false;
        ClearOverlays();
        if (FlowerClickMoveController.Instance != null) FlowerClickMoveController.Instance.ResetForLevel();
        gameIn.SetActive(false);
        levelInfoArea.SetActive(false);
        foreach (var old in legacyMenu) if(old != null) old.SetActive(false);
        mainMenu.SetActive(true);
        topPanel.SetActive(true);
        RefreshMenu();
    }
    public async void PlaySavedLevel()
    {
        if ( running || (adController != null && adController.FullScreenBusy) || !loader.HasLevel(GameData.LevelIndex)) return;
        startingLevel = true;
        int request = ++startRequest;
        isLoading = false;
        ShowLoadingPanel();
        await UniTask.WaitWhile(() => !isLoading);
        if (this == null || request != startRequest) return;
        //startingLevel = false;
        if (running || !loader.HasLevel(GameData.LevelIndex)) return;
        ClearOverlays();
        mainMenu.SetActive(false);
        foreach (var old in legacyMenu) if(old != null) old.SetActive(false);
        gameIn.SetActive(true);
        gameInput.interactable = true;
        gameInput.blocksRaycasts = true;
        completed = false;
        rewardClaim = null;
        
        RefreshRewardButton();
        bool tutorial = firstGameTutorial != null && firstGameTutorial.ShouldStart;
        if (tutorial) { running = true; firstGameTutorial.Begin(loader, this); }
        else running = loader.LoadLevel(GameData.LevelIndex);
        foreach(var booster in gameIn.GetComponentsInChildren<BoosterBase>(true)) booster.BoosterData();
        if (!running) ShowMenu();
      // YENI: Level veya tutorial oynanirken banner gosterilir.
        else if (bannerAds != null) bannerAds.Show();
        
    }
    public void FinishTutorial()
    {
        running = false;
        PlaySavedLevel();
    }
    void ShowLoadingPanel()
    {
        loadingPanel.interactable = true;
        loadingPanel.blocksRaycasts = true;
        loadingPanelText.AnimateLoadingText();
        LeanTween.value(loadingPanel.alpha, 1f, 0.5f).setOnUpdate((float alpha) => {
            loadingPanel.alpha = alpha;
        }).setOnComplete(()=>
        {
            LeanTween.value(loadingPanel.alpha, 0f, 0.5f).setOnUpdate((float alpha) =>
            {
                loadingPanel.alpha = alpha;
            }).setDelay(2f);
            loadingPanel.interactable = false;
            loadingPanel.blocksRaycasts = false;
            isLoading = true;
            levelInfoArea.SetActive(true);
            topPanel.SetActive(true);
        });
         
    }
    public async void OnLevelCompleted()
    {
        if (firstGameTutorial != null && firstGameTutorial.IsActive) return;
        if (!running || completed) return;
        completed = true;
        gameInput.interactable = false;
        gameInput.blocksRaycasts = false;
        rewardClaim = new RewardClaim { amount = Mathf.Max(0, levelRewardCoins) };
        startingLevel = false;
        rewardText.text = rewardClaim.amount.ToString();
        topPanel.SetActive(false);
        celebration = StartCoroutine(Celebrate());
    }
    private void OnLevelFailed()
    {
        if (!running || completed) return;
        completed = true;
        gameInput.interactable = false;
        gameInput.blocksRaycasts = false;
        failedPanel.transform.SetAsLastSibling();
        failedPanel.SetActive(true);

        SoundManager.Instance.PlayLoseSound();
    }

    private IEnumerator Celebrate()
    {
        confettiRoot.SetActive(true);
        foreach (var t in confettiRoot.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
        foreach (var p in confettiRoot.GetComponentsInChildren<ParticleSystem>(true))
        {
            p.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            p.Play(false);
        }
        if (SoundManager.Instance != null) SoundManager.Instance.PlayWinSound();
        yield return new WaitForSecondsRealtime(confettiDelay);
        bool adClosed = false;
        if (interstitialAds != null && interstitialAds.TryShowAfterLevel(loader.CurrentLevelIndex, () => adClosed = true))
            yield return new WaitUntil(() => adClosed);
        if (!running || !completed) yield break;
       // completePanel.transform.SetAsLastSibling();
        completePanel.SetActive(true);
        RefreshRewardButton();
        celebration = null;
        
        
       
        RefreshRewardButton();
        nextButton.interactable = loader.HasLevel(loader.CurrentLevelIndex + 1);
    }
    public void NextLevel()
    {
        // YENI: Odullu reklam bitmeden yeni levele ve odul animasyonuna gecme.
        if (adController != null && adController.FullScreenBusy) return;
        if (rewardClaim != null && rewardClaim.pending) return;
        coinEarnAnimation.Play(
            rewardCoin,
            coinAnimationStartPos,
            async () =>
            {
                GameData.AddCoins(rewardClaim.amount);
                await UniTask.Delay(1000);
                if (startingLevel || (adController != null && adController.FullScreenBusy) || !completed || !completePanel.activeSelf || !loader.HasLevel(loader.CurrentLevelIndex + 1)) return;
                GameData.SetLevel(loader.CurrentLevelIndex + 1);
                running = false;
                PlaySavedLevel();
            }
        );
        
    }
    public void ReplayLevel()
    {
        
        running = false;
        startingLevel = false;
        PlaySavedLevel();
    }
    private void RefreshRewardButton()
    {
        bool ready = rewardedAds != null && rewardedAds.IsReady;
        if (earnCoinButton != null) earnCoinButton.interactable = ready;
        bool available = completed && rewardClaim != null && !rewardClaim.claimed && !rewardClaim.pending;
        if (doubleRewardButton != null) doubleRewardButton.interactable = available && ready;
        if (doubleRewardLabel != null)
            doubleRewardLabel.text = rewardClaim != null && rewardClaim.claimed ? "Reward Claimed" :
                (rewardClaim != null && rewardClaim.pending ? "Please Wait" :
                (ready ? "Get +" + (rewardClaim != null ? rewardClaim.amount : levelRewardCoins) + " Coins" : "Ad Unavailable"));
    }
    public void WatchAdForDoubleReward()
    {
        if (!completed || !completePanel.activeInHierarchy || rewardClaim == null || rewardClaim.claimed || rewardClaim.pending || rewardedAds == null || !rewardedAds.IsReady) return;
        var claim = rewardClaim;
        claim.pending = true;
        bool started = rewardedAds.TryShow(() =>
        {
            if (claim.claimed) return;
            claim.claimed = true;
            // YENI: Odul reklam onayinda kaydolur; gorsel animasyona bagli degildir.
            GameData.AddCoins(claim.amount);
            if (this != null && coinEarnAnimation != null)
                coinEarnAnimation.Play(rewardCoin, coinAnimationStartPos, () => { });
            if (this != null && ReferenceEquals(rewardClaim, claim))
            {
                rewardText.text = (claim.amount * 2).ToString();
                RefreshRewardButton();
            }
        }, () =>
        {
            claim.pending = false;
            if (this != null) RefreshRewardButton();
        });
        if (!started) claim.pending = false;
        RefreshRewardButton();
    }
    public void WacthEarnCoinReward()
    {
        // AdMob odul onayinda sabit altin miktarini bir kez kaydet.
        if (rewardedAds == null || !rewardedAds.IsReady) { RefreshRewardButton(); return; }
        int amount = earnCoinAmount;
        if (earnCoinButton != null) earnCoinButton.interactable = false;
        bool started = rewardedAds.TryShow(() =>
        {
            GameData.AddCoins(amount);
            if (this != null && coinEarnAnimation != null)
                coinEarnAnimation.Play(rewardCoin, rewardCoinSpawnPos, () => { });
        }, () => { if (this != null) RefreshRewardButton(); });
        if (!started) RefreshRewardButton();
    }
}
