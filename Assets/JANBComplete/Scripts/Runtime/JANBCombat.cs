using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBCombat : MonoBehaviour
    {
        public int hitPoints=1;
        public bool isBoss, isTrainingTarget, isEnemy;
        public Renderer visual;
        [System.NonSerialized] public Transform skin;
        [System.NonSerialized] public Animator animator;
        public int Health { get; private set; }
        public bool IsDead => Health<=0;
        float flinch;
        public float Windup { get; set; }

        void Awake() => Health=hitPoints;

        public void Hit(int amount)
        {
            var game=JANBGame.Instance;
            if(IsDead || !game.Playing) return;
            Health=Mathf.Max(0,Health-amount);
            flinch=1;
            if(animator) animator.Play(IsDead?"Die":"Hit",0,0);
            game.Stage.Burst(transform.position+Vector3.back*.6f,"Star",IsDead && isBoss?42:6);
            if(!IsDead) return;
            GetComponent<Collider>().enabled=false;
            game.OnDefeated(this);
            if(!isBoss) gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if(!skin || isTrainingTarget) return;
            flinch=Mathf.MoveTowards(flinch,0,Time.deltaTime*4);
            if(IsDead)
            {
                skin.localRotation=Quaternion.RotateTowards(skin.localRotation,Quaternion.Euler(-86,0,0),Time.deltaTime*105);
                skin.localPosition=Vector3.MoveTowards(skin.localPosition,Vector3.down*.32f,Time.deltaTime);
                return;
            }
            if(animator) ToyStage.ReturnToIdle(animator);
            float t=Time.time*3+transform.position.x;
            skin.localPosition=Vector3.up*((isBoss?.22f:.06f)+Mathf.Sin(t)*.055f+Windup*.28f);
            skin.localRotation=Quaternion.Euler(flinch*19-Windup*16,0,Mathf.Sin(t)*4+flinch*11);
        }
    }
}
