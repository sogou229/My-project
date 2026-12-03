using UnityEngine;


public class TitleScreenController : MonoBehaviour
{
    public GameObject titleCanvas;

   void Start()
    {
        //ゲーム開始前は停止
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        // ゲームを開始
        Time.timeScale = 1f;

        // タイトル画面を消す
        titleCanvas.SetActive(false);

      
    }
}
