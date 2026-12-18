using UnityEngine;

namespace Starlight
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Comet : MonoBehaviour
    {
        static readonly System.Collections.Generic.HashSet<Comet> flying=new();
        void OnDisable() => flying.Remove(this);
        Journey owner;
        bool hostile,spent;
        int power;
        public void Launch(Journey game,Collider source,Vector3 direction,float speed,int damage,bool enemy)
        {
            owner=game;
            hostile=enemy;
            power=damage;
            var rb=GetComponent<Rigidbody>();
            rb.useGravity=false;
            // Volleys share a muzzle. Sibling projectiles must not collide at spawn.
            var shell=GetComponent<Collider>();
            foreach(var other in flying)
                if(other!=this && other.hostile==hostile) Physics.IgnoreCollision(shell,other.GetComponent<Collider>());
            flying.Add(this);
            rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            Physics.IgnoreCollision(GetComponent<Collider>(),source);
            rb.linearVelocity=direction.normalized*speed;
            Destroy(gameObject,7);
        }
        void OnCollisionEnter(Collision hit)
        {
            if(spent || !owner) return;
            spent=true;
            owner.Impact(hit.collider,transform.position,hostile,power);
            Destroy(gameObject);
        }
    }
}
