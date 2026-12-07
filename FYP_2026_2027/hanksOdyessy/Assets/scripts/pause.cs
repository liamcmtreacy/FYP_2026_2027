using UnityEngine;

public class pause : MonoBehaviour
{
    public GameObject container;
    void Update()
    {
         if (Input.GetKeyDown(KeyCode.Escape))
        {
            container.SetActive(true);
            Time.timeScale = 0;
        }
    }
    //
    public void pauseButton()
    {
        container.SetActive(false); // Just inversing to pause which is surprisingly simple
        Time.timeScale = 1;
    }
    // Update is called once per frame

    public void mainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("startMenu");
    }

}
