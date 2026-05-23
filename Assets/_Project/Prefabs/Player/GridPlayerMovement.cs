using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement; // 【追加】シーン切り替えに必要
using System.Collections;

public class GridPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Tilemap obstacleTilemap;

    [Header("攻撃設定")]
    public KeyCode attackKey = KeyCode.Space;
    public float attackDuration = 0.2f;
    public GameObject attackEffectPrefab;

    private bool isMoving = false;
    private bool isAttacking = false;
    private Vector3 targetPosition;
    private Vector2 lookDirection = Vector2.down;

    void Start()
    {
        // 【重要】もしワープ直後なら、WarpManagerに保存されたマスへテレポート
        if (WarpManager.isWarped)
        {
            targetPosition = new Vector3(WarpManager.nextCellPos.x + 0.5f, WarpManager.nextCellPos.y + 0.5f, transform.position.z);
            WarpManager.isWarped = false; // フラグをリセット
        }
        else
        {
            targetPosition = SnapToGrid(transform.position);
        }

        transform.position = targetPosition;
    }

    void Update()
    {
        if (isMoving || isAttacking)
        {
            if (isMoving)
            {
                MoveSmoothly();
            }
            return;
        }

        if (Input.GetKeyDown(attackKey))
        {
            StartCoroutine(AttackRoutine());
            return;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        if (inputX != 0) inputY = 0;

        if (inputX != 0 || inputY != 0)
        {
            lookDirection = new Vector2(inputX, inputY);

            Vector3 direction = new Vector3(inputX, inputY, 0);
            Vector3 possibleTargetPos = targetPosition + direction;

            if (CanMove(possibleTargetPos))
            {
                targetPosition = possibleTargetPos;
                isMoving = true;
            }
        }
    }

    private void MoveSmoothly()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        
        // 目的地（マス）にぴったり到着した瞬間
        if (transform.position == targetPosition)
        {
            isMoving = false;

            // 💡【追加】足元にワープゲートがあるかチェック
            CheckForWarpGate();
        }
    }

    // 足元のワープゲートを検知してシーンを切り替える関数
    private void CheckForWarpGate()
    {
        // プレイヤーの足元（中心点）にあるコライダーを検索
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        if (hit != null)
        {
            // もし足元に GridWarpGate スクリプトがついたオブジェクトがあれば
            GridWarpGate gate = hit.GetComponent<GridWarpGate>();
            if (gate != null)
            {
                // 次の部屋の情報を受け渡してシーン遷移
                WarpManager.nextCellPos = gate.targetCellPosition;
                WarpManager.isWarped = true;
                SceneManager.LoadScene(gate.nextSceneName);
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        Vector3 attackPosition = transform.position + (Vector3)lookDirection;

        if (attackEffectPrefab != null)
        {
            GameObject effect = Instantiate(attackEffectPrefab, attackPosition, Quaternion.identity);
            Destroy(effect, attackDuration);
        }

        Vector2 attackSize = new Vector2(0.8f, 0.8f);
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPosition, attackSize, 0f);

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                // 💡 どの種類の敵スクリプトがついているか順番にチェックして、見つかったやつを倒す
                GridEnemyAI e1 = enemy.GetComponent<GridEnemyAI>();
                if (e1 != null) e1.TakeDamage();

                GridEnemyRanged e2 = enemy.GetComponent<GridEnemyRanged>();
                if (e2 != null) e2.TakeDamage();

                GridEnemyArea e3 = enemy.GetComponent<GridEnemyArea>();
                if (e3 != null) e3.TakeDamage();
            }
        }
        yield return new WaitForSeconds(attackDuration);
        isAttacking = false;
    }

    private bool CanMove(Vector3 targetPos)
    {
        Vector3Int cellPosition = obstacleTilemap.WorldToCell(targetPos);
        return !obstacleTilemap.HasTile(cellPosition);
    }

    private Vector3 SnapToGrid(Vector3 pos)
    {
        return new Vector3(Mathf.Floor(pos.x) + 0.5f, Mathf.Floor(pos.y) + 0.5f, pos.z);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 debugAttackPos = transform.position + (Vector3)lookDirection;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(debugAttackPos, new Vector3(0.8f, 0.8f, 0.1f));
    }
}