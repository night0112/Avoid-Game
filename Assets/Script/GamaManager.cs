using UnityEngine;
using UnityEngine.UI; // スコア表示用

public class GameManager : MonoBehaviour
{
    [SerializeField] public GameObject enemyPrefab;
    float spawnInterval = 0.7f;//Enemyのスポーン時間
    private float timer;

    [SerializeField] public Text scoreText;//右上にあるタイム用のテキスト
    private float score;
    private bool isGameOver = false;

    [SerializeField] GameObject gameOverPanels;

    void Update()
    {
        if (isGameOver) return;

        //時間とスコアの加算
        timer += Time.deltaTime;
        score += Time.deltaTime;
        scoreText.text = "Time: " + score.ToString("F1");

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    //Enemyのスポーン処理
    void SpawnEnemy()
    {
        float x = Random.Range(-8.5f, 8.5f);//落下する範囲
        Vector2 spawnPos = new Vector2(x, 6f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

    //ゲームオーバー処理
    public void GameOver()
    {
        isGameOver = true;
        Instantiate(gameOverPanels, transform.position, Quaternion.identity);
    }
}
