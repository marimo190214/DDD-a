using UnityEngine;

public class GridWarpGate : MonoBehaviour
{
    [Header("移動先のシーン名（例: Room_B）")]
    public string nextSceneName;

    [Header("次の部屋での出現マス（インスペクターで整数を入力 例: X=2, Y=1）")]
    public Vector2Int targetCellPosition;

    void Start()
    {
        // ゲート自体の位置もマスの中心（x.5, y.5）に自動で合わせる
        transform.position = new Vector3(Mathf.Floor(transform.position.x) + 0.5f, Mathf.Floor(transform.position.y) + 0.5f, transform.position.z);
    }
}