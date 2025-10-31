using UnityEngine;

public class Player : MonoBehaviour
{
    float moveSpeed = 3.0f;//プレイヤーの移動速度
    private float horizontal;

    [SerializeField] Transform faceObject;//キャラの向き取得用
    bool facingRight = true;//初期は右向き

    void Start()
    {
        
    }

    void Update()
    {
        //移動用キー
        horizontal = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * horizontal * moveSpeed * Time.deltaTime);

        //向きをチェック
        if (horizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if (horizontal < 0 && facingRight)
        {
            Flip();
        }

        //画面外に出ないように制限
        float x = Mathf.Clamp(transform.position.x, -7.5f, 7.5f);
        transform.position = new Vector2(x, transform.position.y);
    }

    //キャラの向き用
    void Flip()
    {
        facingRight = !facingRight;

        //白い□の位置を反転
        Vector3 localPos = faceObject.localPosition;
        localPos.x *= -1;
        faceObject.localPosition = localPos;
    }

    //プレイヤーの当たり判定
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Enemyタグのオブジェクトに触れたら
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //ゲームオーバーを呼ぶ
            FindObjectOfType<GameManager>().GameOver();

            //プレイヤー削除
            Destroy(gameObject);
        }
    }
}
