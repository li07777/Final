using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Item = JANBComplete.JANBInteractable.Item;

namespace JANBComplete
{
    public sealed class JANBGame : MonoBehaviour
    {
        public static JANBGame Instance { get; private set; }
        public int level=1, totalEnemies=3, totalTargets=5, bossHP=100;
        public Camera playerCamera;
        public GameObject projectilePrefab;
        public Transform muzzle;
        public float buffDuration=18, projectileSpread=5, accurateSpread=.25f;
        public int powerBonus=2;
        public bool Done { get; private set; }
        public bool Intro { get; private set; } = true;
        public bool HasSlingshot { get; private set; }
        public bool Playing => !Intro && !Done && !Stage.Walking;
        public int PlayerHP { get; private set; } = 100;
        public JANBCombat Boss { get; set; }
        public ToyStage Stage { get; private set; }
        public int Progress { get; private set; }
        public int Goal => level==1 ? 3 : level==2 ? totalTargets : level==3 ? totalEnemies+2 : bossHP;
        public string Prompt { get; private set; } = "";
        public string Notice => Time.time < until ? notice : "";
        public string Objective => level switch
        {
            1 => Progress==0 ? (bottle?"回到嬰兒床餵奶":"拿起左前方桌上的奶瓶") :
                Progress==1 ? (diaper?"幫寶寶換尿布":"到左側矮櫃拿尿布") : "靠近粉紅愛心，陪寶寶學走路",
            _ when !HasSlingshot => "看向前方，拿起金色彈弓",
            2 => "命中五座霓虹標靶",
            3 when !milkUsed || !focusUsed => "使用兩種增益，擊敗三隻機器人",
            3 => "擊敗剩下的機器人",
            _ => "閃開魔法星雨，打敗泰迪國王"
        };
        public string Milk => BuffText("奶瓶",milk,milkUsed,milkEnd);
        public string Focus => BuffText("奶嘴",focus,focusUsed,focusEnd);
        public bool Accurate => Time.time<focusEnd;
        bool bottle,diaper,milk,focus,milkUsed,focusUsed;
        float milkEnd,focusEnd,until;
        string notice="";
        static readonly string[] Labels={"拿奶瓶","拿尿布","照顧寶寶","學走路","拿彈弓","收集力量奶瓶","收集專注奶嘴","開門"};

        static string BuffText(string id,bool owned,bool used,float end)
        {
            if(!owned) return id+"  未取得";
            if(end>Time.time) return id+"  "+Mathf.CeilToInt(end-Time.time)+" s";
            return id+(used?"  可再用":"  可使用");
        }

        void Awake()
        {
            Instance=this;
            if(!playerCamera) playerCamera=Camera.main;
        }

        void Start()
        {
            Stage=gameObject.AddComponent<ToyStage>();
            Stage.Build(this);
            gameObject.AddComponent<ToyHUD>().Build(this);
            var cam=playerCamera.transform;
            cam.localPosition=new Vector3(0,level==1?1.12f:.84f,level==1?2.5f:1.65f);
            cam.localRotation=Quaternion.Euler(7,180,0);
        }

