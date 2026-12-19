using Controls=JANBComplete.JANBInput;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Starlight
{
    public sealed partial class Journey
    {
        [Header("HOUSE")]
        [SerializeField, Range(1,3599)] int challengeSeconds=60;
        float remaining;
        int lastSecond;
        bool tutorial, timeUp;
        RectTransform lesson, expired, clock, hint, startButton, retryButton, menuButton;
        TextMeshProUGUI digits, hintText;
        Image meter;
        static TMP_FontAsset houseFont;
        static readonly Color Plum=new Color32(67,43,92,255), Cream=new Color32(255,249,235,255),
            Rose=new Color32(186,51,99,255), Lilac=new Color32(227,214,255,255);
        static string Stamp(int seconds)=>$"{seconds/60:00}:{seconds%60:00}";

        RectTransform Box(Transform parent,string id,float x,float y,float w,float h,Color color,bool curved=true)
        {
            var rect=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.sizeDelta=new Vector2(w,h);
            rect.anchoredPosition=new Vector2(x,y);
            var image=rect.gameObject.AddComponent<Image>();
            image.color=color;
            image.raycastTarget=false;
            if(curved){ image.sprite=card; image.type=Image.Type.Sliced; }
            return rect;
        }
        Sprite card;
        TextMeshProUGUI Caption(RectTransform parent,string text,float y,float size,Color color)
        {
            var t=new GameObject("Caption",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            t.transform.SetParent(parent,false);
            t.font=houseFont;
            t.fontSize=size;
            t.color=color;
            t.alignment=TextAlignmentOptions.Center;
            t.raycastTarget=false;
            t.rectTransform.sizeDelta=new Vector2(parent.sizeDelta.x-12,size*1.6f);
            t.rectTransform.anchoredPosition=new Vector2(0,y);
            t.text=text;
            return t;
        }
        void BuildChallenge()
        {
            if(!houseFont)
                houseFont=TMP_FontAsset.CreateFontAsset(Resources.Load<Font>("HouseTC"));
            card=Sprite.Create(round,new Rect(0,0,48,48),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(23,23,23,23));
            var canvas=new GameObject("House challenge",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1120,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            RectTransform Panel(string title,float height)
            {
                var shade=Box(canvas.transform,title,0,0,6000,6000,new Color(.13f,.07f,.23f,.67f),false);
                var p=Box(shade,"Card",0,0,810,height,Cream);
                Caption(p,title,height/2-55,39,Rose);
                return p;
            }
            var page=Panel("餵奶小幫手",564);
            lesson=(RectTransform)page.parent;
            Caption(page,Stamp(state.houseSeconds>0?Mathf.CeilToInt(state.houseSeconds):challengeSeconds)+
                (Has("bottle")?"   /   返回二樓嬰兒房餵奶":"   /   一樓廚房拿奶瓶，再到二樓嬰兒房餵奶"),161,25,Plum);
            string[] keys={"WASD","Mouse","Shift","Space","E","Esc"};
            string[] actions={"移動","轉動視角","奔跑","跳躍","互動","暫停"};
            for(int i=0;i<6;i++)
            {
                float x=i%2==0?-180:180, y=78-82*(i/2);
                Caption(Box(page,keys[i],x-84,y,144,62,Lilac),keys[i],0,26,Plum);
                Caption(Box(page,actions[i],x+80,y,170,62,Cream),actions[i],0,26,Plum);
            }
            startButton=Box(page,"Start",0,-198,350,78,Rose);
            Caption(startButton,"START   /   開始",0,28,Cream);
            var end=Panel("TIME UP",354);
            expired=(RectTransform)end.parent;
            Caption(end,"時間到了！再試一次吧",30,29,Plum);
            retryButton=Box(end,"Retry",-175,-79,310,82,Rose);
            menuButton=Box(end,"Main menu",175,-79,310,82,Lilac);
            Caption(retryButton,"RETRY   重試",0,26,Cream);
            Caption(menuButton,"MAIN MENU   主選單",0,24,Plum);
            clock=Box(canvas.transform,"Clock",0,-63,280,100,Cream);
            clock.anchorMin=clock.anchorMax=new Vector2(.5f,1);
            digits=Caption(clock,"",14,38,Plum);
            var track=Box(clock,"Track",0,-25,232,14,Lilac,false);
            meter=Box(track,"Remaining",0,0,232,14,Rose,false).GetComponent<Image>();
            meter.type=Image.Type.Filled;
            meter.fillMethod=Image.FillMethod.Horizontal;
            meter.sprite=Sprite.Create(round,new Rect(20,20,8,8),Vector2.one*.5f);
            hint=Box(canvas.transform,"Next step",0,110,620,72,Cream);
            hint.anchorMin=hint.anchorMax=new Vector2(.5f,0);
            hintText=Caption(hint,"",0,27,Plum);
            remaining=state.houseSeconds>0 ? Mathf.Min(challengeSeconds,state.houseSeconds) : challengeSeconds;
            lastSecond=Mathf.CeilToInt(remaining)+1;
            tutorial=true;
            expired.gameObject.SetActive(false);
            lesson.gameObject.SetActive(false);
            DrawClock();
        }
        void StartClock()
        {
            tutorial=false;
            lesson.gameObject.SetActive(false);
            Lock(true);
            DrawClock();
        }
        bool pointerHeld;
        bool Clicked(RectTransform button,bool pressed)
        {
            var mouse=Mouse.current;
            bool hover=mouse!=null && RectTransformUtility.RectangleContainsScreenPoint(button,mouse.position.ReadValue());
            button.localScale=Vector3.one*(hover?1.06f:button==startButton?1+.018f*Mathf.Sin(Time.unscaledTime*4):1);
            return hover && pressed;
        }
        void ChallengeInput()
        {
            var keys=Keyboard.current;
            var mouse=Mouse.current;
            bool down=mouse!=null && mouse.leftButton.isPressed;
            bool pressed=!pointerHeld && (down || mouse?.leftButton.wasPressedThisFrame==true);
            pointerHeld=down;
            if(tutorial)
            {
                Lock(false);
                lesson.gameObject.SetActive(true);
                if(Clicked(startButton,pressed) || keys?.enterKey.wasPressedThisFrame==true || Controls.Use()) StartClock();
                return;
            }
            if(Clicked(retryButton,pressed) || Controls.Restart() || Controls.Use()) Retry();
            else if(Clicked(menuButton,pressed) || Controls.Escape()) { carry=null; Load(0); }
        }
        void TickClock(float delta)
        {
            if(!Active || Has("fed")) return;
            remaining=Mathf.Max(0,remaining-delta);
            int seconds=Mathf.CeilToInt(remaining);
            if(seconds!=lastSecond && seconds<=15 && seconds>0 && (seconds%5==0 || seconds<=3))
                Sound(1.38f,.38f);
            lastSecond=seconds;
            if(remaining==0)
            {
                pointerHeld=Mouse.current?.leftButton.isPressed==true;
                timeUp=true;
                Lock(false);
                expired.gameObject.SetActive(true);
                Sound(.65f);
            }
            DrawClock();
        }
        void DrawClock()
        {
            bool show=Active && !Has("fed");
            clock.gameObject.SetActive(show);
            hint.gameObject.SetActive(show);
            digits.text=Stamp(Mathf.CeilToInt(remaining));
            meter.fillAmount=remaining/challengeSeconds;
            meter.color=remaining<=15?Color.Lerp(new Color32(189,17,46,255),new Color32(255,74,81,255),
                .5f+.5f*Mathf.Sin(remaining*6.28f)):new Color32(242,119,168,255);
            digits.color=remaining<=15?new Color32(191,19,47,255):Plum;
            if(!show) return;
            hintText.text=prompt!=""?prompt:!Has("bottle")?"到一樓廚房的餐桌拿奶瓶":
                player.transform.position.y<3.22f?"返回寶寶身邊   /   沿樓梯上二樓":"返回寶寶身邊   /   左側嬰兒房";
        }
    }
}
