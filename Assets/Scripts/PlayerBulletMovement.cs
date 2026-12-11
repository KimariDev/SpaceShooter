using UnityEngine;

public class PlayerBulletMovement : MonoBehaviour
{
    Rigidbody2D rb;

    [Header("Movement Variables")]
    [SerializeField] float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = speed * transform.up;
    }
}
