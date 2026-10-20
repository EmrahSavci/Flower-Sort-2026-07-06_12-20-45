using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Color = UnityEngine.Color;

public class FlowerColumn : MonoBehaviour, IPointerClickHandler
{

   
    [Header("Çiçeklerin durduğu parent")]
    [SerializeField] private RectTransform flowerContainer;
    [SerializeField] private Image flowerIvyImage;
    [Header("Slot noktaları alttan üste doğru sıralı olmalı")]
    [SerializeField] private RectTransform[] slotsBottomToTop;

    [Header("Column üst giriş/çıkış noktası")]
    [SerializeField] private RectTransform movePoint;

    [Header("Tamamlanınca saksıya giriş noktaları")]
    [SerializeField] private RectTransform cupEnterPoint;
    [SerializeField] private RectTransform cupInsidePoint;
    [SerializeField] private RectTransform cupInsideContainer;

    [Header("Tamamlanınca")]
    [SerializeField] private GameObject completeEffect;
    [SerializeField] private bool hideFlowersAfterComplete = true;
    [SerializeField] private ParticleSystem completeParticleEffect;
    [SerializeField] private CupGrowthSpiral growthSpiralEffect;
    [SerializeField] private float completeEffectScale = 0.75f;

    [Header("İsteğe bağlı: sadece hedef renge izin ver")]
    [SerializeField] private bool onlyAcceptTargetColor;
    public FlowerColorId targetColor;
    [SerializeField] private FlowerColorId cupTargetColor;
    [Header("Dizilim animasyonu")]
    [SerializeField] private float arrangeDuration = 0.12f;

    [Header("Cup Referances")]
    [SerializeField] private GameObject cupObject;
    [SerializeField] private Image cupImage;
    [SerializeField] private Image cupFrontImage;
    [SerializeField] private Image cupBackImage;
    [SerializeField] private Image[] cupFlowerImage;


    public List<FlowerItem> Flowers  = new List<FlowerItem>();

    public int Capacity => slotsBottomToTop.Length;
    public int FlowerCount => Flowers.Count;
    public int FreeSpace => Capacity - FlowerCount;
    public int firsFlowerCount = 0;
    public RectTransform FlowerContainer => flowerContainer;
    public RectTransform CupInsideContainer => cupInsideContainer != null ? cupInsideContainer : flowerContainer;

    public bool IsCompleted { get; private set; }
    public bool HideFlowersAfterComplete => hideFlowersAfterComplete;
    public bool isEmptyColumn = false;

    [Header("Mix Animation")]
    [SerializeField] private float mixDuration = 0.55f;
    [SerializeField] private float mixCurveWidth = 180f;
    [SerializeField] private float mixDelay = 0.1f;

    private bool isMixing;
    private FlowerSpriteDatabase loadedSpriteDatabase;
    public Vector3 MovePointWorldPosition
    {
        get
        {
            if (movePoint != null)
                return movePoint.position;

            if (slotsBottomToTop != null && slotsBottomToTop.Length > 0)
                return slotsBottomToTop[slotsBottomToTop.Length - 1].position;

            return transform.position;
        }
    }

    public Vector3 CupEnterWorldPosition
    {
        get
        {
            if (cupEnterPoint != null)
                return cupEnterPoint.position;

            return MovePointWorldPosition;
        }
    }

    public Vector3 CupInsideWorldPosition
    {
        get
        {
            if (cupInsidePoint != null)
                return cupInsidePoint.position;

            return CupEnterWorldPosition;
        }
    }

    private void Awake()
    {
        Image image = GetComponent<Image>();

        if (image != null)
            image.raycastTarget = true;

        if (completeEffect != null)
            completeEffect.SetActive(false);
    }

