using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using System.Collections;

public class GridPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Tilemap obstacleTilemap;

    [Header("攻撃設定")]
    public KeyCode attackKey = KeyCode.Space;
    public float attackDuration = 0.2f;
    public GameObject attackEffectPrefab;

    private bool isAttacking = false;
    private bool isWarping = false; // ワープ中の移動制限用
    private Vector3 targetPosition;
    private Vector2 lookDirection = Vector2.down;

    void Start()
    {
        if (WarpManager.isWarped && !string.IsNullOrEmpty(WarpManager.targetExitName))
        {
            GridWarpGate[] gates = FindObjectsOfType<GridWarpGate>();
            Vector3 spawnPos = transform.position;

            foreach (GridWarpGate gate in gates)
            {
                if (gate.gateType == GridWarpGate.GateType.Exit && gate.gameObject.name == WarpManager.targetExitName)
                {
                    spawnPos = gate.transform.position;
                    break;
                }
            }

            targetPosition = new Vector3(spawnPos.x, spawnPos.y, transform.position.z);
            WarpManager.isWarped = false;
            WarpManager.targetExitName = "";
        }
        else
        {
            targetPosition = SnapToGrid(transform.position);
        }

        transform.position = targetPosition;
    }

    void Update()
    {
        // 攻撃中、またはワープ演出中は動けないようにする
        if (isAttacking || isWarping)
        {
            return;
        }

        // 現在のマスへ向かってスムーズに移動する処理
        if (transform.position != targetPosition)
        {
            MoveSmoothly();
            return;
        }

        // 攻撃ボタンの入力チェック
        if (Input.GetKeyDown(attackKey))
        {
            StartCoroutine(AttackRoutine());
            return;
        }

        // 十字キー・WASDの入力チェック
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        if (inputX != 0) inputY = 0; // 斜め移動を防止

        if (inputX != 0 || inputY != 0)
        {
            lookDirection = new Vector2(inputX, inputY);
            Vector3 direction = new Vector3(inputX, inputY, 0);
            Vector3 possibleTargetPos = targetPosition + direction;

            if (CanMove(possibleTargetPos))
            {
                targetPosition = possibleTargetPos;
            }
        }
    }

    private void MoveSmoothly()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        if (transform.position == targetPosition)
        {
            CheckForWarpGate();
        }
    }

    private void CheckForWarpGate()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        if (hit != null)
        {
            GridWarpGate gate = hit.GetComponent<GridWarpGate>();
            if (gate != null && gate.gateType == GridWarpGate.GateType.Entrance)
            {
                StartCoroutine(WarpSequenceRoutine(gate));
            }
        }
    }

    private IEnumerator WarpSequenceRoutine(GridWarpGate gate)
    {
        isWarping = true;

        if (ScreenFader.instance != null)
        {
            yield return ScreenFader.instance.FadeOut();
        }

        WarpManager.targetExitName = gate.targetExitName;
        WarpManager.isWarped = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(gate.nextSceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        if (ScreenFader.instance != null)
        {
            yield return ScreenFader.instance.FadeIn();
        }

        isWarping = false;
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