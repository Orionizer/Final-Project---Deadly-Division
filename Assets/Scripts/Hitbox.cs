using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    PlayerAttack hitboxStats;
    public int hitSpeed;
    public float hitAngle;

    void Start()
    {
        //StartCoroutine(lifeTime());
        hitboxStats = GetComponentInParent<PlayerAttack>();
        hitSpeed = hitboxStats.HitSpeed;
        hitAngle = hitboxStats.HitAngle;
        transform.localScale = hitboxStats.HitboxScale;
        transform.position = GetComponentInParent<Transform>().position 
            + new Vector3(hitboxStats.HitboxOffset.x, hitboxStats.HitboxOffset.y, 0f);
        Destroy(gameObject, hitboxStats.HitboxLifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            Destroy(gameObject);
        }
    }

    IEnumerator lifeTime()
    {
        yield return hitboxStats.HitboxLifetime;
        Destroy(gameObject);
    }
}
