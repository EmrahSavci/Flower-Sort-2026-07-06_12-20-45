using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Flower Sort/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelNumber;
    public int moveLimit = 20;
    public int columnCapacity = 6;
    public int columnCount = 5;
    public FlowerColumn flowerColumn;
    public List<ColumnData> columns = new List<ColumnData>();

}
[System.Serializable]
public class ColumnData
{
    public int rowIndex;
    public int columnIndex;

    public bool hasCup = true;
    public bool isEmptyColumn;

    public FlowerColorId targetCupColor;
    public FlowerColorId hiddenFlowerTargetColor;
    [Tooltip("Alttan üste doğru sıralı renkler")]
    public List<FlowerColorId> flowersBottomToTop = new List<FlowerColorId>();
}