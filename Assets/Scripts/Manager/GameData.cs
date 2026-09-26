using System;
using UnityEngine;

public static class GameData
{
    public const string CoinKey = "Coin";
    public const string LevelKey = "LevelIndex";
    public const string SoundKey = "Settings.SoundEnabled";
    public const string MusicKey = "Settings.MusicEnabled";
    public const string VibrationKey = "Settings.VibrationEnabled";
    public const string TutorialCompletedKey = "Tutorial.FirstGame.Completed";
    public static bool TutorialCompleted => PlayerPrefs.GetInt(TutorialCompletedKey, 0) == 1;
    public static void CompleteTutorial() { PlayerPrefs.SetInt(TutorialCompletedKey, 1); PlayerPrefs.Save(); }
    public static event Action Changed;
    public static int Coin => Mathf.Max(0, PlayerPrefs.GetInt(CoinKey, 200));
    public static int LevelIndex => Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
    public static bool SoundEnabled => GetSetting(SoundKey);
    public static bool MusicEnabled => GetSetting(MusicKey);
    public static bool VibrationEnabled => GetSetting(VibrationKey);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents() { Changed = null; }
    public static void AddCoins(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        PlayerPrefs.SetInt(CoinKey, checked(Coin + amount));
        Save();
    }
    public static void SpendCoins(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        PlayerPrefs.SetInt(CoinKey, Mathf.Max(0, Coin - amount));
        Save();
    }
    public static void SetLevel(int level)
    {
        PlayerPrefs.SetInt(LevelKey, Mathf.Max(1, level));
        Save();
    }
    public static bool GetSetting(string key) => PlayerPrefs.GetInt(key, 1) != 0;
    public static void SetSetting(string key, bool enabled)
    {
        PlayerPrefs.SetInt(key, enabled ? 1 : 0);
        Save();
    }
    private static void Save() { PlayerPrefs.Save(); Changed?.Invoke(); }
}
