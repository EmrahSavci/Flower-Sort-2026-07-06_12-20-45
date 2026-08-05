using System.Collections.Generic;
using UnityEngine;


public class FlowerDragController : MonoBehaviour
{
    public static FlowerDragController Instance { get; private set; }

    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform dragLayer;

    private Camera uiCamera;

    public List<FlowerItem> activeGroup;
    public FlowerColorId selectedFlowerColorId;
    private FlowerColumn sourceColumn;

    private Vector3 startPointerWorldPosition;
    private readonly List<Vector3> startFlowerWorldPositions = new List<Vector3>();

    private void Awake()
    {
        Instance = this;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            uiCamera = null;
        else
            uiCamera = canvas.worldCamera;
    }
    public void SelectedFlowers(FlowerItem item)
    {
        activeGroup.Add(item);
        selectedFlowerColorId = item.colorId;
    }
    
}