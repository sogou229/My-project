using UnityEngine;
using UnityEngine.SceneManagement;
public class BallController : MonoBehaviour
{
    public float laneDistance = 3f;
    public float moveSpeed = 5f;

    private int currentLane = 1;
    public bool isGameOver = false;

    public int score = 0;
    private float survivalTime = 0f;

    public float maxMoveSpeed = 10f;
    private float moveSpeedTimer = 0f;

    public Animator animator;

    void Update()
    {
        if (isGameOver) return;

        // 3秒ごとにプレイヤーの移動速度を上げる
        moveSpeedTimer += Time.deltaTime;

        if (moveSpeedTimer >= 2f)
        {
            moveSpeed = Mathf.Min(
                moveSpeed + 0.5f,
                maxMoveSpeed
            );

            moveSpeedTimer -= 2f;

            Debug.Log("現在のプレイヤー速度：" + moveSpeed);
        }

        // 生存時間を計測
        survivalTime += Time.deltaTime;

        // 1秒ごとにスコアを加算
        score = Mathf.FloorToInt(survivalTime);

        // 左に移動
        if (Input.GetKeyDown(KeyCode.A))
        {
            currentLane--;
        }

        // 右に移動
        if (Input.GetKeyDown(KeyCode.D))
        {
            currentLane++;
        }

        // レーンの範囲を制限
        currentLane = Mathf.Clamp(currentLane, 0, 2);

        // 左右移動中かどうかをAnimatorに伝える
        bool isMoving = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D);

        animator.SetBool("IsMoving", isMoving);
    }

    void FixedUpdate()
    {
        if (isGameOver) return;
        // 移動先の位置を計算
        float targetX = (currentLane - 1) * laneDistance;

        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );

        // なめらかに移動
        Vector3 newPosition = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        GetComponent<Rigidbody>().MovePosition(newPosition);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            isGameOver = true;

            Debug.Log("ゲームオーバー！");
        }
    }

    void OnGUI()
    {
        if (Time.timeScale > 0)
        {
            // スコア表示
            GUIStyle scoreStyle = new GUIStyle();

            scoreStyle.fontSize = 30;
            scoreStyle.alignment = TextAnchor.UpperCenter;
            scoreStyle.normal.textColor = Color.white;

            GUI.Label(
                new Rect(0, 20, Screen.width, 50),
                "SCORE : " + score,
                scoreStyle
            );
        }

        if (isGameOver)
        {
            GUIStyle style = new GUIStyle();

            style.fontSize = 50;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.red;

            // 最終スコア表示
            GUIStyle finalScoreStyle = new GUIStyle();

            finalScoreStyle.fontSize = 35;
            finalScoreStyle.alignment = TextAnchor.MiddleCenter;
            finalScoreStyle.normal.textColor = Color.white;

            GUI.Label(
                new Rect(0, 0, Screen.width, Screen.height),
                "GAME OVER",
                style
            );
            // もう一度遊ぶボタン
            if (GUI.Button(
                new Rect(Screen.width / 2 - 100, Screen.height / 2 + 80, 200, 60),
                "もう一度遊ぶ"))
            {
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().buildIndex
                );
            }
        }
    }

}
