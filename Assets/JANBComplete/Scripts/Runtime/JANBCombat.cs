using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBCombat : MonoBehaviour
        {
            public int hitPoints = 1;
            public bool isBoss;
            public bool isTrainingTarget;
            public bool isEnemy;
            public Renderer visual;
            public Color hitColor = Color.white;

            private int hp;
            private Color baseColor;
            private bool dead;

            private void Start()
            {
                hp = hitPoints;
                if (visual != null)
                    baseColor = visual.material.color;
            }

            public void Hit(int amount)
            {
                if (dead) return;

                hp -= amount;
                if (visual != null)
                    visual.material.color = hitColor;

                if (hp <= 0)
                {
                    dead = true;
                    if (JANBGame.Instance != null)
                        JANBGame.Instance.OnDefeated(this);
                    gameObject.SetActive(false);
                }
                else
                {
                    Invoke(nameof(ResetColor), 0.12f);
                }
            }

            private void ResetColor()
            {
                if (visual != null)
                    visual.material.color = baseColor;
            }

            public int Health => hp;
            public bool IsDead => dead;
        }
}
