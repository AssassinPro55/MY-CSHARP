using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public Transform target;
    public int playerDamage = 2;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // враг не заваливается набок
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous; // не пролетает сквозь пол и стены
    }

    void FixedUpdate()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0; // не взлетает и не проваливается за игроком

        if (direction.sqrMagnitude > 0.01f)
        {
            rb.MovePosition(rb.position + direction.normalized * speed * Time.fixedDeltaTime);

            Vector3 lookPoint = new Vector3(target.position.x, transform.position.y, target.position.z);
            transform.LookAt(lookPoint);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Player>(out Player player))
        {
            player.TakeDamage(playerDamage);
        }
    }
}
