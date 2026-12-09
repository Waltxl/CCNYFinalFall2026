using UnityEngine;

public class NewGameReset : MonoBehaviour
{
    private static bool GameStarted = false;
    void Awake()
    {
        if (!GameStarted)
        {
            PlayerPrefs.DeleteKey("MazeKey");
            PlayerPrefs.DeleteKey("ZombieKey");
            PlayerPrefs.DeleteKey("PotatoKey");

            PlayerPrefs.Save();

            GameStarted = true;

            Debug.Log("New game session started!");
        }
    }
}
