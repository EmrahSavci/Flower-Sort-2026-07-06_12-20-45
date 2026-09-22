using Cysharp.Threading.Tasks;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelFlow : MonoBehaviour
{
    [SerializeField] private LevelLoader loader;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameIn;
    [SerializeField] private GameObject[] legacyMenu;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject confettiRoot;
    [SerializeField] private CanvasGroup gameInput;

    [SerializeField] private CanvasGroup loadingPanel;
    [SerializeField] private TextMeshProUGUI menuCoinText;
    [SerializeField] private TextMeshProUGUI menuLevelText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private Button nextButton;
    [SerializeField] private settings settingsPanel;
    [SerializeField] private BoosterBuyPanel boosterPanel;
    [SerializeField] private float confettiDelay = 2f;
    private bool running;
    private bool isLoading;
    private bool completed;
    private Coroutine celebration;
    private void OnEnable()
    {
        loader.LevelCompleted += OnLevelCompleted;
        GameData.Changed += RefreshMenu;
    }
    private void OnDisable()
    {
        loader.LevelCompleted -= OnLevelCompleted;
        GameData.Changed -= RefreshMenu;
    }
    private void Start() { ShowMenu(); }
    public void RefreshMenu()
    {
        menuCoinText.text = GameData.Coin.ToString();
        menuLevelText.text = "Level " + GameData.LevelIndex;
    }
    private void ClearOverlays()
    {
        if (celebration != null) { StopCoroutine(celebration); celebration = null; }
        completePanel.SetActive(false);
        foreach (var p in confettiRoot.GetComponentsInChildren<ParticleSystem>(true))
            p.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        confettiRoot.SetActive(false);
        if (settingsPanel != null) settingsPanel.Close();
        if (boosterPanel != null) boosterPanel.Close();
    }
    public void ShowMenu()
    {
        running = false;
        ClearOverlays();
        if (FlowerClickMoveController.Instance != null) FlowerClickMoveController.Instance.ResetForLevel();
        gameIn.SetActive(false);
        foreach (var old in legacyMenu) if(old != null) old.SetActive(false);
        mainMenu.SetActive(true);
        RefreshMenu();
    }
    public async void PlaySavedLevel()
    {   isLoading = false;
        ShowLoadingPanel();
        await UniTask.WaitWhile(() => !isLoading);
        if (running || !loader.HasLevel(GameData.LevelIndex)) return;
        ClearOverlays();
        mainMenu.SetActive(false);
        foreach (var old in legacyMenu) if(old != null) old.SetActive(false);
        gameIn.SetActive(true);
        gameInput.interactable = true;
        gameInput.blocksRaycasts = true;
        completed = false;
        running = loader.LoadLevel(GameData.LevelIndex);
        foreach(var booster in gameIn.GetComponentsInChildren<BoosterBase>(true)) booster.BoosterData();
        if (!running) ShowMenu();
        
    }
    void ShowLoadingPanel()
    {
        loadingPanel.interactable = true;
        loadingPanel.blocksRaycasts = true;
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
        });
         
    }
    private void OnLevelCompleted()
    {
        if (!running || completed) return;
        completed = true;
        gameInput.interactable = false;
        gameInput.blocksRaycasts = false;
        GameData.AddCoins(100);
        rewardText.text = "100";
        nextButton.interactable = loader.HasLevel(loader.CurrentLevelIndex + 1);
        celebration = StartCoroutine(Celebrate());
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
        completePanel.transform.SetAsLastSibling();
        completePanel.SetActive(true);
        celebration = null;
    }
    public void NextLevel()
    {
        if (!completed || !completePanel.activeSelf || !loader.HasLevel(loader.CurrentLevelIndex + 1)) return;
        GameData.SetLevel(loader.CurrentLevelIndex + 1);
        running = false;
        PlaySavedLevel();
    }
    public void ReplayLevel()
    {
        if (!completed || !completePanel.activeSelf) return;
        running = false;
        PlaySavedLevel();
    }
}
