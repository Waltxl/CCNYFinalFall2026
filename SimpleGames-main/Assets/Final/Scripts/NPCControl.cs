using UnityEngine;

public class NPCControl : MonoBehaviour
{
    public float Speed = 4f;

    public HotPotatoPlayer[] Players;

    public HotPotatoPlayer MyPlayer;

    public Rigidbody2D RB;
    public HotPotatoManager Manager;
    public Vector2 LastPosition;
    public float StuckTime = 0f;
    public Vector2 EscapeDirection;
    public float EscapeTime = 0f;
    public int WallMask;

    void Start()
    {
        MyPlayer = GetComponent<HotPotatoPlayer>();

        RB = GetComponent<Rigidbody2D>();

        Manager = FindFirstObjectByType<HotPotatoManager>();

        LastPosition = RB.position;

        WallMask = LayerMask.GetMask("Walls");
    }

    void FixedUpdate()
    {
        if (!MyPlayer.IsAlive || Manager == null ||
            !Manager.IsGameRunning())
        {
            RB.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 Direction;

        if (MyPlayer.HasBomb)
        {
            Direction = GetChaseDirection();
        }
        else
        {
            Direction = GetRunAwayDirection();
        }

        if (Direction == Vector2.zero)
        {
            RB.linearVelocity = Vector2.zero;
            return;
        }

        if (Vector2.Distance(RB.position, LastPosition) < 0.02f)
        {
            StuckTime += Time.fixedDeltaTime;
        }
        else
        {
            StuckTime = 0f;
        }

        LastPosition = RB.position;

        if (StuckTime > 0.6f)
        {
            EscapeDirection = FindEscapeDirection();
            EscapeTime = 1.2f;
            StuckTime = 0f;
        }

        if (EscapeTime > 0f)
        {
            RB.linearVelocity = EscapeDirection * Speed;
            EscapeTime -= Time.fixedDeltaTime;
        }
        else
        {
            Direction = AvoidWalls(Direction);
            RB.linearVelocity = Direction * Speed;
        }
    }

    Vector2 GetChaseDirection()
    {
        HotPotatoPlayer ClosestPlayer = null;
        float ClosestDistance = Mathf.Infinity;

        foreach (HotPotatoPlayer player in Players)
        {
            if (player == null || player == MyPlayer ||
                !player.IsAlive)
            {
                continue;
            }

            float Distance = Vector2.Distance(
                transform.position,
                player.transform.position
            );

            if (Distance < ClosestDistance)
            {
                ClosestDistance = Distance;
                ClosestPlayer = player;
            }
        }

        if (ClosestPlayer == null)
            return Vector2.zero;

        return (ClosestPlayer.transform.position -
                transform.position).normalized;
    }

    Vector2 GetRunAwayDirection()
    {
        HotPotatoPlayer BombHolder = null;

        foreach (HotPotatoPlayer player in Players)
        {
            if (player != null && player.HasBomb && player.IsAlive)
            {
                BombHolder = player;
                break;
            }
        }

        if (BombHolder == null)
            return Vector2.zero;

        return (transform.position -
                BombHolder.transform.position).normalized;
    }

    Vector2 AvoidWalls(Vector2 Direction)
    {
        RaycastHit2D Hit = Physics2D.Raycast(
            transform.position,
            Direction,
            1.2f,
            WallMask
        );

        if (Hit.collider != null)
        {
            return FindEscapeDirection();
        }

        return Direction;
    }

    Vector2 FindEscapeDirection()
    {
        Vector2 BestDirection = Random.insideUnitCircle.normalized;
        float BestDistance = 0f;

        // Try several directions and choose the most open one
        for (int i = 0; i < 16; i++)
        {
            Vector2 TestDirection =
                Random.insideUnitCircle.normalized;

            RaycastHit2D Hit = Physics2D.Raycast(
                transform.position,
                TestDirection,
                1.5f,
                WallMask
            );

            if (Hit.collider == null)
            {
                return TestDirection;
            }

            if (Hit.distance > BestDistance)
            {
                BestDistance = Hit.distance;
                BestDirection = TestDirection;
            }
        }

        return BestDirection;
    }
}