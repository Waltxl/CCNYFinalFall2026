using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform ShootPoint;
    public float ShootCooldown = 0.3f;
    private float NextShootTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) &&
            Time.time >= NextShootTime)
        {
            Shoot();
            NextShootTime = Time.time + ShootCooldown;
        }
    }
    void Shoot()
    {
        Vector3 MousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 Direction =
            (MousePosition - ShootPoint.position).normalized;

        GameObject NewBullet = Instantiate(
            BulletPrefab,
            ShootPoint.position,
            Quaternion.identity
        );

        NewBullet.GetComponent<Bullet>().Shoot(Direction);
    }
}
