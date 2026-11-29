using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
   public static SoundManager Instance { get; private set; }

    [Header("Audiosource Referances")]  
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;


    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip buttonCloseSound;
    [SerializeField] private AudioClip winSoundClip;
    [SerializeField] private AudioClip loseSoundClip;
    [SerializeField] private AudioClip flowerMoveSoundClip;
    [SerializeField] private AudioClip flowerSelectSoundClip;
    [SerializeField] private AudioClip flowerDeselectSoundClip;
    [SerializeField] private AudioClip flowerSwapSoundClip;
    [SerializeField] private AudioClip flowerDestroySoundClip;
    [SerializeField] private AudioClip flowerSpawnSoundClip;
    [SerializeField] private AudioClip flowerCollectSoundClip;
    [SerializeField] private AudioClip flowerDropSoundClip;
    [SerializeField] private AudioClip columnCompleteSoundClip;
    [SerializeField] private AudioClip wrongColumnSoundClip;
    [SerializeField] private AudioClip iceBreakSoundClip;
    private void Awake()
    {
        Instance = this;
        SetAudioMuted(!settings.SoundEnabled, !settings.MusicEnabled);
        PlayBackgroundMusic();
    }
    public void SetAudioMuted(bool soundMuted, bool musicMuted)
    {
        if (sfxAudioSource != null) sfxAudioSource.mute = soundMuted;
        if (musicAudioSource != null) musicAudioSource.mute = musicMuted;
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null)
        {
            musicAudioSource.clip = backgroundMusic;
            musicAudioSource.loop = true;
            musicAudioSource.Play();
        }
    }
    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
        {
            sfxAudioSource.PlayOneShot(buttonClickSound);
        }
    }
    public void PlayButtonCloseSound()
    {
        if (buttonCloseSound != null)
        {
            sfxAudioSource.PlayOneShot(buttonCloseSound);
        }
    }
    public void PlayWinSound()
    {
        if (winSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(winSoundClip);
        }
    }
    public void PlayLoseSound()
    {
        if (loseSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(loseSoundClip);
        }
    }
    public void PlayFlowerMoveSound()
    {
        if (flowerMoveSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerMoveSoundClip);
        }
    }
    public void PlayFlowerSelectSound()
    {
        if (flowerSelectSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerSelectSoundClip);
        }
    }
    public void PlayFlowerDeselectSound()
    {
        if (flowerDeselectSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerDeselectSoundClip);
        }
    }
    public void PlayFlowerSwapSound()
    {
        if (flowerSwapSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerSwapSoundClip);
        }
    }
    public void PlayFlowerDestroySound()
    {
        if (flowerDestroySoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerDestroySoundClip);
        }
    }
    public void PlayFlowerSpawnSound()
    {
        if (flowerSpawnSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerSpawnSoundClip);
        }
    }
    public void PlayFlowerCollectSound()
    {
        if (flowerCollectSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerCollectSoundClip);
        }
    }
    public void PlayFlowerDropSound()
    {
        if (flowerDropSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(flowerDropSoundClip);
        }
    }
    public void PlayColumnCompleteSound()
    {
        if (columnCompleteSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(columnCompleteSoundClip);
        }
    }
    public void PlayIceBreakSound()
    {
        if (iceBreakSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(iceBreakSoundClip);
        }
    }
    public void PlayWrongColumnSound()
    {
        if (wrongColumnSoundClip != null)
        {
            sfxAudioSource.PlayOneShot(wrongColumnSoundClip);
            Vibration.VibratePeek();
        }
    }
}
