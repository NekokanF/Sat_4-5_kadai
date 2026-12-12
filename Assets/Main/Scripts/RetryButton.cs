using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public string SceneName;
    public virtual void Retry()
    {
        SceneManager.LoadScene(SceneName);
    }
}
