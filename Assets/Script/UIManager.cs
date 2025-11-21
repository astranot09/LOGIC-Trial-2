using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject settingsMenu;

    private void Update()
    {
        if (pauseMenu != null)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!pauseMenu.activeSelf && PauseController.IsGamePaused)
                    return;
                pauseMenu.SetActive(!pauseMenu.activeSelf);
                PauseController.SetPause(pauseMenu.activeSelf);
            }
        }

    }



    public void closePausePanel()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
        PauseController.SetPause(pauseMenu.activeSelf);
    }
    public void closeSettingPanel()
    {
        settingsMenu.SetActive(!settingsMenu.activeSelf);
    }
}
