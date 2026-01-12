using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed = 10.0f;
    public GameObject sparkPrefab; // ここに火花のプレハブを入れる

    void Start()
    {
        // 右方向に発射！
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * speed;
        // 3秒後に自動で消える（画面外対策）
        Destroy(gameObject, 3.0f);
    }

    // 何かに当たった瞬間に呼ばれる
    void OnTriggerEnter2D(Collider2D other)
    {
        // 火花を自分の位置に生成
        Instantiate(sparkPrefab, transform.position, Quaternion.identity);

        // 敵に当たった場合は、敵も消す処理（以前のコードがあるなら合体させてください）
        if (other.gameObject.name.Contains("Enemy"))
        {
            Destroy(other.gameObject);
        }

        // 弾自身を消す
        Destroy(gameObject);
    }
}