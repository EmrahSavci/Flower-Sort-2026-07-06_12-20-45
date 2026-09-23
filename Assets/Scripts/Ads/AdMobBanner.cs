using GoogleMobileAds.Api;
using UnityEngine;

[RequireComponent(typeof(AdMobController))]
public sealed class AdMobBanner : MonoBehaviour
{
    [SerializeField] private string androidAdUnitId = "";
    [SerializeField] private string iosAdUnitId = "";
    [SerializeField] private RectTransform gameplayControls;
    private Vector2 controlsPosition;
    private Canvas controlsCanvas;
    private readonly Vector3[] controlCorners = new Vector3[4];
    private AdMobController controller;
    private BannerView banner;
    private bool requested, loaded, loading;
    private float retryAt;
    public bool IsRequested => requested;
    private void Awake()
    {
        controller = GetComponent<AdMobController>();
        if (gameplayControls != null) { controlsPosition = gameplayControls.anchoredPosition; controlsCanvas = gameplayControls.GetComponentInParent<Canvas>().rootCanvas; }
    }
    //private void LateUpdate()
    //{
    //    if (gameplayControls == null || controlsCanvas == null) return;
    //    gameplayControls.anchoredPosition = controlsPosition;
    //    if (!requested || !loaded || banner == null || controller.FullScreenBusy) return;
    //    gameplayControls.GetWorldCorners(controlCorners);
    //    var camera = controlsCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : controlsCanvas.worldCamera;
    //    float bottom = RectTransformUtility.WorldToScreenPoint(camera, controlCorners[0]).y;
    //    float extra = Mathf.Max(0, banner.GetHeightInPixels() + 12f - bottom);
    //    gameplayControls.anchoredPosition = controlsPosition + Vector2.up * extra / controlsCanvas.scaleFactor;
    //}
    private void OnEnable() { controller.StateChanged += UpdateVisibility; }
    private void OnDisable() { controller.StateChanged -= UpdateVisibility; Hide(); }
    public void Show() { requested = true; UpdateVisibility(); }
    public void Hide() { requested = false; banner?.Hide(); if (gameplayControls != null) gameplayControls.anchoredPosition = controlsPosition; }
    private void Update()
    {
        if (requested && controller.IsReady && !loaded && !loading && Time.unscaledTime >= retryAt) Load();
    }
    private void Load()
    {
        var id = controller.ResolveId(androidAdUnitId, iosAdUnitId,
            "ca-app-pub-3940256099942544/9214589741", "ca-app-pub-3940256099942544/2435281174");
        retryAt = Time.unscaledTime + 30f;
        if (string.IsNullOrWhiteSpace(id)) return;
        loading = true;
        if (banner == null)
        {
            banner = new BannerView(id, AdSize.Banner, AdPosition.Bottom);
            var current = banner;
            current.OnBannerAdLoaded += () => controller.Post(() =>
            {
                if (this == null || banner != current) return;
                loading = false; loaded = true; UpdateVisibility();
            });
            current.OnBannerAdLoadFailed += error => controller.Post(() =>
            {
                if (this == null || banner != current) return;
                loading = false; loaded = false; retryAt = Time.unscaledTime + 30f;
                current.Hide(); Debug.LogWarning("AdMob banner: " + error);
            });
        }
        banner.Hide();
        banner.LoadAd(new AdRequest());
    }
    private void UpdateVisibility()
    {
        if (banner == null) return;
        if (requested && loaded && !controller.FullScreenBusy) banner.Show();
        else banner.Hide();
    }
    private void OnDestroy() { banner?.Destroy(); banner = null; }
}
