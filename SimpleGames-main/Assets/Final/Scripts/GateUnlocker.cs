using UnityEngine;

public class GateUnlocker : MonoBehaviour
{
    public string RequiredKey;

    void Start()
    {
        if (PlayerPrefs.GetInt(RequiredKey, 0) == 1)
        {
            Destroy(gameObject);

            Debug.Log(RequiredKey + " unlocked this gate!");
        }
    }
}
