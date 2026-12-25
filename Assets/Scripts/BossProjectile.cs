using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce(Vector2.left * 5, ForceMode2D.Impulse);
        Destroy(gameObject, 4f);
    }
}