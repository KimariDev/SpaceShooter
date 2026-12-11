using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] GameObject vfx;
    [SerializeField] GameObject powerUp;

    [Header("Variables")]
    [SerializeField] float dropChance;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            if (Random.Range(0f, 1f) <= dropChance)
            {
                Instantiate(powerUp, transform.position, Quaternion.identity);
            }
            Instantiate(vfx, transform.position, Quaternion.identity);
            Instantiate(vfx, collision.transform.position, Quaternion.identity);
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<SpaceShipLife>().Death();
            Destroy(gameObject);
        }
    }
}
