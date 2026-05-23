using UnityEngine;

public static class WarpManager
{
    public static Vector2Int nextCellPos; // 次の部屋のセルの位置（例：X=5, Y=2）
    public static bool isWarped = false;   // ワープ直後かどうかのフラグ
}