    private void Start()
    {

        InitFromContainer();
        // YENI - Level en ustte buzla baslarsa da secilemez bir column olusmasin.
        StartCoroutine(RevealExposedTop());
    }
    public void LoadColumnData(
    ColumnData columnData,
    FlowerColorId hiddenColorId,
    FlowerItem flowerPrefab,
    FlowerSpriteDatabase spriteDatabase,
    CupSpriteDataBase cupSpriteDataBase,
    int flowerScale)
    {
        ClearColumn();
        loadedSpriteDatabase = spriteDatabase;

        gameObject.SetActive(true);

        if (columnData == null)
            return;

        cupTargetColor = columnData.targetCupColor;//Column'un cap renk idsini alıyoruz

        for (int i = 0; i < columnData.flowersBottomToTop.Count; i++)
        {
            FlowerColorId colorId = columnData.flowersBottomToTop[i];

            FlowerItem flower = Instantiate(flowerPrefab, slotsBottomToTop[i].anchoredPosition,Quaternion.identity, flowerContainer);
            flower.name = $"Flower_{colorId}_{i}";
            // YENI - Freeze bir renk degil kilittir; buz altinda asil renk/sprite gorunur.
            bool frozen = colorId == FlowerColorId.Freeze;
            colorId = frozen ? columnData.GetFrozenFlowerColor(i) : colorId;
            flower.colorId = colorId;
            flower.ConfigureFreeze(frozen);
            flower.currentColumn = this;
            flower.hiddenColorId = columnData.GetHiddenFlowerColor(i);
            flower.Rect.sizeDelta =Vector2.one* flowerScale;
            Image image = flower.GetComponent<Image>();

            if (image != null && spriteDatabase != null)
            {
                image.sprite = spriteDatabase.GetSprite(colorId);
                //image.SetNativeSize();
            }

            Flowers.Add(flower);
        }

        //Get Cup Sprites from CupSpriteDataBase and set them to cupImage, cupFlowerImage, cupFrontImage, cupBackImage
        if(columnData.isEmptyColumn)
        {
            cupObject.SetActive(false);
            isEmptyColumn = true;
            FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
        }
        else
        {
            cupObject.SetActive(true);
            cupImage.sprite = cupSpriteDataBase.GetCupSprite(columnData.targetCupColor);
            
            cupFrontImage.sprite = cupSpriteDataBase.GetFrontCupSprite(columnData.targetCupColor);
            cupBackImage.sprite = cupSpriteDataBase.GetBackCupSprite(columnData.targetCupColor);

            for (int i = 0; i < cupFlowerImage.Length; i++)
            {
                cupFlowerImage[i].sprite = cupSpriteDataBase.GetComplateFlowerSprite(columnData.targetCupColor);
            }
        }
        


        Arrange(false);
    }

