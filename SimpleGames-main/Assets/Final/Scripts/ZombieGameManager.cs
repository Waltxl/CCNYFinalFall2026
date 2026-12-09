using TMPro;
using UnityEngine;

public class ZombieGameManager : MonoBehaviour
{
    public TextMeshProUGUI zombieText;
    public TextMeshProUGUI keyText;
    public GameObject keyObject;
    public int zombiesLeft = 15;

    void Start()
    {
        zombiesLeft = 15;

        zombieText.text = "Zombies Left: " + zombiesLeft;

        keyText.gameObject.SetActive(false);

        if (keyObject != null)
        {
            keyObject.SetActive(false);
        }
    }
    public void ZombieKilled()
    {
        zombiesLeft--;

        zombieText.text = "Zombies Left: " + zombiesLeft;

        if (zombiesLeft <= 0)
        {
            zombiesLeft = 0;

            keyText.gameObject.SetActive(true);
            keyText.text = "Grab the Key!";

            if (keyObject != null)
            {
                keyObject.SetActive(true);
            }
        }
    }
}
