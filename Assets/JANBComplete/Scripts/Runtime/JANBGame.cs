using UnityEngine;
using UnityEngine.SceneManagement;
namespace JANBComplete {
public sealed class JANBGame : MonoBehaviour {
 public static JANBGame Instance {get;private set;}
 public int level=1;public Camera playerCamera;public GameObject projectilePrefab;public Transform muzzle;
 public int totalEnemies=3;public int totalTargets=5; public int bossHP=100;
 public bool Done {get;private set;} public bool HasBottle {get;private set;} public bool HasDiaper {get;private set;} public bool BabyFed {get;private set;}
 public bool DiaperChanged {get;private set;} public bool Walked {get;private set;} public bool HasSlingshot {get;private set;}
 public bool MilkUsed {get;private set;} public bool PacifierUsed {get;private set;}
 public int Score {get;private set;}public int Defeated {get;private set;} public int PlayerHP {get;private set;}=100;
 public float buffDuration=18f; public int powerBonus=2; public float projectileSpread=5f; public float accurateSpread=0.25f;
 float milkUntil, pacifierUntil; int milkPower; string prompt=""; string notice=""; float noticeUntil; GUIStyle textStyle, bigStyle, smallStyle;
 void Awake(){Instance=this;if(!playerCamera)playerCamera=Camera.main;}
 void Update(){if(JANBInput.Restart()){SceneManager.LoadScene(SceneManager.GetActiveScene().name);return;}
  if(Done){if(JANBInput.Next()) LoadNext();return;}
  TryInteract(); // Allow E/A interaction in all four levels, including Level 4.
  if(level>=2 && HasSlingshot && JANBInput.Fire()&&Cursor.lockState==CursorLockMode.Locked) Shoot();
  if(level==3||level==4){if(JANBInput.BuffMilk())UseMilkBuff();if(JANBInput.BuffPacifier())UsePacifierBuff();}
 }
 void TryInteract(){prompt="";if(!playerCamera)return;RaycastHit hit;
  if(Physics.Raycast(playerCamera.transform.position,playerCamera.transform.forward,out hit,3f,~0,QueryTriggerInteraction.Collide)){
   var item=hit.collider.GetComponentInParent<JANBInteractable>();if(item){prompt="E / A : "+item.Label;if(JANBInput.Use())item.Use();}}
 }
 public void Interact(JANBInteractable item){if(Done)return;
  switch(item.type){
   case JANBInteractable.Item.Bottle: if(level==1){HasBottle=true;Message("Milk bottle collected");item.gameObject.SetActive(false);}break;
   case JANBInteractable.Item.Diaper:if(level==1){HasDiaper=true;Message("Diaper collected");item.gameObject.SetActive(false);}break;
   case JANBInteractable.Item.Baby:if(level==1){if(HasBottle&&!BabyFed){BabyFed=true;Message("Baby fed!");}else if(BabyFed&&HasDiaper&&!DiaperChanged){DiaperChanged=true;Message("Diaper changed!");}else Message("Find milk bottle, then diaper");}break;
   case JANBInteractable.Item.WalkMarker:if(level==1&&BabyFed&&DiaperChanged){Walked=true;Complete();}else Message("Complete feeding and diaper tasks first");break;
   case JANBInteractable.Item.Slingshot:HasSlingshot=true;item.gameObject.SetActive(false);Message("Slingshot equipped! LMB / RT to fire");break;
   case JANBInteractable.Item.MilkBuff:if(level>=3){milkPower=powerBonus;milkUntil=Time.time+buffDuration;MilkUsed=true;Message("Milk buff active: more power");item.gameObject.SetActive(false);CheckLevel3Completion();}break;
   case JANBInteractable.Item.PacifierBuff:if(level>=3){pacifierUntil=Time.time+buffDuration;PacifierUsed=true;Message("Pacifier buff active: more accuracy");item.gameObject.SetActive(false);CheckLevel3Completion();}break;
   case JANBInteractable.Item.Door:if(level==1&&Walked)Complete();else Message("Complete current tasks first");break;
  }
 }
 void Shoot(){if(!projectilePrefab||!playerCamera)return;Vector3 origin=muzzle?muzzle.position:playerCamera.transform.position+playerCamera.transform.forward*0.8f;
  Quaternion rot=playerCamera.transform.rotation;
  float spread=(Time.time<pacifierUntil)?accurateSpread:projectileSpread;
  rot*=Quaternion.Euler(Random.Range(-spread,spread),Random.Range(-spread,spread),0);
  var projectile=Instantiate(projectilePrefab,origin,rot);var bullet=projectile.GetComponent<JANBProjectile>();if(bullet)bullet.damage=(Time.time<milkUntil)?powerBonus:1;
 }
 void UseMilkBuff(){if(!MilkUsed)Message("Find the milk buff item first"); else if(Time.time<milkUntil)Message("Milk buff: active");else Message("Milk buff expired");}
 void UsePacifierBuff(){if(!PacifierUsed)Message("Find the pacifier buff item first"); else if(Time.time<pacifierUntil)Message("Pacifier buff: active");else Message("Pacifier buff expired");}
 public void OnDefeated(JANBCombat target){if(Done)return;
  if(level==2&&target.isTrainingTarget){Score++;Message("Target hit: "+Score+"/"+totalTargets);if(Score>=totalTargets)Complete();}
  if(level==3&&target.isEnemy){Defeated++;Message("Robot disabled: "+Defeated+"/"+totalEnemies);CheckLevel3Completion();}
  if(level==4&&target.isBoss){Complete();}
 }
 void CheckLevel3Completion(){if(level==3&&Defeated>=totalEnemies){if(MilkUsed&&PacifierUsed)Complete();else Message("Try BOTH buffs before finishing");}}
 public void Hurt(int amount){if(Done)return;PlayerHP=Mathf.Max(0,PlayerHP-amount);if(PlayerHP<=0){Message("Game over! Press R to retry");Done=true;}}
 void Complete(){Done=true;JANBPlayer.SetCursor(false);Message("LEVEL "+level+" COMPLETE");}
 void Message(string s){notice=s;noticeUntil=Time.time+3f;Debug.Log("[JANB] "+s);}
 void LoadNext(){if(level>=4)return;string path="JANB_Level"+(level+1);if(Application.CanStreamedLevelBeLoaded(path)) SceneManager.LoadScene(path);else Message("Add JANB scenes to Build Profiles Scene List");}
 string Objective(){switch(level){case 1:return !BabyFed?"Collect bottle and feed baby":!DiaperChanged?"Collect diaper and change baby":"Interact with glowing walk marker";
  case 2:return !HasSlingshot?"Pick up slingshot":"Hit training targets: "+Score+"/"+totalTargets;
  case 3:return "Use BOTH buffs and defeat robots: "+Defeated+"/"+totalEnemies;
  default:return "Defeat MEGA TOY-X (100 HP)";}}
 void OnGUI(){if(textStyle==null){textStyle=new GUIStyle(GUI.skin.label){fontSize=17};textStyle.normal.textColor=Color.white;
  smallStyle=new GUIStyle(textStyle){fontSize=14};bigStyle=new GUIStyle(textStyle){fontSize=29,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};}
  GUI.Box(new Rect(12,12,Mathf.Min(650,Screen.width-24),108),"");
  GUI.Label(new Rect(24,18,580,28),"JUST A NORMAL BABY  |  LEVEL "+level,textStyle);
  GUI.Label(new Rect(24,50,610,38),"TASK: "+Objective(),textStyle);
  GUI.Label(new Rect(24,83,580,24),"HP: "+PlayerHP+"  |  Milk buff: "+(Time.time<milkUntil?"ON":"OFF")+"  |  Pacifier buff: "+(Time.time<pacifierUntil?"ON":"OFF"),smallStyle);
  if(!Done){GUI.Label(new Rect(Screen.width/2f-8,Screen.height/2f-19,30,32),"+",bigStyle);
   if(prompt.Length>0){GUI.Box(new Rect(Screen.width/2f-225,Screen.height-120,450,42),"");GUI.Label(new Rect(Screen.width/2f-215,Screen.height-114,430,30),prompt,textStyle);}
   GUI.Label(new Rect(15,Screen.height-42,Screen.width-20,35),"WASD/Left stick move | Mouse/Right stick look | E/A use | LMB/RT shoot | 1/2 or LB/RB buffs | Esc unlock | R retry",smallStyle);
  }else{GUI.Box(new Rect(Screen.width/2f-290,Screen.height/2f-95,580,190),"");
   GUI.Label(new Rect(Screen.width/2f-270,Screen.height/2f-74,540,70),PlayerHP<=0?"GAME OVER":"LEVEL COMPLETE!",bigStyle);
   GUI.Label(new Rect(Screen.width/2f-220,Screen.height/2f+12,500,36),level<4?"Press N / Start for next level | R retry":"Press R to replay",textStyle);}
  if(Time.time<noticeUntil)GUI.Label(new Rect(30,130,650,40),notice,textStyle);
 }
}
}
