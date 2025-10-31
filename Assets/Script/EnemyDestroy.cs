using UnityEngine;

public class EnemyDestroy : MonoBehaviour
{
    float dTimer = 2.0f;//削除時間
    [SerializeField] GameObject destroyEffect; //パーティクルPrefabを指定

    void Start()
    {
        //Startで1回だけDestroyを予約
        Invoke(nameof(DestroySelf), dTimer);
    }

    void DestroySelf()
    {
        //パーティクルを生成（弾の位置に）
        if (destroyEffect != null)
        {
            Instantiate(destroyEffect, transform.position, Quaternion.identity);
        }

        //弾本体を削除
        Destroy(gameObject);
    }
}
