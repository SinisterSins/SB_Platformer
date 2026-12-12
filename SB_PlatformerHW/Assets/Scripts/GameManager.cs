using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    //Audio stuff


    //Wall of Death Stuff
    [SerializeField] SliderJoint2D deathSlider;

    //Game State Stuff

    //Menu Stuff
    public Canvas mainMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //disables joint
        deathSlider.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
   
    public void ActivateDeathWall()
    {
        Debug.Log("Death Wall active");
        deathSlider.enabled = true;
    }

    public void LoadNextLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    public void StartGame()
    {
        mainMenu.enabled = false;
    }
}
