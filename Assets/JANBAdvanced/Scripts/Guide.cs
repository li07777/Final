using System.Linq;
using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        string District(Vector3 pos)
        {
            float x=pos.x,z=pos.z;
            if(level==3 && x>30) return pos.y>2.5f?"貨運平台":"工業街道";
            if(x>190) return "地下密室";
            if(x>50)
            {
                if(House) return pos.y>3.22f?(pos.z<8.9f?"住宅二樓":pos.x<97?"嬰兒房":"臥室"):pos.z>13.8f?"廚房":"住宅一樓";
                if(level==1) return pos.y>12?"隱藏露台":pos.y>3?"住宅二樓":"住宅一樓";
                if(level==2) return pos.y>4?"二樓商店":"中央廣場";
                return z< -58?"城牆觀景橋":"城堡外庭";
            }
            if(level==1)
            {
                if(Mathf.Abs(z)<1.38f) return "家庭走廊";
                if(z>0) return x<-3?"臥室":x>3?"客廳":"餐廳";
                return x<-.45f?"衛浴區":x>5?"家庭區":"嬰兒房";
            }
            if(level==2 && pos.y<-4)return "地下遊戲區";
            if(level==2) return z<-7?"基礎大廳":z>7?"綜合挑戰":x<-4?"移動區":x>9?"限時區":"霓虹走廊";
            if(level==3)
            {
                if(Mathf.Abs(z)<4) return "交叉走廊";
                if(z>0) return x<-10?"倉庫":x>10?"組裝室":"儲藏區";
                return x<-10?"隱藏房間":x>10?"控制室":"能源室";
            }
            return z<-12?"吊橋":z>21?"王座大廳":z>12?"皇家長廊":x<-14?"左塔":x>14?"右塔":"中央庭院";
        }
        string Goal()
        {
            string goal=Mission();
            if(House || level==3) return goal;
            var here=player.transform.position;
            var there=points[goal].transform.position;
            if(level==1 && here.y>12) return "gardenBack";
            if(level==4 && here.z< -58 && Equipped) return "sky";
            if(level==4 && here.z>= -58 && !Equipped) return "skyBack";
            if(level==4 && here.x>190) return goal=="seal"?goal:"cryptBack";
            if(level==4 && goal=="seal" && here.x<50) return "crypt";
            if(here.x>50 && there.x<50)
            {
                if(level==2 && here.y<4) return "lift";
                if(level==1 && here.y<3) return "stair";
                return "inbound";
            }
            if(here.x<50 && there.x>50) return "outbound";
            if(level==2 && here.x>50 && there.x>50)
            {
                if(here.y<4 && there.y>5) return "lift";
                if(here.y>=5 && there.y<5) return "upperBack";
            }
            if(level==1 && !Has("bottle") && here.x>50 && here.y<3) return "stair";
            return goal;
        }
        string Mission()
        {
            if(level==1) return Has("bottle")?"baby":"bottle";
            if(!Equipped) return "sling";
            if(level==2)
            {
                for(int z=0;z<4;z++)
                {
                    if(z==3 && !Has("mallKey")) return "mallKey";
                    for(int i=0;i<rules.Count(z);i++)
                    {
                        string id="target"+z+"_"+i;
                        if(!Has(id)) return id;
                    }
                }
                return "target3_0";
            }
            if(level==3)
            {
                if(!Has("milkUsed")) return "milk";
                if(!Has("focusUsed")) return "focus";
                for(int g=0;g<2;g++)
                {
                    foreach(var bot in points.Values)
                        if(bot.zone==g && bot.kind=="robot" && bot.gameObject.activeSelf) return bot.key;
                    if(g==0 && !Has("gemA")) return "gemA";
                }
                foreach(var k in new[]{"powerL","powerR","gemB","storeLeft","storeRight","gemC","fix"})
                    if(!Has(k)) return k;
                return "portal";
            }
            if(!Has("starKey")) return Has("sun")?"starKey":"sun";
            if(!Has("moonKey")) return Has("luna")?"moonKey":"luna";
            if(!Has("seal")) return "seal";
            if(Shield && !Has("king")) return Has("shieldL")?"shieldR":"shieldL";
            return "king";
        }
        string Objective()
        {
            string id=Goal();
            if(House) return id=="bottle"?"尋找奶瓶，準備餵寶寶":"返回寶寶身邊";
            if(level==3 && !Has("inside"))
                return Has("entrance")?"進入工廠":"尋找通往工廠內部的走廊";
            if(id.StartsWith("target")) return new[]{"基礎大廳：命中固定靶","西側：命中移動靶","二樓：完成限時試煉","地下遊戲區：完成綜合挑戰"}[points[id].zone];
            if(id.StartsWith("robot")) return points[id].zone==0?"清除東北組裝室的機器人":"清除南側能源室的機器人";
            return id switch
            {
                "milk" when Has("milk")=>"按 "+PowerKey+" 啟用奶瓶力量",
                "focus" when Has("focus")=>"按 "+FocusKey+" 啟用奶嘴專注",
                "bottle"=>"到二樓尋找奶瓶",
                "baby"=>"回嬰兒房，按 "+UseKey+" 餵奶",
                "relay"=>"射擊中央走廊北牆的開關",
                "powerL" or "powerR"=>"擊中能源室的兩個開關",
                "storeLeft" or "storeRight"=>"擊中西北倉庫的兩個開關",
                "fix"=>"到東南控制室安裝三顆 Crystal",
                "sling"=>"尋找彈弓，靠近後按 "+UseKey,
                "mallKey"=>"到二樓商店拿淡紫色 door_key",
                "sun"=>"前往左側塔樓，射擊高處機關",
                "luna"=>"前往右側塔樓，射擊高處機關",
                "portal"=>"能源已恢復，前往城堡出口",
                "king"=>arena?"閃躲團子，瞄準熊王腹部":"穿過皇家長廊，進入王座大廳",
                "shieldL" or "shieldR"=>"擊中左右能源裝置解除護盾",
                _=>points[id].label
            };
        }
        string Status()
        {
            if(level==1) return Has("bottle")?"✓ 奶瓶已取得   1 / 2":"奶瓶未取得   0 / 2";
            if(level==2) return $"✓ 命中  {state.flags.Count(x=>x.StartsWith("target"))} / {rules.Total}    "+(trial>=0?$"倒數  {trial:0.0} s":Has("zone3")?"挑戰完成":"四區試煉");
            if(level==3) return $"✓ Crystal  {Gems} / 3     剩餘機器人  {points.Values.Count(x=>x.kind=="robot" && x.gameObject.activeSelf)}";
            if(Has("moonKey") && Has("starKey"))return $"✓ door_key 2/2   Crystal 封印 {(Has("seal")?1:0)}/1";
            return $"door_key  {(Has("starKey")?1:0)+(Has("moonKey")?1:0)} / 2     左塔 {(Has("starKey")?"✓":"○")}    右塔 {(Has("moonKey")?"✓":"○")}";
        }
    }
}
