using System;
using Facebook.Unity;
using UnityEngine;

// Yalnızca Facebook SDK başlatma ve uygulama aktivasyonu; özel event göndermez.
public static class FacebookSdkBootstrap
{
    private static bool initializationRequested;
    private static bool activationSent;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        initializationRequested = false;
        activationSent = false;
    }

    // İlk sahne açıldıktan sonra otomatik çalışır; sahneye bileşen eklemek gerekmez.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        // Editor'deki sahte Facebook oturumu yerine gerçek cihazda başlatılır.
        if (Application.isEditor || initializationRequested) return;
        // TinySauce sahnede bulunduğunda Facebook başlatma ve izin akışını SDK yönetir.
        // TinySauce kullanılmayan sahnelerde mevcut bağımsız başlatma devam eder.
        var tinySauceType = Type.GetType("Voodoo.Tiny.Sauce.Internal.TinySauceBehaviour, Assembly-CSharp");
        if (tinySauceType != null && UnityEngine.Object.FindAnyObjectByType(tinySauceType) != null) return;
        initializationRequested = true;
        try
        {
            if (FB.IsInitialized) OnInitialized();
            else FB.Init(OnInitialized);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[Facebook SDK] Başlatma başarısız: " + exception.Message);
        }
    }

    private static void OnInitialized()
    {
        if (!FB.IsInitialized)
        {
            Debug.LogWarning("[Facebook SDK] SDK başlatılamadı. Facebook Settings ayarlarını kontrol edin.");
            return;
        }
        // Tek başlatma için yalnızca bir aktivasyon çağrısı yap.
        if (activationSent) return;
        try
        {
            FB.ActivateApp();
            activationSent = true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[Facebook SDK] Uygulama aktivasyonu başarısız: " + exception.Message);
        }
    }
}
