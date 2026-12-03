using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonUtilities: MonoBehaviour
{
    public string SceneToLoad;
    public GameObject ToggleHideObject;
    
    public void OnButtonClick()
    {
        SceneManager.LoadScene(SceneToLoad);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void SaveReplay()//I'm just gonna assume I'm not dumb enough to try and save a replay on the main menu. But if I am, it's not very large.
    {
        ReplayWriter.Instance.TryForceReplayWrite();
    }
    public void HideMenu()
    {
        if (ToggleHideObject != null)
        {
            if (ToggleHideObject.activeSelf) //For this limited usecase, this is enough.
            {
                ToggleHideObject.SetActive(false);
            }
            else
            {
                ToggleHideObject.SetActive(true);
            }
        }
    }
}
