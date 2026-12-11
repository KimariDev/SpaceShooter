using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject deadScreen;
    [SerializeField] GameObject controls;

    public void Retry()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void DeathScreen()
    {
        deadScreen.SetActive(true);
        controls.SetActive(false);
    }
}
