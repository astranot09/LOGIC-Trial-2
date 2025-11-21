using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform bulletSpawner;
    public Transform playerLocation;

    public float shootForce = 500f;
    public float reloadSpeed = 5f;

    private bool isReloading = false;

    public int currAmmoCount;
    private int maxAmmoCount = 1;

    public Enemy enemy;

    public Animator animator;

    private void Start()
    {

        enemy = GetComponent<Enemy>();

        currAmmoCount = maxAmmoCount;
        //playerLocation = GameObject.Find("Player").transform;
        playerLocation = GameObject.Find("newPlayer").transform;

    }
    private void Update()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (currAmmoCount > 0 && !isReloading && (enemy.health > 0))
        {
            Shooting();
        }
        else if(currAmmoCount == 0 && !isReloading && (enemy.health > 0))
        {
            Reload();
        }


    }

    void Shooting()
    {
        Vector3 directionToPlayer = playerLocation.position - transform.position;
        directionToPlayer.y = 0; // Biar rotate hanya di Y
        animator.SetTrigger("attack");

        // Rotasi halus
        if (directionToPlayer != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 2f);
        }

        // Normalisasi untuk peluru
        Vector3 shootDir = (playerLocation.position - bulletSpawner.position).normalized;

        // Spawn bullet
        GameObject bulletClone = Instantiate(
            bulletPrefab,
            bulletSpawner.position,
            Quaternion.LookRotation(shootDir)
        );

        bulletClone.GetComponent<Rigidbody>().AddForce(shootDir * shootForce);
        bulletClone.GetComponent<BulletScript>().shooterType = EntityType.enemy;
        bulletClone.GetComponent<BulletScript>().damage = enemy.enemyData.damage;

        currAmmoCount--;
    }

    void Reload()
    {
        isReloading = true;
        StartCoroutine(Reloading());
    }

    IEnumerator Reloading()
    {
        Debug.Log("Reloading...");
        yield return new WaitForSeconds(reloadSpeed);
        currAmmoCount = maxAmmoCount;
        isReloading = false;
        PlayerUI.instance.UpdateUI();
        Debug.Log("Reload complete.");
    }
}
