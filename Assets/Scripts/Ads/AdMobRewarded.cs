using System;
using GoogleMobileAds.Api;
using UnityEngine;

[RequireComponent(typeof(AdMobController))]
public sealed class AdMobRewarded : MonoBehaviour
{
    [SerializeField] private string androidAdUnitId = "";
    [SerializeField] private string iosAdUnitId = "";
    private AdMobController controller;
    private RewardedAd ad;
    private bool loading, showing;
    private float retryAt, loadedAt;
    public event Action AvailabilityChanged;
    public bool IsReady => controller != null && controller.IsReady && !controller.FullScreenBusy && !showing && ad != null && ad.CanShowAd();
    private void Awake() { controller = GetComponent<AdMobController>(); }
    private void OnEnable() { controller.StateChanged += Notify; }
    private void OnDisable() { controller.StateChanged -= Notify; }
    private void Notify() => AvailabilityChanged?.Invoke();
    private void Update()
    {
        if (showing || !controller.IsReady) return;
        if (ad != null && Time.unscaledTime - loadedAt > 3300f) { ad.Destroy(); ad = null; Notify(); }
        if (ad == null && !loading && Time.unscaledTime >= retryAt) Load();
    }
    private void Load()
    {
        retryAt = Time.unscaledTime + 30f;
        var id = controller.ResolveId(androidAdUnitId, iosAdUnitId,
            "ca-app-pub-3940256099942544/5224354917", "ca-app-pub-3940256099942544/1712485313");
        if (string.IsNullOrWhiteSpace(id)) return;
        loading = true;
        RewardedAd.Load(id, new AdRequest(), (result, error) => controller.Post(() =>
        {
            if (this == null) { result?.Destroy(); return; }
            loading = false;
            if (error != null || result == null)
            {
                result?.Destroy(); retryAt = Time.unscaledTime + 30f;
                Debug.LogWarning("AdMob rewarded: " + error); Notify(); return;
            }
            ad = result; loadedAt = Time.unscaledTime; Notify();
        }));
    }

    public bool TryShow(Action onRewardEarned, Action onClosed)
    {
        if (!IsReady || !controller.TryBeginFullScreen(this)) return false;
        showing = true;
        var current = ad;
        // These flags belong to this impression, never to the currently selected panel/booster.
        bool finished = false, rewarded = false, failed = false;
        void Grant()
        {
            if (rewarded || failed) return;
            rewarded = true;
            onRewardEarned?.Invoke();
        }
        void Finish()
        {
            if (finished) return;
            finished = true;
            current.Destroy(); ad = null; showing = false; retryAt = 0;
            controller.EndFullScreen(this);
            Notify(); onClosed?.Invoke();
        }
        current.OnAdFullScreenContentClosed += () => controller.Post(Finish);
        current.OnAdFullScreenContentFailed += error => controller.Post(() =>
        {
            failed = true; Debug.LogWarning("AdMob rewarded show: " + error); Finish();
        });
        Notify();
        try { current.Show(reward => controller.Post(Grant)); }
        catch (Exception error) { failed = true; Debug.LogException(error); Finish(); }
        return true;
    }
    private void OnDestroy() { ad?.Destroy(); ad = null; if (controller != null) controller.EndFullScreen(this); }
}
