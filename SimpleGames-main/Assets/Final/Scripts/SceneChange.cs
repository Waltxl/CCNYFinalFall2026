using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void StartGameButton()
    {
        SceneManager.LoadScene("UpSide");
    }
}
