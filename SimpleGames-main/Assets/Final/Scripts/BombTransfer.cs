using UnityEngine;

public class BombTransfer : MonoBehaviour
{
    public HotPotatoManager Manager;

    public HotPotatoPlayer MyPlayer;

    void Start()
    {
        MyPlayer = GetComponent<HotPotatoPlayer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HotPotatoPlayer OtherPlayer =
            collision.gameObject.GetComponentInParent<HotPotatoPlayer>();

        if (OtherPlayer == null)
        {
            Debug.Log(name + " touched something that isn't a player.");
            return;
        }

        Debug.Log(name + " collided with " + OtherPlayer.name);

        if (MyPlayer == null || OtherPlayer == MyPlayer)
            return;

        if (MyPlayer.HasBomb && OtherPlayer.IsAlive)
        {
            Debug.Log(name + " is trying to transfer the bomb to " + OtherPlayer.name);

            if (Manager != null)
            {
                Manager.TransferBomb(OtherPlayer);
            }
            else
            {
                Debug.LogError(name + " has no HotPotatoManager assigned!");
            }
        }
    }
}