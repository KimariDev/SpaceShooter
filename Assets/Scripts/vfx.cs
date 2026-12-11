using UnityEngine;

public class vfx : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Random.Range(0, 1) == 1)
        {
            GetComponent<Animator>().SetTrigger("OtherAnim");
        }
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
