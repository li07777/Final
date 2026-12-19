using System.Linq;
using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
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
            if(House) return id=="bottle"?"到一樓廚房的餐桌拿奶瓶":
                player.transform.position.y<3.22f?"沿客廳旁的樓梯上二樓":"到嬰兒房，按 E 餵奶";
            if(level==3 && player.transform.position.x>30 && points[id].transform.position.x<30)
                return "沿黃線穿過入口，進入工廠";
            if(level==3 && id=="focus" && !Has("focus") && player.transform.position.y<2)
                return "上樓梯或搭貨梯，拿取奶嘴";
            if(id.StartsWith("target")) return new[]{"基礎大廳：命中固定靶","西側：命中移動靶","二樓：完成限時試煉","地下遊戲區：完成綜合挑戰"}[points[id].zone];
            if(id.StartsWith("robot")) return points[id].zone==0?"清除東北組裝室的機器人":"清除南側能源室的機器人";
            return id switch
            {
                "milk" when Has("milk")=>"按 1 / LB 啟用奶瓶力量",
                "focus" when Has("focus")=>"按 2 / RB 啟用奶嘴專注",
                "bottle"=>"到二樓尋找奶瓶",
                "baby"=>"回嬰兒房，按 E 餵奶",
                "relay"=>"射擊中央走廊北牆的開關",
                "powerL" or "powerR"=>"擊中能源室的兩個開關",
                "storeLeft" or "storeRight"=>"擊中西北倉庫的兩個開關",
                "fix"=>"到東南控制室安裝三顆水晶",
                "sun" or "luna"=>"探索雙塔，射擊高處的星月機關",
                "king"=>arena?"閃躲星彈，瞄準國王核心":"穿過皇家長廊，進入王座大廳",
                "shieldL" or "shieldR"=>"擊中左右能源裝置解除護盾",
                _=>points[id].label
            };
        }
        string Status()
        {
            if(level==1) return Has("bottle")?"奶瓶已取得   1 / 2":"奶瓶未取得   0 / 2";
            if(level==2) return $"認證  {state.flags.Count(x=>x.StartsWith("target"))} / {rules.Total}    "+(trial>=0?$"倒數  {trial:0.0} s":Has("zone3")?"挑戰完成":"四區試煉");
            if(level==3) return $"水晶  {Gems} / 3     剩餘機器人  {points.Values.Count(x=>x.kind=="robot" && x.gameObject.activeSelf)}";
            return "星星鑰匙  "+(Has("starKey")?"已取得":"未取得")+"    月亮鑰匙  "+(Has("moonKey")?"已取得":"未取得");
        }
    }
}
