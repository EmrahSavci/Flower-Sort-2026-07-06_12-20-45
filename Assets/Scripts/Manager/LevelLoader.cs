using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }
    [Header("Oynatılacak Level")]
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


    private int currentMoves;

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
        LoadCurrentLevel();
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

        ClearAllColumns();

        currentMoves = currentLevelData.moveLimit;

        if (levelText != null)
            levelText.text = $"Level {currentLevelData.levelNumber}";

        if (movesText != null)
            movesText.text = currentMoves.ToString();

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
            column.name = "Column_" + (i + 1).ToString();
            column.LoadColumnData(
                columnData,
                currentLevelData.columns[i].hiddenFlowerTargetColor,
                flowerPrefab,
                flowerSpriteDatabase,
                cupSpriteDataBase
            );
        }

        Debug.Log($"Level yüklendi: {currentLevelData.levelNumber}");
    }
    public void AddExtraColumn()
    {
        FlowerColumn column = Instantiate(currentLevelData.flowerColumn, columnsParent);
        // sceneColumns[i].gameObject.SetActive(true);
        ColumnData extraColumn = new ColumnData();
        extraColumn.isEmptyColumn = true;
        column.LoadColumnData(
            extraColumn,
            extraColumn.hiddenFlowerTargetColor,
            flowerPrefab,
            flowerSpriteDatabase,
            cupSpriteDataBase
        );
    }
    private void ClearAllColumns()
    {
        foreach (FlowerColumn column in sceneColumns)
        {
            if (column != null)
                column.ClearColumn();
        }
    }

    public void SetLevel(LevelData levelData)
    {
        currentLevelData = levelData;
        LoadCurrentLevel();
    }

    public void DecreaseMove(int moveCount)
    {
        currentMoves-=moveCount;

        if (movesText != null)
            movesText.text = currentMoves.ToString();

        if (currentMoves <= 0)
        {
            Debug.Log("Hamle bitti.");
        }
    }
}