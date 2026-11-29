using System;
using GoogleMobileAds.Api;
using UnityEngine;

[RequireComponent(typeof(AdMobController))]
public sealed class AdMobInterstitial : MonoBehaviour
{
    [SerializeField] private string androidAdUnitId = "";
    [SerializeField] private string iosAdUnitId = "";
    private AdMobController controller;
    private InterstitialAd ad;
    private bool loading, showing;
    private float retryAt, loadedAt;
    private void Awake() { controller = GetComponent<AdMobController>(); }
    // YENI: Ilk level dahil her tamamlama sonunda hazir reklam gosterilir; sure/level siniri yoktur.
    public bool TryShowAfterLevel(int level, Action onClosed)
    {

        return TryShow(onClosed);
    }
    private void Update()
    {
        if (showing || !controller.IsReady) return;
        if (ad != null && Time.unscaledTime - loadedAt > 3300f) { ad.Destroy(); ad = null; }
        if (ad == null && !loading && Time.unscaledTime >= retryAt) Load();
    }
    private void Load()
    {
        retryAt = Time.unscaledTime + 30f;
        var id = controller.ResolveId(androidAdUnitId, iosAdUnitId,
            "ca-app-pub-3940256099942544/1033173712", "ca-app-pub-3940256099942544/4411468910");
        if (string.IsNullOrWhiteSpace(id)) return;
        loading = true;
        InterstitialAd.Load(id, new AdRequest(), (result, error) => controller.Post(() =>
        {
            if (this == null) { result?.Destroy(); return; }
            loading = false;
            if (error != null || result == null)
            {
                result?.Destroy(); retryAt = Time.unscaledTime + 30f;
                Debug.LogWarning("AdMob interstitial: " + error); return;
            }
            ad = result; loadedAt = Time.unscaledTime;
        }));
    }
    public bool TryShow(Action onClosed)
    {
        if (showing || ad == null || !ad.CanShowAd() || !controller.TryBeginFullScreen(this)) return false;
        showing = true;
        var current = ad;
        bool finished = false;

        void Finish()
        {
            if (finished) return;
            finished = true;

            current.Destroy(); ad = null; showing = false; retryAt = 0;
            controller.EndFullScreen(this);
            onClosed?.Invoke();
        }
        current.OnAdFullScreenContentClosed += () => controller.Post(Finish);
        current.OnAdFullScreenContentFailed += error => controller.Post(() => { Debug.LogWarning("AdMob interstitial show: " + error); Finish(); });
        try { current.Show(); } catch (Exception error) { Debug.LogException(error); Finish(); }
        return true;
    }
    private void OnDestroy() { ad?.Destroy(); ad = null; if (controller != null) controller.EndFullScreen(this); }
}
