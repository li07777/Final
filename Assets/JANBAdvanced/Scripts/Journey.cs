using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Controls=JANBComplete.JANBInput;

namespace Starlight
{
    [Serializable]
    public class QuestState
    {
        public int level, mode, hp, checkpoints, badges, stars;
        public float elapsed, hunger=100, mood=100;
        public Vector3 spawn;
        public List<string> flags=new();
    }

    public sealed partial class Journey : MonoBehaviour
    {
        public int level;
        public Vector2 mapSize;
        public GameObject projectile;
        public float shotSpeed=32, bossInterval=2.9f;
        const string SaveKey="Starlight.v1";
        static QuestState carry;
        QuestState state;
        DifficultyConfig rules;
        readonly Dictionary<string,Landmark> points=new();
        CharacterController player;
        Camera view;
        Transform held;
        Light sun;
        [Header("Movement")]
        [Min(.1f)] public float walkSpeed=5f, sprintSpeed=8f;
        [Range(.5f,1.5f)] public float jumpHeight=1.15f;
        const float Gravity=20f;
        float jumpRequestUntil=-1;
        float pitch, gravity, noticeEnd, fade, stepClock;
        string notice="", prompt="", story="";
        bool paused, failed, transition, walking, credits;
        int selected=1;
        static readonly string[] Modes={"簡單","普通","困難"};
        static readonly string[] Titles={"只是個普通寶寶","溫馨的家","霓虹遊戲中心","失控玩具工廠","夢幻玩具城堡","回到現實"};
        static readonly string[] Openings={"","保母日記 01　先照顧寶寶。餐桌上留了紙條。","玩具箱裡竟有一座遊戲城！拿起彈弓，通過四區認證。","警報！尋回三顆水晶，讓工廠重新運轉。","國王關閉了大門。雙塔的星月鑰匙能解開封印。","燈光重新亮起。保母低頭一看，寶寶已抱著泰迪熊睡著了。"};
        bool intro;
        bool Active => !intro && level>=1 && level<=4 && !paused && !failed && !transition;
        bool Has(string id) => string.IsNullOrEmpty(id) || state.flags.Contains(id);
        bool Mark(string id)
        {
            if(Has(id)) return false;
            state.flags.Add(id);
            return true;
        }
        bool Equipped => level==3 || Has("sling");
        int Gems => (Has("gemA")?1:0)+(Has("gemB")?1:0)+(Has("gemC")?1:0);
        void Start()
        {
            Time.timeScale=1;
            AudioListener.volume=PlayerPrefs.GetFloat("Starlight.volume",.65f);
            selected=Mathf.Clamp(PlayerPrefs.GetInt("Starlight.mode",1),0,2);
            view=Camera.main;
            player=FindAnyObjectByType<CharacterController>();
            sun=GameObject.Find("Key light").GetComponent<Light>();
            sun.transform.rotation=Quaternion.Euler(53,-27,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=level==2 || level==3?new Color(.55f,.49f,.78f):new Color(.83f,.76f,.75f);
            SetupUI();
            SetupSound();
            fade=1;
            if(level==0 || level==5)
            {
                Lock(false);
                state=carry??Read()??new QuestState();
                view.transform.LookAt(new Vector3(0,1,0));
                return;
            }
            bool resume=carry!=null && carry.level==level;
            state=resume?carry:new QuestState{level=level,mode=carry?.mode??selected,
                badges=carry?.badges??0,stars=carry?.stars??0,spawn=player.transform.position};
            carry=null;
            rules=Resources.Load<DifficultyConfig>("Mode"+state.mode);
            if(state.hp<=0) state.hp=rules.health;
            player.enabled=false;
            player.transform.position=state.spawn;
            player.enabled=true;
            held=view.transform.Find("Equipped");
            foreach(var p in FindObjectsByType<Landmark>())
            {
                p.Setup();
                points.Add(p.key,p);
            }
            if(level==1) AttachAnimation(points["baby"],"Nursery");
            if(level==4)
            {
                AttachAnimation(points["king"],"Royal");
                points["king"].hp=rules.bossHealth;
                if(!Has("king")) state.flags.RemoveAll(id=>id=="phase3" || id=="shieldL" || id=="shieldR" || id.StartsWith("guard"));
            }
            if(level==2 && !Has("zone2")) state.flags.RemoveAll(id=>id.StartsWith("target2_"));
            if(level==3 && Has("fix")) sun.intensity=1.7f;
            if(level==1 && Has("walk")) points["baby"].transform.position=WalkEnd;
            Refresh(true);
            Lock(true);
            var avatar=player.transform.Find("Avatar");
            if(resume) avatar.gameObject.SetActive(false);
            else StartCoroutine(Reveal(avatar));
            if(held) held.gameObject.SetActive(Equipped && !intro);
            Tell(Openings[level],6);
            if(!resume && (level!=1 || !PlayerPrefs.HasKey(SaveKey))) Store();
        }
        // The original controllers animate a unit-scale rig, leaving Visual offsets editable.
        void AttachAnimation(Landmark anchor,string controller)
        {
            if(!anchor.visual || anchor.visual.childCount==0) return;
            var rig=anchor.visual.GetChild(0);
            if(rig.GetComponentInChildren<Animator>()) return;
            var asset=Resources.Load<RuntimeAnimatorController>("Toybox/"+controller);
            if(!asset) return;
            anchor.actor=rig.gameObject.AddComponent<Animator>();
            anchor.actor.runtimeAnimatorController=asset;
            anchor.actor.applyRootMotion=false;
        }
        IEnumerator Reveal(Transform avatar)
        {
            intro=true;
            var camera=view.transform;
            Vector3 eye=camera.localPosition;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime*.55f)
            {
                float a=Mathf.SmoothStep(0,1,t);
                camera.localPosition=level==4?Vector3.Lerp(new Vector3(0,10,-2),eye,a)
                    :Vector3.Lerp(new Vector3(1.25f,1.64f,1.75f),new Vector3(0,1.58f,1.5f),a);
                camera.LookAt(level==4?new Vector3(0,2,0):avatar.position+Vector3.up*.22f);
                if(Controls.Use() || Controls.Click()) break;
                yield return null;
            }
            avatar.gameObject.SetActive(false);
            camera.SetLocalPositionAndRotation(eye,Quaternion.identity);
            intro=false;
        }
        static QuestState Read() => PlayerPrefs.HasKey(SaveKey)?JsonUtility.FromJson<QuestState>(PlayerPrefs.GetString(SaveKey)):null;
        void Store()
        {
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(state));
            PlayerPrefs.Save();
        }
        void Checkpoint(bool major=false)
        {
            state.checkpoints++;
            if(major || state.checkpoints%rules.checkpointStride==0)
            {
                state.spawn=player.transform.position;
                if(level==4 && state.spawn.z>21) state.spawn=new Vector3(0,.1f,23);
                Store();
            }
        }
        static void Lock(bool yes) => JANBComplete.JANBPlayer.SetCursor(yes);
        void OnDestroy()
        {
            Time.timeScale=1;
            Lock(false);
            CleanupUI();
            if(tone) Destroy(tone);
        }
        static void Load(int n)
        {
            Time.timeScale=1;
            SceneManager.LoadScene(n==0?"JANB_MainMenu":n==5?"JANB_Ending":"JANB_Adv_Level"+n);
        }
        void Begin(bool resume)
        {
            carry=resume?Read():null;
            if(!resume)
            {
                PlayerPrefs.SetInt("Starlight.mode",selected);
                PlayerPrefs.DeleteKey(SaveKey);
                PlayerPrefs.Save();
            }
            Load(carry?.level??1);
        }
        void Retry()
        {
            carry=Read();
            if(carry==null || carry.level!=level) carry=new QuestState{mode=state.mode};
            carry.hp=0;
            carry.hunger=carry.mood=100;
            Load(level);
        }
        void Pause(bool on)
        {
            paused=on;
            Time.timeScale=on?0:1;
            Lock(!on);
        }
        void Tell(string text,float seconds=2.6f){notice=text;noticeEnd=Time.time+seconds;}
        void Update()
        {
            if(!transition) fade=Mathf.MoveTowards(fade,0,Time.unscaledDeltaTime*1.6f);
            if(level==0 || level==5) { MenuInput(); return; }
            if(transition || intro) return;
            if(failed)
            {
                if(Controls.Restart() || Controls.Use()) Retry();
                return;
            }
            if(Controls.Escape() || Gamepad.current?.startButton.wasPressedThisFrame==true)
            {
                Pause(!paused);
                return;
            }
            if(paused){MenuInput();return;}
            if(Cursor.lockState!=CursorLockMode.Locked)
            {
                if(Controls.Click() || Controls.Use()) Lock(true);
                return;
            }
            state.elapsed+=Time.deltaTime;
            Move();
            TickLevel();
            if(!Active) return;
            if(held) held.gameObject.SetActive(Equipped);
            if(level>=3)
            {
                if(Controls.BuffMilk()) Buff(true);
                if(Controls.BuffPacifier()) Buff(false);
            }
            if(Equipped && Controls.Fire()) Shoot();
            Interact();
        }
        void Move()
        {
            var root=player.transform;
            var look=Controls.Look();
            root.Rotate(Vector3.up,look.x*.115f);
            pitch=Mathf.Clamp(pitch-look.y*.115f,-76,76);
            view.transform.localRotation=Quaternion.Euler(pitch,0,0);
            var keys=Keyboard.current;
            var pad=Gamepad.current;
            bool sprint=keys?.leftShiftKey.isPressed==true || keys?.rightShiftKey.isPressed==true ||
                        pad?.leftStickButton.isPressed==true;
            bool jump=keys?.spaceKey.wasPressedThisFrame==true || pad?.buttonWest.wasPressedThisFrame==true;
            MoveBody(Controls.Move(),sprint,jump);
        }

