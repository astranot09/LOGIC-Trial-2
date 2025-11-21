using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 enemyVelocity;
    public Transform playerLocation;
    public float speed = 5f;
    private float gravity = -20f;
    private bool isGrounded;
    private Enemy enemy;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerLocation = GameObject.Find("newPlayer").transform;
        enemy = GetComponent<Enemy>();
    }

    // Update is called once per frame
    void Update()
    {
        if(enemy.health >0)
            ProcessMove();
    }

    public void ProcessMove()
    {
        isGrounded = controller.isGrounded;

        // Hitung arah ke player
        Vector3 direction = (playerLocation.position - transform.position).normalized;

        // Hanya gerak di XZ
        Vector3 move = new Vector3(direction.x, 0, direction.z);

        controller.Move(move * speed * Time.deltaTime);

        // Gravity
        if (isGrounded && enemyVelocity.y < 0)
        {
            enemyVelocity.y = -2f; // biar nempel ke tanah
        }

        enemyVelocity.y += gravity * Time.deltaTime;
        controller.Move(enemyVelocity * Time.deltaTime);
    }
}
