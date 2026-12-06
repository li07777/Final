using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBEnemyMotion : MonoBehaviour
        {
            public Transform player;
            public float speed = 1.0f;
            public float triggerDistance = 7f;
            public float stopDistance = 2f;

            private void Update()
            {
                if (player == null) return;

                Vector3 direction = player.position - transform.position;
                direction.y = 0f;

                if (direction.magnitude < triggerDistance && direction.magnitude > stopDistance)
                {
                    transform.position += direction.normalized * speed * Time.deltaTime;
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(direction),
                        Time.deltaTime * 3f);
                }
            }
        }
}
