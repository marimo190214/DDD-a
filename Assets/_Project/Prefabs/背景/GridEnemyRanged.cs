using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class GridEnemyRanged : MonoBehaviour
{
    public float moveSpeed = 2f;       // 移動速度（遅め）
    public float waitTime = 2f;        // 移動のクールタイム
    public float attackInterval = 4f;  // 攻撃の間隔（秒）
    public Tilemap obstacleTilemap;
    public GameObject redAreaPrefab;   // さっき作った RedArea プレハブを入れる

    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool isAttacking = false;
    private Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
    private Transform playerTransform;

    void Start()
    {
        targetPosition = new Vector3(Mathf.Floor(transform.position.x) + 0.5f, Mathf.Floor(transform.position.y) + 0.5f, transform.position.z);
        transform.position = targetPosition;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;

        StartCoroutine(PatrolRoutine());
        StartCoroutine(AttackTimerRoutine());
    }

    IEnumerator PatrolRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitTime);

            if (!isAttacking)
            {
                Vector2 randomDir = directions[Random.Range(0, directions.Length)];
                Vector3 possibleTargetPos = targetPosition + (Vector3)randomDir;

                if (CanMove(possibleTargetPos))
                {
                    targetPosition = possibleTargetPos;
                    isMoving = true;
                    while (transform.position != targetPosition)
                    {
                        if (isAttacking) break; // 攻撃が始まったら移動を即中断
                        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                        yield return null;
                    }
                    isMoving = false;
                }
            }
        }
    }

    IEnumerator AttackTimerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);
            if (playerTransform != null && !isMoving)
            {
                yield return StartCoroutine(AttackRoutine());
            }
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        List<GameObject> indicators = new List<GameObject>();

        // 1. プレイヤーのいる方向（上下左右の4方向）を計算
        Vector3 targetDir = playerTransform.position - transform.position;
        Vector2 attackDir = Vector2.down;
        if (Mathf.Abs(targetDir.x) > Mathf.Abs(targetDir.y))
        {
            attackDir = targetDir.x > 0 ? Vector2.right : Vector2.left;
        }
        else
        {
            attackDir = targetDir.y > 0 ? Vector2.up : Vector2.down;
        }

        // 2. 直線3マスに赤い予兆を生成（壁があったらそこでストップ）
        for (int i = 1; i <= 3; i++)
        {
            Vector3 spawnPos = transform.position + (Vector3)attackDir * i;
            if (HasWall(spawnPos)) break; // 壁があったらループを抜ける

            if (redAreaPrefab != null)
            {
                GameObject ind = Instantiate(redAreaPrefab, spawnPos, Quaternion.identity);
                indicators.Add(ind);
            }
        }

        // 3. 1.0秒間タメ（予測ゾーン表示）
        yield return new WaitForSeconds(1.0f);

        // 4. 当たり判定チェック（赤いエリアのマスにプレイヤーがいればダメージ）
        foreach (GameObject ind in indicators)
        {
            if (ind != null)
            {
                Collider2D hit = Physics2D.OverlapPoint(ind.transform.position);
                if (hit != null && hit.CompareTag("Player"))
                {
                    PlayerDamageHandler dmg = hit.GetComponent<PlayerDamageHandler>();
                    if (dmg != null) dmg.ExecuteDamage();
                }
                Destroy(ind); // 予兆を消す
            }
        }

        isAttacking = false;
    }

    private bool CanMove(Vector3 targetPos) => !HasWall(targetPos);
    private bool HasWall(Vector3 targetPos) => obstacleTilemap.HasTile(obstacleTilemap.WorldToCell(targetPos));

    public void TakeDamage() => Destroy(gameObject); // プレイヤーに斬られたら消滅
}