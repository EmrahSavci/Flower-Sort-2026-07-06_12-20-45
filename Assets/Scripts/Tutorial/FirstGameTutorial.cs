using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class FirstGameTutorial : MonoBehaviour
{
    [SerializeField] private LevelData tutorialLevel;
    [SerializeField] private GameObject overlay;
    [SerializeField] private Button tapTarget;
    [SerializeField] private Image hand;
    [SerializeField] private Sprite[] handFrames;
    [SerializeField] private TextMeshProUGUI instruction;
    [SerializeField] private int[] sourceColumns = { 0, 2, 1, 3 };
    [SerializeField] private int[] targetColumns = { 3, 0, 2, 1 };
    private LevelLoader loader;
    private LevelFlow flow;
    private int step;
    private bool choosingTarget, waiting;
    private Transform focus;
    private Canvas canvas;
    private float frameTime;
    private RectTransform tapRect;
    private Vector2 flowerTapSize;
    private readonly Vector3[] columnCorners = new Vector3[4];
    public bool IsActive { get; private set; }
    public bool ShouldStart => tutorialLevel != null && !GameData.TutorialCompleted;
    private void Awake()
    {
        canvas = overlay.GetComponentInParent<Canvas>();
        tapRect = tapTarget.GetComponent<RectTransform>();
        flowerTapSize = tapRect.sizeDelta;
        tapTarget.onClick.AddListener(OnTap);
    }
    private void OnDestroy() { if (tapTarget != null) tapTarget.onClick.RemoveListener(OnTap); }
    public void Begin(LevelLoader levelLoader, LevelFlow levelFlow)
    {
        Cancel(); loader = levelLoader; flow = levelFlow;
        IsActive = true; step = 0; choosingTarget = waiting = false;
        loader.LoadTutorial(tutorialLevel);
        overlay.SetActive(true); //overlay.transform.SetAsLastSibling();
        SetPrompt();
    }
    public void Cancel()
    {
        StopAllCoroutines(); IsActive = false; focus = null;
        if (overlay != null) overlay.SetActive(false);
    }
    private void OnDisable() { Cancel(); }
    private void SetPrompt()
    {
        var columns = loader.ActiveColumns;
        if (step >= sourceColumns.Length) return;
        var source = columns[sourceColumns[step]];
        var target = columns[targetColumns[step]];
        focus = choosingTarget ? target.FlowerContainer : source.GetTopFlower()?.transform;
        instruction.text = choosingTarget ? (step == 0 ? "Tap the empty vine" : "Tap the matching vine") : "Tap the top flower";
        instruction.text += "\n" + (step + 1) + " / " + sourceColumns.Length;
        hand.gameObject.SetActive(true); tapTarget.interactable = true;
    }
    private void LateUpdate()
    {
        if (!IsActive || waiting || focus == null) return;
        var rect = (RectTransform)overlay.transform;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(camera, focus.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, camera, out var point);
        if (choosingTarget)
        {
            // Convert the whole column to overlay coordinates, including Canvas/layout scaling.
            var columnRect = (RectTransform)loader.ActiveColumns[targetColumns[step]].transform;
            columnRect.GetWorldCorners(columnCorners);
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            for (int i = 0; i < columnCorners.Length; i++)
            {
                var cornerScreen = RectTransformUtility.WorldToScreenPoint(camera, columnCorners[i]);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, cornerScreen, camera, out var corner);
                min = Vector2.Min(min, corner);
                max = Vector2.Max(max, corner);
            }
            tapRect.anchoredPosition = (min + max) * .5f;
            tapRect.sizeDelta = max - min;
        }
        else
        {
            tapRect.anchoredPosition = point;
            tapRect.sizeDelta = flowerTapSize;
        }
        hand.rectTransform.anchoredPosition = point + new Vector2(68, -75);
        frameTime += Time.unscaledDeltaTime;
        if (handFrames != null && handFrames.Length > 0) hand.sprite = handFrames[(int)(frameTime * 10f) % handFrames.Length];
        hand.rectTransform.localScale = Vector3.one * (1f + .06f * Mathf.Sin(frameTime * 6f));
    }
    private void OnTap()
    {
        var movement = FlowerClickMoveController.Instance;
        if (!IsActive || waiting || movement == null || movement.IsAnimating) return;
        if (!choosingTarget)
        {
            var flower = loader.ActiveColumns[sourceColumns[step]].GetTopFlower();
            if (flower == null) return;
            movement.OnFlowerClicked(flower);
            choosingTarget = true; SetPrompt();
        }
        else
        {
            movement.OnColumnClicked(loader.ActiveColumns[targetColumns[step]]);
            waiting = true; tapTarget.interactable = false; hand.gameObject.SetActive(false);
            instruction.text = "Match four flowers of the same color";
            StartCoroutine(AfterMove());
        }
    }
    private IEnumerator AfterMove()
    {
        yield return null;
        yield return new WaitUntil(() => FlowerClickMoveController.Instance == null || !FlowerClickMoveController.Instance.IsAnimating);
        if (!IsActive) yield break;
        step++; choosingTarget = false; waiting = false;
        if (step < sourceColumns.Length) { SetPrompt(); yield break; }
        for (int i = 0; i < 3; i++)
            if (!loader.ActiveColumns[i].IsCompleted) { Begin(loader, flow); yield break; }
        instruction.text = "Great job! Let's play!";
        yield return new WaitForSecondsRealtime(1.2f);
        GameData.CompleteTutorial();
        Cancel(); flow.FinishTutorial();
    }
}
