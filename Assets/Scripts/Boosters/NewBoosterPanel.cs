using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewBoosterPanel : MonoBehaviour
{
    [SerializeField] private Image boosterImage;
    [SerializeField] private TextMeshProUGUI boosterName;

    [SerializeField] private GameObject radialEffect;
    private void OnEnable()
    {
        LeanTween.rotateAroundLocal(radialEffect, Vector3.forward, -360f, 5f).setLoopClamp();
    }
    void OnDisable()
    {
        LeanTween.cancel(radialEffect);
    }
    

    public void SetBoosterData(Sprite image, string name)
    {
        if (boosterImage != null)
            boosterImage.sprite = image;
        if (boosterName != null)
            boosterName.text = name;
    }
}
