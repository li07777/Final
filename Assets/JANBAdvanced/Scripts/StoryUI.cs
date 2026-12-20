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
        void Spark(Vector3 pos,bool heart=false)
        {
            string id=heart?"Heart":"Star";
            var shape=Resources.Load<GameObject>("Toybox/"+id).GetComponentInChildren<MeshFilter>().sharedMesh;
            var obj=new GameObject("Confetti");
            obj.transform.position=pos;
            var ps=obj.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;
            main.loop=false;
            main.startLifetime=.69f;
            main.startSpeed=2.6f;
            main.gravityModifier=.54f;
            main.startSize=.25f/shape.bounds.size.magnitude;
            var emission=ps.emission;
            emission.enabled=false;
            var emitter=ps.shape;
            emitter.shapeType=ParticleSystemShapeType.Sphere;
            emitter.radius=.11f;
            var renderer=obj.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode=ParticleSystemRenderMode.Mesh;
            renderer.mesh=shape;
            renderer.sharedMaterial=heart?heartMaterial:starMaterial;
            ps.Play();
            ps.Emit(13);
            Destroy(obj,1);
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
