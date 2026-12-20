using System.Collections;
using System.Linq;
using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        float trial=-1, milkUntil, focusUntil, hurtUntil, discoUntil, nextShot, warningAt, lastFire;
        bool reinforced, arena;
        int phase=1;
        bool Shield => phase==3 && !(Has("shieldL") && Has("shieldR"));
        void TickLevel()
        {
            var pos=player.transform.position;
            if(level==2)
            {
                if(Time.time<discoUntil) sun.color=Color.HSVToRGB(Mathf.Repeat(Time.time*1.6f,1),.8f,1);
                else sun.color=Color.white;
                if(Has("zone1") && pos.x>50 && pos.y>5 && pos.z<6 && trial<0 && !Has("zone2") && rules.trialSeconds>0)
                    trial=rules.trialSeconds;
                if(trial>=0 && (trial-=Time.deltaTime)<=0)
                {
                    for(int i=0;i<rules.Count(2);i++) state.flags.Remove("target2_"+i);
                    trial=-1;
                    Refresh();
                    Tell("時間到！只重試限時區。");
                    Warp(points["lift"].landing);
                }
            }
            if(level==4 && !Has("king"))
            {
                if(pos.x<50 && pos.z>-10 && Mark("yard")) {Tell("先探索雙塔，兩把鑰匙才能開門。");Checkpoint(true);}
                if(!arena && pos.x<50 && pos.z>22 && Has("keys") && Has("seal"))
                {
                    arena=true;
                    nextShot=Time.time+2;
                    Tell("側移閃開團子，瞄準拉拉熊腹部的泡泡！");
                    Checkpoint(true);
                }
                if(arena)
                {
                    var king=points["king"];
                    king.transform.position=king.home+Vector3.right*(1.25f*Mathf.Sin(Time.time*(.55f+.15f*phase)));
                    BossTick(king);
                    GroundAttack(pos);
                }
            }
            foreach(var p in points.Values)
            {
                if(!p.gameObject.activeSelf) continue;
                if(p.unlocked) p.Open(false);
                if(p.travel>0)
                    p.transform.position=p.home+Vector3.right*(p.travel*Mathf.Sin(Time.time*(1.1f+state.mode*.6f)+p.zone));
                if(p.kind=="robot" && (level!=3 || Has("inside"))) RobotTick(p,pos);
                if((p.key.StartsWith("gem") || p.key.EndsWith("Key") || p.key.StartsWith("badge")) && p.visual)
                    p.visual.localRotation=Quaternion.Euler(0,Time.time*95,0);
            }
        }
        void Warp(Vector3 pos)
        {
            player.enabled=false;
            player.transform.position=pos;
            player.enabled=true;
        }
        void RobotTick(Landmark bot,Vector3 pos)
        {
            Vector3 delta=pos-bot.transform.position;
            delta.y=0;
            float distance=delta.magnitude;
            if(distance>14 || distance<.01f) return;
            if(Physics.Raycast(bot.transform.position,delta,out var hit,distance,~0,QueryTriggerInteraction.Ignore) &&
                hit.collider!=player) return;
            // Share one pulse across enemies and bridge brief breaks in line of sight.
            dangerUntil=Time.time+.7f;
            int type=bot.slot%3;
            Vector3 toward=delta.normalized;
            if(type!=2) bot.transform.rotation=Quaternion.LookRotation(-toward);
            bot.visual.localPosition=Vector3.up*(Mathf.Sin(Time.time*5)*.075f);
            if(distance<1.85f)
            {
                if(Time.time>=bot.cooldown)
                {
                    bot.cooldown=Time.time+1.35f;
                    Hurt(type==2?15:10);
                }
                return;
            }
            // Ranged units keep their firing distance. The sight ray above blocks shots through walls.
            if(type==1 && distance<=10)
            {
                if(bot.cooldown==0) bot.cooldown=Time.time+1.1f;
                if(Time.time>=bot.cooldown)
                {
                    var origin=bot.transform.position;
                    Fire(origin,view.transform.position-origin,bot.GetComponent<Collider>(),true,8);
                    bot.cooldown=Time.time+2.6f;
                }
                if(distance>=5) return;
                toward=-toward;
            }
            var dir=type==1?(toward+Vector3.Cross(Vector3.up,toward)*Mathf.Sin(Time.time*5)).normalized:toward;
            float step=(type==0?1.36f:type==1?2.8f:.8f)*Time.deltaTime;
            if(!Physics.SphereCast(bot.transform.position,.56f,dir,out _,step+.12f))
                bot.transform.position+=dir*step;
        }
        void Buff(bool power)
        {
            if(!Has(power?"milk":"focus")) {Tell("先到補給點拿取道具。");return;}
            if((power?milkUntil:focusUntil)>Time.time) return;
            if(power) milkUntil=Time.time+rules.buffSeconds;
            else focusUntil=Time.time+rules.buffSeconds;
            if(level==3 && Mark(power?"milkUsed":"focusUsed"))
            {
                if(Gems==3 && Has("milkUsed") && Has("focusUsed")) Mark("allGems");
                Refresh();
                Checkpoint(true);
            }
            Sound(power?.84f:1.44f);
            Spark(view.transform.position+view.transform.forward*1.1f,power);
            Tell(power?"力量加倍，可以穿透機器人護盾。":"專注提升，護盾啟動！");
        }
        void Shoot()
        {
            if(Time.time<lastFire) return;
            lastFire=Time.time+.17f;
            var cam=view.transform;
            var ray=view.ViewportPointToRay(new Vector3(.5f,.5f,0));
            Fire(cam.position,ray.direction,player,false);
            Sound(.62f,.21f);
            if(held) StartCoroutine(Bounce(held));
        }
        void Fire(Vector3 origin,Vector3 direction,Collider owner,bool hostile,int enemyDamage=16)
        {
            var ball=Instantiate(projectile,origin,Quaternion.LookRotation(direction));
            if(hostile) ball.transform.localScale=Vector3.one*.47f;
            if(hostile && level==4 && owner==points["king"].GetComponent<Collider>()) Dango(ball);
            int damage=hostile?enemyDamage:milkUntil>Time.time?2:1;
            ball.GetComponent<Comet>().Launch(this,owner,direction,hostile?5+phase:shotSpeed,damage,hostile);
        }
        public void Impact(Collider other,Vector3 position,bool hostile,int power)
        {
            if(!Active || (level==3 && !Has("inside"))) return;
            if(hostile)
            {
                if(other==player) Hurt(power);
                return;
            }
            var p=other.GetComponentInParent<Landmark>();
            if(!p || !p.Shootable || Has(p.key)) return;
            if(p.kind=="target")
            {
                if(p.zone>0 && !Has("zone"+(p.zone-1))) return;
                if(p.zone==2 && rules.trialSeconds>0 && trial<0) { Tell("進入限時區啟動計時。");return; }
            }
            if(p.kind=="robot")
            {
                if(p.slot%3==2 && power<2 && Vector3.Dot(-p.transform.forward,(player.transform.position-p.transform.position).normalized)>.38f)
                {
                    Tell("正面有護盾！繞到側面或使用奶瓶。");return;
                }
                p.hp-=power;
                if(p.hp>0) { Spark(position);StartCoroutine(Bounce(p.visual));return; }
            }
            if(p.kind=="boss")
            {
                if(!arena || Time.time<p.cooldown) return;
                if(Shield) {Tell("護盾啟動！先關閉左右兩個能源裝置。");return;}
                p.cooldown=Time.time+.25f;
                bool core=Vector3.Distance(position,p.transform.Find("Core").position)<.72f;
                p.hp=Mathf.Max(0,p.hp-(core?10:5)*power);
                if(p.hp>0) BossTick(p);
                Spark(position);
                Sound(.82f);
                if(p.hp>0){p.Animate("Hit");StartCoroutine(Bounce(p.visual));return;}
                if(blastRing) blastRing.enabled=false;
                p.Animate("Die");
                StartCoroutine(Fall(p));
                Tell("國王醒了！玩具王國恢復和平。",5);
                foreach(var guard in points.Values.Where(a=>a.zone==2 && a.kind=="robot")) Mark(guard.key);
                for(int i=0;i<5;i++) Spark(p.transform.position+Random.insideUnitSphere*2);
            }
            if(!Mark(p.key)) return;
            if(p.key=="disco") discoUntil=Time.time+6;
            if(p.key.StartsWith("shield") && !Shield) Tell("護盾解除！攻擊核心。");
            Award(p);
        }
        IEnumerator Fall(Landmark boss)
        {
            for(float t=0;t<1;t+=Time.deltaTime)
            {
                boss.visual.localRotation=Quaternion.Euler(-85*Mathf.SmoothStep(0,1,t),0,0);
                yield return null;
            }
        }
        LineRenderer blastRing;
        float blastAt, nextBlast, blastRadius;

        void GroundAttack(Vector3 target)
        {
            if(phase<2 || Time.time<nextBlast) return;
            if(!blastRing)
            {
                blastRing=new GameObject("Royal shockwave").AddComponent<LineRenderer>();
                blastRing.sharedMaterial=heartMaterial;
                blastRing.useWorldSpace=false;
                blastRing.loop=true;
                blastRing.positionCount=48;
                blastRing.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if(!blastRing.enabled || blastAt==0)
            {
                blastRing.transform.position=new Vector3(target.x,.13f,target.z);
                blastRadius=phase==2?2.1f:2.85f;
                for(int n=0;n<blastRing.positionCount;n++)
                {
                    float a=2*Mathf.PI*n/blastRing.positionCount;
                    blastRing.SetPosition(n,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*blastRadius);
                }
                blastRing.enabled=true;
                blastAt=Time.time+1.65f;
                Sound(.56f);
            }
            blastRing.widthMultiplier=.12f+.12f*Mathf.PingPong(Time.time*5,1);
            if(Time.time<blastAt) return;
            var offset=target-blastRing.transform.position;
            offset.y=0;
            blastRing.enabled=false;
            nextBlast=Time.time+(phase==2?5f:3f);
            Spark(blastRing.transform.position);
            if(offset.sqrMagnitude<=blastRadius*blastRadius) Hurt(phase==2?12:18);
        }

        void BossTick(Landmark boss)
        {
            int hp=boss.hp*100;
            phase=hp>rules.bossHealth*70?1:hp>rules.bossHealth*30?2:3;
            if(phase>=2 && !reinforced)
            {
                reinforced=true;Refresh();
                Tell("發條增援！小心兩側。");
            }
            if(phase==3 && Mark("phase3"))
            {
                Refresh();Tell("核心暴走！擊中左右兩個能源裝置。",5);
            }
            var core=boss.transform.Find("Core");
            var toward=view.transform.position-boss.transform.position;
            toward.y=0;
            if(toward.sqrMagnitude>.001f)
                boss.visual.localRotation=Quaternion.LookRotation(-toward);
            core.localPosition=boss.visual.localRotation*new Vector3(0,-.76f,-1.36f);
            core.localScale=Vector3.one*(Shield?.92f:.67f)*(1+.12f*Mathf.Sin(Time.time*8));
            if(Time.time>=nextShot-.75f && warningAt!=nextShot)
            {
                warningAt=nextShot;
                boss.Animate("Attack");
                Sound(.48f);
            }
            if(Time.time<nextShot) return;
            // Muzzle stands clear of the snout, including the .235 m shell radius.
            Vector3 from=boss.transform.position+boss.visual.localRotation*new Vector3(0,.69f,-1.57f);
            var aim=view.transform.position-from;
            var source=boss.GetComponent<Collider>();
            Fire(from,aim,source,true);
            if(phase>=2)
            {
                float spread=phase==2?20:14;
                for(int side=-1;side<=1;side+=2)
                    Fire(from,Quaternion.AngleAxis(side*spread,Vector3.up)*aim,source,true);
            }
            nextShot=Time.time+bossInterval/(phase==1?1:phase==2?1.55f:1.89f);
        }
        System.Collections.IEnumerator DamagePulse(int amount)
        {
            speaker.pitch=1;
            speaker.PlayOneShot(impact);
            var wash=Box(canvas.transform,"Damage flash",0,0,0,0,Color.red,false);
            wash.anchorMin=Vector2.zero;
            wash.anchorMax=Vector2.one;
            var tint=wash.GetComponent<UnityEngine.UI.Image>();
            var chip=Box(wash,"Damage",0,-108,240,54,new Color(.69f,.03f,.13f,.94f));
            Text(chip,$"受到攻擊   -{amount} HP",0,23,White);
            var group=chip.gameObject.AddComponent<CanvasGroup>();
            for(float t=0;t<.75f;t+=Time.unscaledDeltaTime)
            {
                tint.color=new Color(1,.025f,.07f,.32f*Mathf.Clamp01(1-t/.26f));
                group.alpha=Mathf.Clamp01((.75f-t)*5);
                chip.anchoredPosition=Vector2.up*(-108+26*t);
                yield return null;
            }
            Destroy(wash.gameObject);
        }

        void Hurt(int damage)
        {
            if(!Active || Time.time<hurtUntil) return;
            hurtUntil=Time.time+.85f;
            if(Time.time<focusUntil) damage=Mathf.CeilToInt(damage*.5f);
            damage=Mathf.Min(state.hp,damage);
            if(damage<=0)return;
            state.hp-=damage;
            StartCoroutine(DamagePulse(damage));
            if(state.hp>0) return;
            failed=true;
            OpenPanel(Panel.Failure);
            Time.timeScale=0;
            Lock(false);
        }
    }
}
