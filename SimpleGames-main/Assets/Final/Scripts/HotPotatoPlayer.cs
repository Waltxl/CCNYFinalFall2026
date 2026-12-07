using UnityEngine;

public class HotPotatoPlayer : MonoBehaviour
{
    public bool IsAlive = true;

    public bool HasBomb = false;

    public GameObject BombVisual;

    void Start()
    {
        UpdateBombVisual();
    }

    public void GiveBomb()
    {
        if (!IsAlive)
        {
            return;
        }

        HasBomb = true;
        UpdateBombVisual();
    }

    public void RemoveBomb()
    {
        HasBomb = false;
        UpdateBombVisual();
    }

    public void Eliminate()
    {
        IsAlive = false;
        HasBomb = false;

        UpdateBombVisual();

        gameObject.SetActive(false);
    }

    void UpdateBombVisual()
    {
        if (BombVisual != null)
        {
            BombVisual.SetActive(HasBomb && IsAlive);
        }
    }
}