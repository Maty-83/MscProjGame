using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonUtilities: MonoBehaviour
{
    public string SceneToLoad;
    public GameObject ToggleHideObject=null;
    public bool ShouldAffectShipControls = false;
    public ShipMovementScript movementScript=null; //Stored reference if we have a movement script
    public bool hasAudio = true;
    public void LoadScene()
    {
        if (hasAudio)
        {
            if (SceneToLoad == "MainMenu") AudioManager.PlayButtonNegative();
            else AudioManager.PlayButtonPositive();
        }
        SceneManager.LoadScene(SceneToLoad);
    }
    public void QuitGame()
    {
        if(hasAudio) AudioManager.PlayButtonNegative();
        Application.Quit();
    }
    public void SaveReplay()//I'm just gonna assume I'm not dumb enough to try and save a replay on the main menu. But if I am, it's not very large.
    {
        if (hasAudio) AudioManager.PlayButtonPositive();
        ReplayWriter.Instance.TryForceReplayWrite();
    }
    public void ToggleHideMenu(bool hideCursorOnHide=true)
    {
        if (ToggleHideObject != null)
        {
            if (ToggleHideObject.activeSelf) //For this limited usecase, this is enough.
            {
                if (hasAudio) AudioManager.PlayButtonNegative();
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
                if (hasAudio) AudioManager.PlayButtonPositive();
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
        AudioManager.PlayButtonPositive();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Start()
    {
        var instance=AudioManager.Instance;
    }
}
