using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBase : MonoBehaviour
{
    public Button boosterButton;
    public TextMeshProUGUI boosterCountText;
    public int boosterCount;

    public Image buttonImage;
    public Sprite passiveSprite;
   public Sprite activeSprite;
    public string boosterDataKey;

    private void Start()
    {
        boosterButton = GetComponent<Button>();
    }
    public void BoosterData()
    {
        boosterCount = PlayerPrefs.GetInt(boosterDataKey, 1);
        boosterCountText.text = boosterCount.ToString();
        if (boosterCount <= 0)
            buttonImage.sprite = passiveSprite;
        else
            buttonImage.sprite = activeSprite;
    }
}
