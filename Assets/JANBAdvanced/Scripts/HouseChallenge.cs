using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        [Header("HOUSE")]
        [SerializeField,Range(1,3599)] int challengeSeconds=60;
        float remaining;
        int lastSecond=-1;
        bool tutorial,timeUp;
        static string Stamp(int seconds)=>$"{seconds/60:00}:{seconds%60:00}";
        void TickClock(float delta)
        {
            if(!Active || Has("fed"))return;
            remaining=Mathf.Max(0,remaining-delta);
            int seconds=Mathf.CeilToInt(remaining);
            if(seconds!=lastSecond && seconds<=15 && seconds>0 && (seconds%5==0 || seconds<=3))
                Sound(1.38f,.38f);
            lastSecond=seconds;
            if(remaining>0)return;
            timeUp=true;
            OpenPanel(Panel.Failure);
            Sound(.65f);
        }
    }
}
