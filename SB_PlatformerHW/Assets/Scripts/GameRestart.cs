using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRestart : MonoBehaviour
{    
    public void RestartGame() //Restarts game, loads game screen
    {
        SceneManager.LoadScene("Level One");
    }

    public void BeginGame() //Takes player back to title screen
    {
        SceneManager.LoadScene("Tutorial LVL");
    } 

}
