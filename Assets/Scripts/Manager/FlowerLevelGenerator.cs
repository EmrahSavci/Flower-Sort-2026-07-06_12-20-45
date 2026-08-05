using System.Collections.Generic;
using UnityEngine;

public class FlowerLevelGenerator : MonoBehaviour
{
    [Header("Level Ayarları")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private int moveLimit = 20;

    [Header("Board Ayarları")]
    [SerializeField] private int colorCount = 4;
    [SerializeField] private int columnCapacity = 5;
    [SerializeField] private int emptyColumnCount = 2;

    [Header("Karıştırma")]
    [SerializeField] private int shuffleMoveCount = 40;

    [Header("Layout")]
    [SerializeField] private int maxColumnPerRow = 5;

    [Header("Kullanılacak Renkler")]
    [SerializeField]
    private List<FlowerColorId> availableColors = new List<FlowerColorId>
    {
        FlowerColorId.Blue,
        FlowerColorId.Pink,
        FlowerColorId.Yellow,
        FlowerColorId.Orange,
        FlowerColorId.Red,
        FlowerColorId.Purple,
        FlowerColorId.Green,
        FlowerColorId.Cyan
    };

    [Header("Debug")]
    [SerializeField] private LevelData lastGeneratedLevel;

    [ContextMenu("Generate Level")]
    public void GenerateLevelContext()
    {
        lastGeneratedLevel = GenerateLevel();
        Debug.Log("Level generated.");
    }

    public LevelData GenerateLevel()
    {
        ValidateSettings();

        LevelData levelData = ScriptableObject.CreateInstance<LevelData>();
        levelData.levelNumber = levelNumber;
        levelData.moveLimit = moveLimit;
        levelData.columnCapacity = columnCapacity;
        levelData.columns = CreateSolvedColumns();

        ShuffleLevel(levelData);

        ApplyColumnLayout(levelData);
        ApplyCupTargets(levelData);

        return levelData;
    }

    private void ValidateSettings()
    {
        colorCount = Mathf.Clamp(colorCount, 1, availableColors.Count);
        columnCapacity = Mathf.Max(2, columnCapacity);
        emptyColumnCount = Mathf.Max(1, emptyColumnCount);
        shuffleMoveCount = Mathf.Max(0, shuffleMoveCount);
        maxColumnPerRow = Mathf.Max(1, maxColumnPerRow);
    }

    private List<ColumnData> CreateSolvedColumns()
    {
        List<ColumnData> columns = new List<ColumnData>();

        for (int i = 0; i < colorCount; i++)
        {
            FlowerColorId color = availableColors[i];

            ColumnData column = new ColumnData();
            column.hasCup = true;
            column.isEmptyColumn = false;
            column.targetCupColor = color;

            for (int f = 0; f < columnCapacity; f++)
            {
                column.flowersBottomToTop.Add(color);
            }

            columns.Add(column);
        }

        for (int i = 0; i < emptyColumnCount; i++)
        {
            ColumnData emptyColumn = new ColumnData();
            emptyColumn.hasCup = false;
            emptyColumn.isEmptyColumn = true;
            emptyColumn.flowersBottomToTop = new List<FlowerColorId>();

            columns.Add(emptyColumn);
        }

        return columns;
    }

    private void ShuffleLevel(LevelData levelData)
    {
        int safetyCounter = 0;
        int successfulMoves = 0;

        while (successfulMoves < shuffleMoveCount && safetyCounter < shuffleMoveCount * 20)
        {
            safetyCounter++;

            int fromIndex = Random.Range(0, levelData.columns.Count);
            int toIndex = Random.Range(0, levelData.columns.Count);

            if (fromIndex == toIndex)
                continue;

            ColumnData fromColumn = levelData.columns[fromIndex];
            ColumnData toColumn = levelData.columns[toIndex];

            if (!CanMoveForShuffle(fromColumn, toColumn))
                continue;

            int moveCount = GetMovableCountForShuffle(fromColumn, toColumn);

            if (moveCount <= 0)
                continue;

            MoveFlowers(fromColumn, toColumn, moveCount);

            successfulMoves++;
        }
    }

    private bool CanMoveForShuffle(ColumnData fromColumn, ColumnData toColumn)
    {
        if (fromColumn.flowersBottomToTop.Count == 0)
            return false;

        if (toColumn.flowersBottomToTop.Count >= columnCapacity)
            return false;

        FlowerColorId movingColor = GetTopColor(fromColumn);

        if (toColumn.flowersBottomToTop.Count == 0)
            return true;

        FlowerColorId targetTopColor = GetTopColor(toColumn);

        return targetTopColor == movingColor;
    }

    private int GetMovableCountForShuffle(ColumnData fromColumn, ColumnData toColumn)
    {
        FlowerColorId topColor = GetTopColor(fromColumn);

        int sameColorCount = 0;

        for (int i = fromColumn.flowersBottomToTop.Count - 1; i >= 0; i--)
        {
            if (fromColumn.flowersBottomToTop[i] == topColor)
                sameColorCount++;
            else
                break;
        }

        int freeSpace = columnCapacity - toColumn.flowersBottomToTop.Count;

        return Mathf.Min(sameColorCount, freeSpace);
    }

    private void MoveFlowers(ColumnData fromColumn, ColumnData toColumn, int count)
    {
        List<FlowerColorId> movingFlowers = new List<FlowerColorId>();

        for (int i = 0; i < count; i++)
        {
            int topIndex = fromColumn.flowersBottomToTop.Count - 1;
            FlowerColorId color = fromColumn.flowersBottomToTop[topIndex];

            fromColumn.flowersBottomToTop.RemoveAt(topIndex);
            movingFlowers.Add(color);
        }

        movingFlowers.Reverse();

        foreach (FlowerColorId color in movingFlowers)
        {
            toColumn.flowersBottomToTop.Add(color);
        }
    }

    private FlowerColorId GetTopColor(ColumnData column)
    {
        return column.flowersBottomToTop[column.flowersBottomToTop.Count - 1];
    }

    private void ApplyColumnLayout(LevelData levelData)
    {
        for (int i = 0; i < levelData.columns.Count; i++)
        {
            ColumnData column = levelData.columns[i];

            column.rowIndex = i / maxColumnPerRow;
            column.columnIndex = i % maxColumnPerRow;
        }
    }

    private void ApplyCupTargets(LevelData levelData)
    {
        for (int i = 0; i < levelData.columns.Count; i++)
        {
            ColumnData column = levelData.columns[i];

            if (column.flowersBottomToTop.Count == 0)
            {
                column.hasCup = false;
                column.isEmptyColumn = true;
                continue;
            }

            column.hasCup = true;
            column.isEmptyColumn = false;

            // Saksı rengini başlangıçtaki hedef renge göre bırakıyoruz.
            // İstersen burada column içindeki çoğunluk rengine göre de ayarlayabilirsin.
        }
    }
}