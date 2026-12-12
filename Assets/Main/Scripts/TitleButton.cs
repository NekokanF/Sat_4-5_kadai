using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleButton : MonoBehaviour
{
    public string stageName;
    public GameObject Desc_obj;

    public void StartButton()
    {
        SceneManager.LoadScene(stageName);
    }

    public void DescriptionOn()
    {
        Desc_obj.SetActive(true);
    }
    public void DescriptionOff()
    {
        Desc_obj.SetActive(false);
    }
}
