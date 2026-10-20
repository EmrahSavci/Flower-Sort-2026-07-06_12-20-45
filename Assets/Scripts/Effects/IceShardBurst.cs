using UnityEngine;

// YENI - Canvas buz parcalarini fizik kullanmadan hafif savurup dusurur.
public sealed class IceShardBurst : MonoBehaviour
{
    [SerializeField] private RectTransform[] shards = new RectTransform[0];
    [SerializeField, Min(0.1f)] private float duration = 1.4f;
    [SerializeField, Range(0f, 1f)] private float sideways = 0.24f;
    [SerializeField, Range(0f, 1f)] private float lift = 0.08f;
    [SerializeField, Min(0f)] private float drop = 2.5f;
    [SerializeField] private float rotation = 28f;
    private GameObject burstRoot;

    // YENI - Kaynak gorseller yerlerinde kalir; sadece gecici kopyalar animasyon alir.
    public void ResetBurst()
    {
        if (burstRoot != null)
        {
            foreach (Transform piece in burstRoot.transform) LeanTween.cancel(piece.gameObject);
            Destroy(burstRoot);
            burstRoot = null;
        }
        foreach (var shard in shards) if (shard != null) shard.gameObject.SetActive(false);
    }

    // YENI - FlowerItem bu metodu Animator'un son karesi tamamlaninca cagirir.
    public void PlayBurst()
    {
        ResetBurst();
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null || shards == null || shards.Length == 0) return;
        burstRoot = new GameObject("IceShardBurst_Runtime", typeof(RectTransform));
        var root = (RectTransform)burstRoot.transform;
        root.SetParent(canvas.rootCanvas.transform, false);
        root.SetAsLastSibling();
        var sourceParent = shards[0] != null ? shards[0].parent as RectTransform : null;
        if (sourceParent == null) { ResetBurst(); return; }
        // YENI - Mesafeler buzun boyutuna baglidir, farkli ekran/flower olceklerinde tutarlidir.
        float width = root.InverseTransformVector(sourceParent.TransformVector(Vector3.right * sourceParent.rect.width)).magnitude;
        int remaining = 0;
        foreach (var source in shards) if (source != null) remaining++;
        if (remaining == 0) { ResetBurst(); return; }
        var thisRoot = burstRoot;
        for (int i = 0; i < shards.Length; i++)
        {
            var source = shards[i];
            if (source == null) continue;
            // YENI - Dunya konumunu koruyarak Canvas'a ayir: cicek hareket etse bile parca onu izlemez.
            var piece = Instantiate(source, source.parent, false);
            piece.SetParent(root, true);
            piece.gameObject.SetActive(true);
            foreach (var graphic in piece.GetComponentsInChildren<UnityEngine.UI.Graphic>(true)) graphic.raycastTarget = false;
            var image = piece.GetComponent<UnityEngine.UI.Image>();
            Vector3 start = piece.localPosition;
            Quaternion startRotation = piece.localRotation;
            Color tint = image != null ? image.color : Color.white;
            float sign = source.anchoredPosition.x < 0f ? -1f : 1f;
            float travel = width * sideways * (1f + (i % 2) * 0.12f);
            float height = width * lift * (source.anchoredPosition.y > 0f ? 1.2f : 0.7f);
            LeanTween.value(piece.gameObject, 0f, 1f, duration + (i % 2) * 0.04f)
                .setEaseLinear()
                .setOnUpdate((float t) =>
                {
                    if (piece == null) return;
                    // YENI - Yumusak yatay acilma, hafif yukari itme ve hizlanan asagi dusus.
                    piece.localPosition = start + new Vector3(sign * travel * t, 4f * height * t * (1f - t) - width * drop * t * t, 0f);
                    piece.localRotation = startRotation * Quaternion.Euler(0f, 0f, -sign * rotation * t);
                    if (image != null) { var color = tint; color.a *= 1f - Mathf.InverseLerp(0.8f, 1f, t); image.color = color; }
                })
                .setOnComplete(() =>
                {
                    if (piece != null) Destroy(piece.gameObject);
                    if (--remaining == 0 && thisRoot != null)
                    {
                        Destroy(thisRoot);
                        if (burstRoot == thisRoot) burstRoot = null;
                    }
                });
        }
    }

    // YENI - Menu/level degisiminde kalan kopya ve tweenleri temizler.
    // DEGISTI - Saksida gizlenen cicek parcaciklari erken kesmez; menu/column kapaninca temizlenir.
    private void OnDisable()
    {
        if (transform.parent == null || !transform.parent.gameObject.activeInHierarchy) ResetBurst();
    }
}
