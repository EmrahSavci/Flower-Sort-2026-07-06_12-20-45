using UnityEngine;
using UnityEngine.UI;

public class settings : MonoBehaviour
{
    public const string SoundKey = "Settings.SoundEnabled";
    public const string MusicKey = "Settings.MusicEnabled";
    public const string VibrationKey = "Settings.VibrationEnabled";
    public static bool SoundEnabled => PlayerPrefs.GetInt(SoundKey, 1) != 0;
    public static bool MusicEnabled => PlayerPrefs.GetInt(MusicKey, 1) != 0;
    public static bool VibrationEnabled => PlayerPrefs.GetInt(VibrationKey, 1) != 0;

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

    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private SwitchView sound;
    [SerializeField] private SwitchView music;
    [SerializeField] private SwitchView vibration;
    [SerializeField] private Button closeButton;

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
    }
    private void OnDisable()
    {
        sound.toggle.onValueChanged.RemoveListener(SetSound);
        music.toggle.onValueChanged.RemoveListener(SetMusic);
        vibration.toggle.onValueChanged.RemoveListener(SetVibration);
        closeButton.onClick.RemoveListener(Close);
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
        PlayerPrefs.SetInt(key, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
