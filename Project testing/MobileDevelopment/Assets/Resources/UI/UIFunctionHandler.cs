using UnityEngine;
using UnityEngine.UI;
using tsyk5.MobileHapticFeedback;
using UnityEngine.SceneManagement;

public class UIFunctionHandler : MonoBehaviour
{
    

    [Header("Main Menu Nav")]
    public GameObject TitleCardObj;
    public GameObject LevelSelectObj;
    public GameObject SettingsSelectObj;
    public GameObject VibrationButton;
    public PlayerSavedData playerSettings; //Ref playerPref update script to keep this code tidy as other script can be reusable in level and across toggleable settings

    [Header("VibrationSettingImages")]
    public Sprite vibrationSettingImg1;
    public Sprite vibrationSettingImg2;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TitleCardObj.SetActive(true);
        LevelSelectObj.SetActive(false); 
        SettingsSelectObj.SetActive(false);
        if (PlayerPrefs.GetInt("VibrationState") == 1)
            VibrationButton.GetComponent<Image>().sprite = vibrationSettingImg1;
        else
            VibrationButton.GetComponent<Image>().sprite = vibrationSettingImg2;

    }

    public void ReturnToTitle()
    {
        TitleCardObj.SetActive(true);
        LevelSelectObj.SetActive(false);
        SettingsSelectObj.SetActive(false);
    }
    public void ToLevelSelect()
    {
        LevelSelectObj.SetActive(true);
        TitleCardObj.SetActive(false);
        if (PlayerPrefs.GetInt("VibrationState") == 1)
        {
            MobileHapticFeedback.PlayImpact(ImpactStyle.Medium);
            MobileHapticFeedback.PlaySelection();
        }
    }
    public void ToSettings()
    {
        SettingsSelectObj.SetActive(true);
        TitleCardObj.SetActive(false);
    }
    public void VibrationSettingToggle()
    {
        playerSettings.prefSetting = "VibrationState";

        playerSettings.SettingsToggler();

        if (PlayerPrefs.GetInt("VibrationState") == 1)
        {
            VibrationButton.GetComponent<Image>().sprite = vibrationSettingImg1;
            MobileHapticFeedback.PlayImpact(ImpactStyle.Medium);
            MobileHapticFeedback.PlaySelection();
            Debug.Log("Vibrate");
        }
        else
            VibrationButton.GetComponent<Image>().sprite = vibrationSettingImg2;

    }
    public void LoadFirstLevel()
    {
        SceneManager.LoadScene(1);
    }
    
}
