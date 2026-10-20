using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(Image))]
public class FlowerItem : MonoBehaviour, IPointerClickHandler
{
    public FlowerColorId colorId;
    public FlowerColorId hiddenColorId;
    [HideInInspector] public FlowerColumn currentColumn;

    [Header("Seçim efekti")]
    [SerializeField] private GameObject selectedFrame;
    [SerializeField] private GameObject freezeImage;
    [SerializeField] private ParticleSystem freezeImpactEffect;
    [SerializeField] private Animator freezeAnimation;
    public bool isSelectedFlower = false;
    public RectTransform Rect { get; private set; }
    public CanvasGroup CanvasGroup { get; private set; }

    private Vector3 defaultScale;

    // YENI - Freeze: renk colorId'de kalir; buz ayri bir secim kilididir.
    public bool IsFrozen { get; private set; }
    public bool IsBreakingFreeze { get; private set; }
    public bool IsMoveLocked => IsFrozen || IsBreakingFreeze;
    private const string FreezeBreakState = "Base Layer.freeze break";

    private void Awake()
    {
        Rect = GetComponent<RectTransform>();
        CanvasGroup = GetComponent<CanvasGroup>();
        defaultScale = transform.localScale;

        Image image = GetComponent<Image>();
        image.raycastTarget = true;

        SetSelected(false, true);

        // DEGISTI - Olusurken buz kirmak yerine normal cicegi efektsiz baslat.
        ConfigureFreeze(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (FlowerClickMoveController.Instance == null)
            return;

        FlowerClickMoveController.Instance.OnFlowerClicked(this);
    }

    public void SetSelected(bool selected, bool instant = false)
    {
        // YENI - Buz kirilana kadar secim cercevesi ve buyume uygulanmaz.
        if (selected && IsMoveLocked) return;
        if (selectedFrame != null)
            selectedFrame.SetActive(selected);

        isSelectedFlower = selected;
        LeanTween.cancel(gameObject);

        Vector3 targetScale = selected ? defaultScale * 1.25f : defaultScale;

        if (instant)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            LeanTween.scale(gameObject, targetScale, 0.1f)
                .setEaseOutBack();
        }
    }
    // YENI - LevelData yuklenirken buzun ilk karesini sabit tutar; rengi degistirmez.
    public void ConfigureFreeze(bool frozen)
    {
        StopAllCoroutines();

       
        // YENI - Yeniden yuklemede onceki buz parcalarini temizle.
        GetComponent<IceShardBurst>()?.ResetBurst();
        IsFrozen = frozen;
        IsBreakingFreeze = false;
        if (freezeAnimation == null && freezeImage != null)
            freezeAnimation = freezeImage.GetComponent<Animator>();
        if (freezeImpactEffect != null)
            freezeImpactEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (freezeImage != null) freezeImage.SetActive(frozen);
        if (frozen && freezeAnimation != null && freezeAnimation.runtimeAnimatorController != null)
        {
            freezeAnimation.enabled = true;
            freezeAnimation.speed = 0f;
            freezeAnimation.Play(FreezeBreakState, 0, 0f);
            freezeAnimation.Update(0f);
        }
    }

    // DEGISTI - Eski 500 ms gecikmesi yerine gercek Animator bitisini bekler.
    public void RemoveFreeze()
    {
        if (IsFrozen && !IsBreakingFreeze && currentColumn != null &&
            currentColumn.GetTopFlower() == this && isActiveAndEnabled)
            StartCoroutine(BreakFreeze());
    }

    // YENI - Ustu acilmayan cicek kirilmaz; tekrar cagrilar ikinci efekt olusturmaz.
    public IEnumerator BreakFreeze()
    {
        if (!IsFrozen || currentColumn == null || currentColumn.GetTopFlower() != this)
            yield break;
        if (IsBreakingFreeze)
        {
            while (IsBreakingFreeze) yield return null;
            yield break;
        }
        IsBreakingFreeze = true;
        SoundManager.Instance.PlayIceBreakSound();
        if (freezeAnimation != null && freezeAnimation.runtimeAnimatorController != null)
        {
            freezeImage.SetActive(true);
            freezeAnimation.enabled = true;
            freezeAnimation.speed = 1f;
            freezeAnimation.Play(FreezeBreakState, 0, 0f);
            freezeAnimation.Update(0f);
            // YENI - Son frame tamamlanmadan particle baslatilmaz; zaman olcegiyle uyumludur.
            while (freezeAnimation.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;
            freezeAnimation.speed = 0f;
        }
        // YENI - Animator bittikten sonra dort parcanin Canvas kopyalarini savur.
        GetComponent<IceShardBurst>()?.PlayBurst();
        if (freezeImage != null) freezeImage.SetActive(false);
        if (freezeImpactEffect != null) freezeImpactEffect.Play(true);
        IsFrozen = false;
        IsBreakingFreeze = false;
    }

    // YENI - Menuye donus/level yenileme sirasinda yarim kalan animasyonu temizler.
    private void OnDisable()
    {
        StopAllCoroutines();
        IsBreakingFreeze = false;
        if (freezeImpactEffect != null)
            freezeImpactEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
