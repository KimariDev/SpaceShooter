using UnityEngine;

public class SpaceShipLife : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameUI gameUI;

    public void Death()
    {
        Time.timeScale = 0;
        gameUI.DeathScreen();
        Destroy(gameObject);
    }
}
