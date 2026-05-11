using UnityEngine;
using System.Collections.Generic;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject monsterPrefab;
    public GameObject bossPrefab;
    public Transform spawnPoint; // Đặt ở bên phải màn hình
    public float spawnInterval = 2f;

    private float spawnTimer;

    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnMonster();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnMonster()
    {
        // MVP: Spawn thẳng object mới (có thể tối ưu bằng Object Pool sau)
        Instantiate(monsterPrefab, spawnPoint.position, Quaternion.identity);
    }

    public void SpawnBoss()
    {
        Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);
    }
}
