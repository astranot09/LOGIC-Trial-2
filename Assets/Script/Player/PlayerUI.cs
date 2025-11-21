using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI instance;
    private void Awake()
    {
        instance = this;
    }

    public Image healthBar;
    public TMP_Text healthText;
    public TMP_Text ammoCount;
    public TMP_Text namePlayer;
    public Player player;
    public PlayerShooting playerShooting;

    public void Start()
    {
        player = GetComponent<Player>();
        playerShooting = GetComponent<PlayerShooting>();
        UpdateUI();
    }
    public void UpdateUI()
    {
        healthText.text = $"{player.health} / {player.maxHealth}";
        healthBar.fillAmount = player.health / player.maxHealth;
        ammoCount.text = playerShooting.currAmmoCount.ToString();
        namePlayer.text = player.playerData.entityName;
    }
}
