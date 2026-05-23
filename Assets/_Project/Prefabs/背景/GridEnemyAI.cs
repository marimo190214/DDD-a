using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class GridEnemyAI : MonoBehaviour
{
    public float moveSpeed = 3f;       // 敵の移動速度（プレイヤーより少し遅めがおすすめ）
    public float waitTime = 1f;        // 次のマスに動くまでの待ち時間（秒）
    public Tilemap obstacleTilemap;    // インスペクターで「壁用タイルマップ」を入れる

    private Vector3 targetPosition;
    // 上下左右の方向ベクトル配列
    private Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    void Start()
    {
        // 最初に出現した位置をグリッドの中心（x.5, y.5）に合わせる
        targetPosition = new Vector3(Mathf.Floor(transform.position.x) + 0.5f, Mathf.Floor(transform.position.y) + 0.5f, transform.position.z);
        transform.position = targetPosition;

        // 自動パトロール（コルーチン）を開始
        StartCoroutine(PatrolRoutine());
    }

    // 🤖 自動パトロール処理
    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            // 指定した秒数だけその場で待機
            yield return new WaitForSeconds(waitTime);

            // 上下左右の中からランダムに1つの方向を選ぶ
            Vector2 randomDir = directions[Random.Range(0, directions.Length)];
            Vector3 possibleTargetPos = targetPosition + (Vector3)randomDir;

            // 進もうとしたマスに壁がないかチェック
            if (CanMove(possibleTargetPos))
            {
                targetPosition = possibleTargetPos;

                // 目的地にぴったり着くまで滑らかに移動させる
                while (transform.position != targetPosition)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                    yield return null; // 1フレーム待つ
                }
            }
        }
    }

    // 壁の判定
    private bool CanMove(Vector3 targetPos)
    {
        Vector3Int cellPosition = obstacleTilemap.WorldToCell(targetPos);
        return !obstacleTilemap.HasTile(cellPosition);
    }

    // ⚔️ プレイヤーの剣が当たった時に呼び出される関数
    public void TakeDamage()
    {
        Debug.Log(gameObject.name + " を倒した！");
        
        // 【演出用】もしTさんが「消滅エフェクト」を作ってくれたらここに1行足せます
        
        // 自分自身を消滅させる
        Destroy(gameObject);
    }
}