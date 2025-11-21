using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    public EntitySO enemyData;
    public float health { get; set; }
    public float maxHealth;
    public float currHealth;

    public Animator animator;

    //private Vector3 enemyVelocity;
    //private float gravity = -100f;
    public void Start()
    {
        maxHealth = enemyData.health;
        health = maxHealth;
        currHealth = health;
        EnemyUI.instance.UpdateUI();
        
    }

    void Update()
    {
        if(animator==null)
            animator = GetComponent<Animator>();
        currHealth = health;
        //enemyVelocity.y += gravity * Time.deltaTime;
        //transform.position += enemyVelocity * Time.deltaTime;
    }
    public void TakeDamage(float damage)
    {
        health -= damage;
        EnemyUI.instance.UpdateUI();
        if (health <= 0)
        {
            animator.SetBool("death",true);
            health = 0;
            AudioManager.instance.PlaySFX(AudioManager.instance.enemyDeath);
            ScoreManager.instance.scoreCount += 100;
            ScoreManager.instance.enemyDefeatedCount += 1;
            ScoreManager.instance.UpdateUI();
            Debug.Log("Dead");
            EnemySpawner.instance.totalSpawn--;
            StartCoroutine(dying());
        }
    }


    IEnumerator dying()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

}