    public void ClearColumn()
    {
        Flowers.Clear();

        if (flowerContainer == null)
            return;

        for (int i = flowerContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(flowerContainer.GetChild(i).gameObject);
        }
    }
   
    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsCompleted)
            return;

        if (FlowerClickMoveController.Instance == null)
            return;

        if(!FlowerClickMoveController.Instance.isMixActive)
        FlowerClickMoveController.Instance.OnColumnClicked(this);
        else
        {
            FlowerClickMoveController.Instance.isMixActive = false;
            MixFlowersInColumn();
        }
        Vibration.VibratePop();
    }

    public void InitFromContainer()
    {
        Flowers.Clear();

        if (flowerContainer == null)
        {
            Debug.LogError($"{name} için flowerContainer atanmamış.");
            return;
        }

        FlowerItem[] items = flowerContainer.GetComponentsInChildren<FlowerItem>(true);

        foreach (FlowerItem item in items)
        {
            item.currentColumn = this;
            Flowers.Add(item);
        }

        Flowers.Sort((a, b) => a.Rect.position.y.CompareTo(b.Rect.position.y));

        Arrange(false);
    }
   

    #region Mix Booster
    public void MixFlowersInColumn()
    {
        if (isMixing)
            return;

        if (Flowers == null || Flowers.Count <= 1)
            return;

        StartCoroutine(MixFlowersRoutine());

    }
    private IEnumerator MixFlowersRoutine()
    {
        isMixing = true;

        if (Flowers == null || Flowers.Count <= 1)
        {
            isMixing = false;
            yield break;
        }

        // Mantıksal sıralamayı tersine çevir.
        Flowers.Reverse();

        int completedCount = 0;

        // Animasyon sırasında tıklanamasın.
        foreach (FlowerItem flower in Flowers)
        {
            flower.CanvasGroup.blocksRaycasts = false;
        }

        for (int i = 0; i < Flowers.Count; i++)
        {
            FlowerItem flower = Flowers[i];

            Vector2 startPosition = flower.Rect.anchoredPosition;
            Vector2 targetPosition = slotsBottomToTop[i].anchoredPosition;

            float sideOffset;

            // Çiçek yukarı çıkıyorsa sol taraftan,
            // aşağı iniyorsa sağ taraftan dolaşsın.
            if (targetPosition.y > startPosition.y)
            {
                sideOffset = -mixCurveWidth;
            }
            else if (targetPosition.y < startPosition.y)
            {
                sideOffset = mixCurveWidth;
            }
            else
            {
                // Ortadaki çiçek kendi yerinde kalıyorsa curve gerekmez.
                flower.Rect.anchoredPosition = targetPosition;
                completedCount++;
                continue;
            }
            SoundManager.Instance.PlayFlowerDropSound();
            StartCoroutine(
                MoveMixedFlowerCurve(
                    flower,
                    targetPosition,
                    sideOffset,
                    () => completedCount++
                )
            );

            yield return new WaitForSeconds(mixDelay);
        }

        yield return new WaitUntil(() => completedCount >= Flowers.Count);

        // Hierarchy sırasını da Flowers listesiyle eşitle.
        for (int i = 0; i < Flowers.Count; i++)
        {
            Flowers[i].Rect.SetSiblingIndex(i);
            Flowers[i].currentColumn = this;
            Flowers[i].CanvasGroup.blocksRaycasts = true;
        }

        // YENI - Karistirma sonrasinda aciga cikan gri/buzlu cicegi de cozer.
        yield return RevealExposedTop();
        isMixing = false;
        FlowerClickMoveController.Instance.backMoveButton.Clickable(false);
    }
    private IEnumerator MoveMixedFlowerCurve(
    FlowerItem flower,
    Vector2 targetPosition,
    float sideOffset,
    System.Action onComplete)
    {
        yield return FlowerClickMoveController.Instance.MoveLocalSideCurve(
            flower.Rect,
            targetPosition,
            mixDuration,
            sideOffset
        );

        flower.Rect.anchoredPosition = targetPosition;

        onComplete?.Invoke();
    }

    #endregion
    #region Cut Booster
    public List<FlowerItem> GetCutGroupFromFlower(FlowerItem clickedFlower)
    {
        if (IsCompleted)
            return null;

        if (clickedFlower == null)
            return null;

        if (Flowers == null || Flowers.Count == 0)
            return null;

        int clickedIndex = Flowers.IndexOf(clickedFlower);

        if (clickedIndex < 0)
            return null;

        // En alttaki çiçekten kesmeye izin verme.
        // Çünkü bu durumda komple column taşınmış olur.
        if (clickedIndex == 0)
        {
            Debug.Log("Column en alttan kesilemez.");
            return null;
        }

        int count = Flowers.Count - clickedIndex;

        if (count <= 0)
            return null;

        // YENI - Makas, uzeri hala buzlu bir cicegi tasiyarak kilidi atlayamaz.
        for (int i = clickedIndex; i < Flowers.Count; i++)
            if (Flowers[i].IsMoveLocked) return null;
        return Flowers.GetRange(clickedIndex, count);
    }
    #endregion
    public List<FlowerItem> GetSelectedGroupFromTopFlower(FlowerItem clickedFlower)
    {
        if (IsCompleted)
            return null;

        if (Flowers == null || Flowers.Count == 0)
            return null;

        int clickedIndex = Flowers.IndexOf(clickedFlower);

        if (clickedIndex < 0)
            return null;

        int topIndex = Flowers.Count - 1;



        if (clickedIndex != topIndex)
        {
            Debug.Log("Sadece en üstteki çiçek seçilebilir.");
            SoundManager.Instance.PlayWrongColumnSound();
            return null;
        }

        // YENI - Buzlu ust cicek animasyon tamamlanana kadar secilemez.
        if (clickedFlower.IsMoveLocked) return null;
        FlowerColorId selectedColor = clickedFlower.colorId;

        int startIndex = topIndex;

        for (int i = topIndex - 1; i >= 0; i--)
        {
            // YENI - Ayni renkte olsa bile alttaki buzlu cicek gruba katilmaz.
            if (!Flowers[i].IsMoveLocked && Flowers[i].colorId == selectedColor )
                startIndex = i;
            else
                break;
        }

        return Flowers.GetRange(startIndex, Flowers.Count - startIndex);
    }

    public bool CanAcceptColor(FlowerColorId colorId)
    {
        if (IsCompleted)
            return false;

        if (FreeSpace <= 0)
            return false;

        if (onlyAcceptTargetColor && colorId != targetColor && colorId!=FlowerColorId.Rainbow)
            return false;

        if (Flowers.Count == 0)
            return true;

        FlowerItem topFlower = Flowers[Flowers.Count - 1];
       
        // YENI - Kirilmakta olan buzun ustune yeni cicek birakilmaz.
        return !topFlower.IsMoveLocked && (topFlower.colorId == colorId || topFlower.colorId==FlowerColorId.Rainbow);
    }

    public int GetAcceptableMoveCount(List<FlowerItem> selectedGroup)
    {
        if (selectedGroup == null || selectedGroup.Count == 0)
            return 0;

        if (IsCompleted || FreeSpace <= 0) return 0;

        // YENI - Programatik tasimada da buz kilidi korunur.
        foreach (var item in selectedGroup) if (item == null || item.IsMoveLocked) return 0;
        FlowerColorId selectedColor = selectedGroup[0].colorId;
        if(selectedColor==FlowerColorId.Rainbow)
            return Mathf.Min(selectedGroup.Count, FreeSpace);

        foreach (FlowerItem flower in selectedGroup)
        {
            if (flower.colorId != selectedColor)
                return 0;
        }

        if (!CanAcceptColor(selectedColor))
            return 0;

        return Mathf.Min(selectedGroup.Count, FreeSpace);
    }

    public bool IsFullAndSameColor(FlowerItem flowerItem)
    {
        if (isEmptyColumn || IsCompleted || Flowers.Count == 0 || Flowers.Count != Capacity)
            return false;

        // Rainbow is a wildcard; every ordinary flower must match this pot's target.
        foreach (FlowerItem flower in Flowers)
        {
            // YENI - Buzlu cicek bulunan column tamamlanmis sayilmaz.
            if (flower.IsMoveLocked || (flower.colorId != cupTargetColor && flower.colorId != FlowerColorId.Rainbow))
                return false;
        }
        return true;
    }

    public List<FlowerItem> GetAllFlowersBottomToTopCopy()
    {
        return new List<FlowerItem>(Flowers);
    }

    public void RemoveGroup(List<FlowerItem> group)
    {
        if (group == null)
            return;

        foreach (FlowerItem flower in group)
        {
            Flowers.Remove(flower);
        }
        if(Flowers.Count == 0)
        {
            targetColor = FlowerColorId.Empty;
            if(IsCompleted==false)
                FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
        }
            
    }

    public void AttachFlowerWithoutArrange(FlowerItem flower)
    {
        flower.currentColumn = this;
        flower.Rect.SetParent(flowerContainer, true);
        flower.Rect.SetAsLastSibling();

        if (!Flowers.Contains(flower))
            Flowers.Add(flower);
    }

    public Vector3 GetSlotWorldPosition(int index)
    {
        index = Mathf.Clamp(index, 0, slotsBottomToTop.Length - 1);
        return slotsBottomToTop[index].position;
    }

    public void SetCompleted()
    {
        IsCompleted = true;

        Image image = GetComponent<Image>();

        if (image != null)
            image.raycastTarget = false;

        cupImage.gameObject.SetActive(false);
        completeParticleEffect.Play();
        if (growthSpiralEffect != null) growthSpiralEffect.PlayEffect();

        if (completeEffect != null)
        {
            completeEffect.SetActive(true);
            LeanTween.scale(completeEffect, Vector3.one*completeEffectScale, 1f).setEaseOutBack();
        }
        SoundManager.Instance.PlayColumnCompleteSound();
        Vibration.VibratePeek();
        LeanTween.value(flowerIvyImage.gameObject, 1f, 0f, 0.5f).setOnUpdate((float val) =>
        {
            flowerIvyImage.color = new Color(1f, 1f, 1f, val);
        });
        
    }

    public void Arrange(bool animated)
    {
        for (int i = 0; i < Flowers.Count; i++)
        {
            if (i >= slotsBottomToTop.Length)
                return;

            FlowerItem flower = Flowers[i];

            flower.Rect.SetSiblingIndex(i);

            Vector3 targetPosition = slotsBottomToTop[i].position;

            if (animated)
            {
                StartCoroutine(MoveToSlot(flower.Rect, targetPosition));
            }
            else
            {
                flower.Rect.position = targetPosition;
            }
        }
    }

    private IEnumerator MoveToSlot(RectTransform rect, Vector3 targetWorldPosition)
    {
        Vector3 startPosition = rect.position;
        float timer = 0f;

        while (timer < arrangeDuration)
        {
            timer += Time.deltaTime;

            float t = timer / arrangeDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            rect.position = Vector3.Lerp(startPosition, targetWorldPosition, t);

            yield return null;
        }

        rect.position = targetWorldPosition;
    }

    // YENI - Normal tasima, makas ve mix ayni gri/buz acilma akisini kullanir.
    public IEnumerator RevealExposedTop()
    {
        var top = GetTopFlower();
        if (top == null) yield break;
        if (top.colorId == FlowerColorId.Gray)
            TryChangeTopGrayFlowerColor(top.hiddenColorId, loadedSpriteDatabase);
        if (top.IsFrozen) yield return top.BreakFreeze();
    }

    #region Gray Flower Color Change
    public FlowerItem GetTopFlower()
    {
        if (Flowers == null || Flowers.Count == 0)
            return null;

        return Flowers[Flowers.Count - 1];
    }

    public FlowerColorId GetTopFlowerColor()
    {
        FlowerItem topFlower = GetTopFlower();

        if (topFlower == null)
            return FlowerColorId.Empty;

        return topFlower.colorId;
    }

    public bool TryChangeTopGrayFlowerColor(
        FlowerColorId newColorId,
        FlowerSpriteDatabase spriteDatabase)
    {
        FlowerItem topFlower = GetTopFlower();

        if (topFlower == null)
            return false;

        if (topFlower.colorId != FlowerColorId.Gray)
            return false;

        topFlower.colorId = newColorId;

        Image image = topFlower.GetComponent<Image>();

        if (image != null && spriteDatabase != null)
        {
            image.sprite = spriteDatabase.GetSprite(newColorId);
        }

        return true;
    }
    #endregion
}
