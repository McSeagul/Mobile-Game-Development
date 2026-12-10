using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverHandler : MonoBehaviour
{

    [Header("GameEnd Data")]
    public PlayerHP endGame;
    public GameObject gameOver;
    public int sceneIndex;


    void Start()
    {
        gameOver.SetActive(false);
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
        
    }
    void FixedUpdate()
    {
        if (endGame.endState)
            gameOver.SetActive(true);
    }

    public void LevelReset()
    {
        SceneManager.LoadScene(sceneIndex); 
    }
    public void ReturnHome()
    {
        SceneManager.LoadScene(0);
    }
}
