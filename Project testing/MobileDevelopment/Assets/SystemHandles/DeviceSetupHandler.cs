using UnityEngine;

public class DeviceSetupHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //FullApplication fixed settings. 
        Screen.orientation = ScreenOrientation.Portrait; //Portrait by default

        Screen.autorotateToPortrait = true;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.autorotateToPortraitUpsideDown = false; //force portrait only


        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 30; //Adjust once UI is developed. Add 30hz/60hz switching for device setup
    }

}
