using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private float time = 1f;
    public float damage;

    public EntityType shooterType;

    private void Start()
    {
        StartCoroutine(Lifetime());
        
    }


    private void OnCollisionEnter(Collision collision)
    {
        IDamageable damageable = collision.transform.GetComponent<IDamageable>();
        //if (collision.transform.CompareTag("Player")) return;

        //Enemy enemy = collision.transform.GetComponent<Enemy>();
        //Player player = collision.transform.GetComponent<Player>();

        if (shooterType == EntityType.player && collision.transform.CompareTag("Player")) return; // jangan damage player
        if (shooterType == EntityType.enemy && collision.transform.CompareTag("Enemy")) return; // jangan damage enemy

        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            gameObject.SetActive(false);
        }

    }


    IEnumerator Lifetime()
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}
