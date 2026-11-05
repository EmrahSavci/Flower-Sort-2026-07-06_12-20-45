using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }
    [Header("Oynatılacak Level")]
    [SerializeField] private bool isTestLevel;
    [SerializeField] private int testLevelIndex = 0;
    // YENI - Ayri freeze test asset'i; kampanyanin 250 level listesini degistirmez.
    [SerializeField] private LevelData testLevelData;
    [SerializeField] private LevelData currentLevelData;

    [Header("Sahnedeki hazır columnlar")]
    [SerializeField] private List<FlowerColumn> sceneColumns = new List<FlowerColumn>();
    [SerializeField] private Transform columnsParent;
    [Header("Prefab ve Sprite")]
    [SerializeField] private FlowerItem flowerPrefab;
    [SerializeField] private FlowerSpriteDatabase flowerSpriteDatabase;
    [SerializeField] private CupSpriteDataBase cupSpriteDataBase;
    [Header("UI")]
    [SerializeField] private TMPro.TextMeshProUGUI levelText;
    [SerializeField] private TMPro.TextMeshProUGUI movesText;
    [SerializeField] private BoosterCutColumn cutBooster;
    [SerializeField] private BoosterAddMove addMoveBooster;
    [SerializeField] private NewBoosterPanel newBoosterPanel;
    [SerializeField] private LevelData[] levels;
    [SerializeField] private bool loadOnStart = true;
    public int CurrentLevelIndex { get; private set; }
    public event Action LevelCompleted;
    public event Action LevelFailed;
    private readonly HashSet<FlowerColumn> finishedColumns = new HashSet<FlowerColumn>();
    private bool completionSent;
    // Tutorial raporlarını kampanya levellarından ayrı tutar.
    private bool analyticsTutorial;
    public System.Collections.Generic.IReadOnlyList<FlowerColumn> ActiveColumns => sceneColumns;
    public void LoadTutorial(LevelData data) { analyticsTutorial = true; CurrentLevelIndex = 0; currentLevelData = data; LoadCurrentLevel(); if (levelText != null) levelText.text = "Tutorial"; }
    public bool HasLevel(int index) => levels != null && index > 0 && index <= levels.Length && levels[index - 1] != null;
    public bool LoadLevel(int index)
    {
        if (!HasLevel(index)) return false;
        analyticsTutorial = false;
        if(isTestLevel)
        {
            // YENI - Ozel test leveli kayitli level numarasini degistirmeden yuklenir.
            if (testLevelData != null)
            {
                CurrentLevelIndex = 0;
                currentLevelData = testLevelData;
                LoadCurrentLevel();
                return true;
            }
            GameData.SetLevel(testLevelIndex);
            CurrentLevelIndex = testLevelIndex;
            currentLevelData = levels[testLevelIndex - 1];
        }
        else
        {
            CurrentLevelIndex = index;
            currentLevelData = levels[index - 1];
        }
        
        LoadCurrentLevel();
        return true;
    }
    public void NotifyColumnCompleted(FlowerColumn column)
    {
        if (completionSent || column == null || column.isEmptyColumn || !column.IsCompleted || !sceneColumns.Contains(column)) return;
        finishedColumns.Add(column);
        int targets = 0;
        foreach (var c in sceneColumns)
        {
            if (c == null || c.isEmptyColumn) continue;
            targets++;
            if (!c.IsCompleted || !finishedColumns.Contains(c)) return;
        }
        if (targets == 0) return;
        completionSent = true;
        // Ödül/reklam akışından önce bu denemenin başarılı sonucunu raporla.
        LevelProgressionAnalytics.Complete();
        LevelCompleted?.Invoke();
    }
    public int currentMoves;

    public Action<int> OnMove;

    
    void OnEnable()
    {
        OnMove += DecreaseMove;
    }
    void OnDisable()
    {
        OnMove -= DecreaseMove;
    }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }
    private void Start()
    {
        if (loadOnStart) LoadCurrentLevel();
    }

    public void LoadCurrentLevel()
    {
        if (currentLevelData == null)
        {
            Debug.LogError("Current Level Data atanmamış.");
            return;
        }

        if (flowerPrefab == null)
        {
            Debug.LogError("Flower Prefab atanmamış.");
            return;
        }

        if (FlowerClickMoveController.Instance != null) FlowerClickMoveController.Instance.ResetForLevel();
        ClearAllColumns();
        finishedColumns.Clear();
        completionSent = false;

        currentMoves = currentLevelData.moveLimit;
        addMoveBooster.maxMoveCount = currentMoves;
        addMoveBooster.ControllBooster(currentMoves);
        if (levelText != null)
            levelText.text = $"Level {(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.levelNumber)}";

        if (movesText != null)
        {
            movesText.text = currentMoves.ToString();
            LeanTween.cancel(movesText.gameObject);
            movesText.transform.localScale = Vector3.one;
        }
            

        for (int i = 0; i < currentLevelData.columnCount; i++)
        {
            //if (i >= currentLevelData.columns.Count)
            //{
            //    sceneColumns[i].gameObject.SetActive(false);
            //    continue;
            //}

            ColumnData columnData = currentLevelData.columns[i];
            
            FlowerColumn column=Instantiate(currentLevelData.flowerColumn, columnsParent);
            // sceneColumns[i].gameObject.SetActive(true);
            sceneColumns.Add(column);
            column.name = "Column_" + (i + 1).ToString();
            column.LoadColumnData(
                columnData,
                currentLevelData.columns[i].hiddenFlowerTargetColor,
                flowerPrefab,
                flowerSpriteDatabase,
                cupSpriteDataBase,
                currentLevelData.flowerScale
            );
        }

        Debug.Log($"Level yüklendi: {(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.levelNumber)}");

        FlowerClickMoveController.Instance.backMoveButton.Clickable(false);
        YsoCorp.GameUtils.YCManager.instance.OnGameStarted(CurrentLevelIndex);
        // Başarılı yükleme sonunda, gerçekten oynanan level numarasıyla Start gönder.
        LevelProgressionAnalytics.Begin(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.levelNumber, analyticsTutorial);
    }
    public const int MaxColumnCount = 8;
    public bool CanAddExtraColumn => currentLevelData != null && sceneColumns.Count < MaxColumnCount;

    public void AddExtraColumn()
    {
        if (!CanAddExtraColumn) return;
        FlowerColumn column = Instantiate(currentLevelData.flowerColumn, columnsParent);
        // sceneColumns[i].gameObject.SetActive(true);
        sceneColumns.Add(column);
        ColumnData extraColumn = new ColumnData();
        extraColumn.isEmptyColumn = true;
        column.LoadColumnData(
            extraColumn,
            extraColumn.hiddenFlowerTargetColor,
            flowerPrefab,
            flowerSpriteDatabase,
            cupSpriteDataBase,
            currentLevelData.flowerScale
        );
    }
    private void ClearAllColumns()
    {
        foreach (var column in columnsParent.GetComponentsInChildren<FlowerColumn>(true))
        {
            column.gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(column.gameObject);
            else DestroyImmediate(column.gameObject);
        }
        sceneColumns.Clear();
    }

    public void SetLevel(LevelData levelData)
    {
        analyticsTutorial = false;
        currentLevelData = levelData;
        LoadCurrentLevel();
    }
    public void ControllEmptyColumn()
    {
        FlowerClickMoveController.Instance.isHaveEmptyColumn = false;
        foreach (var column in sceneColumns)
        {
            if (column == null) continue;
            if (!column.IsCompleted && column.targetColor == FlowerColorId.Empty)
            {
                FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
            }
        }
        cutBooster.ActiveCutBooster();
    }
    public async void DecreaseMove(int moveCount)
    {
        currentMoves-=moveCount;

       
        addMoveBooster.ControllBooster(currentMoves);

        if (currentMoves<6)
        {
            LeanTween.scale(movesText.gameObject, Vector3.one * 1.2f, 0.2f).setLoopPingPong().setEaseInOutSine();
        }
        if (currentMoves < 0)
        {
            Debug.Log("Hamle bitti.");
            currentMoves = 0;
            // Bekleme sırasında yeni level açılırsa Fail eski denemeye ait kalır.
            int analyticsAttempt = LevelProgressionAnalytics.AttemptToken;
            await UniTask.Delay(2000);
            LevelFailed?.Invoke();
            YsoCorp.GameUtils.YCManager.instance.OnGameFinished(false);
            LevelProgressionAnalytics.Fail(analyticsAttempt);
           
        }
        if (movesText != null)
            movesText.text = currentMoves.ToString();
    }
    public void AddMoved(int moveCount)
    {
        currentMoves += moveCount;
        if (movesText != null)
            movesText.text = currentMoves.ToString();
        addMoveBooster.ControllBooster(currentMoves);
        if (currentMoves >= 6)
        {
            LeanTween.cancel(movesText.gameObject);
            movesText.transform.localScale = Vector3.one;
        }
    }
    public void ShowNewBooster(Sprite image, string name)
    {
        if (newBoosterPanel != null)
        {
            newBoosterPanel.SetBoosterData(image, name);
            newBoosterPanel.gameObject.SetActive(true);
        }
    }
}