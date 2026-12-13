using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Item = JANBComplete.JANBInteractable.Item;

namespace JANBComplete
{
    // All meshes are Blender model prefabs. Keep collision and interaction on the scene anchors.
    public sealed class ToyStage : MonoBehaviour
    {
        readonly Dictionary<string, Material> palette = new();
        Shader shader;
        JANBGame game;
        Transform child, hand, held, avatar;
        readonly Transform[] feet = new Transform[2];
        readonly List<Transform> floating = new();
        readonly List<Vector3> rest = new();
        float recoil;
        AudioClip bell;
        AudioSource audioSource;
        public static Animator Animate(Transform root,string id)
        {
            var animator=root.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController=Resources.Load<RuntimeAnimatorController>("Toybox/"+id);
            animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            return animator;
        }

        void SetupChime()
        {
            audioSource=gameObject.AddComponent<AudioSource>();
            const int rate=24000;
            float[] samples=new float[rate/3];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                float phase=2*Mathf.PI*660*t;
                samples[i]=(.24f*Mathf.Sin(phase)+.07f*Mathf.Sin(phase*2.01f))*Mathf.Exp(-15*t);
            }
            bell=AudioClip.Create("Toy piano",samples.Length,1,rate,false);
            bell.SetData(samples,0);
        }

        public bool Walking { get; private set; }

