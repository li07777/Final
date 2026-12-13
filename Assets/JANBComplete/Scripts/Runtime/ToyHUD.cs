using UnityEngine;
using UnityEngine.UI;

namespace JANBComplete
{
    public sealed class ToyHUD : MonoBehaviour
    {
        static readonly string[] Titles={"","寶寶的第一步","霓虹練習場","電玩大作戰","泰迪的星光城堡"};
        static readonly string[] Brief={"","餵奶、換尿布，陪寶寶學走路","拿起彈弓，命中五個標靶","收集奶瓶和奶嘴，體驗兩種能力","使用增益，躲開泰迪國王的星雨"};
        static readonly string[] Colors={"","FF93A6","53F0E3","DBA4FF","FFD36B"};
        JANBGame game;
        GameObject poster, banner, reticle, task, action, skills;
        Text title, subtitle, hint, objective, count, toast, buffs, hp, chapter;
        RectTransform fill;
        Font font;
        Sprite pill;
        Texture2D tex;
        Color accent;
        static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            return c;
        }

        // Anchoring at the screen edges keeps the centre clear on narrow displays.
        GameObject Box(Transform parent,string name,Vector2 anchor,float x,float y,float w,float h,string color)
        {
            var obj=new GameObject(name,typeof(RectTransform));
            var rect=(RectTransform)obj.transform;
            rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=anchor;
            rect.anchoredPosition=new Vector2(x,y);
            rect.sizeDelta=new Vector2(w,h);
            if(color!=null)
            {
                var panel=obj.AddComponent<Image>();
                panel.sprite=pill;
                panel.type=Image.Type.Sliced;
                panel.pixelsPerUnitMultiplier=1.3f;
                panel.color=Tint(color);
                panel.raycastTarget=false;
            }
            return obj;
        }

        Text Label(GameObject parent,float x,float y,float width,int size,string color="FFF8EC")
        {
            var obj=Box(parent.transform,"Caption",Vector2.one*.5f,x,y,width,size*1.65f,null);
            var text=obj.AddComponent<Text>();
            text.font=font;
            text.fontSize=size;
            text.color=Tint(color);
            text.alignment=TextAnchor.MiddleCenter;
            text.raycastTarget=false;
            text.horizontalOverflow=HorizontalWrapMode.Overflow;
            text.verticalOverflow=VerticalWrapMode.Overflow;
            return text;
        }

        public void Build(JANBGame owner)
        {
            game=owner;
            font=Resources.Load<Font>("Toybox/Story");
            var canvas=new GameObject("星光冒險",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);
            scaler.matchWidthOrHeight=.8f;
            tex=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int y=0;y<64;y++) for(int x=0;x<64;x++)
            {
                float a=Mathf.Clamp01(32-Vector2.Distance(new Vector2(x,y),Vector2.one*31.5f));
                tex.SetPixel(x,y,new Color(1,1,1,a));
            }
            tex.Apply();
            pill=Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,Vector4.one*31);
            var root=canvas.transform;
            var center=Vector2.one*.5f;
            string key=Colors[game.level];
            accent=Tint(key);
            const string ink="221D41F5";
            task=Box(root,"Mission",Vector2.up,226,-80,404,116,ink);
            Label(task,-70,31,228,20,key).text="0"+game.level+"   /   "+Titles[game.level];
            objective=Label(task,0,-4,392,21);
            count=Label(task,136,31,102,18);
            var track=Box(task.transform,"Track",center,0,-36,354,9,"514A72");
            fill=(RectTransform)Box(track.transform,"Progress",new Vector2(0,.5f),0,0,354,9,key).transform;
            fill.pivot=new Vector2(0,.5f);
            skills=Box(root,"Pocket",Vector2.one,-205,-67,360,88,ink);
            buffs=Label(skills,0,14,350,16,key);
            hp=Label(skills,0,-15,350,17);
            action=Box(root,"Action",new Vector2(.5f,0),0,52,564,55,ink);
            toast=Label(action,0,0,554,18);
            reticle=Box(root,"Focus",center,0,0,7,7,"FFFFFF");
            for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI*.5f;
                Box(reticle.transform,"Tick",center,14*Mathf.Cos(a),14*Mathf.Sin(a),i%2==0?8:3,i%2==0?3:8,key);
            }
            poster=Box(root,"Storybook",center,0,0,0,0,null);
            var photo=poster.AddComponent<RawImage>();
            photo.texture=Resources.Load<Texture2D>("Toybox/Storybook");
            photo.raycastTarget=false;
            var fit=poster.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio=(float)photo.texture.width/photo.texture.height;
            banner=Box(root,"Chapter",new Vector2(.5f,0),0,122,652,196,ink);
            chapter=Label(banner,0,66,600,16,key);
            title=Label(banner,0,23,620,36);
            subtitle=Label(banner,0,-20,620,19);
            var button=Box(banner.transform,"Continue",center,0,-62,390,42,key);
            hint=Label(button,0,0,380,18,"221D41");
            chapter.text="JUST A NORMAL BABY     /     0"+game.level+"    OF    04";
            title.text=Titles[game.level];
            subtitle.text=Brief[game.level];
            hint.text="E   /   A       開始冒險";
        }

        void LateUpdate()
        {
            bool play=game.Playing;
            task.SetActive(play);
            reticle.SetActive(play);
            action.SetActive(play);
            skills.SetActive(play && game.level>=3);
            bool cover=(game.Intro && game.level==1) || (game.Done && game.level==4 && game.PlayerHP>0);
            poster.SetActive(cover);
            if(cover) ((RectTransform)banner.transform).localScale=Vector3.one*.84f;
            else ((RectTransform)banner.transform).localScale=Vector3.one;
            banner.SetActive(game.Intro || game.Done);
            if(game.Done)
            {
                bool lost=game.PlayerHP<=0;
                title.text=lost?"再試一次吧":game.level==4?"星光冒險大成功！":"完成挑戰！";
                subtitle.text=Titles[game.level]+"     /     "+(lost?"記得躲開地上的光圈":"已完成");
                hint.text="N   /   START      "+(lost?"重新挑戰":game.level==4?"回到第一關":"下一關");
            }
            if(!play) return;
            int progress=game.level==4 && game.Boss?Mathf.Max(0,game.Boss.Health):game.Progress;
            count.text=progress+" / "+game.Goal;
            fill.sizeDelta=new Vector2(354f*progress/game.Goal,9);
            objective.text=game.Objective;
            buffs.text="1  LB   "+game.Milk+"      2  RB   "+game.Focus;
            hp.text=game.level==4?"生命   "+game.PlayerHP+"     /     100":"力量加倍     +     專注瞄準";
            reticle.transform.localScale=Vector3.one*(game.Accurate?.68f:1);
            reticle.GetComponent<Image>().color=game.Accurate?accent:Color.white;
            toast.text=game.Boss && game.Boss.Windup>0 ? "星雨來了！快離開光圈" : game.Prompt!=""?game.Prompt:game.Notice!=""?game.Notice:
                "WASD  移動     E / A  互動     "+(game.level>1?"左鍵 / RT  發射     ":"")+"R / Y  重試";
        }

        void OnDestroy() { Destroy(pill); Destroy(tex); }
    }
}
