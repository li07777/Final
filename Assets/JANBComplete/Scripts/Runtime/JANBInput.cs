using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace JANBComplete {
public static class JANBInput {
 public static Vector2 Move() {
#if ENABLE_INPUT_SYSTEM
  Vector2 v=Vector2.zero; var k=Keyboard.current;
  if(k!=null) v=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
  if(Gamepad.current!=null && Gamepad.current.leftStick.ReadValue().sqrMagnitude>0.04f) v=Gamepad.current.leftStick.ReadValue(); return Vector2.ClampMagnitude(v,1);
#else
  return new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
#endif
 }
 public static Vector2 Look(){
#if ENABLE_INPUT_SYSTEM
  Vector2 v=Mouse.current!=null?Mouse.current.delta.ReadValue():Vector2.zero;
  if(Gamepad.current!=null) v+=Gamepad.current.rightStick.ReadValue()*12f;
  return v;
#else
  return new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*12f;
#endif
 }
 public static bool Use(){
#if ENABLE_INPUT_SYSTEM
  return (Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.buttonSouth.wasPressedThisFrame);
#else
  return Input.GetKeyDown(KeyCode.E);
#endif
 }
 public static bool Fire(){
#if ENABLE_INPUT_SYSTEM
  return (Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.rightTrigger.wasPressedThisFrame);
#else
  return Input.GetMouseButtonDown(0);
#endif
 }
 public static bool BuffMilk(){
#if ENABLE_INPUT_SYSTEM
  return (Keyboard.current!=null&&Keyboard.current.digit1Key.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.leftShoulder.wasPressedThisFrame);
#else
  return Input.GetKeyDown(KeyCode.Alpha1);
#endif
 }
 public static bool BuffPacifier(){
#if ENABLE_INPUT_SYSTEM
  return (Keyboard.current!=null&&Keyboard.current.digit2Key.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.rightShoulder.wasPressedThisFrame);
#else
  return Input.GetKeyDown(KeyCode.Alpha2);
#endif
 }
 public static bool Next(){
#if ENABLE_INPUT_SYSTEM
  return (Keyboard.current!=null&&Keyboard.current.nKey.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.startButton.wasPressedThisFrame);
#else
  return Input.GetKeyDown(KeyCode.N);
#endif
 }
 public static bool Restart(){
#if ENABLE_INPUT_SYSTEM
  return (Keyboard.current!=null&&Keyboard.current.rKey.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.buttonNorth.wasPressedThisFrame);
#else
  return Input.GetKeyDown(KeyCode.R);
#endif
 }
 public static bool Escape(){
#if ENABLE_INPUT_SYSTEM
  return Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame;
#else
  return Input.GetKeyDown(KeyCode.Escape);
#endif
 }
 public static bool Click(){
#if ENABLE_INPUT_SYSTEM
  return Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame;
#else
  return Input.GetMouseButtonDown(0);
#endif
 }
}
}
