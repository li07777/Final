using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


namespace Starlight
{
    [Serializable]
    public class QuestState
    {
        public int level, mode, hp, checkpoints, badges, stars;
        public float houseSeconds;
        public float elapsed, hunger=100, mood=100;
        public Vector3 spawn;
        public int factoryRevision;
        public bool walnutHouse;
        public float facing;
        public bool facingSaved;
        public List<string> flags=new();
    }

    public sealed partial class Journey : MonoBehaviour
    {
        public int level;
        public Vector2 mapSize;
        public GameObject projectile;
        public float shotSpeed=32, bossInterval=2.9f;
        const string SaveKey="Starlight.Verticals.v3";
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
        System.Func<string> notice;
        int levelRating;
        string prompt="", story="";
        bool paused, failed, transition;
        int selected=1;
        static readonly string[] Modes={"簡單","普通","困難"};
        static readonly string[] Titles={"只是個普通寶寶","溫馨的家","星光購物中心","失控玩具工廠","夢幻玩具城堡","回到現實"};
        static readonly string[] Openings={"","寶寶餓了！先找奶瓶，再回嬰兒房餵奶。","拿起彈弓，通過三區訓練，再用鑰匙開啟地下遊戲區。","警報！尋回三顆水晶，讓工廠重新運轉。","國王關閉了大門。雙塔的鑰匙能解開封印。","燈光重新亮起。保母低頭一看，寶寶已抱著泰迪熊睡著了。"};
        bool intro;
        bool Active => !crossing && !tutorial && !timeUp && !intro && level>=1 && level<=4 && !paused && !failed && !transition;
        bool Has(string id) => string.IsNullOrEmpty(id) || state.flags.Contains(id);
        bool Mark(string id)
        {
            if(Has(id)) return false;
            state.flags.Add(id);
            return true;
        }
        bool House => level==1 && gameObject.scene.name=="JANB_Adv_Level1_VisualEdit";
        bool Equipped => level==3 || Has("sling");
        int Gems => (Has("gemA")?1:0)+(Has("gemB")?1:0)+(Has("gemC")?1:0);
        bool initialized;
        void Start()
        {
            // Unity can still call Update after a failed Start. Never tick a zeroed clock.
            InitializeScene();
            initialized=true;
        }

