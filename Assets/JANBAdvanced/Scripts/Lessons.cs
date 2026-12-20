using UnityEngine;
using TMPro;

namespace Starlight
{
    public sealed partial class Journey
    {
        int LastPage=>level==1?2:3;
        RectTransform example;
        TextMeshProUGUI practice;
        bool aimed,practised;
        void Lesson()
        {
            bool final=page==LastPage;
            string topic=final?"本關任務":page==0?"移動與探索":page==1?"靠近與互動":"瞄準與閃避";
            Text(modal,$"{page+1} / {LastPage+1}    {topic}",191,23,Plum);
            void Row(int i,string key,string detail)
            {
                float y=121-68*i;
                var b=Box(modal,"Key", -354,y,232,55,Lilac);
                Text(b,key,0,23,Rose);
                Text(modal,detail,y,25,Plum,124,670);
                if(i==0)example=b;
            }
            if(final)
            {
                string[] steps=level switch{
                    1=>new[]{"尋找奶瓶，準備餵寶寶","到一樓廚房，從餐桌拿起奶瓶","沿樓梯上二樓，走進左側嬰兒房","對著寶寶餵奶，倒數立即停止"},
                    2=>new[]{"取彈弓，射中大廳固定靶","到西側追蹤移動靶，完成後上二樓","進入限時區，射完標靶取得 door_key","用 door_key 進地下遊戲區，完成綜合挑戰"},
                    3=>new[]{"尋找通往工廠內部的走廊","進入工廠，取得並啟用兩種增益","清除機器人、射擊開關，收集三顆 Crystal","前往中央控制室修復能源，從出口進入城堡"},
                    _=>new[]{"沿城牆取回彈弓，搭升降梯進城","射擊雙塔的機關，拿到兩把 door_key","探索地下密室，解開封印後進入王座大廳","擊敗玩具國王，護盾亮起時先射兩側裝置"}};
                for(int i=0;i<steps.Length;i++)Row(i,"0"+(i+1),steps[i]);
                Text(modal,House?"按 START 開始倒數   "+Stamp(Mathf.CeilToInt(remaining)):"依左側任務與方向提示前進",-141,19,Rose);
            }
            else if(page==0)
            {
                Row(0,MoveKey,Pad?"向前推就前進，左右推能側移":"W 向前、S 後退、A 左移、D 右移");
                Row(1,LookKey,Pad?"輕推右搖桿環顧，放開停止轉動":"移動滑鼠環顧四周，讓準星對準物品");
                Row(2,Key("Shift","L3","L3"),Pad?"移動時按住左搖桿按鈕，加速奔跑":"移動時按住加速，鬆開恢復走路");
                Row(3,Key("Space","A","×"),"遇到矮障礙時按一下跳過，落地後可再跳");
                Text(modal,PauseKey+"   暫停遊戲，選 CONTROLS 可重看教學",-141,19,Rose);
            }
            else if(page==1)
            {
                Row(0,LookKey,"轉向物品，讓它位於畫面中央");
                Row(1,MoveKey,"靠近到畫面下方出現物品名稱");
                Row(2,UseKey,level switch{1=>"按一下拿取奶瓶，回到寶寶身邊再按一次",2=>"拿起彈弓，之後也能使用升降梯和 door_key",3=>"拾取 Crystal，收齊後操作控制台",_=>"取得 door_key 後，到密室入口按一下進入"});
                if(level>=3)Row(3,PowerKey+"  /  "+FocusKey,"拿到道具後，分別啟用雙倍力量與減傷護盾");
                else Row(3,"✓","完成後確認左上方的新任務，再尋找下一站");
            }
            else
            {
                Row(0,AimKey,"按住放大視野，微調準星對準目標");
                Row(1,FireKey,"按下發射彈丸，按住可連續射擊");
                Row(2,MoveKey,"敵人攻擊時向左右移動，離開地面警示圈");
                example=Box(modal,"Target",0,-79,52,52,Pink);
                Text(example,"◎",0,32,Rose);
                practice=Text(modal,"",-142,20,Rose);
            }
            Button(final?(returnTo==Panel.Play?"START   開始":"完成"):"NEXT   下一步",-205,298,262);
            Button("BACK   上一步",-205,-298,262);
            Button("SKIP   跳到任務",-205,0,262);
        }
        void AnimateLesson()
        {
            if(!example)return;
            example.localScale=Vector3.one*(1+.04f*Mathf.Sin(Time.unscaledTime*5));
            if(page!=2 || LastPage!=3)return;
            if(Held("Aim"))aimed=true;
            if(Held("Aim") && Down("Fire") && !practised){practised=true;Sound(1.5f);}
            if(Held("Aim"))example.localScale=Vector3.one*1.25f;
            practice.text=practised?"✓ 練習成功！實戰時對準靶心再發射":aimed?
                "繼續按住 "+AimKey+"，按 "+FireKey+" 試射":"練習：按住 "+AimKey+" 瞄準圓靶";
        }
    }
}
