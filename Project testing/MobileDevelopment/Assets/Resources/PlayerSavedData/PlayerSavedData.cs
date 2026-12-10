using UnityEngine;

public class PlayerSavedData : MonoBehaviour
{
    [Header("PlayerPrefs String")]
    public string prefSetting = "";
    void Start()
    {
        if(!PlayerPrefs.HasKey("VibrationState"))
        {
            PlayerPrefs.SetInt("VibrationState", 1);
        }
    }
    public void SettingsToggler()
    {
        //Code more ideal for a custom button state, image, or animation

        bool toggle = PlayerPrefs.GetInt(prefSetting) == 1; //Where 1 is true and anything else is false. 
        toggle = !toggle; // true is false and false is true
        int newInt = toggle ? 1 : 0; //Reconvert to another int, is it 1 or 0?
        PlayerPrefs.SetInt(prefSetting, newInt); //Set the new int
        PlayerPrefs.Save(); //Save settings
    }
}
