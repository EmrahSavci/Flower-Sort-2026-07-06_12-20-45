using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "FlowerSpriteDatabase", menuName = "Flower Sort/Cup Sprite Database")]
public class CupSpriteDataBase : ScriptableObject
{
    public List<CupSpritePair> flowerSprites = new List<CupSpritePair>();

    public Sprite GetCupSprite(FlowerColorId colorId)
    {
        foreach (CupSpritePair pair in flowerSprites)
        {
            if (pair.colorId == colorId)
                return pair.FirstCupSprite;
        }

        Debug.LogWarning($"Sprite bulunamadı: {colorId}");
        return null;
    }

    public Sprite GetFrontCupSprite(FlowerColorId colorId)
    {
        foreach (CupSpritePair pair in flowerSprites)
        {
            if (pair.colorId == colorId)
                return pair.FrontCupSprite;
        }

        Debug.LogWarning($"Sprite bulunamadı: {colorId}");
        return null;
    }

    public Sprite GetBackCupSprite(FlowerColorId colorId)
    {
        foreach (CupSpritePair pair in flowerSprites)
        {
            if (pair.colorId == colorId)
                return pair.BackCupSprite;
        }

        Debug.LogWarning($"Sprite bulunamadı: {colorId}");
        return null;
    }

    public Sprite GetComplateFlowerSprite(FlowerColorId colorId)
    {
        foreach (CupSpritePair pair in flowerSprites)
        {
            if (pair.colorId == colorId)
                return pair.CompleteFlowerSprite;
        }

        Debug.LogWarning($"Sprite bulunamadı: {colorId}");
        return null;
    }
}

[System.Serializable]
public class CupSpritePair
{
    public FlowerColorId colorId;
    public Sprite FirstCupSprite;
    public Sprite FrontCupSprite;
    public Sprite BackCupSprite;
    public Sprite CompleteFlowerSprite;
}
