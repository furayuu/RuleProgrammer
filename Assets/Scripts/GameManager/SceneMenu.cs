
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMenu : MonoBehaviour
{
    [SerializeField] public Canvas Title;
    [SerializeField] public Canvas Select;

    void Start()
    {
        if (Title != null && Select != null)
        {
            Title.gameObject.SetActive(true);
            Select.gameObject.SetActive(false);
        }
    }

    public void StartButton()
    {
        if (Title != null && Select != null)
        {
            Title.gameObject.SetActive(false);
            Select.gameObject.SetActive(true);
        }
    }

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
