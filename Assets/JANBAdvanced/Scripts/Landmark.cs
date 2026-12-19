using UnityEngine;

namespace Starlight
{
    // Keep colliders and quest IDs on the anchor when swapping the Visual child.
    [RequireComponent(typeof(BoxCollider))]
    public sealed class Landmark : MonoBehaviour
    {
        public string key, kind, requires, label;
        public int zone, slot;
        public Vector3 landing;
        public float arrivalYaw;
        public string lockFlag;
        public float travel;
        [Min(.5f)] public float range=3.4f;
        [Min(1)] public float doorSpeed=5;
        [System.NonSerialized] public Vector3 home;
        [System.NonSerialized] public Transform visual;
        [System.NonSerialized] public int hp;
        [System.NonSerialized] public float cooldown;
        [System.NonSerialized] public bool unlocked;
        public bool Shootable => kind=="target" || kind=="switch" || kind=="robot" || kind=="boss";

        [System.NonSerialized] public Animator actor;
        public void Animate(string state)
        {
            if(actor) actor.Play(state,0,0);
        }
        void LateUpdate()
        {
            if(!actor) return;
            var state=actor.GetCurrentAnimatorStateInfo(0);
            if(!state.loop && state.normalizedTime>=1 && !state.IsName("Die")) Animate("Idle");
        }

        public void Setup()
        {
            home=transform.position;
            visual=transform.Find("Visual");
            hp=kind=="robot" && slot%3==2 ? 4 : slot%3==1 ? 1 : 2;
        }

        public void Open(bool immediate)
        {
            bool gate=kind=="door";
            Vector3 dest=home+(gate?Vector3.up*5.5f:Vector3.back*.45f);
            transform.position=immediate?dest:Vector3.MoveTowards(transform.position,dest,doorSpeed*Time.deltaTime);
            if(gate) GetComponent<Collider>().enabled=transform.position.y<home.y+2;
        }
    }
}