        void InitializeScene()
        {
            Time.timeScale=1;
            AudioListener.volume=1;
            selected=Mathf.Clamp(PlayerPrefs.GetInt("Starlight.mode",1),0,2);
            view=Camera.main;
            player=FindAnyObjectByType<CharacterController>();
            sun=GameObject.Find("Key light").GetComponent<Light>();
            sun.transform.rotation=Quaternion.Euler(53,-27,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=level==2 || level==3?new Color(.55f,.49f,.78f):new Color(.83f,.76f,.75f);
            Connect();
            SetupUI();
            SetupSound();
            fade=1;
            if(level==0 || level==5)
            {
                Lock(false);
                state=carry??Read()??new QuestState();
                OpenPanel(level==5?Panel.End:Panel.Home);
                view.transform.LookAt(new Vector3(0,1,0));
                return;
            }
            bool fromMall=level==3 && carry?.level==2;
            bool resume=carry!=null && carry.level==level;
            state=resume?carry:new QuestState{level=level,mode=carry?.mode??selected,
                badges=carry?.badges??0,stars=carry?.stars??0,spawn=player.transform.position};
            carry=null;
            rules=Resources.Load<DifficultyConfig>("Mode"+state.mode);
            if(state.hp<=0) state.hp=rules.health;
            player.enabled=false;
            // Preserve quest flags from the old, detached industrial street.
            if(level==3 && state.factoryRevision<2)
            {
                if(state.spawn.x>30 || state.spawn.y<-.5f || !resume)
                {
                    state.spawn=player.transform.position;
                    state.facingSaved=false;
                }
                else {Mark("entrance");Mark("inside");}
                state.factoryRevision=2;
            }
            if(House && !state.walnutHouse)
            {
                state.spawn=player.transform.position;
                state.facingSaved=false;
                state.walnutHouse=true;
            }
            player.transform.position=state.spawn;
            if(state.facingSaved) player.transform.rotation=Quaternion.Euler(0,state.facing,0);
            player.enabled=true;
            held=view.transform.Find("Equipped");
            foreach(var p in FindObjectsByType<Landmark>())
            {
                p.Setup();
                points.Add(p.key,p);
            }
            if(level==1)
            {
                var baby=points["baby"];
                if(House)
                {
                    SetupCareHand();
                    remaining=state.houseSeconds>0?Mathf.Min(state.houseSeconds,challengeSeconds):challengeSeconds;
                    babyParts=baby.visual.GetComponentsInChildren<Renderer>();
                    cot=baby.transform.parent.Find("Cot");
                    var box=baby.GetComponent<BoxCollider>();
                    box.center=baby.transform.InverseTransformPoint(BabyPosition(baby));
                }
                if(!House) AttachAnimation(baby,"Nursery");
            }
            if(level==4)
            {
                // Standing plush has no skeleton. Keep the hit and fall motion on Visual.
                points["king"].hp=rules.bossHealth;
                if(!Has("king")) state.flags.RemoveAll(id=>id=="phase3" || id=="shieldL" || id=="shieldR" || id.StartsWith("guard"));
            }
            if(level==2)
            {
                // Preserve completed ranges when resuming a save from the smaller layout.
                for(int zone=0;zone<4;zone++)
                    if(Has("zone"+zone))
                        for(int slot=0;slot<rules.Count(zone);slot++)
                            Mark("target"+zone+"_"+slot);
                if(!Has("zone2"))state.flags.RemoveAll(id=>id.StartsWith("target2_"));
            }
            if(level==3 && Has("fix")) sun.intensity=1.7f;
            Refresh(true);
            Lock(true);
            var avatar=player.transform.Find("Avatar");
            if(resume || fromMall) avatar.gameObject.SetActive(false);
            else StartCoroutine(Reveal(avatar));
            if(held) held.gameObject.SetActive(Equipped && !intro);
            BuildHud();
            if(!intro) Welcome();
            PrepareGates();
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
                camera.LookAt(level==4?player.transform.position+Vector3.forward*60+Vector3.up*15:avatar.position+Vector3.up*.22f);
                if(actions["Confirm"].WasPressedThisFrame() || actions["Fire"].WasPressedThisFrame()) break;
                yield return null;
            }
            avatar.gameObject.SetActive(false);
            camera.SetLocalPositionAndRotation(eye,Quaternion.identity);
            intro=false;
            Welcome();
        }
        static QuestState Read() => PlayerPrefs.HasKey(SaveKey)?JsonUtility.FromJson<QuestState>(PlayerPrefs.GetString(SaveKey)):null;
        void Store()
        {
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(state));
            PlayerPrefs.Save();
        }
        void Checkpoint(bool major=false)
        {
            if(House) state.houseSeconds=remaining;
            state.checkpoints++;
            if(major || state.checkpoints%rules.checkpointStride==0)
            {
                state.spawn=player.transform.position;
                state.facing=player.transform.eulerAngles.y;
                state.facingSaved=true;
                if(level==4 && state.spawn.x<50 && state.spawn.z>21) state.spawn=new Vector3(0,.1f,23);
                Store();
            }
        }
        static void Lock(bool yes) => JANBComplete.JANBPlayer.SetCursor(yes);
        void OnDestroy()
        {
            Time.timeScale=1;
            Lock(false);
            Disconnect();
            if(card) Destroy(card);
            if(border) Destroy(border);
            if(rim) Destroy(rim);
            if(loopMesh)Destroy(loopMesh);
            CleanupUI();
            if(tone) Destroy(tone);
        }
        static string SceneName(int n) => n==1?"JANB_Adv_Level1_VisualEdit":n==3?"JANB_Adv_Level3_VisualEdit":n==0?"JANB_MainMenu":n==5?"JANB_Ending":"JANB_Adv_Level"+n;
        static string ScenePath(int n) => "Assets/JANBAdvanced/Scenes/"+SceneName(n)+".unity";

