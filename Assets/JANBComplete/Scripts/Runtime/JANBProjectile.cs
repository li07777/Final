using UnityEngine;

namespace JANBComplete
{
    public sealed class JANBProjectile : MonoBehaviour
        {
            public int damage = 1;
            public float speed = 25f;
            public float lifetime = 4f;

            private Rigidbody rb;
            private bool spent;

            private void Start()
            {
                rb = GetComponent<Rigidbody>();
                if (rb != null)
                {
                    // Training shots travel straight instead of dropping onto the floor.
                    rb.useGravity = false;
                    rb.isKinematic = false;
                    rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                    rb.interpolation = RigidbodyInterpolation.Interpolate;
                    rb.AddForce(transform.forward * speed, ForceMode.VelocityChange);
                }

                Destroy(gameObject, lifetime);
            }

            private void OnCollisionEnter(Collision collision)
            {
                HandleHit(collision.collider);
            }

            private void OnTriggerEnter(Collider other)
            {
                HandleHit(other);
            }

            private void HandleHit(Collider other)
            {
                if (spent || other.GetComponentInParent<JANBInteractable>() || other.GetComponentInParent<JANBPlayer>()) return;
                spent = true;

                JANBCombat target = other.GetComponentInParent<JANBCombat>();
                if (target != null)
                    target.Hit(damage);

                Destroy(gameObject);
            }
        }
}
