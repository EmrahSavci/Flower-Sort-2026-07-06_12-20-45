using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FlowerSpriteDatabase", menuName = "Flower Sort/Flower Sprite Database")]
public class FlowerSpriteDatabase : ScriptableObject
{
    public List<FlowerSpritePair> flowerSprites = new List<FlowerSpritePair>();

    public Sprite GetSprite(FlowerColorId colorId)
    {
        foreach (FlowerSpritePair pair in flowerSprites)
        {
            if (pair.colorId == colorId)
                return pair.sprite;
        }

        Debug.LogWarning($"Sprite bulunamadı: {colorId}");
        return null;
    }
}

[System.Serializable]
public class FlowerSpritePair
{
    public FlowerColorId colorId;
    public Sprite sprite;
}