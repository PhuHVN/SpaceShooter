using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadMap : MonoBehaviour
{
    [SerializeField] private string mapName;

    public void LoadNewMap()
    {
        SceneManager.LoadScene(mapName);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
