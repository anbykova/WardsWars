using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private string nextScene = "MainMenuScene";

    private void Start()
    {
        SceneManager.LoadScene(nextScene);
    }
}
