using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    public EntitySO playerData;
    public float health { get; set; }
    public float maxHealth;
    bool death = false;

    public void Start()
    {
        maxHealth = playerData.health;
        health = maxHealth;
        PlayerUI.instance.UpdateUI();
    }

    
    public void TakeDamage(float damage)
    {
        if (!death)
        {
            health -= damage;
            PlayerUI.instance.UpdateUI();
            if (health <= 0)
            {
                health = 0;
                AudioManager.instance.PlaySFX(AudioManager.instance.playerDeath);
                death = true;
                LoseManager.instance.LoseSystem();
                Debug.Log("Dead");
            }
        }
    }

}
