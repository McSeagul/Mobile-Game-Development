
using TMPro;
using tsyk5.MobileHapticFeedback;
using UnityEngine;


public class PlayerHP : MonoBehaviour
{
    [Header("Health txt")]
    public TextMeshProUGUI hitPointDisplay;

    [Header("Health logic")]
    public int hitPoints = 3; //Variables handle player HP (Scalable)
    public bool endState = false;

    void Start()
    {
        Time.timeScale = 1f; //Temp code
        endState = false;
        hitPoints = 3; //Set player health on spawn
        hitPointUpdate(); //Update set health on first frame
    }
    private void hitPointUpdate()
    {
        hitPointDisplay.text = "HP: " + hitPoints; //Update hitpoint value per frame
    }
    void Update()
    {
        hitPointUpdate(); //Update HP display per frame.

        
    }
    void FixedUpdate()
    {
        if (hitPoints == 0)
        {
            endState = true;

            Debug.Log("PlayerDeathRegister"); //Note player death in console for now   
            //Makes Vibration on death.
            MobileHapticFeedback.Prepare();
            MobileHapticFeedback.PlayImpact(intensity: 0.7f, sharpness: 0.3f, durationSec: 0.3f);
            
            
            Time.timeScale = 0f; //Temp code


        }
    }
}
