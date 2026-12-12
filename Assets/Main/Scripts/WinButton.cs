using UnityEngine;
using UnityEngine.SceneManagement;

public class WinButton : MonoBehaviour
{
    public string SceneName;
    
    public void NextStage()
    {
        SceneManager.LoadScene(SceneName);
    }
}