        void MoveBody(Vector2 move,bool sprint,bool jump)
        {
            var root=player.transform;
            if(jump) jumpRequestUntil=Time.time+.1f;
            if(player.isGrounded && gravity<=0)
            {
                gravity=-2;
                if(Time.time<=jumpRequestUntil)
                {
                    gravity=Mathf.Sqrt(2*Gravity*jumpHeight);
                    jumpRequestUntil=-1;
                }
            }
            float dt=Time.deltaTime;
            float speed=sprint?sprintSpeed:walkSpeed;
            var direction=root.right*move.x+root.forward*move.y;
            var velocity=direction*speed+Vector3.up*(gravity-.5f*Gravity*dt);
            var hits=player.Move(velocity*dt);
            gravity=Mathf.Max(gravity-Gravity*dt,-40);
            if((hits & CollisionFlags.Above)!=0 && gravity>0) gravity=0;
            if(player.isGrounded && move.sqrMagnitude>.1f && Time.time>stepClock)
            {
                Sound(.38f,.08f);
                stepClock=Time.time+(sprint?.23f:.37f);
            }
        }
        void Refresh(bool initial=false)
        {
            foreach(var p in points.Values)
            {
                if(p.kind=="door" || p.kind=="drawer")
                {
                    bool open=p.kind=="drawer"?Has(p.key):Has(p.requires);
                    if(open && !p.unlocked && !initial) Sound(.72f);
                    p.unlocked=open;
                    if(initial && open) p.Open(true);
                    continue;
                }
                bool show=Has(p.requires) && (!Has(p.key) || p.key=="baby" || p.kind=="boss");
                if(p.kind=="target") show&=p.slot<rules.Count(p.zone);
                if(p.kind=="robot") show&=p.zone==2?reinforced && !Has("king"):p.slot<rules.robots/2;
                if(p.key=="baby") p.GetComponent<Collider>().enabled=!Has("walk");
                if(p.kind=="boss" && Has("king"))
                {
                    p.GetComponent<Collider>().enabled=false;
                    if(initial) p.visual.localRotation=Quaternion.Euler(-85,0,0);
                }
                p.gameObject.SetActive(show);
            }
        }
        void Interact()
        {
            prompt="";
            if(!Physics.Raycast(view.transform.position,view.transform.forward,out var hit,5)) return;
            var p=hit.collider.GetComponentInParent<Landmark>();
            if(!p || hit.distance>p.range || p.Shootable) return;
            if(p.kind=="door")
            {
                if(p.key=="nursery" && !p.unlocked)
                {
                    prompt="E  /  A    打開嬰兒房門";
                    if(Controls.Use()){Mark("nurseryOpen");Refresh();}
                }
                else prompt=p.unlocked?"":"尚未解鎖  /  "+Objective();
                return;
            }
            if(Has(p.key)) return;
            prompt="E  /  A    "+p.label;
            if(!Controls.Use()) return;
            if(p.key=="baby")
            {
                if(!Has("fed") && Has("bottle")) {Mark("fed");state.hunger=100;Tell("喝飽了！到玩具室打開神祕箱子。");}
                else if(Has("fed") && Has("diaper") && !Has("changed")) {Mark("changed");state.mood=100;Tell("換好尿布，準備學步！");}
                else {Tell(Objective());return;}
                p.Animate(Has("changed")?"Change":"Drink");
                StartCoroutine(Bounce(p.visual));
                StartCoroutine(Giggle());
            }
            else if(p.key=="walk")
            {
                if(!Has("changed")){Tell("先餵奶並換尿布。");return;}
                if(!walking) StartCoroutine(Walk());
                return;
            }
            else if(p.kind=="exit")
            {
                if(p.key=="box" && (!Has("fed") || walking)) return;
                StartCoroutine(Finish(p));
                return;
            }
            else
            {
                Mark(p.key);
                if(p.key.StartsWith("badge")){state.badges++;Tell("收藏徽章  "+state.badges+" / 8");}
                if(p.key=="note") Tell("紙條：奶瓶在廚房的矮櫃裡。");
                if(p.key=="agent") Tell("特工證件 007：偽裝身份，普通寶寶。");
                if(p.key=="rattle") state.mood=100;
                if(p.key=="heal") state.hp=rules.health;
                if(p.key=="milk" || p.key=="focus") Tell("按 1 / LB 增強力量，2 / RB 提升專注。");
                if(p.key=="sling") Tell("滑鼠左鍵 / RT 發射。瞄準發光圓環！");
                if(p.key=="fix") {Tell("能源恢復！穿過星星傳送門。");sun.intensity=1.7f;}
            }
            Award(p);
        }
        IEnumerator Giggle()
        {
            yield return new WaitForSeconds(.13f);
            Sound(1.68f);
            yield return new WaitForSeconds(.12f);
            Sound(1.39f);
        }
        void Award(Landmark p)
        {
            bool milestone=p.key=="baby" && Has("fed");
            if(level==2)
                for(int i=0;i<4;i++)
                {
                    if(Enumerable.Range(0,rules.Count(i)).All(j=>Has("target"+i+"_"+j)) && Mark("zone"+i))
                    {
                        milestone=true;
                        Tell("試煉完成！   "+Objective());
                        if(i==2) trial=-1;
                    }
                }
            if(level==3)
            {
                bool Clear(int g)=>points.Values.All(a=>a.kind!="robot" || a.zone!=g || a.slot>=rules.robots/2 || Has(a.key));
                if(Clear(0) && (Has("milk") || Has("focus"))) milestone|=Mark("assembly");
                if(Clear(1) && Has("powerL") && Has("powerR")) milestone|=Mark("power");
                if(Has("storeLeft") && Has("storeRight")) milestone|=Mark("stores");
                if(Gems==3) milestone|=Mark("allGems");
            }
            if(level==4 && Has("starKey") && Has("moonKey")) milestone|=Mark("keys");
            Sound(1.2f);
            Spark(p.transform.position,p.key=="baby");
            Refresh();
            if(p.kind=="robot" && p.zone==2) return;
            if(!(p.kind=="target" && p.zone==2 && !Has("zone2")))
                Checkpoint(milestone || p.key.StartsWith("gem") || p.key.EndsWith("Key") || p.key=="walk" || p.key=="king" || p.key=="fix");
        }
        IEnumerator Finish(Landmark exit)
        {
            transition=true;
            carry=state;
            int rating=1+(state.hp>=rules.health*.5f?1:0)+(Has("badge1") && Has("badge2")?1:0);
            state.stars+=rating;
            story=new[]{"","箱蓋打開了！寶寶跟著星光進入玩具世界。","認證通過！警報：玩具工廠能源故障。","水晶亮了。城堡傳來泰迪國王的求救聲。","封印解除，玩具世界恢復了色彩。"}[level];
            story+="    評分  "+rating+" / 3";
            if(level==2)
            {
                foreach(var l in FindObjectsByType<Light>()) l.enabled=false;
                RenderSettings.ambientLight=Color.black;
                Sound(.33f);
            }
            else { Sound(1.45f);Spark(exit.transform.position,true); }
            for(float t=0;t<3;t+=Time.deltaTime)
            {
                fade=Mathf.Clamp01(t/2.4f);
                if(level==1) exit.visual.localRotation=Quaternion.Euler(-Mathf.Min(30,30*t),0,0);
                yield return null;
            }
            if(level==4) {state.level=5;Store();}
            Load(level+1);
        }
    }
}
