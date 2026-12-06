#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using JANBComplete;

public static class JANBSceneBuilder {
 const string ROOT="Assets/JANBComplete";
 static Material floorMat,wallMat,pinkMat,blueMat,whiteMat,yellowMat,brownMat,robotMat,redMat,purpleMat,greenMat,glowMat;
 static JANBGame game;static JANBPlayer player; static Camera cam;
 [MenuItem("Tools/Just a Normal Baby/Complete 4 Levels/Create ALL 4 Scenes + Prefabs")]
 public static void BuildAll(){
  Directory.CreateDirectory(ROOT+"/Scenes");Directory.CreateDirectory(ROOT+"/Materials");Directory.CreateDirectory(ROOT+"/Prefabs"); AssetDatabase.Refresh();
  floorMat=MakeMat("Cream",new Color(.96f,.86f,.7f));wallMat=MakeMat("Walls",new Color(.96f,.62f,.72f));pinkMat=MakeMat("Pink",new Color(.96f,.36f,.64f));
  blueMat=MakeMat("BlueNeon",new Color(.27f,.34f,.92f));purpleMat=MakeMat("Purple",new Color(.5f,.22f,.7f));whiteMat=MakeMat("White",new Color(.97f,.95f,.96f));
  yellowMat=MakeMat("Yellow",new Color(1f,.85f,.3f));brownMat=MakeMat("Brown",new Color(.52f,.35f,.22f));robotMat=MakeMat("Robot",new Color(.35f,.83f,.91f));
  redMat=MakeMat("Red",new Color(.99f,.23f,.31f));greenMat=MakeMat("Green",new Color(.46f,.87f,.48f));glowMat=MakeMat("Glow",new Color(1f,.95f,.52f));
  CreateProjectilePrefab();
  for(int n=1;n<=4;n++)BuildScene(n);
  var old=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
  for(int i=1;i<=4;i++){string p=ROOT+"/Scenes/JANB_Level"+i+".unity";bool found=false;foreach(var s in old)if(s.path==p){found=true;break;}if(!found)old.Add(new EditorBuildSettingsScene(p,true));}
  EditorBuildSettings.scenes=old.ToArray();
  EditorSceneManager.OpenScene(ROOT+"/Scenes/JANB_Level1.unity");
  AssetDatabase.SaveAssets();AssetDatabase.Refresh();
  EditorUtility.DisplayDialog("Just a Normal Baby","4 playable scenes created! Level 1 is open. Press Play.\nOld BabyLevel1 folder was NOT modified.","OK");
 }
 static Material MakeMat(string name,Color c){string p=ROOT+"/Materials/JANB_"+name+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(p);if(existing)return existing;
  Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");if(!s)s=Shader.Find("Sprites/Default");var m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;}
 static GameObject Prim(string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat,Transform parent=null){var go=GameObject.CreatePrimitive(type);go.name=name;if(parent)go.transform.SetParent(parent);go.transform.position=pos;go.transform.localScale=scale;if(mat)go.GetComponent<Renderer>().sharedMaterial=mat;return go;}
 static GameObject Cube(string name,Vector3 pos,Vector3 scale,Material mat,Transform parent=null){return Prim(name,PrimitiveType.Cube,pos,scale,mat,parent);}
 static GameObject Sphere(string name,Vector3 pos,Vector3 scale,Material mat,Transform parent=null){return Prim(name,PrimitiveType.Sphere,pos,scale,mat,parent);}
 static void Label(string name,Vector3 pos,string text,Color color){var go=new GameObject(name);go.transform.position=pos;var t=go.AddComponent<TextMesh>();t.text=text;t.fontSize=64;t.characterSize=.045f;t.color=color;go.transform.rotation=Quaternion.Euler(0,180,0);}
 static GameObject Interact(GameObject go,JANBInteractable.Item kind){var it=go.AddComponent<JANBInteractable>();it.type=kind;return go;}
 static void Lighting(bool neon){var light=new GameObject("Directional Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;light.color=neon?new Color(.76f,.82f,1f):new Color(1f,.93f,.83f);light.transform.rotation=Quaternion.Euler(45,-35,0);
  RenderSettings.ambientLight=neon?new Color(.5f,.43f,.7f):new Color(.79f,.69f,.7f);}
 static void Room(int n){bool neon=n==2||n==3;Material wall=neon?purpleMat:wallMat;Material floor=neon?blueMat:floorMat;
  Cube("Solid Floor",new Vector3(0,-.22f,0),new Vector3(13,.42f,13),floor);
  Cube("Back Wall",new Vector3(0,2.7f,6.5f),new Vector3(13,5.4f,.3f),wall);
  Cube("Left Wall",new Vector3(-6.5f,2.7f,0),new Vector3(.3f,5.4f,13),wall);
  Cube("Right Wall",new Vector3(6.5f,2.7f,0),new Vector3(.3f,5.4f,13),wall);
  if(neon){Cube("Neon Strip L",new Vector3(-6.22f,2.2f,0),new Vector3(.1f,.13f,12f),pinkMat);Cube("Neon Strip R",new Vector3(6.22f,2.2f,0),new Vector3(.1f,.13f,12f),pinkMat);}
  else{Cube("Soft Rug",new Vector3(0,.02f,0),new Vector3(5,.05f,4.3f),whiteMat);}
 }
 static void SetupPlayer(Vector3 pos){var root=new GameObject("PLAYER - Replace visual models only");root.transform.position=pos;
  var cc=root.AddComponent<CharacterController>();cc.height=1.7f;cc.radius=.33f;cc.center=new Vector3(0,.85f,0);
  player=root.AddComponent<JANBPlayer>();var cameraObj=new GameObject("Main Camera");cameraObj.tag="MainCamera";cameraObj.transform.SetParent(root.transform);cameraObj.transform.localPosition=new Vector3(0,1.52f,0);
  cam=cameraObj.AddComponent<Camera>();cameraObj.AddComponent<AudioListener>();player.view=cam;cam.fieldOfView=70f;
  var muzzle=new GameObject("Slingshot_Muzzle");muzzle.transform.SetParent(cameraObj.transform);muzzle.transform.localPosition=new Vector3(.24f,-.18f,.9f);
  game.playerCamera=cam;game.muzzle=muzzle.transform;
  game.projectilePrefab=AssetDatabase.LoadAssetAtPath<GameObject>(ROOT+"/Prefabs/Projectile.prefab");
 }
 static void SetupGame(int n){var go=new GameObject("JANB GameManager - Level"+n);game=go.AddComponent<JANBGame>();game.level=n;game.totalTargets=5;game.totalEnemies=3;game.bossHP=100;}
 static void CreateProjectilePrefab(){string path=ROOT+"/Prefabs/Projectile.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path))return;
  var p=Sphere("Projectile",Vector3.zero,Vector3.one*.22f,yellowMat);var coll=p.GetComponent<SphereCollider>();coll.radius=.5f;
  var rb=p.AddComponent<Rigidbody>();rb.mass=.08f;rb.useGravity=true;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
  p.AddComponent<JANBProjectile>();PrefabUtility.SaveAsPrefabAsset(p,path);Object.DestroyImmediate(p);
 }
 static void Level1(){
  Cube("Baby Crib Base",new Vector3(2f,.43f,2.5f),new Vector3(2.7f,.85f,2f),whiteMat);
  Cube("Crib Back Rail",new Vector3(2f,1.05f,3.5f),new Vector3(2.7f,.5f,.15f),pinkMat);
  var baby=new GameObject("Baby - model replacement anchor");baby.transform.position=new Vector3(2f,1.08f,2.5f);
  var torso=Sphere("Baby Body",baby.transform.position,new Vector3(.62f,.6f,.55f),whiteMat,baby.transform);
  Sphere("Baby Head",baby.transform.position+Vector3.up*.39f,Vector3.one*.51f,yellowMat,baby.transform);
  var catchBox=baby.AddComponent<BoxCollider>();catchBox.center=new Vector3(0,.18f,0);catchBox.size=new Vector3(1.3f,1.6f,1.3f);
  var babyIt=baby.AddComponent<JANBInteractable>();babyIt.type=JANBInteractable.Item.Baby;
  Cube("Side Table",new Vector3(-2.6f,.53f,2f),new Vector3(1.5f,1.05f,1.2f),pinkMat);
  var milk=Sphere("MilkBottle - REPLACE MODEL",new Vector3(-2.6f,1.33f,2f),new Vector3(.35f,.55f,.35f),whiteMat);Interact(milk,JANBInteractable.Item.Bottle);
  var cap=Sphere("BottleCap Visual",new Vector3(-2.6f,1.66f,2f),Vector3.one*.20f,pinkMat,milk.transform);Object.DestroyImmediate(cap.GetComponent<Collider>());
  Cube("Diaper Table",new Vector3(-3.3f,.48f,-1.5f),new Vector3(2f,.95f,1.3f),pinkMat);
  Interact(Cube("Diaper - REPLACE MODEL",new Vector3(-3.3f,1.05f,-1.5f),new Vector3(.6f,.2f,.52f),whiteMat),JANBInteractable.Item.Diaper);
  var marker=Interact(Sphere("Walk Marker - Press E after diaper",new Vector3(2.2f,.38f,-2f),new Vector3(.65f,.65f,.65f),greenMat),JANBInteractable.Item.WalkMarker);
  Label("Walk Goal Sign",new Vector3(1.5f,1.5f,-3f),"WALK GOAL",pinkMat.color);
  Cube("Closet",new Vector3(4.7f,1.4f,3.7f),new Vector3(1.8f,2.8f,1.4f),brownMat);
 }
 static void SlingshotOnFloor(){var root=new GameObject("Slingshot - REPLACE MODEL");root.transform.position=new Vector3(0,.85f,-2.1f);
  var col=root.AddComponent<BoxCollider>();col.size=new Vector3(.7f,.8f,.7f);var it=root.AddComponent<JANBInteractable>();it.type=JANBInteractable.Item.Slingshot;
  Cube("Slingshot Handle",root.transform.position,new Vector3(.12f,.6f,.15f),brownMat,root.transform);
  Cube("Slingshot Left Arm",root.transform.position+new Vector3(-.20f,.38f,0),new Vector3(.13f,.35f,.15f),brownMat,root.transform);
  Cube("Slingshot Right Arm",root.transform.position+new Vector3(.20f,.38f,0),new Vector3(.13f,.35f,.15f),brownMat,root.transform);
 }
 static JANBCombat Target(string name,Vector3 pos,Material mat,int hp,bool training,bool enemy,bool boss){var root=new GameObject(name);root.transform.position=pos;
  var body=Cube("Visual - Replace Model",pos,new Vector3(boss?2.1f:.9f,boss?2.5f:1f,.55f),mat,root.transform);
  var cb=root.AddComponent<BoxCollider>();cb.size=new Vector3(boss?2.3f:1.1f,boss?2.7f:1.25f,.85f);
  var combat=root.AddComponent<JANBCombat>();combat.hitPoints=hp;combat.isTrainingTarget=training;combat.isEnemy=enemy;combat.isBoss=boss;combat.visual=body.GetComponent<Renderer>();
  if(enemy){var motion=root.AddComponent<JANBEnemyMotion>();motion.player=player.transform;motion.speed=.75f;}
  return combat;
 }
 static void Level2(){SlingshotOnFloor();for(int i=0;i<5;i++){
   float x=(i-2)*2.0f;Target("Training Target "+(i+1),new Vector3(x,1.1f,4.2f),yellowMat,1,true,false,false);
   Cube("Target Stand "+i,new Vector3(x,.46f,4.65f),new Vector3(.2f,.9f,.2f),brownMat);
  }
  Label("Training Sign",new Vector3(-4f,3f,5.8f),"HIT 5 TARGETS",whiteMat.color);
  Cube("Arcade Console",new Vector3(4.3f,.9f,-.9f),new Vector3(1.1f,1.8f,.8f),pinkMat);
 }
 static void Level3(){SlingshotOnFloor();
  for(int i=0;i<3;i++)Target("Training Robot "+(i+1),new Vector3((i-1)*3.3f,.7f,3.8f),robotMat,2,false,true,false);
  Interact(Sphere("Milk Buff - REPLACE MODEL",new Vector3(-3f,.7f,-2f),Vector3.one*.75f,whiteMat),JANBInteractable.Item.MilkBuff);
  Interact(Sphere("Pacifier Buff - REPLACE MODEL",new Vector3(3f,.7f,-2f),Vector3.one*.75f,pinkMat),JANBInteractable.Item.PacifierBuff);
  Cube("Obstacle L",new Vector3(-2.2f,.75f,.45f),new Vector3(1.5f,1.5f,.9f),blueMat);
  Cube("Obstacle R",new Vector3(2.2f,.75f,.45f),new Vector3(1.5f,1.5f,.9f),blueMat);
  Label("Buff Sign",new Vector3(-4f,3f,5.8f),"MILK + PACIFIER BUFFS",whiteMat.color);
 }
 static void Level4(){SlingshotOnFloor();
  var boss=Target("MEGA TOY-X - REPLACE MODEL",new Vector3(0,1.35f,3.3f),robotMat,100,false,false,true);
  var attacker=boss.gameObject.AddComponent<JANBBossAttack>();attacker.player=player.transform;attacker.interval=2.5f;attacker.damageRange=3.5f;
  Sphere("BOSS CORE",new Vector3(0,1.8f,2.90f),new Vector3(.58f,.58f,.25f),redMat,boss.transform);
  Cube("Toy Castle Left",new Vector3(-4.5f,1.3f,3f),new Vector3(2.3f,2.6f,2.2f),pinkMat);
  Cube("Toy Castle Right",new Vector3(4.5f,1.3f,3f),new Vector3(2.3f,2.6f,2.2f),pinkMat);
  Cube("Boss Platform",new Vector3(0,.18f,3.3f),new Vector3(3.5f,.35f,2.5f),yellowMat);
  Label("Boss Sign",new Vector3(-3.5f,3.5f,5.8f),"MEGA TOY-X  100 HP",yellowMat.color);
 }
 static void BuildScene(int n){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);SetupGame(n);Lighting(n==2||n==3);Room(n);SetupPlayer(new Vector3(0,.03f,-4.4f));
  switch(n){case 1:Level1();break;case 2:Level2();break;case 3:Level3();break;case 4:Level4();break;}
  EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ROOT+"/Scenes/JANB_Level"+n+".unity");
 }
}
#endif
