
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    // the LEVEL COMPLETE text on the screen
    public GameObject endScreen;

    // the level complete sound
    public AudioClip woo;

    // checks if the level has been completed
    private bool levelCompleted = false;


    void Start()
    {
        // hides the text when the game starts
        endScreen.SetActive(false);

        // makes sure the game is not paused
        Time.timeScale = 1f;
    }


    void Update()
    {
        // press R to retry after completing the level
        if (levelCompleted && Input.GetKeyDown(KeyCode.R))
        {
            // restarts the current level
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (Input.GetKeyDown(KeyCode.J) && !levelCompleted)
        {
            CompleteLevel();
        }
    }


void OnTriggerEnter(Collider other)
{
    // checks if Hank has touched the end platform
    if (other.CompareTag("Player") && !levelCompleted)
    {
        CompleteLevel();
    }
}
   // Handles the level being completed
void CompleteLevel()
{
    levelCompleted = true;

    // shows the level complete text
    endScreen.SetActive(true);

    // plays the victory sound
    AudioSource.PlayClipAtPoint(woo, transform.position);

    // RANKING SYSTEM WILL GO HERE

    // stops the game
    Time.timeScale = 0f;
}
    
}


