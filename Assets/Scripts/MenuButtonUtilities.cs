using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonUtilities: MonoBehaviour
{
    public string SceneToLoad;
    public void OnButtonClick()
    {
        SceneManager.LoadScene(SceneToLoad);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void SaveReplay()//I'm just gonna assume I'm not
    {

    }
}
