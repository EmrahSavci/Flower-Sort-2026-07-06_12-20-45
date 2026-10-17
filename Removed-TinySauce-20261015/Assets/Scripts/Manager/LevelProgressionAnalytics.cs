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
        // Yeniden başlatılan denemeyi başarısız sonuçla kapat; yeni denemeden ayrı tut.
        if (active) Finish(GAProgressionStatus.Fail, Token);
        Token++;
        category = tutorial ? "Tutorial" : "Campaign";
        level = tutorial ? "Tutorial" : number.ToString(System.Globalization.CultureInfo.InvariantCulture);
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
    // Menüye dönmek, tamamlanmamış denemeyi bir kez başarısız olarak kapatır.
    public void Abandon() { Finish(GAProgressionStatus.Fail, Token); Token++; }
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
            if (Application.isEditor)
            {
                // Editor denemeleri gerçek oyuncu istatistiklerine gönderilmez.
                Debug.Log($"[TinySauce Progression Preview] {status} | {category} | {level}");
                return;
            }
            // Başlatma ve oyuncu izni TinySauce preload sahnesi tarafından yönetilir.
            // Aynı event'i ayrıca GameAnalytics'e göndererek çift sayım oluşturma.
            if (!Voodoo.Tiny.Sauce.Privacy.PrivacyManager.ConsentReady ||
                !Voodoo.Tiny.Sauce.Privacy.PrivacyManager.AnalyticsConsent) return;
            if (status == GAProgressionStatus.Start)
                TinySauce.OnGameStarted(level);
            else
                // Flower Sort'ta puan sistemi yok; altın ödülünü skor olarak sayma.
                TinySauce.OnGameFinished(status == GAProgressionStatus.Complete, 0f, level);
        }
        catch (Exception exception) { Debug.LogWarning("[TinySauce Progression] " + exception.Message); }
    }
}

