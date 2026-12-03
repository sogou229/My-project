using UnityEngine;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject obstaclePrefab;

    //敵の出現頻度
    public float spawnInterval = 1.5f;           //敵が出現する間隔
    public float minSpawnInterval = 0.5f;       //出現間隔の最小値　　　

    //内部処理用の数値
    private float spawnIntervalTimer = 0f;
    private float speedUpTimer = 0f;

    //敵の出現位置
    public float spawnDistance = 20f;           //プレイヤーから何メートル先に敵を出すか
    public float laneDistance = 3f;             //左・中央・右のレーンの間隔

    //敵の移動速度
    public float obstacleSpeed = 6f;            //敵がプレイヤーに向かって進む速度
    public float maxObstacleSpeed = 25f;　　　　//敵の最高速度
   
    
    private float timer = 0f;

    private List<GameObject> obstacles = new List<GameObject>();


    void Update()
    {
        if (player == null) return;

        BallController ball = player.GetComponent<BallController>();

        if (ball != null && ball.isGameOver) return;

        // 1秒ごとに障害物の出現間隔を短くする
        spawnIntervalTimer += Time.deltaTime;

        if (spawnIntervalTimer >= 1f)
        {
            spawnInterval = Mathf.Max(
                spawnInterval - 0.05f,
                minSpawnInterval
            );

            spawnIntervalTimer -= 2f;

            Debug.Log("現在の出現間隔：" + spawnInterval);
        }

        //1.5秒ごとに障害物の速度を上げる
        speedUpTimer += Time.deltaTime;

        if (speedUpTimer >= 1.5f)
        {
            obstacleSpeed = Mathf.Min(
                obstacleSpeed + 1f,
                maxObstacleSpeed
            );

            speedUpTimer -= 3f;

            Debug.Log("現在の障害物速度：" + obstacleSpeed);
        }

        // 障害物を出現させる
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }

        // 障害物をプレイヤーに向かって移動させる
        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            GameObject obstacle = obstacles[i];

            obstacle.transform.Translate(
                Vector3.back * obstacleSpeed * Time.deltaTime,
                Space.World
            );

            // 通り過ぎた障害物を削除
            if (obstacle.transform.position.z < player.position.z - 5f)
            {
                Destroy(obstacle);
                obstacles.RemoveAt(i);
            }
        }
    }
    void SpawnObstacle()
    {
        if (obstaclePrefab == null)
        {
            Debug.LogError("敵のプレハブが設定されていません！");
            return;
        }

        int lane = Random.Range(0, 3);

        float x = (lane - 1) * laneDistance;

        Vector3 spawnPosition = new Vector3(
            x,
            0f,
            player.position.z + spawnDistance
        );

        GameObject obstacle = Instantiate(
            obstaclePrefab,
            spawnPosition,
           obstaclePrefab.transform.rotation
        );

        obstacle.tag = "Obstacle";

        obstacles.Add(obstacle);
    }
}
