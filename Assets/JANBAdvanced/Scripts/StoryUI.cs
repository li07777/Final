using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Controls=JANBComplete.JANBInput;

namespace Starlight
{
    public sealed partial class Journey
    {
        GlyphSheet glyphs;
        Texture2D cover,round;

        Transform[] walls;
        AudioSource speaker;
        AudioClip tone;
        int cursor;
        float width;
        readonly Color ink=new(.085f,.067f,.19f,.95f), gold=new(1,.79f,.33f), aqua=new(.43f,1,.89f);
        void SetupUI()
        {
            glyphs=new GlyphSheet();
            cover=Resources.Load<Texture2D>("Toybox/Storybook");
            walls=FindObjectsByType<BoxCollider>().Where(c=>c.name=="Wall").Select(c=>c.transform).ToArray();
            round=new Texture2D(48,48,TextureFormat.RGBA32,false);
            for(int y=0;y<48;y++) for(int x=0;x<48;x++)
            {
                float alpha=Mathf.Clamp01(24-Vector2.Distance(new Vector2(x,y),Vector2.one*23.5f));
                round.SetPixel(x,y,new Color(1,1,1,alpha));
            }
            round.Apply();
        }
        void CleanupUI(){if(round) Destroy(round);glyphs?.Release();}
        void SetupSound()
        {
            speaker=gameObject.AddComponent<AudioSource>();
            tone=AudioClip.Create("Celesta",10000,1,24000,false);
            float[] samples=new float[10000];
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/24000f, a=2*Mathf.PI*690*t;
                samples[i]=(.42f*Mathf.Sin(a)+.13f*Mathf.Sin(2.01f*a))*Mathf.Exp(-12*t);
            }
            tone.SetData(samples,0);
        }
        void Sound(float pitchValue,float volume=.55f)
        {
            speaker.pitch=pitchValue;
            speaker.PlayOneShot(tone,volume);
        }
        void Spark(Vector3 pos,bool heart=false)
        {
            string id=heart?"Heart":"Star";
            var shape=Resources.Load<GameObject>("Toybox/"+id).GetComponentInChildren<MeshFilter>().sharedMesh;
            var obj=new GameObject("Confetti");
            obj.transform.position=pos;
            var ps=obj.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;
            main.loop=false;
            main.startLifetime=.69f;
            main.startSpeed=2.6f;
            main.gravityModifier=.54f;
            main.startSize=.25f/shape.bounds.size.magnitude;
            var emission=ps.emission;
            emission.enabled=false;
            var emitter=ps.shape;
            emitter.shapeType=ParticleSystemShapeType.Sphere;
            emitter.radius=.11f;
            var renderer=obj.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode=ParticleSystemRenderMode.Mesh;
            renderer.mesh=shape;
            renderer.sharedMaterial=heart?heartMaterial:starMaterial;
            ps.Play();
            ps.Emit(13);
            Destroy(obj,1);
        }
        public Material starMaterial,heartMaterial;
        IEnumerator Bounce(Transform visual)
        {
            Vector3 size=visual.localScale;
            for(float t=0;t<1;t+=Time.deltaTime*6.5f)
            {
                visual.localScale=size*(1-.19f*Mathf.Sin(t*Mathf.PI));
                yield return null;
            }
            visual.localScale=size;
        }
        void RectFill(float x,float y,float w,float h,Color col,bool dot=false)
        {
            GUI.color=col;
            GUI.DrawTexture(new Rect(x,y,w,h),dot?round:Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Plate(float x,float y,float w,float h,Color c)
        {
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,16);
        }
        void Label(float x,float y,float w,string s,int size,Color color,bool middle=false)
        {
            glyphs.Draw(x,y,w,s,size,color,middle);
        }
        string[] Options()
        {
            if(credits || level==5) return new[]{"返回主選單"};
            string volume="音量    "+Mathf.RoundToInt(AudioListener.volume*100)+" %";
            if(paused) return new[]{"繼續遊戲",volume,House?"重新挑戰第一關":"重新挑戰檢查點","返回主選單"};
            if(failed) return new[]{"從檢查點重試    R","返回主選單"};
            return new[]{"開始新冒險",PlayerPrefs.HasKey(SaveKey)?"繼續進度":"尚無存檔","難度    "+Modes[selected],volume,"製作名單","離開遊戲"};
        }
        void Select(int row,int step=1)
        {
            if(credits){credits=false;cursor=0;return;}
            if(level==5){carry=null;Load(0);return;}
            if(failed){if(row==0) Retry();else Load(0);return;}
            if(row==(paused?1:3))
            {
                int value=(Mathf.RoundToInt(AudioListener.volume*10)+step+11)%11;
                AudioListener.volume=value*.1f;
                PlayerPrefs.SetFloat("Starlight.volume",AudioListener.volume);
                PlayerPrefs.Save();
                Sound(1);
                return;
            }
            if(paused)
            {
                if(row==0) Pause(false);
                if(row==2) Retry();
                if(row==3) Load(0);
                return;
            }
            if(row==0) Begin(false);
            if(row==1 && PlayerPrefs.HasKey(SaveKey)) Begin(true);
            if(row==2) selected=(selected+step+3)%3;
            if(row==4){credits=true;cursor=0;}
            if(row==5) Application.Quit();
        }
        void MenuInput()
        {
            var k=Keyboard.current;
            var d=Gamepad.current?.dpad;
            int count=Options().Length;
            if(k?.downArrowKey.wasPressedThisFrame==true || d?.down.wasPressedThisFrame==true) cursor=(cursor+1)%count;
            if(k?.upArrowKey.wasPressedThisFrame==true || d?.up.wasPressedThisFrame==true) cursor=(cursor+count-1)%count;
            if(Controls.Use() || k?.enterKey.wasPressedThisFrame==true) Select(cursor);
            else if((level==0 && (cursor==2 || cursor==3)) || (paused && cursor==1))
            {
                if(k?.leftArrowKey.wasPressedThisFrame==true || d?.left.wasPressedThisFrame==true) Select(cursor,-1);
                if(k?.rightArrowKey.wasPressedThisFrame==true || d?.right.wasPressedThisFrame==true) Select(cursor);
            }
        }
        void Menu()
        {
            bool finale=level==5 || credits;
            if(level==0 || level==5) GUI.DrawTexture(new Rect(0,0,width,720),cover,ScaleMode.ScaleAndCrop);
            RectFill(0,0,width,720,new Color(.05f,.03f,.14f,.28f));
            float x=paused || failed || finale?width/2-216:40;
            string title=paused?"休息一下":failed?"再試一次吧":credits?"製作名單":Titles[level];
            string[] rows=Options();
            float h=finale?380:184+rows.Length*65,y=(720-h)/2;
            Plate(x,y,432,h,ink);
            Label(x,y+24,432,"JUST   A   NORMAL   BABY   !",17,aqua,true);
            Label(x,y+58,432,title,34,gold,true);
            if(finale)
            {
                Label(x,y+133,432,level==5?"寶寶抱著泰迪熊，在家裡睡著了。":"星光冒險   /   期末專案",20,Color.white,true);
                Label(x,y+174,432,level==5?$"徽章 {state.badges}/6    收藏 {state.badges*100/6}%    評分 {state.stars}/12":"3D   Blender     /     Unity 6.6",18,aqua,true);
                Label(x,y+216,432,"JANB Team    /    字型  Noto Sans TC",16,Color.white,true);
            }
            for(int i=0;i<rows.Length;i++)
            {
                var r=new Rect(x+32,y+(finale?280:134)+65*i,368,51);
                bool focus=cursor==i || r.Contains(Event.current.mousePosition);
                Plate(r.x,r.y,r.width,r.height,focus?gold:new Color(.22f,.19f,.36f));
                Label(r.x,r.y+8,r.width,rows[i],21,focus?ink:Color.white,true);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){Select(i);break;}
            }
        }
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
            if(level==2) return z<-7?"基礎大廳":z>7?"綜合挑戰":x<-4?"移動區":x>9?"限時區":"霓虹走廊";
            if(level==3)
            {
                if(Mathf.Abs(z)<4) return "交叉走廊";
                if(z>0) return x<-10?"倉庫":x>10?"組裝室":"儲藏區";
                return x<-10?"隱藏房間":x>10?"控制室":"能源室";
            }
            return z<-12?"吊橋":z>21?"王座大廳":z>12?"皇家長廊":x<-14?"星星塔樓":x>14?"月亮塔樓":"中央庭院";
        }
        void MiniMap()
        {
            float cx=width-116,cy=118,k=170/Mathf.Max(mapSize.x,mapSize.y);
            Plate(cx-98,cy-98,196,211,ink);
            if(level==3) k=1.28f;
            float origin=level==3?35:0;
            if(level==3 || player.transform.position.x<50)
            foreach(var wall in walls)
            {
                Vector3 p=wall.position,size=wall.lossyScale;
                RectFill(cx+(p.x-origin-size.x/2)*k,cy-(p.z+size.z/2)*k,Mathf.Max(2,k*size.x),Mathf.Max(2,k*size.z),new Color(.67f,.61f,.88f));
            }
            var pos=player.transform.position;
            var target=points[Goal()];
            Vector3 dest=House && target.key=="baby" ? BabyPosition(target) : target.transform.position;
            if(level==3)
            {
                if((pos.x>30)!=(dest.x>30) && Mathf.Abs(pos.z)>3)
                    dest=new Vector3(30,0,0);
                dest.x-=origin;
                pos.x-=origin;
                RectFill(cx-3,cy-3,6,6,aqua,true);
            }
            else if(pos.x>50)
            {
                var center=House?new Vector3(99,0,10):level==4 && pos.z< -58?new Vector3(120,0,-75):pos.x>190?new Vector3(220,0,42):new Vector3(level==4?120:100,0,level==1?7:level==2?10:0);
                pos-=center;
                dest-=center;
                k=House?6:level==1?5:level==2?2:1.35f;
            }
            if(rules.guidance==2 || (rules.guidance==1 && (dest-pos).magnitude<24))
                RectFill(cx+dest.x*k-6,cy-dest.z*k-6,12,12,gold,true);
            var dir=player.transform.forward;
            RectFill(cx+pos.x*k-5,cy-pos.z*k-5,10,10,aqua,true);
            RectFill(cx+pos.x*k+dir.x*9-2,cy-pos.z*k-dir.z*9-2,4,4,aqua,true);
            Label(cx-92,cy+86,184,"N   /   "+District(player.transform.position)+"   /   "+Modes[state.mode],13,Color.white,true);
            if(rules.guidance==2)
                Label(cx-94,cy+116,188,"目標  "+Mathf.RoundToInt(Vector3.Distance(dest,pos))+" m",16,gold,true);
        }
        void Hud()
        {
            if(House)
            {
                Plate(18,18,284,99,ink);
                Label(38,31,244,$"01   /   {Titles[1]}    HP {state.hp}/{rules.health}",20,aqua);
                Label(38,71,244,Status(),19,gold);
            }
            else
            {
                Plate(18,18,422,169,ink);
                Label(40,30,376,$"0{level}   /   {Titles[level]}      HP   {state.hp} / {rules.health}",20,aqua);
                RectFill(41,70,370,6,new Color(.28f,.22f,.38f));
                RectFill(41,70,370f*state.hp/rules.health,6,aqua);
                Label(40,83,380,Objective(),21,Color.white);
                Label(40,119,380,Status(),17,gold);
                Label(40,149,380,$"徽章  {state.badges} / 6      {state.elapsed/60:00} 分鐘",14,Color.white);
            }
            MiniMap();
            float mid=width*.5f;
            bool boss=level==4 && arena && !Has("king");
            if(boss)
            {
                Plate(mid-169,200,338,66,ink);
                Label(mid-169,205,338,"MEGA TOY-X   /   "+(Shield?"護盾啟動":phase==1?"星彈":phase==2?"增援":"核心暴走")+"   "+points["king"].hp,18,gold,true);
                RectFill(mid-149,245,298f*points["king"].hp/rules.bossHealth,7,Shield?aqua:gold);
            }
            if(level>=3)
            {
                string BuffTime(string key,float end)=>!Has(key)?"未取得":end<=Time.time?"就緒":Mathf.CeilToInt(end-Time.time)+" s";
                Plate(mid-225,651,450,48,ink);
                Label(mid-225,661,450,"1 / LB   奶瓶x2  "+BuffTime("milk",milkUntil)+"      2 / RB   奶嘴護盾  "+BuffTime("focus",focusUntil),17,aqua,true);
            }
            string msg=prompt!=""?prompt:Time.time<noticeEnd?notice:"WASD 移動   Shift 跑   Space 跳   E 互動   Esc 暫停"+(Equipped?"    左鍵 / RT  發射":"");
            if(boss && Time.time>nextShot-.75f) msg="星彈來了！快躲到掩體後。";
            if(boss && blastRing && blastRing.enabled)
                msg="核心暴走！快離開發光圓環！  "+(blastAt-Time.time).ToString("0.0")+" s";
            if(!House)
            {
                Plate(mid-315,577,630,52,ink);
                Label(mid-315,587,630,msg,19,Color.white,true);
            }
            float offset=focusUntil>Time.time?6:12;
            RectFill(mid-2,358,4,4,Color.white,true);
            for(int i=-1;i<=1;i+=2)
            {
                RectFill(mid-1,358+i*offset,2,5,aqua);
                RectFill(mid-2+i*offset,359,5,2,aqua);
            }
            if(Time.time<hurtUntil) RectFill(0,0,width,720,new Color(1,0,.12f,.18f*(hurtUntil-Time.time)));
        }
        void OnGUI()
        {
            if(glyphs==null) return;
            float scale=Mathf.Min(Screen.height/720f,Screen.width/940f);
            width=Screen.width/scale;
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
            if(level==0 || level==5 || paused || failed) Menu();
            else if(intro)
            {
                Plate(width/2-348,539,696,117,ink);
                Label(0,551,width,"0"+level+"   /   "+Titles[level],23,gold,true);
                Label(0,602,width,Openings[level],18,Color.white,true);
            }
            else if(!transition && !tutorial && !timeUp) Hud();
            if(fade>0) RectFill(0,0,width,720,new Color(.04f,.03f,.12f,fade));
            if(transition && level==2)
            {
                Plate(0,300,width,120,ink);
                Label(0,320,width,story,22,gold,true);
                Label(0,367,width,"03   /   "+Titles[3],18,aqua,true);
            }
            else if(transition && (!House || Time.time-feedAt>1.1f)) Label(0,340,width,story,24,gold,true);
            GUI.matrix=old;
        }
    }
}
