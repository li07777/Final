using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Starlight
{
    public sealed partial class Journey
    {
        enum Panel { Play,Home,Lesson,Pause,Settings,Failure,Complete,End,Credits }
        Panel panel,returnTo;
        Canvas canvas;
        RectTransform modal,hud;
        Sprite card, border;
        Texture2D rim;
        static TMP_FontAsset font;
        static readonly Color Cream=new Color32(255,249,242,217),Pink=new Color32(255,183,204,208),
            Plum=new Color32(62,33,79,255), Rose=new Color32(162,36,85,255),
            Lilac=new Color32(232,217,255,210), White=Color.white;
        float typeScale,repeatAt;
        int cursor,page,lastDevice;
        bool lessons,navigation;
        readonly List<RectTransform> choices=new();
        Vector2 previousMouse;
        bool pointerHeld;
        static readonly string[] Missions={"","Find the Milk Bottle","Shopping Mall Training","Restore the Factory","Defeat the Toy King",""};
        void MakeCanvas()
        {
            if(!font)font=TMP_FontAsset.CreateFontAsset(Resources.Load<Font>("HouseTC"));
            card=Sprite.Create(round,new Rect(0,0,48,48),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(23,23,23,23));
            rim=new Texture2D(48,48,TextureFormat.RGBA32,false);
            for(int y=0;y<48;y++)
            for(int x=0;x<48;x++)
            {
                float r=Vector2.Distance(new Vector2(x,y),Vector2.one*23.5f);
                rim.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(24-r)*Mathf.Clamp01(r-20)));
            }
            rim.Apply();
            border=Sprite.Create(rim,new Rect(0,0,48,48),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(23,23,23,23));
            canvas=new GameObject("Adventure UI",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1200,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            typeScale=PlayerPrefs.GetFloat("janb.font",1);
            lessons=PlayerPrefs.GetInt("janb.teach",1)==1;
            navigation=PlayerPrefs.GetInt("janb.nav",1)==1;
        }
        RectTransform Box(Transform parent,string id,float x,float y,float w,float h,Color c,bool curve=true)
        {
            var t=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent,false);
            t.sizeDelta=new Vector2(w,h);
            t.anchoredPosition=new Vector2(x,y);
            if(c.a>0)
            {
                var image=t.gameObject.AddComponent<Image>();
                image.color=c; image.raycastTarget=false;
                if(curve){image.sprite=card;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=1.55f;}
            }
            return t;
        }
        RectTransform Plate(Transform parent,string id,float x,float y,float w,float h)
        {
            var t=Box(parent,id,x,y,w,h,Cream);
            // A hollow sliced outline keeps the centre translucent.
            var edge=Box(t,"Rim",0,0,w,h,Pink).GetComponent<Image>();
            edge.sprite=border;edge.fillCenter=false;
            var shadow=edge.gameObject.AddComponent<Shadow>();
            shadow.effectColor=new Color(.18f,.09f,.25f,.21f);shadow.effectDistance=new Vector2(0,-3);
            return t;
        }
        TextMeshProUGUI Text(RectTransform parent,string text,float y,float size,Color color,float x=0,float w=0)
        {
            var t=new GameObject("Text",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            t.transform.SetParent(parent,false);t.font=font;t.raycastTarget=false;
            t.color=color;t.alignment=TextAlignmentOptions.Center;
            t.enableAutoSizing=true;t.fontSizeMax=size*typeScale;t.fontSizeMin=13;t.fontSize=size*typeScale;
            t.textWrappingMode=TextWrappingModes.NoWrap;
            t.rectTransform.sizeDelta=new Vector2(w>0?w:parent.sizeDelta.x-20,size*1.75f);
            t.rectTransform.anchoredPosition=new Vector2(x,y);t.text=text;
            return t;
        }
        void Button(string label,float y,float x=0,float w=490)
        {
            var b=Box(modal,label,x,y,w,48,Lilac);
            Text(b,label,0,23,Plum);
            choices.Add(b);
        }
        void Welcome()
        {
            returnTo=Panel.Play;
            page=lessons?0:LastPage;
            OpenPanel(lessons || House?Panel.Lesson:Panel.Play);
            Tell(Objective,4);
        }
        void OpenPanel(Panel next,int index=0)
        {
            if(modal){modal.parent.gameObject.SetActive(false);Destroy(modal.parent.gameObject);modal=null;}
            panel=next;
            cursor=index;choices.Clear();lastDevice=device;
            tutorial=panel==Panel.Lesson;
            Time.timeScale=next==Panel.Play?1:0;
            Lock(next==Panel.Play && !transition);
            if(hud)hud.gameObject.SetActive(next==Panel.Play);
            if(next==Panel.Play)return;
            bool cover=next==Panel.Home || next==Panel.End;
            var layer=Box(canvas.transform,"Backdrop",0,0,6000,6000,cover?Color.clear:new Color(.18f,.07f,.25f,.39f),false);
            // Keep the overlay and its buttons under one owner.

            var body=Plate(layer,"Menu",cover?-290:0,0,cover?584:next==Panel.Lesson?1050:744,628);
            modal=body;
            string title=next switch {
                Panel.Home=>"Just a Normal Baby!", Panel.Pause=>"PAUSE   /   暫停",
                Panel.Failure=>timeUp?"TIME UP":"GAME OVER", Panel.Complete=>"LEVEL COMPLETED",
                Panel.Settings=>"SETTINGS   /   設定", Panel.Lesson=>Missions[level],
                Panel.End=>"夢醒時分", _=>"製作名單"};
            if(cover) StoryCover(layer,title,next==Panel.End);
            else Text(modal,title,244,36,Rose);
            if(next==Panel.Lesson) Lesson();
            else
            {
                string[] items;
                switch(next)
                {
                    case Panel.Home:
                        items=new[]{"新遊戲",PlayerPrefs.HasKey(SaveKey)?"繼續進度":"尚無存檔","難度   "+Modes[selected],"設定","製作名單","離開遊戲"};break;
                    case Panel.Settings:
                        items=new[]{"開場教學    "+(lessons?"開":"關"),"任務導航    "+(navigation?"開":"關"),
                            "文字大小    "+Mathf.RoundToInt(typeScale*100)+" %","右搖桿靈敏度    "+sensitivity,
                            "音效    "+Mathf.RoundToInt(speaker.volume*100)+" %","音樂    "+Mathf.RoundToInt(music.volume*100)+" %","BACK   返回"};break;
                    case Panel.Pause:
                        items=new[]{"RESUME   繼續","RESTART   重開本關","CONTROLS   操作教學","SETTINGS   設定","MAIN MENU   主選單"};break;
                    case Panel.Complete:
                        var summary=Text(modal,story,128,33,Plum,0,686);
                        summary.rectTransform.sizeDelta=new Vector2(686,126);
                        summary.textWrappingMode=TextWrappingModes.Normal;
                        summary.fontSizeMin=26;
                        Text(modal,$"評分   {levelRating} / 3",6,26,Rose);
                        Text(modal,"✓   "+Missions[level],48,24,Rose);
                        items=new[]{level==4?"NEXT   查看結局":"NEXT LEVEL   下一關","MAIN MENU   主選單"};break;
                    case Panel.Failure:
                        Text(modal,timeUp?"時間到了！再試一次吧":"體力耗盡，注意側移避開攻擊",148,21,Plum);
                        items=new[]{"RETRY   重試","CONTROLS   操作教學","MAIN MENU   主選單"};break;
                    default:
                        if(next==Panel.Credits) Credits(95);
                        items=new[]{"MAIN MENU   主選單"};break;
                }
                for(int i=0;i<items.Length;i++)Button(items[i],next==Panel.End?-191:(items.Length-1)*29-i*58-(items.Length<=3?87:8),0,cover?490:570);
            }
            Text(modal,Key("方向鍵選擇   Enter 確認   Esc 返回","方向鍵選擇   A 確認   B 返回","方向鍵選擇   × 確認   ○ 返回"),-270,18,Plum);
            Highlight();
        }
        void Credits(float y)
        {
            Text(modal,"JANB Team   /   Unity 6.6   /   Blender",y,21,Rose);
            Text(modal,"字型   Noto Sans TC    ·    場景   Industry / Walnut Gallery",y-37,17,Plum);
        }

        void StoryCover(RectTransform layer,string title,bool ending)
        {
            view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=ending?new Color32(134,121,183,255):new Color32(181,218,249,255);
            view.fieldOfView=54;
            var ribbon=Box(modal,"Chapter",0,264,245,34,Lilac);
            Text(ribbon,ending?"THE END   /   04":"STORY MODE   /   01",0,17,Plum);
            Text(modal,title,206,ending?46:42,Rose);
            Box(modal,"Thread",0,171,400,3,Pink,false);
            if(ending)
            {
                Text(modal,"玩具王國恢復了和平。",131,30,Plum);
                Text(modal,"寶寶抱著拉拉熊，安心地睡著了。",91,26,Plum);
                for(int i=0;i<2;i++)
                {
                    var tag=Box(modal,"Result",i==0?-123:123,19,225,62,i==0?Pink:Lilac);
                    Text(tag,i==0?$"徽章   {state.badges} / 6":$"評分   {state.stars} / 12",0,25,Plum);
                }
                Credits(-63);
            }
            // Frame the cast on the right, leaving the left page clear for controls.
            var caption=Plate(layer,"Story caption",300,-245,444,66);
            Text(caption,ending?"晚安，明天再一起冒險":"從一瓶牛奶開始的冒險",0,25,Rose);
            for(int i=0;i<9;i++)
            {
                float x=45+i*64, y=215+55*Mathf.Sin(i*2.3f);
                var star=Box(layer,"Sparkle",x,y,5,24,i%2==0?White:new Color32(255,223,132,255),false);
                Box(star,"Cross",0,0,19,5,star.GetComponent<Image>().color,false);
                star.localRotation=Quaternion.Euler(0,0,15*i);
            }
        }

        void Highlight()
        {
            for(int i=0;i<choices.Count;i++)
            {
                var b=choices[i];
                b.GetComponent<Image>().color=cursor==i?new Color(.66f,.13f,.34f,.85f):Lilac;
                b.GetComponentInChildren<TextMeshProUGUI>().color=cursor==i?White:Plum;
            }
        }
        void PanelInput()
        {
            if(panel==Panel.Home || panel==Panel.End)
            {
                float shift=5f*Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad)*(600f/720f)*Mathf.Min(1,view.aspect*720f/1200f);
                view.transform.position=new Vector3(-shift,1.42f+.045f*Mathf.Sin(Time.unscaledTime*1.6f),-5);
                view.transform.rotation=Quaternion.Euler(3,0,0);
            }
            if(lastDevice!=device)OpenPanel(panel,cursor);

            if(panel==Panel.Lesson) AnimateLesson();
            if(Down("Back") || Down("Pause"))
            {
                if(panel==Panel.Pause)Pause(false);
                else if(panel==Panel.Lesson && page>0){page--;OpenPanel(panel);}
                else if(panel==Panel.Lesson && returnTo==Panel.Play){page=LastPage;OpenPanel(panel);}
                else if(panel==Panel.Settings || panel==Panel.Lesson)OpenPanel(returnTo);
                else if(panel==Panel.Credits)OpenPanel(Panel.Home);
                else if(panel!=Panel.Home)Home();
                return;
            }
            if(panel==Panel.Lesson && Down("Skip")){page=LastPage;OpenPanel(panel);return;}
            if(panel==Panel.Failure && Down("Retry")){Retry();return;}
            var dir=Axis("Navigate");
            bool adjust=panel==Panel.Settings || (panel==Panel.Home && cursor==2);
            if(dir.sqrMagnitude<.22f)repeatAt=0;
            else if(Time.unscaledTime>=repeatAt)
            {
                repeatAt=Time.unscaledTime+.24f;
                if(adjust && Mathf.Abs(dir.x)>.65f){SelectRow(dir.x>0?1:-1);return;}
                int delta=Mathf.Abs(dir.y)>.45f?(dir.y>0?-1:1):(dir.x>0?1:-1);
                cursor=(cursor+delta+choices.Count)%choices.Count;
                Highlight();
            }
            var mouse=Mouse.current;
            bool heldNow=mouse!=null && mouse.leftButton.isPressed;
            bool click=!pointerHeld && (heldNow || mouse?.leftButton.wasPressedThisFrame==true);
            pointerHeld=heldNow;
            if(mouse!=null && (click || previousMouse!=mouse.position.ReadValue()))
            {
                previousMouse=mouse.position.ReadValue();
                for(int i=0;i<choices.Count;i++)
                    if(RectTransformUtility.RectangleContainsScreenPoint(choices[i],previousMouse))
                    {
                        cursor=i;Highlight();
                        if(click){SelectRow(1);return;}
                    }
            }
            if(Down("Confirm"))SelectRow(1);
        }
        void Home(){carry=null;Load(0);}
        void SelectRow(int step)
        {
            Sound(1.25f,.23f);
            switch(panel)
            {
                case Panel.Home:
                    if(cursor==0)Begin(false);
                    if(cursor==1 && PlayerPrefs.HasKey(SaveKey))Begin(true);
                    if(cursor==2){selected=(selected+3+step)%3;OpenPanel(panel,2);}
                    if(cursor==3){returnTo=panel;OpenPanel(Panel.Settings);}
                    if(cursor==4)OpenPanel(Panel.Credits);
                    if(cursor==5)Application.Quit();
                    break;
                case Panel.Lesson:
                    if(cursor==0 && page==LastPage){OpenPanel(returnTo);if(panel==Panel.Play)Tell(Objective,3);return;}
                    page=cursor==0?page+1:cursor==1?Mathf.Max(0,page-1):LastPage;
                    OpenPanel(panel);break;
                case Panel.Pause:
                    if(cursor==0){Pause(false);return;}
                    if(cursor==1){RestartLevel();return;}
                    if(cursor==4){Home();return;}
                    returnTo=panel;page=0;OpenPanel(cursor==2?Panel.Lesson:Panel.Settings);break;
                case Panel.Failure:
                    if(cursor==0)Retry();
                    else if(cursor==1){returnTo=panel;page=0;OpenPanel(Panel.Lesson);}
                    else Home();
                    break;
                case Panel.Complete:
                    if(cursor==0)OpenPanel(Panel.Play);else Home();break;
                case Panel.Settings:
                    if(cursor==6){OpenPanel(returnTo);return;}
                    if(cursor==0)lessons=!lessons;
                    if(cursor==1)navigation=!navigation;
                    if(cursor==2)
                    {
                        float oldScale=typeScale;
                        typeScale=1+.1f*((Mathf.RoundToInt((typeScale-1)*10)+step+3)%3);
                        if(hud)foreach(var label in hud.GetComponentsInChildren<TextMeshProUGUI>(true))
                            label.fontSizeMax*=typeScale/oldScale;
                    }
                    if(cursor==3)sensitivity=60+((int)sensitivity-60+step*20+200)%200;
                    if(cursor==4)speaker.volume=(Mathf.RoundToInt(speaker.volume*10)+step+11)%11*.1f;
                    if(cursor==5)
                    {
                        music.volume=(Mathf.RoundToInt(music.volume*10)+step+11)%11*.1f;
                        if(music.volume==0)music.Stop();
                        else if(!music.isPlaying)music.Play();
                    }
                    PlayerPrefs.SetInt("janb.teach",lessons?1:0);PlayerPrefs.SetInt("janb.nav",navigation?1:0);
                    PlayerPrefs.SetFloat("janb.turn",sensitivity);PlayerPrefs.SetFloat("janb.font",typeScale);
                    PlayerPrefs.SetFloat("Starlight.volume",speaker.volume);PlayerPrefs.SetFloat("janb.musicOptIn",music.volume);
                    PlayerPrefs.Save();
                    OpenPanel(panel,cursor);break;
                case Panel.Credits:OpenPanel(Panel.Home);break;
                default:Home();break;
            }
        }
    }
}
