using System.Linq;
using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        string Goal()
        {
            if(level==1)
            {
                if(!Has("cupboard")) return "cupboard";
                if(!Has("bottle")) return "bottle";
                if(!Has("fed")) return "baby";
                if(!Has("diaper")) return "diaper";
                if(!Has("changed")) return "baby";
                if(!Has("clear")) return "clear";
                return !Has("walk")?"walk":"box";
            }
            if(!Equipped) return "sling";
            if(level==2)
            {
                for(int z=0;z<4;z++)
                {
                    if(z==2 && !Has("relay")) return "relay";
                    for(int i=0;i<rules.Count(z);i++)
                    {
                        string id="target"+z+"_"+i;
                        if(!Has(id)) return id;
                    }
                }
                return "certificate";
            }
            if(level==3)
            {
                if(!Has("milk") && !Has("focus")) return "milk";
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
            if(Shield && !Has("king")) return Has("shieldL")?"shieldR":"shieldL";
            return Has("king")?"restore":"king";
        }
        string Objective()
        {
            string id=Goal();
            if(id.StartsWith("target")) return new[]{"基礎大廳：命中固定靶","西側：命中移動靶","東側：完成限時試煉","北側：完成綜合挑戰"}[points[id].zone];
            if(id.StartsWith("robot")) return points[id].zone==0?"清除東北組裝室的機器人":"清除南側能源室的機器人";
            return id switch
            {
                "cupboard"=>"廚房開櫃，找到奶瓶",
                "baby"=>Has("fed")?"回嬰兒房幫寶寶換尿布":"回嬰兒房餵奶",
                "diaper"=>"到東北的浴室拿尿布",
                "clear"=>"到客廳移開玩具障礙",
                "walk"=>walking?"跟著寶寶走向玩具室":"靠近客廳愛心，陪寶寶學步",
                "box"=>"到玩具室打開神祕箱子",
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
            if(level==1) return $"飽足 {state.hunger:0}    心情 {state.mood:0}    "+(Has("bottle")?"奶瓶  ":"")+(Has("diaper")?"尿布":"");
            if(level==2) return $"認證  {state.flags.Count(x=>x.StartsWith("target"))} / {rules.Total}    "+(trial>=0?$"倒數  {trial:0.0} s":Has("zone3")?"挑戰完成":"四區試煉");
            if(level==3) return $"水晶  {Gems} / 3     剩餘機器人  {points.Values.Count(x=>x.kind=="robot" && x.gameObject.activeSelf)}";
            return "星星鑰匙  "+(Has("starKey")?"已取得":"未取得")+"    月亮鑰匙  "+(Has("moonKey")?"已取得":"未取得");
        }
    }
}
