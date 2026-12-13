using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBBossAttack : MonoBehaviour
    {
        public Transform player;
        public float interval=2.5f, damageRange=3f, attackDamage=15f;
        float timer;
        Transform warning;
        JANBCombat king;
        Vector3 spot;
        void Start() => king=GetComponent<JANBCombat>();

        void Update()
        {
            var game=JANBGame.Instance;
            if(!game.Playing || !game.HasSlingshot || king.IsDead || !player)
            {
                if(warning) warning.gameObject.SetActive(false);
                return;
            }
            timer+=Time.deltaTime;
            float radius=damageRange*.42f;
            if(timer<interval-1) return;
            if(!warning)
            {
                king.animator.Play("Attack",0,0);
                spot=player.position;
                spot.y=.14f;
                warning=game.Stage.Model("Dial",null,spot,radius/.56f);
                warning.rotation=Quaternion.Euler(90,0,0);
            }
            king.Windup=Mathf.Clamp01(1+timer-interval);
            warning.Rotate(0,0,Time.deltaTime*140);
            if(timer<interval) return;
            Destroy(warning.gameObject);
            king.Windup=timer=0;
            game.Stage.Burst(spot,"Star",16);
            var delta=player.position-spot;
            delta.y=0;
            if(delta.magnitude<radius) game.Hurt((int)attackDamage);
        }
    }
}
