using System;
using GameAnalyticsSDK;
using UnityEngine;

// Yalnızca analitik durumu tutar; hamle, ödül veya level akışına müdahale etmez.
public sealed class LevelProgressionAttempt
{
    private readonly Action<GAProgressionStatus, string, string> send;
    private string category, level;
    private bool active;
    public int Token { get; private set; }
    public LevelProgressionAttempt(Action<GAProgressionStatus, string, string> send) { this.send = send; }
    public void Begin(int number, bool tutorial)
    {
        Token++;
        category = tutorial ? "Tutorial" : "Campaign";
        level = tutorial ? "FirstGame" : "Level_" + number.ToString("D3", System.Globalization.CultureInfo.InvariantCulture);
        active = true;
        send(GAProgressionStatus.Start, category, level);
    }
    public void Finish(GAProgressionStatus status, int token)
    {
        // Eski denemeden gelen gecikmiş Fail veya yinelenen sonuçları gönderme.
        if (!active || token != Token || status == GAProgressionStatus.Start) return;
        active = false;
        send(status, category, level);
    }
    public void Abandon() { active = false; Token++; }
}

public static class LevelProgressionAnalytics
{
    private static LevelProgressionAttempt attempt = new LevelProgressionAttempt(Send);
    public static int AttemptToken => attempt.Token;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { attempt = new LevelProgressionAttempt(Send); }
    public static void Begin(int level, bool tutorial) { attempt.Begin(level, tutorial); }
    public static void Complete() { attempt.Finish(GAProgressionStatus.Complete, attempt.Token); }
    public static void Fail(int token) { attempt.Finish(GAProgressionStatus.Fail, token); }
    public static void Abandon() { attempt.Abandon(); }
    private static void Send(GAProgressionStatus status, string category, string level)
    {
        // Analitik hatası hiçbir zaman oyun akışını kesmemeli.
        try
        {
if (Application.isEditor) {
            // Editor denemeleri gerçek oyuncu istatistiklerini kirletmez.
            Debug.Log($"[GA Progression Preview] {status} | {category} | {level}");
return; }
            if (!GameAnalytics.Initialized)
            {
                // SDK nesnesinin Awake işlemi Initialize çağrısından önce tamamlanır.
                var sdk = UnityEngine.Object.FindFirstObjectByType<GameAnalytics>(FindObjectsInactive.Include);
                if (sdk == null) new GameObject("GameAnalytics").AddComponent<GameAnalytics>();
                else if (!sdk.gameObject.activeInHierarchy) sdk.gameObject.SetActive(true);
                GameAnalytics.Initialize();
            }
            GameAnalytics.NewProgressionEvent(status, category, level);

        }
        catch (Exception exception) { Debug.LogWarning("[GA Progression] " + exception.Message); }
    }
}

