using Unity.VisualScripting;
using UnityEngine;

public class InGamePause : MonoBehaviour
{
    public GameObject pauseObj;
    public GameObject resumeObj;
    public GameObject pauseSlideObj;
    bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resumeObj.SetActive(false);  
        pauseObj.SetActive(true);
        pauseSlideObj.SetActive(false);
    }

    private void OnApplicationFocus(bool focus)
    {
        if(focus == false)
        {
            PauseOn();
        }
    }

    public void PauseOn()
    {
        Time.timeScale = 0f;
        resumeObj.SetActive(true);
        pauseObj.SetActive(false);
        pauseSlideObj.SetActive(true);
    }
    public void PauseOff()
    {
        Time.timeScale = 1f;
        resumeObj.SetActive(false);
        pauseObj.SetActive(true);
        pauseSlideObj.SetActive(false);
    }
}
