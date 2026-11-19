using UnityEngine;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    public Transform player;

    public float spawnInterval = 1.5f;
    public float minSpawnInterval = 0.1f;

    private float spawnIntervalTimer = 0f;
    public float spawnDistance = 20f;

    public float obstacleSpeed = 6f;
    public float laneDistance = 3f;

    private float speedUpTimer = 0f;
    public float maxObstacleSpeed = 30f;
    private float timer = 0f;

    private List<GameObject> obstacles = new List<GameObject>();


    void Update()
    {
        if (player == null) return;

        BallController ball = player.GetComponent<BallController>();

        if (ball != null && ball.isGameOver) return;

        // 3ïbÇ≤Ç∆Ç…è·äQï®ÇÃèoåªä‘äuÇíZÇ≠Ç∑ÇÈ
        spawnIntervalTimer += Time.deltaTime;

        if (spawnIntervalTimer >= 2f)
        {
            spawnInterval = Mathf.Max(
                spawnInterval - 0.05f,
                minSpawnInterval
            );

            spawnIntervalTimer -= 2f;

            Debug.Log("åªç›ÇÃèoåªä‘äuÅF" + spawnInterval);
        }

        // 10ïbÇ≤Ç∆Ç…è·äQï®ÇÃë¨ìxÇè„Ç∞ÇÈ
        speedUpTimer += Time.deltaTime;

        if (speedUpTimer >= 3f)
        {
            obstacleSpeed = Mathf.Min(
                obstacleSpeed + 1f,
                maxObstacleSpeed
            );

            speedUpTimer -= 3f;

            Debug.Log("åªç›ÇÃè·äQï®ë¨ìxÅF" + obstacleSpeed);
        }

        // è·äQï®ÇèoåªÇ≥ÇπÇÈ
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }

        // è·äQï®ÇÉvÉåÉCÉÑÅ[Ç…å¸Ç©Ç¡Çƒà⁄ìÆÇ≥ÇπÇÈ
        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            GameObject obstacle = obstacles[i];

            obstacle.transform.Translate(
                Vector3.back * obstacleSpeed * Time.deltaTime,
                Space.World
            );

            // í ÇËâﬂÇ¨ÇΩè·äQï®ÇçÌèú
            if (obstacle.transform.position.z < player.position.z - 5f)
            {
                Destroy(obstacle);
                obstacles.RemoveAt(i);
            }
        }
    }
    void SpawnObstacle()
    {
        // ç∂ÅEíÜâõÅEâEÇ©ÇÁÉâÉìÉ_ÉÄÇ…ëIë
        int lane = Random.Range(0, 3);

        float x = (lane - 1) * laneDistance;

        // ÉLÉÖÅ[ÉuÇê∂ê¨
        GameObject obstacle = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );
        obstacle.tag = "Obstacle";

        obstacle.transform.position = new Vector3(
            x,
            0.75f,
            player.position.z + spawnDistance
        );

        obstacle.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

        obstacles.Add(obstacle);
    }
}
