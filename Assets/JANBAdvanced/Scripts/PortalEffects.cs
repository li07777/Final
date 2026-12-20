using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Starlight
{
    public sealed partial class Journey
    {
        // One deforming mesh for all instances. The source GLB has 250 samples over 5 seconds.
        readonly Dictionary<Landmark,Renderer> gates=new();
        Mesh loopMesh;
        byte[] loopFrames;
        Vector3[] vertices;
        int lastSample=-1;
        MaterialPropertyBlock glow;
        Landmark nearby;
        bool crossing;
        static bool arriving;
        AsyncOperation pendingCastle;
        RawImage collectible, hintIcon;
        Texture2D keyIcon, crystalIcon;
        string promptId;

        void PrepareGates()
        {
            foreach(var p in points.Values)
            {
                if(p.kind!="passage" && p.key!="portal")continue;
                var filter=p.visual.GetComponentInChildren<MeshFilter>(true);
                if(!filter)continue;
                if(!loopMesh)
                {
                    glow=new MaterialPropertyBlock();
                    loopMesh=Instantiate(filter.sharedMesh);
                    loopMesh.MarkDynamic();
                    vertices=new Vector3[loopMesh.vertexCount];
                    loopFrames=Resources.Load<TextAsset>("PortalLoop")?.bytes;
                }
                filter.sharedMesh=loopMesh;
                gates[p]=filter.GetComponent<Renderer>();
            }
            if(arriving)
            {
                arriving=false;
                StartCoroutine(Arrival());
            }
        }

        void AnimateGates()
        {
            if(!loopMesh || loopFrames==null || loopFrames.Length!=vertices.Length*750)return;
            int sample=(int)(Time.time*50)%250;
            if(sample==lastSample)return;
            lastSample=sample;
            int j=sample*vertices.Length*3;
            for(int i=0;i<vertices.Length;i++)
                vertices[i]=new Vector3(loopFrames[j++],loopFrames[j++],loopFrames[j++])*(4f/255)-Vector3.one*2;
            loopMesh.vertices=vertices;
            loopMesh.bounds=new Bounds(Vector3.zero,Vector3.one*4);
            foreach(var pair in gates)
            {
                if(!pair.Value || !pair.Value.gameObject.activeInHierarchy)continue;
                glow.SetFloat("_NearGate",pair.Key==nearby ? .75f+.25f*Mathf.Sin(Time.time*5) : 0);
                pair.Value.SetPropertyBlock(glow);
            }
        }

        Landmark CloseGate()
        {
            Landmark nearest=null;
            float best=float.MaxValue;
            Vector3 eye=view.transform.position;
            foreach(var p in gates.Keys)
            {
                if(!p.gameObject.activeInHierarchy)continue;
                Vector3 delta=p.transform.position-eye;
                float d=delta.magnitude;
                if(d>=best || d>p.range)continue;
                if(Physics.Raycast(eye,delta,out var hit,d,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    && !hit.transform.IsChildOf(p.transform) && !hit.transform.IsChildOf(player.transform))continue;
                best=d;
                nearest=p;
            }
            return nearest;
        }

        string Destination(Landmark p)
        {
            if(p.key=="portal")return Titles[4];
            if(level==2)return p.key switch{
                "inbound"=>"地下遊戲區","upperBack"=>"中央廣場","lift"=>"二樓商店",_=>"二樓商店"};
            if(level==4)return p.key=="cryptBack"?"皇家長廊":District(p.landing);
            return p.label;
        }

        IEnumerator GateTrip(Landmark gate)
        {
            if(crossing || transition)yield break;
            if(pendingCastle!=null && !pendingCastle.isDone)
            {
                Tell("城堡仍在載入，請稍候。");
                yield break;
            }
            crossing=true;
            prompt="";
            nearby=gate;
            Sound(1.21f,.42f);
            var veil=Veil();
            var ring=Box(veil.rectTransform,"Pulse",0,0,90,90,Pink).GetComponent<Image>();
            ring.sprite=border;
            ring.type=Image.Type.Simple;
            for(int i=0;i<3;i++)
            {
                Spark(gate.transform.position+Random.insideUnitSphere*.5f,true);
                yield return new WaitForSecondsRealtime(.11f);
            }
            for(float t=0;t<.65f;t+=Time.unscaledDeltaTime)
            {
                float s=Mathf.SmoothStep(0,1,t/.65f);
                ring.transform.localScale=Vector3.one*(1+17*s);
                veil.color=new Color(.95f,.79f,1,s);
                yield return null;
            }
            ring.enabled=false;
            if(gate.key=="portal")
            {
                Destroy(veil.gameObject);
                crossing=false;
                StartCoroutine(Finish(gate));
                yield break;
            }
            try { Travel(gate); }
            finally { crossing=false; Destroy(veil.gameObject); }
            yield return Arrival();
        }

        Image Veil()
        {
            var t=Box(canvas.transform,"Portal light",0,0,0,0,White,false);
            t.anchorMin=Vector2.zero;t.anchorMax=Vector2.one;
            var image=t.GetComponent<Image>();
            image.color=Color.clear;
            return image;
        }
        IEnumerator Arrival()
        {
            crossing=true;
            var v=Veil();
            for(float t=0;t<.66f;t+=Time.unscaledDeltaTime)
            {
                v.color=new Color(.95f,.79f,1,1-Mathf.SmoothStep(0,1,t/.66f));
                yield return null;
            }
            Destroy(v.gameObject);
            crossing=false;
        }

        RawImage Icon(RectTransform parent,float x,float y)
        {
            var icon=Box(parent,"Collectible",x,y,33,33,Color.clear).gameObject.AddComponent<RawImage>();
            icon.raycastTarget=false;
            return icon;
        }
        void DrawIcon(RawImage icon,string id)
        {
            bool key=id!=null && id.EndsWith("Key");
            bool crystal=id=="seal" || (id!=null && id.StartsWith("gem"));
            icon.enabled=key || crystal;
            if(!icon.enabled)return;
            icon.texture=key?keyIcon:crystalIcon;
            icon.color=crystal?new Color32(32,147,191,255):id=="mallKey"?new Color32(144,86,212,255):
                id=="moonKey"?new Color32(213,97,18,255):new Color32(208,144,8,255);
        }
    }
}
