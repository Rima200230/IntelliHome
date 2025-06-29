using UnityEngine;
using UnityEngine.SceneManagement;

public class HubToggle : MonoBehaviour
{
    private bool isHubLoaded = false;
    private string hubSceneName = "HUB"; // Change this to match your hub scene's name

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (isHubLoaded)
            {
                SceneManager.UnloadSceneAsync(hubSceneName);
                Time.timeScale = 1f;
                isHubLoaded = false;
            }
            else
            {
                SceneManager.LoadSceneAsync(hubSceneName, LoadSceneMode.Additive);
                Time.timeScale = 0f;
                isHubLoaded = true;
            }
        }
    }
}
