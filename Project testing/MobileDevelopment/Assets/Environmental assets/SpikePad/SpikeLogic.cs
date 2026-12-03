using tsyk5.MobileHapticFeedback;
using UnityEngine;

public class SpikeLogic : MonoBehaviour
{
    [Header("Reference Player HP_Script")]
    public PlayerHP HPUpdate; //Changes values in playerHP
    public PlayerRules playerRules;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) //We dont need to check if player is falling here unlike the bouncepads
        {
            HPUpdate.hitPoints--;
            playerRules.rb.linearVelocityY = 0;

            Destroy(this.gameObject); //Destroys spike barricade
            MobileHapticFeedback.PlayImpact(ImpactStyle.Heavy);
            MobileHapticFeedback.PlaySelection();

        }
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject); //Destroys spike barricade
        }
    }

}
