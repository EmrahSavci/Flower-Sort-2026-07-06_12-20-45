using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class FlowerTrailGraphic : MaskableGraphic
{
    private struct Sample { public Vector2 point; public float time; }
    private readonly List<Sample> samples = new List<Sample>(128);
    private Texture2D glow;
    private Transform source;
    private bool emitting;
    private float life, ribbonWidth;
    private Color tint;
    private FlowerTrailSparkles sparkles;
    public override Texture mainTexture => glow != null ? glow : Texture2D.whiteTexture;
    public void Configure(Texture2D glowTexture, Texture2D sparkleTexture, Material shared, float lifetime, float width)
    {
        glow = glowTexture; material = shared; life = lifetime; ribbonWidth = width; raycastTarget = false; SetMaterialDirty();
        var go = new GameObject("Sparkles", typeof(RectTransform), typeof(CanvasRenderer), typeof(FlowerTrailSparkles));
        go.transform.SetParent(transform, false); var r = (RectTransform)go.transform;
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        sparkles = go.GetComponent<FlowerTrailSparkles>(); sparkles.Configure(sparkleTexture, shared);
    }
    public void Begin(Transform flower, Color color)
    {
        samples.Clear(); sparkles.Clear(); source = flower; tint = color; emitting = true; enabled = true;
        samples.Add(new Sample { point = rectTransform.InverseTransformPoint(flower.position), time = Time.time });
        SetVerticesDirty();
    }
    public void StopEmission() { emitting = false; source = null; }
    private void LateUpdate()
    {
        float now = Time.time;
        while (samples.Count > 0 && now - samples[0].time > life) samples.RemoveAt(0);
        if (emitting && source != null && source.gameObject.activeInHierarchy)
        {
            Vector2 p = rectTransform.InverseTransformPoint(source.position);
            if (samples.Count == 0 || Vector2.SqrMagnitude(p - samples[samples.Count-1].point) > 1f)
            {
                samples.Add(new Sample { point = p, time = now });
                if (samples.Count > 96) samples.RemoveAt(0);
                sparkles.Emit(p, tint, now);
            }
        }
        else emitting = false;
        SetVerticesDirty();
        if (!emitting && samples.Count == 0) enabled = false;
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (samples.Count < 2) return;
        Ribbon(vh, ribbonWidth, 0, tint, .85f);
        Ribbon(vh, ribbonWidth*.4f, 0, Color.Lerp(tint, Color.white, .85f), .95f);
        Ribbon(vh, ribbonWidth*.13f, ribbonWidth*.4f, Color.Lerp(tint, Color.white, .4f), .65f);
        Ribbon(vh, ribbonWidth*.09f, -ribbonWidth*.35f, tint, .7f);
    }
    private void Ribbon(VertexHelper vh, float width, float offset, Color color, float alpha)
    {
        for (int i=0;i<samples.Count;i++)
        {
            var p = samples[i].point;
            Vector2 direction = samples[Mathf.Min(i+1,samples.Count-1)].point - samples[Mathf.Max(i-1,0)].point;
            var normal = new Vector2(-direction.y,direction.x).normalized;
            float fade = Mathf.Clamp01(1f-(Time.time-samples[i].time)/life);
            float taper = fade * Mathf.Clamp01(i/2f);
            var center=p+normal*offset*taper;float half=width*.5f*taper;
            Color c=color;c.a=Mathf.Sqrt(fade)*alpha;
            vh.AddVert(center-normal*half,c,new Vector2(.5f,0));
            vh.AddVert(center+normal*half,c,new Vector2(.5f,1));
            if(i>0){int b=vh.currentVertCount-4;vh.AddTriangle(b,b+1,b+2);vh.AddTriangle(b+1,b+3,b+2);}
        }
    }
}

