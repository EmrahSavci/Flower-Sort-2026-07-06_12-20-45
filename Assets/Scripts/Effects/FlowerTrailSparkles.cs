using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public sealed class FlowerTrailSparkles : MaskableGraphic
{
    private struct Spark { public Vector2 position; public float born, size; public Color tint; }
    private readonly List<Spark> sparks=new List<Spark>(24);
    private Texture2D texture;
    private float nextSpawn;
    private int sequence;
    public override Texture mainTexture => texture != null ? texture : Texture2D.whiteTexture;
    public void Configure(Texture2D t,Material m){texture=t;material=m;raycastTarget=false;SetMaterialDirty();}
    public void Clear(){sparks.Clear();nextSpawn=0;SetVerticesDirty();}
    public void Emit(Vector2 p,Color tint,float now)
    {
        if(now<nextSpawn)return;nextSpawn=now+.045f;sequence++;
        float a=sequence*2.39996f;
        sparks.Add(new Spark{position=p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*25f,born=now,size=14f+(sequence%3)*5f,tint=Color.Lerp(tint,Color.white,.6f)});
        if(sparks.Count>20)sparks.RemoveAt(0);
    }
    private void LateUpdate(){if(sparks.Count==0)return;while(sparks.Count>0&&Time.time-sparks[0].born>.4f)sparks.RemoveAt(0);SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();foreach(var s in sparks){float t=Mathf.Clamp01((Time.time-s.born)/.4f);float size=s.size*Mathf.Sin(t*Mathf.PI)*.5f;var p=s.position+Vector2.up*t*10f;var c=s.tint;c.a=(1f-t)*.9f;int b=vh.currentVertCount;
        vh.AddVert(p+new Vector2(-size,-size),c,new Vector2(0,0));vh.AddVert(p+new Vector2(-size,size),c,new Vector2(0,1));vh.AddVert(p+new Vector2(size,size),c,new Vector2(1,1));vh.AddVert(p+new Vector2(size,-size),c,new Vector2(1,0));vh.AddTriangle(b,b+1,b+2);vh.AddTriangle(b,b+2,b+3);}
    }
}

