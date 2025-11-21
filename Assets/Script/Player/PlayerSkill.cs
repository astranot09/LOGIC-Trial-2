using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    public Player player;
    public PlayerShooting playerShoot;

    private float skillDuration = 5f;
    private float skillCooldown= 10f;
    private bool skillCD = false;

    private float ultiDuration = 20f;
    private float ultiCooldown = 60f;
    private bool ultiCD = false;


    void Start()
    {
        player = GetComponent<Player>();
        playerShoot = GetComponent<PlayerShooting>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!PauseController.IsGamePaused)
        {
            if (Input.GetKeyDown(KeyCode.Q) && !skillCD)
            {
                StartCoroutine(SkillHeal());
            }
            else if (Input.GetKeyDown(KeyCode.Q) && skillCD)
            {
                Debug.Log("skill lagi COOLDOWN");
                AudioManager.instance.PlaySFX(AudioManager.instance.cooldown);
            }
            if (Input.GetKeyDown(KeyCode.E) && !ultiCD)
            {
                StartCoroutine(UltimateBuff());
            }
            else if (Input.GetKeyDown(KeyCode.E) && ultiCD)
            {
                Debug.Log("ulti lagi COOLDOWN");
                AudioManager.instance.PlaySFX(AudioManager.instance.cooldown);
            }
        }

    }

    IEnumerator SkillHeal()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.skillHealCast);
        skillCD = true;
        Debug.Log("CD Nyala");
        StartCoroutine(SkillCooldown());
        Debug.Log("Heal Nyala");
        for (int i = 0; i < skillDuration; i++)
        {
            Debug.Log($"Heal ke{i+1} Nyala");
            
            player.health += 10;

            if (player.health > player.maxHealth)
            {
                player.health = player.maxHealth;
            }

            PlayerUI.instance.UpdateUI();
            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator SkillCooldown()
    {
        yield return new WaitForSeconds(skillCooldown);
        skillCD = false;
    }

    IEnumerator UltimateBuff()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.ultimateCast);
        ultiCD = true;
        playerShoot.isUlti = true;
        playerShoot.ChangeWeapon();
        Debug.Log("CD ulti Nyala");
        StartCoroutine(UltimateCooldown());
        Debug.Log("Buff Nyala");

        float currMaxHealth = player.maxHealth;
        player.maxHealth = 200;
        player.health = player.maxHealth;

        PlayerUI.instance.UpdateUI();

        yield return new WaitForSeconds(ultiDuration);

        player.maxHealth = currMaxHealth;
        playerShoot.isUlti = false;
        playerShoot.ChangeWeapon();
        if (player.health > player.maxHealth)
        {
            player.health = player.maxHealth;
        }

        PlayerUI.instance.UpdateUI();
    }

    IEnumerator UltimateCooldown()
    {
        yield return new WaitForSeconds(ultiCooldown);
        ultiCD = false;
    }


}
