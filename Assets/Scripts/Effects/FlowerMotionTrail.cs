using UnityEngine;

[RequireComponent(typeof(FlowerItem))]
public sealed class FlowerMotionTrail : MonoBehaviour
{
    [SerializeField] private Texture2D glowTexture;
    [SerializeField] private Texture2D sparkleTexture;
    [SerializeField] private Material trailMaterial;
    [SerializeField, Range(.1f, .8f)] private float lifetime = .34f;
    [SerializeField, Range(5f, 150f)] private float width = 30f;
    private FlowerTrailGraphic trail;
    public void BeginTrail(RectTransform layer)
    {
        if (layer == null || glowTexture == null) return;
        if (trail == null)
        {
            var go = new GameObject("Flower Trail", typeof(RectTransform), typeof(CanvasRenderer), typeof(FlowerTrailGraphic));
            go.transform.SetParent(layer, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            trail = go.GetComponent<FlowerTrailGraphic>();
            trail.Configure(glowTexture, sparkleTexture, trailMaterial, lifetime, width);
        }
        else if (trail.transform.parent != layer) trail.transform.SetParent(layer, false);
        trail.transform.SetSiblingIndex(transform.GetSiblingIndex());
        trail.Begin(transform, FlowerTint(GetComponent<FlowerItem>().colorId));
    }
    public void EndTrail() { if (trail != null) trail.StopEmission(); }
    private void OnDisable() { EndTrail(); }
    private void OnDestroy() { if (trail != null) Destroy(trail.gameObject); }
    public static Color FlowerTint(FlowerColorId color)
    {
        switch (color)
        {
            case FlowerColorId.Blue: return new Color(.05f,.55f,1f);
            case FlowerColorId.Pink: return new Color(1f,.08f,.58f);
            case FlowerColorId.Yellow: return new Color(1f,.8f,.03f);
            case FlowerColorId.Orange: return new Color(1f,.32f,.02f);
            case FlowerColorId.Red: return new Color(1f,.06f,.04f);
            case FlowerColorId.Purple: return new Color(.64f,.12f,1f);
            case FlowerColorId.Green: return new Color(.25f,1f,.06f);
            case FlowerColorId.Cyan: return new Color(.05f,1f,.93f);
            case FlowerColorId.Black: return new Color(.22f,.16f,.28f);
            case FlowerColorId.Gray: return new Color(.62f,.67f,.72f);
            default: return new Color(.94f,.97f,1f);
        }
    }
}
