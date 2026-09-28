using System;
using UnityEngine;
using UnityEngine.UI;

public class settings : MonoBehaviour
{
    public const string SoundKey = GameData.SoundKey;
    public const string MusicKey = GameData.MusicKey;
    public const string VibrationKey = GameData.VibrationKey;
    public static bool SoundEnabled => GameData.SoundEnabled;
    public static bool MusicEnabled => GameData.MusicEnabled;
    public static bool VibrationEnabled => GameData.VibrationEnabled;

    [System.Serializable]
    public class SwitchView
    {
        public Toggle toggle;
        public GameObject onArtwork;
        public GameObject offArtwork;
        public RectTransform knob;
        public void Refresh(bool enabled)
        {
            toggle.SetIsOnWithoutNotify(enabled);
            onArtwork.SetActive(enabled);
            offArtwork.SetActive(!enabled);
            knob.anchoredPosition = new Vector2(enabled ? 51f : -51f, 0f);
        }
    }

    [SerializeField] private LevelFlow LevelFlow;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private SwitchView sound;
    [SerializeField] private SwitchView music;
    [SerializeField] private SwitchView vibration;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        LoadSettings();
        Close();
    }
    private void OnEnable()
    {
        sound.toggle.onValueChanged.AddListener(SetSound);
        music.toggle.onValueChanged.AddListener(SetMusic);
        vibration.toggle.onValueChanged.AddListener(SetVibration);
        closeButton.onClick.AddListener(Close);
        homeButton.onClick.AddListener(Home);
        restartButton.onClick.AddListener(Restart);
    }



    private void OnDisable()
    {
        sound.toggle.onValueChanged.RemoveListener(SetSound);
        music.toggle.onValueChanged.RemoveListener(SetMusic);
        vibration.toggle.onValueChanged.RemoveListener(SetVibration);
        closeButton.onClick.RemoveListener(Close);
        homeButton.onClick.RemoveListener(Home);
        restartButton.onClick.RemoveListener(Restart);
    }
    public void LoadSettings()
    {
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (soundManager != null) soundManager.SetAudioMuted(!SoundEnabled, !MusicEnabled);
        sound.Refresh(SoundEnabled);
        music.Refresh(MusicEnabled);
        vibration.Refresh(VibrationEnabled);
    }
    public void Open()
    {
        LoadSettings();
        transform.SetAsLastSibling();
        panelGroup.alpha = 1;
        panelGroup.interactable = true;
        panelGroup.blocksRaycasts = true;
        
        if (LevelFlow.startingLevel)
        {
            homeButton.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
        }
        else
        {
            homeButton.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(false);
        }
    }
    private void Restart()
    {
        LevelFlow.ReplayLevel();
        Close();
    }

    private void Home()
    {
        LevelFlow.ShowMenu();
        Close();
    }
    public void Close()
    {
        panelGroup.alpha = 0;
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = false;
    }
    public void SetSound(bool enabled)
    {
        Save(SoundKey, enabled);
        LoadSettings();
    }
    public void SetMusic(bool enabled)
    {
        Save(MusicKey, enabled);
        LoadSettings();
    }
    public void SetVibration(bool enabled)
    {
        Save(VibrationKey, enabled);
        if (!enabled) Vibration.Cancel();
        LoadSettings();
    }
    private static void Save(string key, bool enabled)
    {
        GameData.SetSetting(key, enabled);
    }
}
