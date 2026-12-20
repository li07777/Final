using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace Starlight
{
    public sealed partial class Journey
    {
        InputActionAsset bindings;
        InputActionMap actions;
        static int device;
        float sensitivity, baseFov;
        bool Pad => device!=0;
        string Key(string keyboard,string xbox,string sony)=>device==0?keyboard:device==1?xbox:sony;
        string UseKey=>Key("E","X","□");
        string MoveKey=>Key("WASD","左搖桿","左搖桿");
        string LookKey=>Key("滑鼠","右搖桿","右搖桿");
        string FireKey=>Key("左鍵","RT","R2");
        string AimKey=>Key("右鍵","LT","L2");
        string PauseKey=>Key("Esc","Menu","Options");
        string PowerKey=>Key("1","LB","L1");
        string FocusKey=>Key("2","RB","R1");
        readonly System.Collections.Generic.HashSet<string> pressed=new();
        bool Down(string name)=>pressed.Contains(name);
        bool Held(string name)=>actions[name].IsPressed();
        Vector2 Axis(string name)=>actions[name].ReadValue<Vector2>();

        void Connect()
        {
            bindings=Instantiate(Resources.Load<InputActionAsset>("AdventureControls"));
            actions=bindings.FindActionMap("Adventure",true);
            actions.actionTriggered+=Detect;
            actions.Enable();
            if(Gamepad.current==null) device=0;
            baseFov=view.fieldOfView;
            sensitivity=PlayerPrefs.GetFloat("janb.turn",140);
        }
        void Detect(InputAction.CallbackContext e)
        {
            if(!e.performed)return;
            if(e.action.type==InputActionType.Button)pressed.Add(e.action.name);
            var d=e.control.device;
            if(d is Gamepad pad)
                device=pad is DualShockGamepad || pad.layout.Contains("DualSense") ||
                    pad.displayName.Contains("PlayStation") ? 2 : 1;
            else if(d is Keyboard || d is Mouse) device=0;
        }
        void Disconnect()
        {
            if(!bindings)return;
            actions.actionTriggered-=Detect;
            actions.Disable();
            Destroy(bindings);
        }
        void ReadMovement()
        {
            bool aim=Equipped && Held("Aim");
            view.fieldOfView=Mathf.MoveTowards(view.fieldOfView,aim?baseFov*.71f:baseFov,105*Time.deltaTime);
            var look=(Axis("Look")*.115f+Axis("Turn")*(sensitivity*Time.deltaTime))*(aim?.52f:1);
            player.transform.Rotate(Vector3.up,look.x);
            pitch=Mathf.Clamp(pitch-look.y,-76,76);
            view.transform.localRotation=Quaternion.Euler(pitch,0,0);
            MoveBody(Axis("Move"),Held("Sprint"),Down("Jump"));
        }
    }
}
