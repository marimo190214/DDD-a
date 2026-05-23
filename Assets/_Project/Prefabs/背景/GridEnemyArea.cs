using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class GridEnemyArea : MonoBehaviour
{
    public float moveSpeed = 1.5f;     
    public float waitTime = 1.5f;
    public float attackInterval = 3f;  
    public Tilemap obstacleTilemap;
    public GameObject redAreaPrefab;   

    [Header("?? 攻撃範囲の設定")]
    [Tooltip("1なら周囲3x3（隣の1マスまで）、2なら周囲5x5（2マス先まで）広がります")]
    public int attackRange = 1; 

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
                        if (isAttacking) break;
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
                // プレイヤーが攻撃範囲＋2マス以内に近づいたら構えに入る
                if (Vector3.Distance(transform.position, playerTransform.position) <= attackRange + 2f)
                {
                    yield return StartCoroutine(AttackRoutine());
                }
            }
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        List<GameObject> indicators = new List<GameObject>();

        // ? インスペクターで設定した attackRange の数値に合わせてループ範囲を自動計算
        for (int x = -attackRange; x <= attackRange; x++)
        {
            for (int y = -attackRange; y <= attackRange; y++)
            {
                Vector3 spawnPos = transform.position + new Vector3(x, y, 0);
                if (HasWall(spawnPos)) continue; // 壁があるマスには出さない

                if (redAreaPrefab != null)
                {
                    GameObject ind = Instantiate(redAreaPrefab, spawnPos, Quaternion.identity);
                    indicators.Add(ind);
                }
            }
        }

        yield return new WaitForSeconds(1.0f); // 1秒タメ

        // 当たり判定チェック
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
                Destroy(ind); 
            }
        }

        isAttacking = false;
    }

    private bool CanMove(Vector3 targetPos) => !HasWall(targetPos);
    private bool HasWall(Vector3 targetPos) => obstacleTilemap.HasTile(obstacleTilemap.WorldToCell(targetPos));

    public void TakeDamage() => Destroy(gameObject);
}