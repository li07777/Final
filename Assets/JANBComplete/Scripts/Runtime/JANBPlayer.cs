using UnityEngine;
namespace JANBComplete {
[RequireComponent(typeof(CharacterController))]
public sealed class JANBPlayer : MonoBehaviour {
 public Camera view; public float speed=4f; public float lookSensitivity=0.11f; public float gravity=-20f;
 CharacterController cc; float pitch, vertical;
 void Awake(){cc=GetComponent<CharacterController>(); if(!view)view=GetComponentInChildren<Camera>();}
 void Start(){SetCursor(true);}
 void Update(){
  var game=JANBGame.Instance; if(game!=null && game.Done){SetCursor(false);return;}
  if(JANBInput.Escape()) SetCursor(false);
  if(Cursor.lockState!=CursorLockMode.Locked && JANBInput.Click()) SetCursor(true);
  if(Cursor.lockState!=CursorLockMode.Locked) return;
  var m=JANBInput.Move();Vector3 h=(transform.right*m.x+transform.forward*m.y)*speed;
  if(cc.isGrounded&&vertical<0) vertical=-2;vertical+=gravity*Time.deltaTime;
  cc.Move((h+Vector3.up*vertical)*Time.deltaTime);
  Vector2 d=JANBInput.Look(); transform.Rotate(Vector3.up,d.x*lookSensitivity);
  pitch=Mathf.Clamp(pitch-d.y*lookSensitivity,-75,75);if(view)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
 }
 public static void SetCursor(bool locked){Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked;}
}
}
