using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FlowerClickMoveController : MonoBehaviour
{
    public static FlowerClickMoveController Instance { get; private set; }

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform dragLayer;

    [Header("Animasyon ayarları")]
    [SerializeField] private float exitUpDuration = 0.08f;
    [SerializeField] private float curveDuration = 0.35f;
    [SerializeField] private float dropDuration = 0.16f;
    [SerializeField] private float delayBetweenFlowers = 0.06f;
    [SerializeField] private float curveHeight = 180f;

    [Header("Column tamamlanma animasyonu")]
    [SerializeField] private float completeExitDuration = 0.08f;
    [SerializeField] private float completeCurveDuration = 0.28f;
    [SerializeField] private float completeEnterDuration = 0.12f;
    [SerializeField] private float completeDelayBetweenFlowers = 0.04f;
    [SerializeField] private float completeCurveHeight = 120f;
    [SerializeField] private float completeScaleOutDuration = 0.08f;

    private Camera uiCamera;

    private FlowerColumn selectedSourceColumn;
   public  FlowerColumn _sourceColumn;
    private List<FlowerItem> selectedGroup;
   
    private bool isAnimating;
    public bool IsAnimating => isAnimating;


    [Header("Flower Sprite Database")]
    [SerializeField] private FlowerSpriteDatabase flowerSpriteDatabase;

    [Header("Gray çiçek açılınca dönüşeceği renk")]
    [SerializeField] private FlowerColorId grayUnlockColor = FlowerColorId.Blue;

    [Space(15)]
    [Header("Boosters Buttons")]

    [Header("Back Goto")]
    public BoosterBackMove backMoveButton;

    [SerializeField] private List<FlowerItem> selectedItems;
    [SerializeField] private FlowerColumn previousColumn;
    [SerializeField] private bool isFlowerBackMove;

    [Header("Mix Booster")]
    public bool isMixActive = false;
    public Action OnMixBooster;

    
    [Header("Cut Booster")]
    public bool isCutActive = false;
    public bool isHaveEmptyColumn = false;
    private FlowerColumn cutSourceColumn;
    private List<FlowerItem> cutSelectedGroup;

    public Action OnCutBooster;
    private void Awake()
    {
        Instance = this;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            uiCamera = null;
        else
            uiCamera = canvas.worldCamera;
    }
    private void Start()
    {
       
    }
    public void OnFlowerClicked(FlowerItem clickedFlower)
    {
        if (isAnimating)
            return;

        if (clickedFlower == null || clickedFlower.currentColumn == null)
            return;
        if (isCutActive)
        {
            HandleCutFlowerClick(clickedFlower);
            return;
        }
        if (isMixActive)
        {
            ClearSelection();

            isMixActive = false;

            clickedFlower.currentColumn.MixFlowersInColumn();
            OnMixBooster?.Invoke();
            return;
        }
        // Bir grup seçiliyken başka column içindeki çiçeğe tıklanırsa,
        // o çiçeğin bulunduğu column hedef kabul edilir.
        if (selectedGroup != null && selectedSourceColumn != null)
        {
            if (clickedFlower.currentColumn != selectedSourceColumn)
            {
                TryMoveSelectedGroupTo(clickedFlower.currentColumn);
                SelectFlowerGroup(clickedFlower);//hedef columda çiçek üzerine tıklanırsa Yeni çiçek seçimi yapılır.
                return;
            }
        }

        SelectFlowerGroup(clickedFlower);
    }

    public void OnColumnClicked(FlowerColumn clickedColumn)
    {
        if (isAnimating)
            return;

        if (clickedColumn == null)
            return;

        
        
        if (isCutActive)
        {
            if (cutSelectedGroup == null || cutSourceColumn == null)
            {
                Debug.Log("Önce kesilecek çiçeği seç.");
                return;
            }

            TryMoveCutGroupTo(clickedColumn);

            return;
        }
        // Normal seçimde column'un herhangi bir yerine basmak üstteki renk grubunu seçer.
        // Grup zaten seçiliyse mevcut hedefe taşıma davranışı aynen devam eder.
        if (selectedGroup == null || selectedSourceColumn == null)
        {
            SelectFlowerGroup(clickedColumn.GetTopFlower());
            return;
        }
        previousColumn = clickedColumn;
        TryMoveSelectedGroupTo(clickedColumn);
    }

    private void SelectFlowerGroup(FlowerItem clickedFlower)
    {
        // Alt çiçeğe tıklansa da normal seçim daima column'un en üstünden başlar.
        // Makas kendi HandleCutFlowerClick akışını kullandığı için kesim noktası değişmez.
        // Başarılı taşıma başladıysa hedefte ikinci bir seçim oluşturmamayı da sağlar.
        if (isAnimating || clickedFlower == null || clickedFlower.currentColumn == null
            || clickedFlower.currentColumn.IsCompleted)
            return;

        clickedFlower = clickedFlower.currentColumn.GetTopFlower();
        if (clickedFlower == null)
            return;

        selectedItems.Clear();
        previousColumn = null;
        //Seçili çiçek tekrar tıklanırsa seçim iptal edilir.
        if (clickedFlower.isSelectedFlower)
        {
            ClearSelection();
            return;
        }

        // Yeni bir çiçek seçildiğinde önceki seçim iptal edilir.
        ClearSelectionVisual();

        FlowerColumn sourceColumn = clickedFlower.currentColumn;

        List<FlowerItem> group = sourceColumn.GetSelectedGroupFromTopFlower(clickedFlower);

        if (group == null || group.Count == 0)
            return;

        selectedSourceColumn = sourceColumn;
        selectedGroup = group;

        previousColumn = selectedSourceColumn;
        foreach (FlowerItem flower in selectedGroup)
        {
            if(selectedItems.Count<LevelLoader.Instance.currentMoves)
            {
                flower.SetSelected(true);
                selectedItems.Add(flower);
            }
        }
        SoundManager.Instance.PlayFlowerSelectSound();
        Vibration.VibratePop();
    }

    //Çiçekleri geri alma işlemi
    public void BackMoveFlower()
    {
        Debug.Log("Önceki kolumn:" + previousColumn.name + "   hedef colum: " + _sourceColumn.name);
        StartCoroutine(MoveGroupRoutine(previousColumn, _sourceColumn, selectedItems));
        
        //selectedItems.Clear();
        //previousColumn = null;
        backMoveButton.Clickable(false);
    }
    #region Cut Booster
    private void HandleCutFlowerClick(FlowerItem clickedFlower)
    {
        FlowerColumn column = clickedFlower.currentColumn;

        if (column == null)
            return;

        // Henüz kesilecek grup seçilmediyse
        if (cutSelectedGroup == null)
        {
            List<FlowerItem> group =
                column.GetCutGroupFromFlower(clickedFlower);

            if (group == null || group.Count == 0)
            {
                Debug.Log("Bu noktadan column kesilemez.");

                // İstersen yanlış seçim sesi:
                 SoundManager.Instance.PlayWrongColumnSound();

                return;
            }

            cutSourceColumn = column;
            cutSelectedGroup = group;

            foreach (FlowerItem flower in cutSelectedGroup)
            {
                flower.SetSelected(true);
            }

            Debug.Log(
                $"Kesilecek çiçek sayısı: {cutSelectedGroup.Count}"
            );

            SoundManager.Instance.PlayFlowerSelectSound();

            return;
        }


        // Kesilecek grup zaten seçiliyken
        // başka dolu column'daki çiçeğe basılırsa
        // hedef olarak kabul etmiyoruz.
        if (column != cutSourceColumn)
        {
            Debug.Log("Kesilen çiçekler sadece boş sarmaşığa taşınabilir.");

             SoundManager.Instance.PlayWrongColumnSound();
        }
    }
    public void ActivateCutBooster()
    {
        if (isAnimating)
            return;

        ClearSelection();

        // Mix açıksa kapat.
        isMixActive = false;

        cutSourceColumn = null;
        cutSelectedGroup = null;

        isCutActive = true;

        Debug.Log("Cut Booster aktif. Kesmek istediğin çiçeği seç.");
    }
    private void TryMoveCutGroupTo(FlowerColumn targetColumn)
    {
        if (targetColumn == null)
            return;

        if (cutSourceColumn == null)
            return;

        if (cutSelectedGroup == null || cutSelectedGroup.Count == 0)
            return;


        // Aynı column olamaz.
        if (targetColumn == cutSourceColumn)
        {
            Debug.Log("Aynı column hedef seçilemez.");
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        // Yalnızca tamamen boş column.
        if (targetColumn.FlowerCount > 0)
        {
            Debug.Log("Makas ile kesilen grup sadece boş column'a taşınabilir.");

             SoundManager.Instance.PlayWrongColumnSound();

            return;
        }


        // İstersen yalnızca gerçek boş sarmaşıklara izin ver.
        if (!targetColumn.isEmptyColumn)
        {
            Debug.Log("Bu column Cut Booster hedefi değil.");
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        // Grup hedefe sığmalı.
        if (targetColumn.FreeSpace < cutSelectedGroup.Count)
        {
            Debug.Log(
                $"Boş yer yetersiz. Gerekli: {cutSelectedGroup.Count}, " +
                $"Mevcut: {targetColumn.FreeSpace}"
            );
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        FlowerColumn sourceColumn = cutSourceColumn;

        List<FlowerItem> group =
            new List<FlowerItem>(cutSelectedGroup);


        // Seçim görsellerini kaldır.
        foreach (FlowerItem flower in group)
        {
            flower.SetSelected(false);
        }


        cutSelectedGroup = null;
        cutSourceColumn = null;

        isCutActive = false;


        // Normal Undo state'ine karışmasın.
        isFlowerBackMove = false;

        if (backMoveButton != null)
            backMoveButton.Clickable(false);


        StartCoroutine(
            MoveCutGroupRoutine(
                sourceColumn,
                targetColumn,
                group
            )
        );


        // Booster UI güncellensin.
        OnCutBooster?.Invoke();
    }
    private IEnumerator MoveCutGroupRoutine(
    FlowerColumn sourceColumn,
    FlowerColumn targetColumn,
    List<FlowerItem> cutGroupBottomToTop)
    {
        isAnimating = true;

        int targetStartIndex = targetColumn.FlowerCount;


        // ==============================
        // KAYNAKTAN ÇIKAR
        // ==============================

        sourceColumn.RemoveGroup(cutGroupBottomToTop);


        // Kaynak column'da Gray çiçek ortaya çıktıysa aç.
        FlowerItem sourceTopFlower =
            sourceColumn.GetTopFlower();

        if (sourceTopFlower != null &&
            sourceTopFlower.colorId == FlowerColorId.Gray)
        {
            sourceColumn.TryChangeTopGrayFlowerColor(
                sourceTopFlower.hiddenColorId,
                flowerSpriteDatabase
            );
        }


        // Alt tarafta kalan çiçekleri yeniden diz.
        sourceColumn.Arrange(true);


        // ==============================
        // ÜSTTEN ALTA DOĞRU TAŞI
        // ==============================

        List<FlowerItem> moveOrder =
            new List<FlowerItem>(cutGroupBottomToTop);

        moveOrder.Reverse();

        int completedCount = 0;


        for (int i = 0; i < moveOrder.Count; i++)
        {
            FlowerItem flower = moveOrder[i];

            int targetSlotIndex =
                targetStartIndex + i;

            Vector3 finalWorldPosition =
                targetColumn.GetSlotWorldPosition(targetSlotIndex);


            StartCoroutine(
                MoveSingleFlowerRoutine(
                    flower,

                    sourceColumn.MovePointWorldPosition,

                    targetColumn.MovePointWorldPosition,

                    finalWorldPosition,

                    targetColumn,

                    () => completedCount++
                )
            );


            yield return new WaitForSeconds(
                delayBetweenFlowers
            );
        }


        yield return new WaitUntil(
            () => completedCount >= moveOrder.Count
        );


        // Hedef normal renkli column değil,
        // boş yardımcı sarmaşık olduğu için
        // completion kontrolüne gerek yok.

        if (backMoveButton != null)
            backMoveButton.Clickable(false);
        isAnimating = false;
    }
    #endregion
    private void TryMoveSelectedGroupTo(FlowerColumn targetColumn)
    {
        if (targetColumn == null)
            return;

        if (targetColumn == selectedSourceColumn)
        {
            ClearSelection();
            return;
        }

        int moveCount = targetColumn.GetAcceptableMoveCount(selectedGroup);

        if (moveCount <= 0)
        {
            Debug.Log("Bu column'a çiçek taşınamaz.");
            SoundManager.Instance.PlayWrongColumnSound();
            ClearSelection();
            return;
        }

        // Eğer 5 çiçek seçili ama hedefte 4 boş yer varsa,
        // en üstten 4 çiçek gider, en alttaki 1 çiçek kaynakta kalır.
        List<FlowerItem> moveGroup = selectedGroup.GetRange(
            selectedGroup.Count - moveCount,
            moveCount
        );
        LevelLoader.Instance.OnMove?.Invoke(moveGroup.Count);
         _sourceColumn = selectedSourceColumn;
        
        ClearSelectionVisual();

        selectedGroup = null;
        selectedSourceColumn = null;

        StartCoroutine(MoveGroupRoutine(_sourceColumn, targetColumn, moveGroup));
        isFlowerBackMove = true;
    }

    private IEnumerator MoveGroupRoutine(
    FlowerColumn sourceColumn,
    FlowerColumn targetColumn,
    List<FlowerItem> moveGroupBottomToTop)
    {
        isAnimating = true;

        int targetStartIndex = targetColumn.FlowerCount;

        sourceColumn.RemoveGroup(moveGroupBottomToTop);

        // Seçilen çiçekler kaynak column'dan çıktıktan sonra,
        // kaynak column'da kalan en üst çiçeği kontrol ediyoruz.
        FlowerItem sourceTopFlower = sourceColumn.GetTopFlower();

        if (sourceTopFlower != null)
        {
            Debug.Log("Kaynak column yeni en üst çiçek: " + sourceTopFlower.colorId);

            if (sourceTopFlower.colorId == FlowerColorId.Gray)
            {
                sourceColumn.TryChangeTopGrayFlowerColor(
                    sourceTopFlower.hiddenColorId,
                    flowerSpriteDatabase
                );

                Debug.Log("Gray çiçek açıldı ve rengi değiştirildi: " + grayUnlockColor);
            }
        }
        sourceColumn.Arrange(true);

        List<FlowerItem> moveOrderTopToBottom = new List<FlowerItem>(moveGroupBottomToTop);
        moveOrderTopToBottom.Reverse();

        int completedCount = 0;

        for (int i = 0; i < moveOrderTopToBottom.Count; i++)
        {
            FlowerItem flower = moveOrderTopToBottom[i];

            int targetSlotIndex = targetStartIndex + i;
            Vector3 finalWorldPosition = targetColumn.GetSlotWorldPosition(targetSlotIndex);

            StartCoroutine(MoveSingleFlowerRoutine(
                flower,
                sourceColumn.MovePointWorldPosition,
                targetColumn.MovePointWorldPosition,
                finalWorldPosition,
                targetColumn,
                () => completedCount++
            ));

            yield return new WaitForSeconds(delayBetweenFlowers);
        }

        yield return new WaitUntil(() => completedCount >= moveOrderTopToBottom.Count);

       
        // Hedef column tamamen dolduysa ve tek renk olduysa saksıya gönder.
        if (targetColumn.IsFullAndSameColor(moveGroupBottomToTop[0]))
        {
            yield return StartCoroutine(CompleteColumnRoutine(targetColumn));
        }
        else if (isFlowerBackMove)
        {
            backMoveButton.Clickable(true);
            isFlowerBackMove = false;
        }
            //adımı geri alma butonunu aktif ediyoruz
        isAnimating = false;
        LevelLoader.Instance.ControllEmptyColumn();
    }

    private IEnumerator CompleteColumnRoutine(FlowerColumn column)
    {
        

        List<FlowerItem> allFlowersBottomToTop = column.GetAllFlowersBottomToTopCopy();

        if (allFlowersBottomToTop == null || allFlowersBottomToTop.Count == 0)
            yield break;

        column.RemoveGroup(allFlowersBottomToTop);

        List<FlowerItem> moveOrderTopToBottom = new List<FlowerItem>(allFlowersBottomToTop);
        moveOrderTopToBottom.Reverse();

        int completedCount = 0;

        for (int i = 0; i < moveOrderTopToBottom.Count; i++)
        {
            FlowerItem flower = moveOrderTopToBottom[i];

            StartCoroutine(MoveCompletedFlowerIntoCupRoutine(
                flower,
                column,
                () => {  completedCount++; Vibration.VibratePop(); SoundManager.Instance.PlayFlowerCollectSound(); }
            ));

            yield return new WaitForSeconds(completeDelayBetweenFlowers);
        }
        column.SetCompleted();
        backMoveButton.Clickable(false);
        yield return new WaitUntil(() => completedCount >= moveOrderTopToBottom.Count);
        LevelLoader.Instance.NotifyColumnCompleted(column);
        LevelLoader.Instance.ControllEmptyColumn();
    }

    private IEnumerator MoveCompletedFlowerIntoCupRoutine(
        FlowerItem flower,
        FlowerColumn column,
        System.Action onComplete)
    {
        LeanTween.cancel(flower.gameObject);

        Vector3 startScale = flower.Rect.localScale;

        flower.CanvasGroup.blocksRaycasts = false;
        flower.SetSelected(false, true);

        flower.Rect.SetParent(dragLayer, true);
        flower.Rect.SetAsLastSibling();
        flower.GetComponent<FlowerMotionTrail>()?.BeginTrail(dragLayer);

        Vector2 exitLocal = WorldToDragLayerLocal(column.MovePointWorldPosition);
        Vector2 cupEnterLocal = WorldToDragLayerLocal(column.CupEnterWorldPosition);
        Vector2 cupInsideLocal = WorldToDragLayerLocal(column.CupInsideWorldPosition);

        // 1) Çiçek önce column ucuna çıksın.
        yield return MoveLocalLine(
            flower.Rect,
            exitLocal,
            completeExitDuration,
            LeanTweenType.easeOutSine
        );

        // 2) Curve ile saksı ağzına gitsin.
        yield return MoveLocalCurve(
            flower.Rect,
            cupEnterLocal,
            completeCurveDuration,
            completeCurveHeight
        );

        // 3) Saksının içine insin.
        yield return MoveLocalLine(
            flower.Rect,
            cupInsideLocal,
            completeEnterDuration,
            LeanTweenType.easeInSine
        );

        flower.GetComponent<FlowerMotionTrail>()?.EndTrail();
        flower.Rect.SetParent(column.CupInsideContainer, true);
        flower.Rect.position = column.CupInsideWorldPosition;

        if (column.HideFlowersAfterComplete)
        {
            yield return ScaleOutFlower(flower.Rect, completeScaleOutDuration);
            flower.gameObject.SetActive(false);
            SoundManager.Instance.PlayFlowerDropSound();
        }
        //else
        //{
        //    flower.Rect.localScale = startScale;
        //}

        flower.CanvasGroup.blocksRaycasts = true;

        onComplete?.Invoke();
    }

    private IEnumerator ScaleOutFlower(RectTransform rect, float duration)
    {
        bool completed = false;

        Vector3 startScale = rect.localScale;

        LeanTween.scale(rect.gameObject, Vector3.zero, duration)
            
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);

        rect.localScale = startScale;
    }
    private IEnumerator MoveSingleFlowerRoutine(
        FlowerItem flower,
        Vector3 sourceExitWorldPosition,
        Vector3 targetEntryWorldPosition,
        Vector3 finalWorldPosition,
        FlowerColumn targetColumn,
        System.Action onComplete)
    {
        LeanTween.cancel(flower.gameObject);

        flower.CanvasGroup.blocksRaycasts = false;

        flower.Rect.SetParent(dragLayer, true);
        flower.Rect.SetAsLastSibling();
        flower.GetComponent<FlowerMotionTrail>()?.BeginTrail(dragLayer);

        Vector2 sourceExitLocal = WorldToDragLayerLocal(sourceExitWorldPosition);
        Vector2 targetEntryLocal = WorldToDragLayerLocal(targetEntryWorldPosition);
        Vector2 finalLocal = WorldToDragLayerLocal(finalWorldPosition);

        // 1) Kaynak column'un üst ucuna çık.
        yield return MoveLocalLine(
            flower.Rect,
            sourceExitLocal,
            exitUpDuration,
            LeanTweenType.easeOutSine
        );

        // 2) Curve şeklinde hedef column'un üst ucuna git.
        yield return MoveLocalCurve(
            flower.Rect,
            targetEntryLocal,
            curveDuration,
            curveHeight
        );

        // 3) Hedef column'un üstünden aşağı slot pozisyonuna in.
        yield return MoveLocalLine(
            flower.Rect,
            finalLocal,
            dropDuration,
            LeanTweenType.easeInOutSine
        );

        flower.GetComponent<FlowerMotionTrail>()?.EndTrail();
        targetColumn.AttachFlowerWithoutArrange(flower);
        flower.Rect.position = finalWorldPosition;

        flower.CanvasGroup.blocksRaycasts = true;
        flower.SetSelected(false);
        onComplete?.Invoke();
        Vibration.VibratePop();
    }

    private IEnumerator MoveLocalLine(
        RectTransform rect,
        Vector2 targetLocalPosition,
        float duration,
        LeanTweenType easeType)
    {
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;
        SoundManager.Instance.PlayFlowerMoveSound();
        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(easeType)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = Vector2.Lerp(
                    startPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    public IEnumerator MoveLocalCurve(
        RectTransform rect,
        Vector2 targetLocalPosition,
        float duration,
        float height)
    {
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;

        Vector2 controlPosition =
            (startPosition + targetLocalPosition) * 0.5f + Vector2.up * height;

        SoundManager.Instance.PlayFlowerSwapSound();

        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(LeanTweenType.easeInOutSine)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = QuadraticBezier(
                    startPosition,
                    controlPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    private Vector2 QuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
    {
        float oneMinusT = 1f - t;

        return oneMinusT * oneMinusT * p0 +
               2f * oneMinusT * t * p1 +
               t * t * p2;
    }

    //Mix booster özelliği için
    public IEnumerator MoveLocalSideCurve(
    RectTransform rect,
    Vector2 targetLocalPosition,
    float duration,
    float sideOffset)
    {
        var motionTrail = rect.GetComponent<FlowerMotionTrail>();
        motionTrail?.BeginTrail((RectTransform)rect.parent);
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;

        // Başlangıç ve hedefin orta noktası
        Vector2 middlePoint = (startPosition + targetLocalPosition) * 0.5f;

        // Curve'ü sağa veya sola doğru dışarı taşıyoruz.
        Vector2 controlPosition = middlePoint + Vector2.right * sideOffset;

        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(LeanTweenType.easeInOutSine)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = QuadraticBezier(
                    startPosition,
                    controlPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                rect.anchoredPosition = targetLocalPosition;
                completed = true;
                SoundManager.Instance.PlayFlowerSwapSound();
            });

        yield return new WaitUntil(() => completed);
        motionTrail?.EndTrail();
    }
    private Vector2 WorldToDragLayerLocal(Vector3 worldPosition)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
            uiCamera,
            worldPosition
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer,
            screenPoint,
            uiCamera,
            out Vector2 localPoint
        );

        return localPoint;
    }

    public void ResetForLevel()
    {
        StopAllCoroutines();
        ClearSelection();
        isAnimating = false;
        isMixActive = false;
        isCutActive = false;
        cutSourceColumn = null;
        cutSelectedGroup = null;
        previousColumn = null;
        _sourceColumn = null;
        if (selectedItems != null) selectedItems.Clear();
        if (backMoveButton != null) backMoveButton.Clickable(false);
    }

    private void ClearSelection()
    {
        ClearSelectionVisual();

        selectedGroup = null;
        selectedSourceColumn = null;
        Vibration.VibratePop();
    }

    private void ClearSelectionVisual()
    {
        if (selectedGroup == null)
            return;

        foreach (FlowerItem flower in selectedGroup)
        {
            if (flower != null)
                flower.SetSelected(false);
        }
        Vibration.VibratePop();
    }
}