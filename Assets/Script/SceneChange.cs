using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChange : MonoBehaviour
{
    [SerializeField] Image fadeImage;//黒いImage（フェードアウト用）
    [SerializeField] float fadeDuration = 1f; //フェード時間

    bool isFading = false;

    //ゲーム画面への遷移処理
    public void ChangeToGame()
    {
        if (!isFading)
        {
            StartCoroutine(FadeAndChangeScene("GameScene"));  
        }
    }

    //タイトル画面への遷移処理
    public void ChangeToOver()
    {
        SceneManager.LoadScene("TitleScene");
    }

    //フェードアウト演出用
    IEnumerator FadeAndChangeScene(string GameScene)
    {
        isFading = true;
        float timer = 0f;
        Color color = fadeImage.color;

        //フェードアウト（透明 → 黒）
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        //シーン切り替え
        SceneManager.LoadScene("GameScene");
    }
}