        static AsyncOperation OpenNext(int next)
        {
            string path=ScenePath(next);
            try
            {
                if(Application.CanStreamedLevelBeLoaded(path))
                    return SceneManager.LoadSceneAsync(path);
#if UNITY_EDITOR
                // A local Build Profile may override the shared scene list.
                if(UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(path))
                    return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                        path,new LoadSceneParameters(LoadSceneMode.Single));
#endif
            }
            catch(Exception error)
            {
                Debug.LogWarning(error.Message);
            }
            return null;
        }

        static void Load(int n)
        {
            Time.timeScale=1;
#if UNITY_EDITOR
            if(!Application.CanStreamedLevelBeLoaded(ScenePath(n)) &&
                UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(ScenePath(n)))
            {
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    ScenePath(n),new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif
            SceneManager.LoadScene(SceneName(n));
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
            if(House)
            {
                carry=new QuestState{level=1,mode=state.mode};
                PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(carry));
                PlayerPrefs.Save();
                Load(1);
                return;
            }
            carry=Read();
            if(carry==null || carry.level!=level) carry=new QuestState{mode=state.mode};
            carry.hp=0;
            carry.hunger=carry.mood=100;
            Load(level);
        }
        void Pause(bool on)
        {
            paused=on;
            OpenPanel(on?Panel.Pause:Panel.Play);
        }
        void Tell(string text,float seconds=2.6f)=>Tell(()=>text,seconds);
        void Tell(System.Func<string> text,float seconds=2.6f){notice=text;noticeEnd=Time.time+seconds;}
        void Update()
        {
            if(!initialized)return;
            try { RunFrame(); }
            finally { pressed.Clear(); }
        }
        void RunFrame()
        {
            AnimateGates();
            if(intro || crossing)return;
            if(panel!=Panel.Play){PanelInput();return;}
            if(transition || failed || timeUp) return;
            if(Down("Pause")) { Pause(true); return; }
            if(House){TickClock(Time.deltaTime);if(timeUp)return;}
            if(Cursor.lockState!=CursorLockMode.Locked)
            {
                if(Pad || Down("Fire") || Down("Interact")) Lock(true);
                return;
            }
            state.elapsed+=Time.deltaTime;
            var here=player.transform.position;
            bool crypt=here.x>190;
            bool bridge=here.z< -58;
            float floor=crypt ? -8f : bridge ? 19f : 0f;
            if(level==4 && here.y<floor-0.75f)
            {
                // Stay in the same district so falling cannot bypass a locked gate.
                Vector3 safe=crypt ? new Vector3(220,-7.82f,29) :
                    bridge ? new Vector3(120,19.12f,-81) :
                    here.x>50 ? new Vector3(120,.16f,-22) :
                    arena ? new Vector3(0,.1f,23) : new Vector3(0,.12f,-36);
                Warp(safe);
                gravity=0;
            }
            else if(here.y < -20)
            {
                Warp(state.spawn);
                gravity=0;
            }
            ReadMovement();
            if(level==3) ExploreDock();
            TickLevel();
            if(!Active) return;
            if(held) held.gameObject.SetActive(Equipped);
            if(level>=3)
            {
                if(Down("Power")) Buff(true);
                if(Down("Focus")) Buff(false);
            }
            if(Equipped && Held("Fire")) Shoot();
            Interact(Down("Interact"));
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
                if(level==3 && p.kind=="passage"){p.gameObject.SetActive(false);continue;}
                if(p.kind=="door" || p.kind=="drawer")
                {
                    bool open=p.kind=="drawer"?Has(p.key):Has(p.requires);
                    if(open && !p.unlocked && !initial) Sound(.72f);
                    p.unlocked=open;
                    if(initial && open) p.Open(true);
                    continue;
                }
                bool show=(House && p.key=="baby" || Has(p.requires)) && (!Has(p.key) || p.key=="baby" || p.kind=="boss");
                if(p.kind=="target") show&=p.slot<rules.Count(p.zone);
                if(p.kind=="robot") show&=p.zone==2?reinforced && !Has("king"):p.slot<rules.robots/2;
                if(p.kind=="boss" && Has("king"))
                {
                    p.GetComponent<Collider>().enabled=false;
                    if(initial) p.visual.localRotation=Quaternion.Euler(-85,0,0);
                }
                p.gameObject.SetActive(show);
            }
        }
        void Travel(Landmark passage)
        {
            prompt="";
            fade=1;
            Warp(passage.landing);
            player.transform.rotation=Quaternion.Euler(0,passage.arrivalYaw,0);
            pitch=gravity=0;
            view.transform.localRotation=Quaternion.identity;
            Sound(1.22f);
            Tell("抵達  /  "+Destination(passage),2.5f);
            Checkpoint(true);
        }

        Renderer[] babyParts;
        Transform cot;
        readonly RaycastHit[] feedingHits=new RaycastHit[32];

        Vector3 BabyPosition(Landmark baby)
        {
            Bounds bounds=default;
            bool found=false;
            foreach(var part in babyParts)
            {
                if(!part || !part.enabled || !part.gameObject.activeInHierarchy || part is ParticleSystemRenderer) continue;
                if(found) bounds.Encapsulate(part.bounds);
                else { bounds=part.bounds; found=true; }
            }
            return found ? bounds.center : baby.visual.position;
        }

        bool InReach(Landmark item)
        {
            if(!item.gameObject.activeInHierarchy) return false;
            var eye=view.transform;
            bool infant=item.key=="baby";
            var target=infant ? BabyPosition(item) : item.GetComponent<Collider>().bounds.center;
            var direction=target-eye.position;
            float distance=direction.magnitude;
            if(distance>item.range || Vector3.Dot(eye.forward,direction)<.84f*distance) return false;

            // The cot is part of the interaction. Other furniture and walls still occlude it.
            int count=Physics.RaycastNonAlloc(eye.position,direction,feedingHits,distance,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(count==feedingHits.Length) return false;
            for(int i=0;i<count;i++)
            {
                var t=feedingHits[i].collider.transform;
                if(t.IsChildOf(item.transform) || t.IsChildOf(player.transform) || (infant && cot && t.IsChildOf(cot))) continue;
                return false;
            }
            return true;
        }

        void Interact(bool pressed)
        {
            prompt="";
            promptId=null;
            nearby=CloseGate();
            if(level==3 && !Has("inside"))return;
            Landmark p;
            if(House && !Has("bottle") && InReach(points["bottle"])) p=points["bottle"];
            else if(House && InReach(points["baby"])) p=points["baby"];
            else
            {
                p=null;
                if(Physics.Raycast(view.transform.position,view.transform.forward,out var hit,5))
                {
                    var aimed=hit.collider.GetComponentInParent<Landmark>();
                    if(aimed && hit.distance<=aimed.range && !aimed.Shootable && aimed.kind!="obstacle" &&
                       !(House && aimed.key=="baby"))p=aimed;
                }
                if(!p || (nearby && p.kind=="door" && p.key!="nursery"))p=nearby;
                if(!p)return;
            }
            promptId=p.key;
            if(p.kind=="door")
            {
                if(p.key=="nursery" && !p.unlocked)
                {
                    prompt=UseKey+"  打開嬰兒房門";
                    if(pressed){Mark("nurseryOpen");Refresh();}
                }
                else prompt=p.unlocked?"":"尚未解鎖  /  "+Objective();
                return;
            }
            if(p.kind=="passage" || p.key=="portal")
            {
                nearby=p;
                bool ready=Has(p.lockFlag) && Has(p.requires);
                prompt="發現傳送門   /   "+Destination(p)+(ready?"   按 "+UseKey+" 進入":"   尚未解鎖  "+Objective());
                if(pressed && ready)StartCoroutine(GateTrip(p));
                return;
            }
            if(Has(p.key)) return;
            prompt=House && p.key=="bottle" ? "按 "+UseKey+" 拿取奶瓶" :
                House && p.key=="baby" ? (Has("bottle")?"按 "+UseKey+" 餵奶":"先到一樓廚房拿奶瓶") :
                UseKey+"   /   "+p.label;
            if(!pressed) return;
            if(p.key=="baby")
            {
                if(!Has("bottle")) { Tell("先找到奶瓶，再來餵奶。"); return; }
                if(!Mark("fed")) return;
                if(House){feedAt=Time.time;}
                p.Animate("Drink");
                StartCoroutine(Bounce(p.visual));
                StartCoroutine(Giggle());
                Spark(House?BabyPosition(p):p.transform.position,true);
                StartCoroutine(Finish(p));
                return;
            }
            else if(p.kind=="exit")
            {
                StartCoroutine(Finish(p));
                return;
            }
            else
            {
                Mark(p.key);
                if(p.key.StartsWith("gem")) Tell(Gems==3?"✓ 三顆水晶集齊！前往中央控制室":$"✓ 水晶 {Gems}/3，還差 {3-Gems} 顆");
                if(p.key.EndsWith("Key")) Tell("✓ 已取得 "+p.label+"！"+(level==2?"前往地下遊戲區入口":"查看下一個目標"));
                if(p.key=="seal")Tell("✓ 水晶王座封印 1 / 1，返回皇家長廊");
                if(p.key.StartsWith("badge")){state.badges++;Tell("收藏徽章  "+state.badges+" / 6");}
                if(House && p.key=="bottle") pickupAt=Time.time;
                if(p.key=="bottle") Tell(House?"拿到奶瓶了！走樓梯到二樓嬰兒房。":"拿到奶瓶了！回到寶寶旁按 E 餵奶。");
                if(p.key=="agent") Tell("特工證件 007：偽裝身份，普通寶寶。");
                if(p.key=="rattle") state.mood=100;
                if(p.key=="heal") state.hp=rules.health;
                if(p.key=="milk" || p.key=="focus") Tell(()=>"按 "+PowerKey+" 增強力量，"+FocusKey+" 提升專注。");
                if(p.key=="sling") Tell(()=>""+AimKey+" 瞄準，"+FireKey+" 發射！");
                if(p.key=="fix") {Tell("能源恢復！前往城堡出口。");sun.intensity=1.7f;}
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
            bool milestone=false;
            if(level==2)
                for(int i=0;i<4;i++)
                {
                    if(Enumerable.Range(0,rules.Count(i)).All(j=>Has("target"+i+"_"+j)) && Mark("zone"+i))
                    {
                        milestone=true;
                        Tell(()=>"試煉完成！   "+Objective());
                        if(i==2) trial=-1;
                    }
                }
            if(level==3)
            {
                bool Clear(int g)=>points.Values.All(a=>a.kind!="robot" || a.zone!=g || a.slot>=rules.robots/2 || Has(a.key));
                if(Clear(0) && (Has("milk") || Has("focus"))) milestone|=Mark("assembly");
                if(Clear(1) && Has("powerL") && Has("powerR")) milestone|=Mark("power");
                if(Has("storeLeft") && Has("storeRight")) milestone|=Mark("stores");
                if(Gems==3 && Has("milkUsed") && Has("focusUsed")) milestone|=Mark("allGems");
            }
            if(level==4 && Has("starKey") && Has("moonKey")) milestone|=Mark("keys");
            Sound(1.2f);
            Spark(p.transform.position,p.key=="baby");
            Refresh();
            if((level==2 && Has("zone3")) || p.key=="king")
            {
                StartCoroutine(Finish(p));
                return;
            }
            if(p.kind=="robot" && p.zone==2) return;
            if(!(p.kind=="target" && p.zone==2 && !Has("zone2")))
                Checkpoint(milestone || p.key.StartsWith("gem") || p.key.EndsWith("Key") || p.key=="bottle" || p.key=="king" || p.key=="fix");
        }
        IEnumerator Finish(Landmark exit)
        {
            transition=true;
            carry=state;
            int rating=1+(state.hp>=rules.health*.5f?1:0)+(level==1 || (Has("badge1") && Has("badge2"))?1:0);
            state.stars+=rating;
            story=new[]{"","餵奶完成！寶寶睡著了。\n夢裡的購物中心亮了起來。","四區挑戰完成！","水晶亮了。\n城堡傳來拉拉熊的求救聲。","封印解除了！\n玩具世界恢復了色彩。"}[level];
            levelRating=rating;
            Sound(1.45f);
            if(level!=2) Spark(exit.transform.position,true);
            Tell("任務完成",1.25f);
            yield return new WaitForSecondsRealtime(exit.key=="portal"?.55f:1.25f);
            OpenPanel(Panel.Complete);
            while(panel==Panel.Complete)yield return null;
            if(panel!=Panel.Play)yield break;
            if(level==2)
            {
                yield return new WaitForSecondsRealtime(.7f);
                var factory=OpenNext(3);
                if(factory==null)
                {
                    // Restore the last shot before switching off the lights.
                    state.flags.Remove("zone3");
                    state.flags.Remove(exit.key);
                    state.stars-=rating;
                    carry=null;
                    transition=false;
                    Refresh();
                    Debug.LogWarning("Cannot load "+ScenePath(3)+". Check the active Build Profile.");
                    Tell("第三關無法載入，請檢查 Build Profiles 後再射擊最後一靶。",10);
                    yield break;
                }
                factory.allowSceneActivation=false;
                story="購物中心停電了！沿地下通道前往工業街，找出工廠斷電的原因。";
                foreach(var l in FindObjectsByType<Light>()) l.enabled=false;
                RenderSettings.ambientLight=Color.black;
                Sound(.33f);
                for(float t=0;t<2.8f;t+=Time.unscaledDeltaTime)
                {
                    fade=Mathf.SmoothStep(0,1,t/1.4f);
                    yield return null;
                }
                fade=1;
                story="正在前往工業街…";
                factory.allowSceneActivation=true;
                yield break;
            }

            if(level==3)
            {
                var veil=Veil();
                for(float t=0;t<.6f;t+=Time.unscaledDeltaTime)
                {
                    veil.color=new Color(.95f,.79f,1,Mathf.SmoothStep(0,1,t/.6f));
                    yield return null;
                }
                veil.color=new Color(.95f,.79f,1);
                arriving=true;
                var castle=pendingCastle=OpenNext(4);
                if(castle!=null)
                {
                    // The new scene normally destroys this coroutine during activation.
                    float deadline=Time.realtimeSinceStartup+15f;
                    while(!castle.isDone && Time.realtimeSinceStartup<deadline)yield return null;
                    if(castle.isDone)yield break;
                }
                arriving=false;
                Destroy(veil.gameObject);
                state.stars-=rating;
                carry=null;
                transition=false;
                // Restore HUD elements hidden by the completion sequence.
                for(int i=0;i<hud.childCount;i++)hud.GetChild(i).gameObject.SetActive(true);
                timer.gameObject.SetActive(false);
                Tell("城堡無法載入，請檢查 Build Profiles 後重試。",8);
                yield break;
            }
            for(float t=0;t<3;t+=Time.deltaTime)
            {
                fade=Mathf.Clamp01(t/2.4f);

                yield return null;
            }
            if(level==4) {state.level=5;Store();}
            Load(level+1);
        }
    }
}
