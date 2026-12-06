using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBBossAttack : MonoBehaviour
        {
            public Transform player;
            public float interval = 2.5f;
            public float damageRange = 3f;
            public float attackDamage = 15f;

            private float timer;
            private bool active = true;

            private void Update()
            {
                if (!active || player == null) return;

                timer += Time.deltaTime;
                if (timer < interval) return;

                timer = 0f;
                Vector3 bossPosition = new Vector3(transform.position.x, 0f, transform.position.z);
                Vector3 playerPosition = new Vector3(player.position.x, 0f, player.position.z);

                if (Vector3.Distance(bossPosition, playerPosition) < damageRange && JANBGame.Instance != null)
                    JANBGame.Instance.Hurt((int)attackDamage);

                transform.Rotate(0f, 30f, 0f);
            }

            public void Stop()
            {
                active = false;
            }
        }
}
