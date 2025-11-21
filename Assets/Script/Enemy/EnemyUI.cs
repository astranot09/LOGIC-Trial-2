using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyUI : MonoBehaviour
{
    public static EnemyUI instance;
    private void Awake()
    {
        instance = this;
    }

    public Image healthBar;
    public TMP_Text nameEnemy;
    public Enemy enemy;

    public void Start()
    {
        enemy = GetComponent<Enemy>();
        UpdateUI();
    }
    public void UpdateUI()
    {
        healthBar.fillAmount = enemy.health / enemy.maxHealth;
        nameEnemy.text = enemy.enemyData.entityName;
    }
}
