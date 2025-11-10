using UnityEngine;
using UnityEngine.SceneManagement;


public class scenesMan : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void muerte()
    {
        SceneManager.LoadScene(3);
    }
    public void play()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1.0f;
    }
    public void exit()
    {
        Application.Quit();
    }
    public void menu()
    {
        SceneManager.LoadScene(0);
    }
    public void win()
    {
        SceneManager.LoadScene(2);
    }
    public void resume()
    {
        Time.timeScale = 1.0f;
        Panel.SetActive(false);
    }
}
