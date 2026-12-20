using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

namespace Starlight
{
    public sealed partial class Journey
    {
        RectTransform timer,bossPanel,toast,arrow,fadeSheet;
        Image healthBar,timeBar,bossBar;
        TextMeshProUGUI digits,hpText,stepText,taskText,items,progress,controls,callout,bossText,turn;
        RectTransform reticle;
        Image bottleIcon;
        float changedAt,flashAt;
        int knownFlags=-1;
        string previousStep;
        bool metBot;
        Transform bend,gate,inside;
        void ExploreDock()
        {
            if(Has("inside") || !gate)return;
            Vector3 pos=player.transform.position;
            if(!Has("entrance") && Mathf.Abs(pos.z-gate.position.z)<3 && pos.x<=33.6f)
            {
                Mark("entrance");
                Tell("✓ 找到走廊！穿過兩盞橙燈進入工廠",3);
                Checkpoint(true);
            }
            if(Has("entrance") && pos.x<=inside.position.x && Mathf.Abs(pos.z)<3.9f)
            {
                Mark("inside");
                Tell("✓ 進入工廠！先搜集走廊兩側的補給",3);
                Checkpoint(true);
            }
        }
        void RestartLevel()
        {
            if(House){Retry();return;}
            carry=new QuestState{mode=state.mode,stars=state.stars,badges=state.badges-
                state.flags.Count(k=>k.StartsWith("badge"))};
            Load(level);
        }
        Image Bar(RectTransform parent,float y,float w)
        {
            var t=Box(parent,"Track",0,y,w,11,Lilac,false);
            var fill=Box(t,"Fill",0,0,w,11,Rose,false);
            fill.pivot=new Vector2(0,.5f);
            fill.anchoredPosition=new Vector2(-w/2,0);
            return fill.GetComponent<Image>();
        }
        static void Fill(Image b,float value)=>b.rectTransform.localScale=new Vector3(Mathf.Clamp01(value),1,1);
        static void Corner(RectTransform t,float x,float y)=>t.anchorMin=t.anchorMax=new Vector2(x,y);
        void BuildHud()
        {
            if(level==3)
            {
                bend=GameObject.Find("Freight bend")?.transform;
                gate=GameObject.Find("Amber gate")?.transform;
                inside=GameObject.Find("Inside corridor")?.transform;
                if(!gate){Mark("entrance");Mark("inside");}
            }
            hud=Box(canvas.transform,"Field guide",0,0,0,0,Color.clear);
            hud.anchorMin=Vector2.zero;hud.anchorMax=Vector2.one;
            var left=Plate(hud,"Mission",210,-122,380,206);
            Corner(left,0,1);
            Text(left,$"0{level}   {Titles[level]}   /   {Missions[level]}",78,18,Rose);
            hpText=Text(left,"",49,17,Plum);
            healthBar=Bar(left,30,330);
            stepText=Text(left,"",4,21,Plum);
            progress=Text(left,"",-29,18,Rose);
            taskText=Text(left,"",-68,17,Plum);
            keyIcon=Resources.Load<Texture2D>("door_keyIcon");
            crystalIcon=Resources.Load<Texture2D>("CrystalIcon");
            collectible=Icon(left,-159,-29);
            var right=Plate(hud,"Inventory",-159,-66,280,94);
            Corner(right,1,1);
            items=Text(right,"",18,18,Plum);
            controls=Text(right,"",-17,16,Rose);
            timer=Plate(hud,"Clock",0,-65,228,88);
            Corner(timer,.5f,1);digits=Text(timer,"",10,33,Rose);timeBar=Bar(timer,-24,184);
            timer.gameObject.SetActive(House);
            bossPanel=Plate(hud,"Rilakkuma",0,-63,358,86);
            Corner(bossPanel,.5f,1);
            bossText=Text(bossPanel,"",11,19,Plum);bossBar=Bar(bossPanel,-20,304);
            arrow=Plate(hud,"Direction",0,-153,183,48);
            Corner(arrow,.5f,1);turn=Text(arrow,"",0,20,Plum);
            toast=Plate(hud,"Prompt",0,81,672,65);
            Corner(toast,.5f,0);callout=Text(toast,"",0,22,Plum,0,560);
            hintIcon=Icon(toast,-300,0);
            var icon=Box(toast,"Bottle",-297,0,18,28,Pink,false);
            Box(icon,"Cap",0,14,20,5,Rose,false);
            Box(icon,"Tip",0,19,9,6,Plum,false);
            for(int i=0;i<3;i++)Box(icon,"Mark",-4,5-i*6,8,2,Rose,false);
            bottleIcon=icon.GetComponent<Image>();
            // Same centre as the shooting ray. Geometry stays independent of TMP metrics.
            reticle=Box(hud,"Reticle",0,0,0,0,Color.clear);
            reticle.anchorMin=reticle.anchorMax=reticle.pivot=Vector2.one*.5f;
            reticle.anchoredPosition=Vector2.zero;
            for(int i=0;i<4;i++)
            {
                Vector2 dir=i==0?Vector2.up:i==1?Vector2.down:i==2?Vector2.left:Vector2.right;
                var stroke=Box(reticle,"Stroke",dir.x*8,dir.y*8,i<2?4:9,i<2?9:4,Plum,false);
                Box(stroke,"Ink",0,0,i<2?2:7,i<2?7:2,White,false);
            }
            var dot=Box(reticle,"Centre",0,0,5,5,Plum,false);
            Box(dot,"Point",0,0,3,3,White,false);
            fadeSheet=Box(canvas.transform,"Transition",0,0,6000,6000,Color.clear,false);
            fadeSheet.gameObject.AddComponent<Image>().raycastTarget=false;
            fadeSheet.gameObject.SetActive(false);
            hud.gameObject.SetActive(false);
        }
        Vector3 DirectionTarget(string id)
        {
            var pos=player.transform.position;
            if(level==3 && !Has("inside") && gate)
            {
                if(Has("entrance"))return inside.position;
                if(pos.z>21 && pos.x>38)return bend.position;
                return pos.z>6?new Vector3(35,0,5):gate.position;
            }
            if(House && id=="baby")
            {
                if(pos.y<3.22f)
                {
                    if(pos.z>7)return new Vector3(96,0,6.4f);
                    if(pos.x<100)return new Vector3(100.5f,0,6.4f);
                    if(pos.z>3.3f)return new Vector3(100.5f,0,2.55f);
                    return new Vector3(108.45f,3.36f,2.55f);
                }
                if(pos.z<5.7f)return new Vector3(108.45f,3.36f,6.6f);
                return pos.z<8.9f?new Vector3(93.25f,3.36f,9.6f):BabyPosition(points["baby"]);
            }
            var target=points[id].transform.position;
            if(level==3 && Mathf.Abs(pos.z)>4 && Mathf.Abs(pos.x-target.x)>10)
                return new Vector3(Mathf.Round(pos.x/20)*20,0,0);
            return target;
        }
        string Tip(string id,bool slow)
        {
            if(House)return !Has("bottle")?"穿過客廳，找廚房餐桌上的奶瓶":
                player.transform.position.y<3.22f?"回到客廳，沿樓梯上二樓":"左側嬰兒房，靠近床邊看向寶寶";
            if(level==3 && !Has("inside"))
            {
                if(Has("entrance"))return "穿過橙燈之間的門洞，向內走";
                if(slow)return "跟黃線到斑馬線，朝西找兩盞橙燈";
                return "繞過貨櫃，留意地上的黃色箭頭";
            }
            if(id=="milk" || id=="focus")return "走廊兩側的補給都要拿取並使用";
            if(id=="fix")return "進入東南控制室，對準控制台按 "+UseKey;
            if(id=="starKey")return "左塔金黃色鑰匙，靠近按 "+UseKey+" 拿取";
            if(id=="moonKey")return "右塔琥珀金鑰匙，靠近按 "+UseKey+" 拿取";
            if(id=="seal")return "找到地下密室的水晶，按 "+UseKey+" 解除封印";
            if(id=="mallKey")return "靠近淡紫色鑰匙，按 "+UseKey+" 拿取";
            if(id=="king" && arena)return Shield?"射擊兩側裝置解除護盾":phase==1?"瞄準熊王腹部，左右閃避團子":phase==2?"避開地面圓環，留意兩側增援":"注意散射團子，持續攻擊熊王";
            if(id.StartsWith("robot"))return PowerKey+" 增傷破盾，"+FocusKey+" 減少傷害";
            if(points[id].Shootable)return AimKey+" 瞄準，"+FireKey+" 發射，移動避開攻擊";
            return slow?"轉動視角尋找目標，靠近後按 "+UseKey:"靠近並對準目標，按 "+UseKey+" 互動";
        }
        void UpdateHud()
        {
            if(!hud)return;
            bool show=Active;
            hud.gameObject.SetActive(show || transition && panel==Panel.Play);
            fadeSheet.gameObject.SetActive(transition && panel==Panel.Play && fade>0);
            if(!transition)fade=0;
            if(!show)
            {
                if(transition && panel==Panel.Play)
                {
                    for(int i=0;i<hud.childCount;i++)hud.GetChild(i).gameObject.SetActive(false);
                    toast.gameObject.SetActive(true);
                    callout.text=level==2 && fade>0?story:"✓   任務完成";
                    hintIcon.enabled=false;
                    bottleIcon.gameObject.SetActive(false);
                    toast.localScale=Vector3.one*(1+.04f*Mathf.Sin(Time.time*6));
                    fadeSheet.GetComponent<Image>().color=new Color(.18f,.09f,.24f,fade*.68f);
                }
                return;
            }
            string id=Goal();
            string current=Objective();
            bool slow=Time.time-changedAt>30;
            if(current!=previousStep || knownFlags!=state.flags.Count)
            {
                if(knownFlags>=0 && state.flags.Count>knownFlags){flashAt=Time.time;Sound(1.55f,.18f);}
                previousStep=current;knownFlags=state.flags.Count;changedAt=Time.time;slow=false;
            }
            float beat=Mathf.Clamp01((Time.time-flashAt)*1.4f);
            stepText.transform.localScale=Vector3.one*(1+.045f*Mathf.Sin(beat*Mathf.PI));
            hpText.text=$"HP   {state.hp} / {rules.health}      {District(player.transform.position)}";
            Fill(healthBar,(float)state.hp/rules.health);
            stepText.text="○  "+current;
            progress.text=Status();
            DrawIcon(collectible,level==3?"gemA":level==2?"mallKey":level==4?
                (!Has("starKey")?"starKey":!Has("moonKey")?"moonKey":"seal"):null);
            if(collectible.enabled)
            {
                progress.rectTransform.sizeDelta=new Vector2(310,34);
                progress.rectTransform.anchoredPosition=new Vector2(18,-29);
            }
            DrawIcon(hintIcon,prompt==""?null:promptId);
            taskText.text=Tip(id,slow);
            if(House)
            {
                digits.text=Stamp(Mathf.CeilToInt(remaining));
                Fill(timeBar,remaining/challengeSeconds);
                timeBar.color=remaining>15?Rose:Color.Lerp(new Color(.76f,.04f,.09f),new Color(1,.31f,.35f),.5f+.5f*Mathf.Sin(Time.time*6.28f));
                digits.color=remaining>15?Plum:new Color(.8f,.04f,.09f);
            }
            string BuffLabel(string name,float until)=>!Has(name)?"—":until>Time.time?Mathf.CeilToInt(until-Time.time)+"s":"✓";
            items.text=level>=3?$"{PowerKey} 力量 {BuffLabel("milk",milkUntil)}    {FocusKey} 護盾 {BuffLabel("focus",focusUntil)}":
                level==2?(Has("mallKey")?"✓ 鑰匙  1 / 1":"鑰匙  0 / 1"):(Has("bottle")?"✓ 奶瓶":"奶瓶  0 / 1");
            controls.text=UseKey+" 互動   "+PauseKey+" 暫停";
            bool boss=level==4 && arena && !Has("king");
            bossPanel.gameObject.SetActive(boss);
            if(boss)
            {
                int hp=points["king"].hp;
                bossText.text=$"Rilakkuma   /   階段 {phase}     {hp} HP";
                Fill(bossBar,(float)hp/rules.bossHealth);
            }
            arrow.gameObject.SetActive(navigation && !boss);
            if(navigation && !boss)
            {
                var d=DirectionTarget(id)-player.transform.position;d.y=0;
                float angle=Vector3.SignedAngle(player.transform.forward,d,Vector3.up);
                turn.text=d.magnitude<2?"附近":Mathf.Abs(angle)>150?"↓  回頭":Mathf.Abs(angle)<25?"↑  前方":angle<0?"←  左方":"→  右方";
            }
            if(level==3 && Has("inside") && !metBot && points.Values.Any(p=>p.kind=="robot" && p.gameObject.activeSelf && Vector3.Distance(p.transform.position,player.transform.position)<10))
            {metBot=true;Tell(()=>"發現機器人！"+AimKey+" 瞄準，"+FireKey+" 發射，側移避開攻擊",4);}
            string msg=prompt!=""?prompt:Time.time<noticeEnd?notice():slow && navigation?Tip(id,true):
                Equipped?AimKey+" 瞄準    "+FireKey+" 發射    "+MoveKey+" 移動":Tip(id,false);
            if(boss && blastRing && blastRing.enabled)msg="離開警示圈！   "+Mathf.Max(0,blastAt-Time.time).ToString("0.0")+" s";
            callout.text=msg;
            bottleIcon.gameObject.SetActive(House && prompt!="" && !Has("bottle"));
            reticle.localScale=Vector3.one*(Equipped && Held("Aim")?.78f:1f);
        }
    }
}
