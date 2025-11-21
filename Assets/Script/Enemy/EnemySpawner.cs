using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public static EnemySpawner instance;

    public int totalSpawn = 0;
    public int maxSpawn = 5;

    public GameObject enemyPrefab;
    public List<Transform> spawnPoints;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(3f);
        }
    }
    public void SpawnEnemy()
    {
        if (totalSpawn < maxSpawn)
        {
            // Cari semua spawn point yang masih kosong
            List<Transform> emptyPoints = new List<Transform>();

            foreach (Transform point in spawnPoints)
            {
                if (point.childCount == 0) // artinya belum ada enemy
                {
                    emptyPoints.Add(point);
                }
            }

            // Kalau tidak ada titik kosong, jangan spawn
            if (emptyPoints.Count == 0)
            {
                Debug.Log("Semua titik spawn penuh!");
                return;
            }

            // Ambil titik random yang kosong
            Transform chosenPoint = emptyPoints[Random.Range(0, emptyPoints.Count)];

            // Spawn enemy dan jadikan child-nya titik tersebut
            GameObject enemy = Instantiate(enemyPrefab, chosenPoint.position, Quaternion.identity);
            enemy.transform.SetParent(chosenPoint);
            totalSpawn++;
        }
        else
        {
            Debug.Log("spawn udah penuh");
        }

    }

}
