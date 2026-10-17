using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class AdMobController : MonoBehaviour
{
    [Tooltip("Use Google's sample ads until your own App IDs and Ad Unit IDs are configured.")]
    [SerializeField] private bool useTestAds = true;
    [SerializeField] private UnityEngine.UI.Button privacyOptionsButton;
    public bool IsReady { get; private set; }
    public bool FullScreenBusy => fullScreenOwner != null;
    public event Action StateChanged;
    private readonly ConcurrentQueue<Action> callbacks = new ConcurrentQueue<Action>();
    private object fullScreenOwner;
    private bool initializing, consentPending, destroyed;
    private float previousTimeScale, nextConsentAttempt;
    private bool previousAudioPause;

    private void Start()
    {
        if (privacyOptionsButton != null) privacyOptionsButton.onClick.AddListener(ShowPrivacyOptions);
        RefreshPrivacyButton();
        if (useTestAds || Application.isEditor) InitializeSdk();
        else RequestConsent();

        
    }

    public void Post(Action callback) { if (!destroyed) callbacks.Enqueue(callback); }
    private void Update()
    {
        while (callbacks.TryDequeue(out var callback))
            try { callback?.Invoke(); } catch (Exception error) { Debug.LogException(error); }
        if (!IsReady && !initializing && !consentPending && !useTestAds && !Application.isEditor && Time.unscaledTime >= nextConsentAttempt)
            RequestConsent();
    }

    private void RequestConsent()
    {
        consentPending = true;
        nextConsentAttempt = Time.unscaledTime + 60f;
        ConsentInformation.Update(new ConsentRequestParameters(), error => Post(() =>
        {
            if (error != null)
            {
                consentPending = false;
                Debug.LogWarning("AdMob consent: " + error.Message);
                if (ConsentInformation.CanRequestAds()) InitializeSdk();
                RefreshPrivacyButton();
                return;
            }
            ConsentForm.LoadAndShowConsentFormIfRequired(formError => Post(() =>
            {
                consentPending = false;
                if (formError != null) Debug.LogWarning("AdMob consent form: " + formError.Message);
                if (ConsentInformation.CanRequestAds()) InitializeSdk();
                RefreshPrivacyButton();
            }));
        }));
    }

    private void InitializeSdk()
    {
        if (initializing || IsReady) return;
        initializing = true;
        MobileAds.Initialize(status => Post(() =>
        {
            initializing = false;
            IsReady = status != null;
            NotifyStateChanged();
        }));
    }

    public string ResolveId(string androidId, string iosId, string androidTestId, string iosTestId)
    {
#if UNITY_IOS && !UNITY_EDITOR
        return useTestAds ? iosTestId : iosId;
#elif UNITY_ANDROID || UNITY_EDITOR
        return (useTestAds || Application.isEditor) ? androidTestId : androidId;
#else
        return null;
#endif
    }

    public bool TryBeginFullScreen(object owner)
    {
        if (FullScreenBusy || !IsReady) return false;
        fullScreenOwner = owner;
        previousTimeScale = Time.timeScale;
        previousAudioPause = AudioListener.pause;
        Time.timeScale = 0;
        AudioListener.pause = true;
        NotifyStateChanged();
        return true;
    }

    public void EndFullScreen(object owner)
    {
        if (!ReferenceEquals(fullScreenOwner, owner)) return;
        fullScreenOwner = null;
        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;
        NotifyStateChanged();
    }

    public void NotifyStateChanged() => StateChanged?.Invoke();
    private void RefreshPrivacyButton()
    {
        if (privacyOptionsButton != null)
            privacyOptionsButton.gameObject.SetActive(!useTestAds && !Application.isEditor &&
                ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required);
    }
    public void ShowPrivacyOptions()
    {
        if (FullScreenBusy) return;
        ConsentForm.ShowPrivacyOptionsForm(error => Post(() =>
        {
            if (error != null) Debug.LogWarning("AdMob privacy options: " + error.Message);
            RefreshPrivacyButton();
        }));
    }
    private void OnDestroy()
    {
        destroyed = true;
        if (fullScreenOwner != null) EndFullScreen(fullScreenOwner);
        if (privacyOptionsButton != null) privacyOptionsButton.onClick.RemoveListener(ShowPrivacyOptions);
        StateChanged = null;
    }
}
