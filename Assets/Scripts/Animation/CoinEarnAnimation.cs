using System;
using System.Collections;
using UnityEngine;

public class CoinEarnAnimation : MonoBehaviour
{
    public static CoinEarnAnimation Instance { get; private set; }

    [Header("Coin")]
    [SerializeField] private GameObject coinIcon;

    [Tooltip("Coinlerin hedef olarak gideceği üstteki coin/altın alanı")]
    [SerializeField] private RectTransform coinTargetPos;

    [Tooltip("Spawnlanan coinlerin parent objesi")]
    [SerializeField] private RectTransform coinSpawnParent;

    [Header("Animation Setting")]
    [SerializeField] private int coinSpawnCount = 10;
    [SerializeField] private float spreadRadius = 90f;
    [SerializeField] private float spreadDuration = 0.35f;
    [SerializeField] private float moveDuration = 0.55f;
    [SerializeField] private float coinDelay = 0.05f;
    [SerializeField] private float targetScale = 0.25f;

    private Action animationComplete;
    private bool isPlaying;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// Coin kazanma işlemini başlatır.
    /// </summary>
    public void Play(
        int rewardAmount,
        RectTransform startPosition,
        Action onComplete = null)
    {
        if (isPlaying)
            return;

        StartCoroutine(
            CoinAnimationRoutine(
                rewardAmount,
                startPosition,
                onComplete
            )
        );
    }

    private IEnumerator CoinAnimationRoutine(
        int rewardAmount,
        RectTransform startPosition,
        Action onComplete)
    {
        isPlaying = true;

        yield return new WaitForSeconds(0.35f);

        GameObject[] spawnedCoins = SpawnCoins(startPosition);

        yield return new WaitForSeconds(spreadDuration + 0.15f);

        for (int i = 0; i < spawnedCoins.Length; i++)
        {
            if (spawnedCoins[i] == null)
                continue;

            MoveSingleCoinToTarget(spawnedCoins[i]);

            yield return new WaitForSeconds(coinDelay);
        }

        yield return new WaitForSeconds(moveDuration + 0.1f);

        // Gerçek coin miktarını ekle
       // CoinManager.Instance.AddGold(rewardAmount);

        isPlaying = false;

        onComplete?.Invoke();
    }

    private GameObject[] SpawnCoins(RectTransform startPosition)
    {
        GameObject[] spawnedCoins =
            new GameObject[coinSpawnCount];

        // startPosition world konumunu doğrudan
        // coinSpawnParent'ın local konumuna çeviriyoruz.
        Vector3 spawnLocalPosition =
            coinSpawnParent.InverseTransformPoint(
                startPosition.position
            );

        for (int i = 0; i < coinSpawnCount; i++)
        {
            GameObject coin =
                Instantiate(
                    coinIcon,
                    coinSpawnParent,
                    false
                );

            RectTransform coinRect =
                coin.GetComponent<RectTransform>();

            coin.SetActive(true);

            // Coin tam olarak satın alınan ürünün
            // gönderdiğimiz startPosition noktasında oluşur.
            coinRect.localPosition =
                spawnLocalPosition;

            coinRect.localScale =
                Vector3.zero;

            spawnedCoins[i] = coin;

            float angle =
                i * Mathf.PI * 2f /
                coinSpawnCount;

            Vector2 spreadDirection =
                new Vector2(
                    Mathf.Cos(angle),
                    Mathf.Sin(angle)
                );

            float randomRadius =
                UnityEngine.Random.Range(
                    spreadRadius * 0.5f,
                    spreadRadius
                );

            Vector3 spreadPosition =
                spawnLocalPosition +
                new Vector3(
                    spreadDirection.x * randomRadius,
                    spreadDirection.y * randomRadius,
                    0
                );

            LeanTween.scale(
                    coinRect,
                    Vector3.one,
                    0.5f
                )
                .setEase(
                    LeanTweenType.easeOutBack
                );

            LeanTween.moveLocal(
                    coin,
                    spreadPosition,
                    spreadDuration
                )
                .setEase(
                    LeanTweenType.easeOutBack
                );
        }

        return spawnedCoins;
    }
    private void MoveSingleCoinToTarget(
        GameObject coin)
    {
        RectTransform coinRect =
            coin.GetComponent<RectTransform>();

        Vector2 targetLocalPosition =
            RectToLocalPosition(
                coinTargetPos,
                coinSpawnParent
            );

        LeanTween.move(
                coinRect,
                targetLocalPosition,
                moveDuration
            )
            .setEase(
                LeanTweenType.easeInBack
            )
            .setOnComplete(() =>
            {
                PlayTargetPunchAnimation();

                Destroy(coin);
            });

        LeanTween.scale(
                coinRect,
                Vector3.one * targetScale,
                moveDuration
            )
            .setEase(
                LeanTweenType.easeInQuad
            );
    }

    private void PlayTargetPunchAnimation()
    {
        if (coinTargetPos == null)
            return;

        LeanTween.cancel(
            coinTargetPos.gameObject
        );

        coinTargetPos.localScale =
            Vector3.one;

        LeanTween.scale(
                coinTargetPos,
                Vector3.one * 1.15f,
                0.08f
            )
            .setEase(
                LeanTweenType.easeOutBack
            )
            .setOnComplete(() =>
            {
                LeanTween.scale(
                        coinTargetPos,
                        Vector3.one,
                        0.08f
                    )
                    .setEase(
                        LeanTweenType.easeInBack
                    );
            });
    }

    private Vector2 RectToLocalPosition(
        RectTransform source,
        RectTransform parent)
    {
        Canvas sourceCanvas =
            source.GetComponentInParent<Canvas>();

        Canvas targetCanvas =
            parent.GetComponentInParent<Canvas>();

        Camera sourceCamera = null;
        Camera targetCamera = null;

        if (sourceCanvas != null &&
            sourceCanvas.renderMode !=
            RenderMode.ScreenSpaceOverlay)
        {
            sourceCamera =
                sourceCanvas.worldCamera;
        }

        if (targetCanvas != null &&
            targetCanvas.renderMode !=
            RenderMode.ScreenSpaceOverlay)
        {
            targetCamera =
                targetCanvas.worldCamera;
        }

        Vector2 screenPoint =
            RectTransformUtility.WorldToScreenPoint(
                sourceCamera,
                source.position
            );

        RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                parent,
                screenPoint,
                targetCamera,
                out Vector2 localPoint
            );

        return localPoint;
    }
}