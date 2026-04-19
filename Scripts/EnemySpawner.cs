using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float cooldown = 2f;
    public GameObject enemyPrefab;
    public Transform[] respawnPoints;

    public float Difficulty = 0.05f;
    public float MaxDifficulty = 0.7f;
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SpawnEnemy();
            timer = cooldown;
            cooldown = Mathf.Max(MaxDifficulty, cooldown - Difficulty);
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || respawnPoints.Length == 0) return;

        int index = Random.Range(0, respawnPoints.Length);
        if (respawnPoints[index] == null) return;

        Instantiate(enemyPrefab, respawnPoints[index].position, Quaternion.identity);
    }
}