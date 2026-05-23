using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替え用

public class PlayerDamageHandler : MonoBehaviour
{
    public float damageCooldown = 1.0f; // ダメージを受けた後の無敵時間（1秒間）
    private float cooldownTimer = 0f;

    void Update()
    {
        // 無敵時間のタイマーを減らす
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // 無敵時間中でなければ、敵との接触をチェック
        if (cooldownTimer <= 0)
        {
            CheckEnemyCollision();
        }
    }

    // 自分の足元に敵がいるかチェックする関数
    private void CheckEnemyCollision()
    {
        // 自分の中心点（transform.position）にあるコライダーを検索
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        
        // 何かに当たっていて、かつそのタグが「Enemy」だった場合
        if (hit != null && hit.CompareTag("Enemy"))
        {
            ExecuteDamage();
        }
    }

    // 💥 実際にダメージを受けたときの処理
    public void ExecuteDamage()
    {
        // 1. 全員共有のメモ帳（PlayerData）のHPを1減らす
        PlayerData.currentHp -= 1;
        Debug.Log("痛い！ 残りHP: " + PlayerData.currentHp);

        // 2. 無敵時間をセット（これで1秒間は連続でダメージを受けない）
        cooldownTimer = damageCooldown;

        // 【演出】もしTさんがプレイヤーの「赤く点滅するアニメ」とかを作ったらここに連動できます

        // 3. HPが0になったらゲームオーバー
        if (PlayerData.currentHp <= 0)
        {
            Debug.Log("ゲームオーバー！初期部屋に戻します");
            
            // 復活のためにHPを満タンにリセット
            PlayerData.currentHp = PlayerData.maxHp;

            // 💡 最初の部屋（シーン名）をロードしてやり直させる
            // ※「StartRoom」の部分は、実際の最初のシーン名に書き換えてください
            SceneManager.LoadScene("StartRoom"); 
        }
    }
}