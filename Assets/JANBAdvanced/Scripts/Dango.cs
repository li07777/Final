using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        static readonly Color[] flavors={new Color32(255,139,182,255),new Color32(255,250,233,255),new Color32(121,238,188,255)};
        MaterialPropertyBlock glaze;

        void Dango(GameObject shot)
        {
            glaze ??= new MaterialPropertyBlock();
            var mesh=shot.GetComponent<MeshFilter>().sharedMesh;
            var renderer=shot.GetComponent<MeshRenderer>();
            renderer.enabled=false;
            int start=Random.Range(0,3);
            void Part(string label,float y,Vector3 scale,Color color)
            {
                var part=new GameObject(label);
                part.transform.SetParent(shot.transform,false);
                part.transform.localPosition=Vector3.up*y;
                part.transform.localScale=scale;
                part.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=part.AddComponent<MeshRenderer>();
                r.sharedMaterial=heartMaterial;
                glaze.SetColor("_BaseColor",color);
                glaze.SetColor("_Color",color);
                glaze.SetColor("_EmissionColor",color*.15f);
                r.SetPropertyBlock(glaze);
            }
            Part("Bamboo",-.06f,new Vector3(.062f,1.38f,.062f),new Color32(182,114,48,255));
            for(int i=0;i<3;i++)
                Part("Dango",(.36f-i*.36f),new Vector3(.43f,.4f,.43f),flavors[(start+i)%3]);
            shot.transform.Rotate(0,0,22,Space.Self);
        }
    }
}
