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
                if (!player || !JANBGame.Instance.Playing || !JANBGame.Instance.HasSlingshot) return;

                Vector3 direction = player.position - transform.position;
                direction.y = 0f;

                if (direction.magnitude < triggerDistance && direction.magnitude > stopDistance)
                {
                    float distance = speed * Time.deltaTime;
                    if (!Physics.SphereCast(transform.position, .47f, direction.normalized,
                            out _, distance, ~0, QueryTriggerInteraction.Ignore))
                        transform.position += direction.normalized * distance;
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(-direction),
                        Time.deltaTime * 3f);
                }
            }
        }
}
