using UnityEngine;

namespace Starlight
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Comet : MonoBehaviour
    {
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