        void Update()
        {
            if(JANBInput.Restart()) { SceneManager.LoadScene(SceneManager.GetActiveScene().name); return; }
            if(Intro)
            {
                if(JANBInput.Use() || JANBInput.Next() || JANBInput.Click())
                {
                    Intro=false;
                    playerCamera.transform.SetLocalPositionAndRotation(new Vector3(0,level==1?1.52f:1.04f,0),Quaternion.identity);
                    JANBPlayer.SetCursor(true);
                }
                return;
            }
            if(Done)
            {
                if(JANBInput.Next() || JANBInput.Use())
                    SceneManager.LoadScene("JANB_Level"+(PlayerHP<=0 ? level : level%4+1));
                return;
            }
            if(!Playing || Cursor.lockState!=CursorLockMode.Locked) return;
            Prompt="";
            var cam=playerCamera.transform;
            if(Physics.Raycast(cam.position,cam.forward,out var hit,3f,~0,QueryTriggerInteraction.Collide)
               || Physics.SphereCast(cam.position,.085f,cam.forward,out hit,3f,~0,QueryTriggerInteraction.Collide))
            {
                var item=hit.collider.GetComponentInParent<JANBInteractable>();
                if(item)
                {
                    Prompt="E  /  A     "+Labels[(int)item.type];
                    if(JANBInput.Use()) item.Use();
                }
            }
            if(level>=3)
            {
                if(JANBInput.BuffMilk()) Activate(true);
                if(JANBInput.BuffPacifier()) Activate(false);
            }
            if(HasSlingshot && JANBInput.Fire()) Shoot();
        }

        public void Interact(JANBInteractable item)
        {
            if(!Playing) return;
            switch(item.type)
            {
                case Item.Bottle: bottle=true; break;
                case Item.Diaper: diaper=true; break;
                case Item.Baby:
                    if(Progress==0 && bottle) { Progress++; Stage.Care("Milk"); Message("喝飽了！"); }
                    else if(Progress==1 && diaper) { Progress++; Stage.Care("Nappy"); Message("乾爽又舒服！"); }
                    else Message(Objective);
                    return;
                case Item.WalkMarker:
                    if(Progress!=2) { Message(Objective); return; }
                    StartCoroutine(Walk(item.transform.position));
                    break;
                case Item.Slingshot: HasSlingshot=true; break;
                case Item.MilkBuff: milk=true; Message("按 1 或 LB 使用力量奶瓶"); break;
                case Item.PacifierBuff: focus=true; Message("按 2 或 RB 使用專注奶嘴"); break;
                default: return;
            }
            Stage.Pop();
            Stage.Burst(item.transform.position);
            item.gameObject.SetActive(false);
            Prompt="";
        }

        IEnumerator Walk(Vector3 goal)
        {
            yield return Stage.FirstSteps(goal);
            Progress++;
            Complete();
        }

        void Activate(bool power)
        {
            if(power ? !milk : !focus) { Message(power?"先收集左側奶瓶":"先收集右側奶嘴"); return; }
            if(power ? milkEnd>Time.time : Accurate) return;
            bool first=power?!milkUsed:!focusUsed;
            if(power) { milkUsed=true; milkEnd=Time.time+buffDuration; }
            else { focusUsed=true; focusEnd=Time.time+buffDuration; }
            Stage.Gesture(power?"Milk":"Soother",playerCamera.transform);
            Message(power?"力量加倍！":"專注提升！");
            if(level==3 && first && ++Progress==Goal) Complete();
        }

        void Shoot()
        {
            Stage.Pop();
            var cam=playerCamera.transform;
            float spread=Accurate?accurateSpread:projectileSpread;
            var dir=cam.rotation*Quaternion.Euler(Random.Range(-spread,spread),Random.Range(-spread,spread),0);
            var shot=Instantiate(projectilePrefab,cam.position+cam.forward*.55f,dir);
            shot.GetComponent<JANBProjectile>().damage=(level==4?5:1)*(milkEnd>Time.time?powerBonus:1);
        }

        public void OnDefeated(JANBCombat target)
        {
            if(Done) return;
            if(target.isBoss) Progress=Goal;
            else Progress++;
            if(Progress>=Goal) Complete();
            else Message(target.isEnemy?"機器人休眠了！":"命中！");
        }

        public void Hurt(int amount)
        {
            if(!Playing) return;
            PlayerHP=Mathf.Max(0,PlayerHP-amount);
            if(PlayerHP==0) Complete();
            else Message("小心星雨！");
        }

        void Complete() { Done=true; JANBPlayer.SetCursor(false); }
        void Message(string text) { notice=text; until=Time.time+2; }
    }
}
