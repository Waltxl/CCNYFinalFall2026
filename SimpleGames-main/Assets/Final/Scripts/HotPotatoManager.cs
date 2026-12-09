using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HotPotatoManager : MonoBehaviour
{
    public HotPotatoPlayer[] Players;

    public TextMeshProUGUI TimerText;
    public TextMeshProUGUI RoundText;
    public TextMeshProUGUI MessageText;

    public GameObject StartButton;
    public GameObject KeyPrefab;
    public Transform KeySpawnPoint;

    public int BombTime = 10;
    public int CooldownTime = 3;
    public int MaxRounds = 3;

    public int CurrentRound = 0;
    public HotPotatoPlayer BombHolder;
    public bool GameStarted = false;
    private float LastTransferTime = -10f;
    public bool IsGameRunning()
    {
        return GameStarted;
    }
    public void StartGame()
    {
        if (GameStarted)
        {
            return;
        }

        if (Players == null || Players.Length != 4)
        {
            Debug.LogError("Please assign all four players!");
            return;
        }

        for (int i = 0; i < Players.Length; i++)
        {
            if (Players[i] == null)
            {
                Debug.LogError("A player is missing from the Players list!");
                return;
            }
        }

        GameStarted = true;

        if (StartButton != null)
        {
            StartButton.SetActive(false);
        }

        MessageText.text = "Game Starting!";

        StartCoroutine(GameRounds());
    }

    IEnumerator GameRounds()
    {
        for (int round = 1; round <= MaxRounds; round++)
        {
            if (GetAliveCount() <= 1)
            {
                break;
            }

            CurrentRound = round;

            RoundText.text = "Round " + CurrentRound;

            GiveBombToRandomPlayer();

            MessageText.text = "Pass the bomb!";

            yield return StartCoroutine(BombCountdown());

            if (GetAliveCount() <= 1)
            {
                break;
            }

            if (CurrentRound < MaxRounds)
            {
                MessageText.text = "Next bomb in " + CooldownTime;

                for (int i = CooldownTime; i > 0; i--)
                {
                    TimerText.text = i.ToString();
                    yield return new WaitForSeconds(1f);
                }
            }
        }

        EndGame();
    }

    void GiveBombToRandomPlayer()
    {
        List<HotPotatoPlayer> AlivePlayers =
            new List<HotPotatoPlayer>();

        foreach (HotPotatoPlayer player in Players)
        {
            player.RemoveBomb();

            if (player.IsAlive)
            {
                AlivePlayers.Add(player);
            }
        }

        if (AlivePlayers.Count == 0)
        {
            BombHolder = null;
            return;
        }

        int RandomNumber = Random.Range(0, AlivePlayers.Count);

        BombHolder = AlivePlayers[RandomNumber];

        BombHolder.GiveBomb();

        Debug.Log(BombHolder.name + " received the bomb!");
    }

    IEnumerator BombCountdown()
    {
        for (int i = BombTime; i > 0; i--)
        {
            TimerText.text = i.ToString();

            yield return new WaitForSeconds(1f);
        }

        ExplodeBomb();
    }

    void ExplodeBomb()
    {
        if (BombHolder == null)
        {
            return;
        }

        Debug.Log(BombHolder.name + " exploded!");

        MessageText.text = BombHolder.name + " was eliminated!";

        BombHolder.Eliminate();

        BombHolder = null;
    }


    public void TransferBomb(HotPotatoPlayer NewHolder)
    {
        Debug.Log("TransferBomb function was called!");

        if (Time.time - LastTransferTime < 0.5f)
        {
            Debug.Log("Transfer blocked: cooldown is active.");
            return;
        }

        if (!GameStarted)
        {
            Debug.Log("Transfer blocked: game is not running.");
            return;
        }

        if (NewHolder == null)
        {
            Debug.Log("Transfer blocked: new holder is missing.");
            return;
        }

        if (!NewHolder.IsAlive)
        {
            Debug.Log("Transfer blocked: new holder is eliminated.");
            return;
        }

        if (BombHolder == null)
        {
            Debug.Log("Transfer blocked: current bomb holder is missing.");
            return;
        }

        if (BombHolder == NewHolder)
        {
            Debug.Log("Transfer blocked: player already has the bomb.");
            return;
        }

        LastTransferTime = Time.time;

        BombHolder.RemoveBomb();

        BombHolder = NewHolder;

        BombHolder.GiveBomb();

        Debug.Log(BombHolder.name + " received the bomb!");

        MessageText.text = BombHolder.name + " has the bomb!";
    }

    int GetAliveCount()
    {
        int AliveCount = 0;

        foreach (HotPotatoPlayer player in Players)
        {
            if (player.IsAlive)
            {
                AliveCount++;
            }
        }

        return AliveCount;
    }

    void EndGame()
    {
        GameStarted = false;

        TimerText.text = "";

        HotPotatoPlayer Winner = null;

        foreach (HotPotatoPlayer player in Players)
        {
            if (player.IsAlive)
            {
                Winner = player;
                break;
            }
        }

        if (Winner != null)
        {
            MessageText.text = Winner.name + " Wins!";
            Debug.Log(Winner.name + " is the winner!");

            // Check if the actual player won
            if (GetAliveCount() == 1 &&
                Winner.CompareTag("Player"))
            {
                MessageText.text = "You Won! You got the key!";

                if (KeyPrefab != null && KeySpawnPoint != null)
                {
                    Instantiate(KeyPrefab, KeySpawnPoint.position,
                        Quaternion.identity);
                }
            }
        }
        else
        {
            MessageText.text = "Nobody won!";
        }

        RoundText.text = "Game Over";
    }
}