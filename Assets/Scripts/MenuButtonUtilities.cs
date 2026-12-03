using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonUtilities: MonoBehaviour
{
    public string SceneToLoad;
    public GameObject ToggleHideObject=null;
    public bool ShouldAffectShipControls = false;
    public ShipMovementScript movementScript=null; //Stored reference if we have a movement script
    public void LoadScene()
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
    public void ToggleHideMenu(bool hideCursorOnHide=true)
    {
        if (ToggleHideObject != null)
        {
            if (ToggleHideObject.activeSelf) //For this limited usecase, this is enough.
            {
                ToggleHideObject.SetActive(false);
                if (hideCursorOnHide)
                {
                    Cursor.lockState=CursorLockMode.Locked;
                }
                if (ShouldAffectShipControls && movementScript != null)
                {
                    movementScript.ShipControlsDisabled = false;
                }
            }
            else
            {
                ToggleHideObject.SetActive(true);
                Cursor.lockState = CursorLockMode.None;//Fallback so we don't forget to deactivate cursor locks.
                if (ShouldAffectShipControls && movementScript != null)
                {
                    movementScript.ShipControlsDisabled = true;
                }
            }
        }
    }
    public void RestartThisLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
