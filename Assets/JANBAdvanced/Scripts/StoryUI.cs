using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Starlight
{
    public sealed partial class Journey
    {
        Texture2D round;
        AudioSource speaker, music;
        AudioClip tone;
        static AudioClip melody, impact;
        void SetupUI()
        {
            round=new Texture2D(48,48,TextureFormat.RGBA32,false);
            for(int y=0;y<48;y++) for(int x=0;x<48;x++)
            {
                float alpha=Mathf.Clamp01(24-Vector2.Distance(new Vector2(x,y),Vector2.one*23.5f));
                round.SetPixel(x,y,new Color(1,1,1,alpha));
            }
            round.Apply();
            MakeCanvas();
        }
        void CleanupUI(){if(round) Destroy(round);if(canvas)Destroy(canvas.gameObject);}
        AudioSource encounter;
        float dangerUntil, tension;

        bool musicPausedForCombat;
        void CombatMusic(bool fighting)
        {
            if(musicPausedForCombat==fighting)return;
            musicPausedForCombat=fighting;
            if(fighting)music.Pause();
            else music.UnPause();
        }

        void UpdateEncounter()
        {
            if(!encounter)return;
            if(!Active || panel!=Panel.Play)
            {
                if(encounter.isPlaying)encounter.Stop();
                tension=0;
                if(failed || transition || timeUp)CombatMusic(false);
                return;
            }
            bool boss=level==4 && arena && !Has("king");
            bool danger=boss || Time.time<dangerUntil;
            tension=Mathf.MoveTowards(tension,danger?1:0,Time.deltaTime*(danger?5f:1.25f));
            if(tension<=0)
            {
                if(encounter.isPlaying)encounter.Stop();
                CombatMusic(false);
                return;
            }
            CombatMusic(true);
            encounter.pitch=boss?1.08f+.08f*(phase-1):1f;
            encounter.volume=speaker.volume*tension*.75f;
            if(!encounter.isPlaying)encounter.Play();
        }

        void SetupSound()
        {
            speaker=gameObject.AddComponent<AudioSource>();
            speaker.volume=PlayerPrefs.GetFloat("Starlight.volume",.65f);
            music=gameObject.AddComponent<AudioSource>();
            music.playOnAwake=false;
            music.volume=PlayerPrefs.GetFloat("janb.music",.26f);
            music.loop=true;
            if(!melody)
            {
                // Sixteen soft mallet notes with a short attack and a silent loop seam.
                int[] notes={60,67,72,76,69,72,67,64,62,69,74,77,72,67,64,55};
                const int rate=22050, beat=11025;
                var wave=new float[notes.Length*beat];
                for(int i=0;i<wave.Length;i++)
                {
                    float t=(i%beat)/(float)rate;
                    float a=2*Mathf.PI*440*Mathf.Pow(2,(notes[i/beat]-69)/12f)*t;
                    wave[i]=.14f*(Mathf.Sin(a)+.24f*Mathf.Sin(2*a))*Mathf.Exp(-9*t)*
                        Mathf.Clamp01(t*110)*Mathf.Clamp01((.5f-t)*50);
                }
                melody=AudioClip.Create("Toy music box",wave.Length,1,rate,false);
                melody.SetData(wave,0);
            }
            if(level==3 || level==4)
            {
                encounter=gameObject.AddComponent<AudioSource>();
                encounter.playOnAwake=false;
                encounter.loop=true;
                encounter.clip=Resources.Load<AudioClip>("Encounter");
            }
            music.clip=melody;
            music.Play();
            tone=AudioClip.Create("Celesta",10000,1,24000,false);
            float[] samples=new float[10000];
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/24000f, a=2*Mathf.PI*690*t;
                samples[i]=(.42f*Mathf.Sin(a)+.13f*Mathf.Sin(2.01f*a))*Mathf.Exp(-12*t);
            }
            tone.SetData(samples,0);
            if(!impact)
            {
                // A short descending thump, distinct from weapon and pickup tones.
                var hit=new float[7200];
                for(int i=0;i<hit.Length;i++)
                {
                    float t=i/24000f;
                    float phase=2*Mathf.PI*(105*t+5*(1-Mathf.Exp(-45*t)));
                    float envelope=Mathf.Min(1,t*450)*Mathf.Exp(-15*t)*(1-t/.3f);
                    hit[i]=envelope*(.7f*Mathf.Sin(phase)+.25f*Mathf.Sin(phase*2.3f));
                }
                impact=AudioClip.Create("Plush impact",hit.Length,1,24000,false);
                impact.SetData(hit,0);
            }
        }
        void Sound(float pitchValue,float volume=.55f)
        {
            speaker.pitch=pitchValue;
            speaker.PlayOneShot(tone,volume);
        }
        // Imported Toybox meshes are GPU-only in Player builds. Render them
        // directly without handing their vertex buffers to ParticleSystem.
        struct SparkPiece
        {
            public Mesh mesh;
            public Material material;
            public Vector3 origin, direction;
            public float birth, size, angle;
        }
        readonly SparkPiece[] sparks=new SparkPiece[156];
        int nextSpark;
        Mesh heartShape,starShape;

        void Spark(Vector3 pos,bool heart=false)
        {
            ref Mesh shape=ref (heart ? ref heartShape : ref starShape);
            string id=heart?"Heart":"Star";
            if(!shape)
                shape=Resources.Load<GameObject>("Toybox/"+id)?.GetComponentInChildren<MeshFilter>(true)?.sharedMesh;
            var material=heart?heartMaterial:starMaterial;
            if(!shape || !material || !material.shader.isSupported)
            {
                Debug.LogError("[JANB FX] Missing mesh or unsupported material for "+id);
                return;
            }
            float size=.25f/Mathf.Max(.001f,shape.bounds.size.magnitude);
            for(int i=0;i<13;i++)
            {
                sparks[nextSpark]=new SparkPiece {
                    mesh=shape,material=material,origin=pos,direction=Random.onUnitSphere,
                    birth=Time.time,size=size,angle=Random.Range(-35f,35f)
                };
                nextSpark=(nextSpark+1)%sparks.Length;
            }
        }

        void DrawSparks()
        {
            if(!view)return;
            for(int i=0;i<sparks.Length;i++)
            {
                ref var piece=ref sparks[i];
                if(!piece.mesh)continue;
                float age=Time.time-piece.birth;
                if(age>=.69f){ piece=default; continue; }
                var position=piece.origin+piece.direction*(.11f+2.6f*age)+Physics.gravity*(.27f*age*age);
                var rotation=view.transform.rotation*Quaternion.Euler(0,age*100,piece.angle+age*90);
                float scale=piece.size*Mathf.Clamp01((.69f-age)/.15f);
                var matrix=Matrix4x4.TRS(position,rotation,Vector3.one*scale)
                    *Matrix4x4.Translate(-piece.mesh.bounds.center);
                var render=new RenderParams(piece.material) {
                    camera=view,shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off,
                    receiveShadows=false
                };
                Graphics.RenderMesh(render,piece.mesh,0,matrix);
            }
        }
        public Material starMaterial,heartMaterial;
        IEnumerator Bounce(Transform visual)
        {
            Vector3 size=visual.localScale;
            for(float t=0;t<1;t+=Time.deltaTime*6.5f)
            {
                visual.localScale=size*(1-.19f*Mathf.Sin(t*Mathf.PI));
                yield return null;
            }
            visual.localScale=size;
        }
    }
}
