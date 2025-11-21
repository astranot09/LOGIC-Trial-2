using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{

    [Header("Range")]
    public GameObject gun;
    public GameObject bulletPrefab;
    public Transform bulletSpawner;
    public float shootForce = 500f;
    public float reloadSpeed = 2f;

    private bool isReloading = false;

    public int currAmmoCount;
    private int maxAmmoCount = 5;

    [Header("Melee")]
    public GameObject sword;
    public bool canAttack = true;
    public float AttackCooldown = 1f;
    public float meleeRange = 5f;
    public float meleeDamage = 40f;
    public LayerMask enemyLayer;

    [Header("Ultimate Active")]
    public bool isUlti = false;


    [Header("Reference")]
    public Camera playerCamera;
    public Player player;

    public Animator animatorGun;
    public Animator animatorSword;
    private void Start()
    {

        player = GetComponent<Player>();

        currAmmoCount = maxAmmoCount;

        if (playerCamera == null)
        {
            playerCamera = Camera.main; // auto assign main camera
        }
        PlayerUI.instance.UpdateUI();


        sword.SetActive(false);
        gun.SetActive(true);

    }
    private void Update()
    {
        if (!PauseController.IsGamePaused)
        {
            if (Input.GetMouseButtonDown(0) && currAmmoCount > 0 && !isReloading && !isUlti)
            {
                Shooting();
            }
            if (Input.GetMouseButtonDown(0) && canAttack && isUlti)
            {   
                MeleeAttack();
            }
            if (Input.GetKeyDown(KeyCode.R) && currAmmoCount < maxAmmoCount)
            {
                Reload();
            }
        }

    }

    public void ChangeWeapon()
    {
        sword.SetActive(!sword.activeSelf);
        gun.SetActive(!gun.activeSelf);
    }

    void Shooting()
    {
        // Raycast ke arah tengah layar
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 shootDirection;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            shootDirection = (hit.point - bulletSpawner.position).normalized;
        }
        else
        {
            // Jika tidak mengenai apapun, arahkan peluru ke depan kamera
            shootDirection = ray.direction;
        }

        // Spawn peluru dan beri gaya ke arah target
        GameObject bulletClone = Instantiate(bulletPrefab, bulletSpawner.position, Quaternion.identity);
        bulletClone.GetComponent<Rigidbody>().AddForce(shootDirection * shootForce);
        bulletClone.GetComponent<BulletScript>().damage = player.playerData.damage;
        bulletClone.GetComponent<BulletScript>().shooterType = EntityType.player;
        currAmmoCount--;
        PlayerUI.instance.UpdateUI();

        AudioManager.instance.PlaySFX(AudioManager.instance.shoot);

        //GameObject bulletClone = Instantiate(bulletPrefab, bulletSpawner.position, bulletSpawner.rotation);
        //bulletClone.GetComponent<Rigidbody>().AddForce(shootForce * bulletSpawner.forward);
        //currAmmoCount--;
        //UpdateUI();
    }

    void MeleeAttack()
    {
        canAttack = false;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, meleeRange, enemyLayer))
        {
            animatorSword.SetTrigger("attack");
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.sword);
                damageable.TakeDamage(meleeDamage);
                Debug.Log("Melee hit: " + hit.collider.name);
            }
        }

        StartCoroutine(ResetAttackCooldown());
    }


    IEnumerator ResetAttackCooldown()
    {
        yield return new WaitForSeconds(AttackCooldown);
        canAttack = true;
    }



    void Reload()
    {
        isReloading = true;
        StartCoroutine(Reloading());
    }

    IEnumerator Reloading()
    {
        Debug.Log("Reloading...");
        AudioManager.instance.PlaySFX(AudioManager.instance.reload);
        yield return new WaitForSeconds(reloadSpeed);
        currAmmoCount = maxAmmoCount;
        isReloading = false;
        PlayerUI.instance.UpdateUI();
        Debug.Log("Reload complete.");
    }
}
