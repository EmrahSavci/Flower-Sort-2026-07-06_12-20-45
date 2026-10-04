using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class LoadingText : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI textMeshProUGUI;
    [SerializeField] private string[] loadingTexts;
    [SerializeField] private float delayBetweenTexts =0.2f;
   

    public async void AnimateLoadingText()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < loadingTexts.Length; j++)
            {
                textMeshProUGUI.text = loadingTexts[j];
                await UniTask.Delay(TimeSpan.FromSeconds(delayBetweenTexts));
            }
        }
       
    }

    void Start()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    
}
