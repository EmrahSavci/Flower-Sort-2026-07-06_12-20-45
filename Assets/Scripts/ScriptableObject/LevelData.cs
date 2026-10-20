using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Flower Sort/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelNumber;
    public int moveLimit = 20;
    public int columnCapacity = 6;
    public int columnCount = 5;

    public int flowerScale = 130;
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
    [Tooltip("Per-slot hidden colors, bottom to top. Empty/missing entries use hiddenFlowerTargetColor for older levels.")]
    public List<FlowerColorId> hiddenFlowerColorsBottomToTop = new List<FlowerColorId>();

    // YENI - Freeze slotunun buz altinda gorunen gercek rengi (alttan uste).
    [Tooltip("Freeze slotlari icin gorunur renk. Normal slotlara Empty yazin.")]
    public List<FlowerColorId> frozenFlowerColorsBottomToTop = new List<FlowerColorId>();

    public FlowerColorId GetFrozenFlowerColor(int slot)
    {
        // YENI - Eksik eski veride gecerli hedef rengini kullanarak kilitlenmeyi onler.
        if (frozenFlowerColorsBottomToTop != null && slot >= 0 && slot < frozenFlowerColorsBottomToTop.Count)
        {
            var color = frozenFlowerColorsBottomToTop[slot];
            if (color >= FlowerColorId.Blue && color <= FlowerColorId.Black) return color;
        }
        return targetCupColor >= FlowerColorId.Blue && targetCupColor <= FlowerColorId.Black
            ? targetCupColor : FlowerColorId.Blue;
    }

    public FlowerColorId GetHiddenFlowerColor(int slot)
    {
        if (hiddenFlowerColorsBottomToTop != null && slot >= 0 && slot < hiddenFlowerColorsBottomToTop.Count)
        {
            var color = hiddenFlowerColorsBottomToTop[slot];
            if (color >= FlowerColorId.Blue && color <= FlowerColorId.Black) return color;
        }
        return hiddenFlowerTargetColor;
    }
    [Tooltip("Alttan üste doğru sıralı renkler")]
    public List<FlowerColorId> flowersBottomToTop = new List<FlowerColorId>();
}