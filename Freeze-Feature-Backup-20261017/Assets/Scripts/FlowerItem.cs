using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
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

    private void Awake()
    {
        Rect = GetComponent<RectTransform>();
        CanvasGroup = GetComponent<CanvasGroup>();
        defaultScale = transform.localScale;

        Image image = GetComponent<Image>();
        image.raycastTarget = true;

        SetSelected(false, true);

        RemoveFreeze();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (FlowerClickMoveController.Instance == null)
            return;

        FlowerClickMoveController.Instance.OnFlowerClicked(this);
    }

    public void SetSelected(bool selected, bool instant = false)
    {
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
    public async void RemoveFreeze()
    {
        freezeImage.gameObject.SetActive(true);
        await UniTask.Delay(500);
        freezeImage.gameObject.SetActive(false);
        freezeImpactEffect.Play();
    }
}