        Material Paint(string hex)
        {
            if (palette.TryGetValue(hex, out var mat)) return mat;
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            mat = new Material(shader) { color = color, name = "Candy " + hex };
            if (hex == "47FFF8" || hex == "FF51C7" || hex == "FFBF32")
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color.linear * (hex == "FFBF32" ? .42f : 2.1f));
            }
            mat.SetFloat("_Smoothness", .36f);
            palette.Add(hex, mat);
            return mat;
        }

        void OnDestroy()
        {
            Destroy(bell);
            foreach (var mat in palette.Values) Destroy(mat);
        }

        public Transform Model(string id, Transform parent, Vector3 position, float size = 1, float yaw = 0)
        {
            var root = Instantiate(Resources.Load<GameObject>("Toybox/" + id), parent, false).transform;
            root.localPosition = position;
            // Normalize the Blender forward axis and file units using a one-metre locator.
            var axis = root.Find("FaceDirection");
            if (axis)
            {
                root.localRotation = Quaternion.FromToRotation(axis.localPosition.normalized, Vector3.back);
                size /= axis.localPosition.magnitude;
            }
            root.localRotation = Quaternion.Euler(0, yaw, 0) * root.localRotation;
            root.localScale = Vector3.one * size;
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                var mats = renderer.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    string key = mats[i] ? mats[i].name : "";
                    int start = key.IndexOf("Toy", System.StringComparison.Ordinal);
                    mats[i] = Paint(start >= 0 && key.Length >= start + 9 ? key.Substring(start+3,6) : "FFF0D6");
                }
                renderer.sharedMaterials = mats;
            }
            return root;
        }

        Transform Doll(Transform parent, bool sitter, Vector3 position)
        {
            var rig = new GameObject(sitter ? "保母" : "兔耳寶寶").transform;
            rig.SetParent(parent, false);
            rig.localPosition = position;
            Model(sitter ? "Sitter" : "Baby", rig, Vector3.zero);
            for (int i = 0; i < 2; i++)
            {
                float sign = i * 2 - 1;
                var arm = Model("Arm", rig, new Vector3(sign*.29f,.035f,0), sitter ? 1.55f : 1);
                arm.localRotation *= Quaternion.Euler(23,0,sign*14);
                var foot = Model("Boot", rig, new Vector3(sign*.12f,sitter ? -.27f : -.14f,0));
                if (sitter) foot.localScale = new Vector3(1,2,1);
                if (parent != game.playerCamera.transform.parent) feet[i] = foot;
            }
            Animate(rig,"Nursery");
            return rig;
        }

        public void Build(JANBGame owner)
        {
            game = owner;
            SetupChime();
            var floor = GameObject.Find("Solid Floor").GetComponent<Renderer>();
            shader = floor.sharedMaterial.shader;
            bool neon = game.level == 2 || game.level == 3;
            string accent = game.level == 2 ? "47FFF8" : "FF51C7";
            floor.sharedMaterial = Paint(neon ? "191936" : "EFBF95");
            foreach (string wall in new[]{"Left Wall","Right Wall","Back Wall"})
                GameObject.Find(wall).GetComponent<Renderer>().sharedMaterial =
                    Paint(neon ? "292452" : game.level == 1 ? "FFCCCA" : "C8ADF7");
            Panel("Front", new Vector3(0,2.7f,-6.5f), new Vector3(13,5.4f,.3f), neon ? "292452":"FFCCCA",true);
            Panel("Ceiling",new Vector3(0,5.5f,0),new Vector3(13,.2f,13),neon?"171537":"FFF1DA");
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = neon ? new Color(.43f,.4f,.68f) : new Color(.84f,.73f,.69f);
            foreach (string wall in new[]{"Front","Left Wall","Right Wall","Back Wall","Ceiling"})
                GameObject.Find(wall).GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var sun = FindAnyObjectByType<Light>();
            if (sun) { sun.intensity = neon ? .68f : 1.12f; sun.shadows = LightShadows.Soft; }
            foreach (var label in FindObjectsByType<TextMesh>()) label.gameObject.SetActive(false);
            GameObject.Find("girl room")?.SetActive(false);
            GameObject.Find("Soft Rug")?.SetActive(false);
            GameObject.Find("Arcade Console")?.SetActive(false);
            var rail = GameObject.Find("Crib Back Rail");
            if (rail) rail.SetActive(false);

            for (int i=-6; i<=6; i++)
            {
                float w = neon ? .021f : .014f;
                Panel("Floor seam", new Vector3(i,-.007f,0), new Vector3(w,.01f,12.7f),neon?"6858C0":"CD9979");
                if (neon) Panel("Grid",new Vector3(0,-.007f,i),new Vector3(12.7f,.01f,w),"6858C0");
                if (i%2==0 || !neon)
                    Model("Star",transform,new Vector3(i,3.97f+Mathf.Cos(i*2)*.46f,6.12f),i%2==0? .9f:.43f);
            }
            foreach (int s in new[]{-1,1})
            {
                var light = new GameObject("Softbox").AddComponent<Light>();
                light.transform.position = new Vector3(3.4f*s,3.4f,.5f);
                light.type = LightType.Point;
                light.color = neon ? (s<0 ? Color.cyan : Color.magenta) : new Color(1,.75f,.55f);
                light.range = 9;
                light.intensity = neon ? 5 : 3;
                for (int i=-5;i<=5;i++)
                {
                    Panel("Wall trim",new Vector3(s*6.29f,neon?2.68f:.67f,i),
                        new Vector3(.09f,neon?4.92f:1.34f,neon?.052f:.94f),neon?(i%2==0?accent:"6954AB"):"FFE5CD");
                    if (!neon && i%2==0)
                        Model("Heart",transform,new Vector3(s*6.15f,2.75f,i),1,90*s);
                }
                if (neon)
                {
                    for (int i=0;i<3;i++)
                    {
                        var cabinet = Model("Cabinet", transform,new Vector3(s*5.62f,1.03f,i*1.65f-2.7f),1,s*90);
                        cabinet.gameObject.AddComponent<BoxCollider>().size=new Vector3(1.2f,2.1f,1);
                    }
                    for (int i=0;i<3;i++)
                        Panel("LED",new Vector3(s*(1.5f+i*1.9f),5.33f,0),new Vector3(.07f,.05f,12.5f),accent);
                    Panel("Ribbon",new Vector3(0,2.9f+s*.12f,6.25f),new Vector3(12.6f,.055f,.06f),accent);
                }
            }
            if (!neon)
            {
                Model("Rainbow",transform,new Vector3(0,2.71f,5.95f),1.22f);
                Model("Rug",transform,new Vector3(0,.033f,0));
            }
            Replace("Baby Crib Base","Crib");
            Replace("Side Table","Chest");
            Replace("Diaper Table","Chest",1,.95f);
            Replace("Closet","Wardrobe");
            Replace("Obstacle L","Block");
            Replace("Obstacle R","Block");
            Replace("Toy Castle Left","Tower");
            Replace("Toy Castle Right","Tower");
            if (game.level == 4)
            {
                AddItem(Item.MilkBuff,-3);
                AddItem(Item.PacifierBuff,3);
                foreach (int s in new[]{-1,1})
                    Model("Tower",transform,new Vector3(2.45f*s,.88f,5.35f),.7f);
            }
            foreach (var item in FindObjectsByType<JANBInteractable>())
            {
                Hide(item.transform);
                var body=item.GetComponent<Collider>();
                body.isTrigger=true;
                if (item.type == Item.Baby)
                {
                    child=Doll(item.transform,false,new Vector3(0,.23f,0));
                    continue;
                }
                string[] ids={"Milk","Nappy","","Heart","Popper","Milk","Soother"};
                if ((int)item.type>=ids.Length) continue;
                var anchor=item.transform;
                if (body is SphereCollider sphere) sphere.radius=.39f;
                if (body is BoxCollider box) box.size=new Vector3(.74f,.62f,.69f);
                anchor.localScale=Vector3.one;
                var prop=Model(ids[(int)item.type],anchor,Vector3.zero,(int)item.type>=(int)Item.MilkBuff?1.45f:1);
                if (item.type!=Item.Diaper)
                {
                    floating.Add(prop);
                    rest.Add(prop.localPosition);
                }
            }
            foreach (var target in FindObjectsByType<JANBCombat>())
            {
                Hide(target.transform);
                target.visual=null;
                var skin=Model(target.isBoss?"King":target.isEnemy?"Bot":"Dial",target.transform,
                    target.isBoss?Vector3.up*.22f:Vector3.zero);
                target.skin=skin;
                if (target.isBoss)
                {
                    game.Boss=target;
                    target.animator=Animate(skin,"Royal");
                }
            }
            var cam=game.playerCamera.transform;
            avatar=Doll(cam.parent,game.level==1,new Vector3(0,game.level==1?.89f:.44f,0));
            avatar.localRotation=Quaternion.Euler(0,180,0);
            hand=Model("Arm",cam,Vector3.zero,.76f);
            hand.localRotation=Quaternion.Euler(-65,0,0);
            var wrist=new GameObject("Gesture").transform;
            wrist.SetParent(cam,false);
            hand.SetParent(wrist,false);
            Animate(wrist,"Nursery");
            held=Model("Popper",cam,Vector3.zero,.39f,180);
            held.gameObject.SetActive(false);
            game.playerCamera.nearClipPlane=.045f;
        }

        void AddItem(Item type, float x)
        {
            var go=new GameObject(type.ToString());
            go.transform.position=new Vector3(x,.72f,-2);
            go.AddComponent<SphereCollider>();
            go.AddComponent<JANBInteractable>().type=type;
        }

        static void Hide(Transform root)
        {
            foreach(var mesh in root.GetComponentsInChildren<Renderer>()) mesh.enabled=false;
            foreach(var col in root.GetComponentsInChildren<Collider>())
                if(col.transform!=root) col.enabled=false;
        }

        void Replace(string anchor,string id,float width=1,float height=1)
        {
            var original=GameObject.Find(anchor);
            if(!original) return;
            Hide(original.transform);
            var model=Model(id,transform,original.transform.position);
            model.localScale=Vector3.Scale(model.localScale,new Vector3(width,height,1));
        }

        void Panel(string id,Vector3 p,Vector3 size,string color,bool solid=false)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=id;
            obj.transform.SetParent(transform);
            obj.transform.position=p;
            obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=Paint(color);
            obj.GetComponent<Collider>().enabled=solid;
        }

        public static void ReturnToIdle(Animator actor)
        {
            var state=actor.GetCurrentAnimatorStateInfo(0);
            if (!state.loop && state.normalizedTime>=1 && !state.IsName("Die"))
                actor.Play("Idle",0,0);
        }

        public void Gesture(string id, Transform parent)
        {
            recoil=1;
            var actor=parent==child?child:hand.parent;
            actor.GetComponent<Animator>().Play(id=="Milk"?"Drink":id=="Nappy"?"Change":"Pacifier",0,0);
            var prop=Model(id,parent,parent==child?new Vector3(0,id=="Nappy"?-.13f:.26f,-.38f):new Vector3(-.13f,-.1f,.45f),.55f);
            Destroy(prop.gameObject,1);
            Burst(parent.position+parent.forward*.65f,id=="Milk"?"Heart":"Star",9);
        }

        public void Care(string id) => Gesture(id,child);
        public void Pop()
        {
            recoil=1;
            hand.parent.GetComponent<Animator>().Play("Attack",0,0);
        }
        public void Burst(Vector3 p,string id="Star",int count=7)
        {
            audioSource.pitch=count>20?1.45f:id=="Heart"?1.17f:.94f;
            audioSource.PlayOneShot(bell);
            var mesh=Resources.Load<GameObject>("Toybox/"+id).GetComponentInChildren<MeshFilter>().sharedMesh;
            var go=new GameObject("Sparkles");
            go.transform.position=p;
            var particles=go.AddComponent<ParticleSystem>();
            particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=particles.main;
            main.loop=false;
            main.startLifetime=new ParticleSystem.MinMaxCurve(.4f,.86f);
            main.startSpeed=new ParticleSystem.MinMaxCurve(1,count>20?5:2.6f);
            main.startSize=.15f/Mathf.Max(.001f,mesh.bounds.size.magnitude);
            main.gravityModifier=.48f;
            var emission=particles.emission;
            emission.enabled=false;
            var shape=particles.shape;
            shape.shapeType=ParticleSystemShapeType.Sphere;
            shape.radius=.12f;
            var render=go.GetComponent<ParticleSystemRenderer>();
            render.renderMode=ParticleSystemRenderMode.Mesh;
            render.mesh=mesh;
            render.sharedMaterial=Paint(id=="Heart"?"FF51C7":"FFBF32");
            var spin=particles.rotationOverLifetime;
            spin.enabled=true;
            spin.z=6;
            particles.Play();
            particles.Emit(count);
            Destroy(go,1.1f);
        }

        public IEnumerator FirstSteps(Vector3 goal)
        {
            Walking=true;
            child.GetComponent<Animator>().Play("Walk",0,0);
            avatar.SetParent(transform,true);
            avatar.position=goal+new Vector3(.89f,.51f,0);
            avatar.rotation=Quaternion.Euler(0,60,0);
            Vector3 start=child.position;
            goal.y=.46f;
            var cam=game.playerCamera.transform;
            cam.position=new Vector3(-.9f,1.41f,-2.82f);
            for(float t=0;t<1;t+=Time.deltaTime/3.6f)
            {
                var step=Vector3.Lerp(start,goal,t);
                // Step off the mattress before crossing the rug.
                step.y=Mathf.Lerp(start.y,goal.y,Mathf.SmoothStep(0,1,(t-.16f)*6));
                child.position=step+Vector3.up*(.06f*Mathf.Abs(Mathf.Sin(t*24)));
                child.rotation=Quaternion.Euler(0,22*t,0);
                for(int i=0;i<2;i++) feet[i].localRotation=Quaternion.Euler(Mathf.Sin(t*24+i*Mathf.PI)*37,0,0);
                cam.LookAt(child.position+Vector3.up*.2f);
                yield return null;
            }
            child.GetComponent<Animator>().Play("Idle");
            Burst(goal,"Heart",18);
        }

        void LateUpdate()
        {
            if (!game) return;
            ReturnToIdle(hand.parent.GetComponent<Animator>());
            if(child && !Walking) ReturnToIdle(child.GetComponent<Animator>());
            for(int i=0;i<floating.Count;i++)
            {
                float phase=Time.time*2+i;
                floating[i].localPosition=rest[i]+Vector3.up*(.036f+.033f*Mathf.Sin(phase));
                floating[i].localRotation=Quaternion.Euler(0,Mathf.Sin(phase)*16,0);
            }
            if (child && !Walking) child.localRotation=Quaternion.Euler(0,Mathf.Sin(Time.time*2)*9,Mathf.Sin(Time.time*3)*3);
            avatar.gameObject.SetActive(game.Intro || Walking);
            hand.gameObject.SetActive(!game.Intro && !Walking && !game.Done);
            held.gameObject.SetActive(game.HasSlingshot && !game.Done);
            float sway=Mathf.Sin(Time.time*9)*JANBInput.Move().magnitude*.014f;
            recoil=Mathf.MoveTowards(recoil,0,Time.deltaTime*4);
            hand.localPosition=new Vector3(.238f,-.30f+sway+recoil*.08f,.23f);
            held.localPosition=new Vector3(.237f,-.216f+sway+recoil*.047f,.47f-recoil*.065f);
        }
    }
}
