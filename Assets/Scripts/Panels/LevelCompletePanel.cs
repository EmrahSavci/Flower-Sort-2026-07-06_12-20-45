using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;

public class LevelCompletePanel : MonoBehaviour
{
    [SerializeField] private GameObject[] stars;
    [SerializeField] private GameObject radialEffect;
    [SerializeField] private GameObject lightEffect;

    [SerializeField] private GameObject rewardButton;

    [SerializeField] private GameObject mainMenuButton;
    [SerializeField] private GameObject nextButton;

    private void OnEnable()
    {   
        ResetEffect();
        ShowEffect();
    }
    private void OnDisable()
    {
       ResetEffect();
    }
    private void ResetEffect()
    {
        radialEffect.transform.localScale = Vector3.zero;
        lightEffect.transform.localScale = Vector3.zero;
        for (int i = 0; i < stars.Length; i++)
            stars[i].transform.localScale = Vector3.zero;
        //  rewardButton.transform.localScale = Vector3.zero;
        //  mainMenuButton.transform.localScale = Vector3.zero;
        //  nextButton.transform.localScale = Vector3.zero;
        rewardButton.gameObject.SetActive(false);
        mainMenuButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
    }
    async void ShowEffect()
    {
        LeanTween.scale(radialEffect, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setOnComplete(() =>
        {
            LeanTween.rotateAround(radialEffect, Vector3.forward,360, 5f).setLoopClamp().setLoopPingPong();
        });
        LeanTween.scale(lightEffect, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack);
        for (int i = 0; i < stars.Length; i++)
            LeanTween.scale(stars[i], Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(i * 0.4f);

        //LeanTween.scale(rewardButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1f).setOnComplete(() =>
        //{
        //    LeanTween.scale(rewardButton, Vector3.one * 1.1f, 0.5f).setLoopPingPong();
        //});
        rewardButton.gameObject.SetActive(true);
        await UniTask.Delay(500);
       // LeanTween.scale(mainMenuButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1.2f);
        //LeanTween.scale(nextButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1.4f);
        nextButton.gameObject.SetActive(true);
    }
}
