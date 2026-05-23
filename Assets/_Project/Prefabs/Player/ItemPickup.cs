using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    // インスペクターから、このアイテムが何なのかを選ぶ
    public enum ItemType { Sword, Key, DKey, Heal }
    public ItemType thisItemType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 拾ったアイテムに応じて、データ置き場（PlayerData）を書き換える
            switch (thisItemType)
            {
                case ItemType.Sword:
                    PlayerData.hasSword = true;
                    Debug.Log("剣を手に入れた！");
                    break;
                case ItemType.Key:
                    PlayerData.hasKey = true;
                    Debug.Log("鍵を手に入れた！");
                    break;
                case ItemType.Heal:
                    // 回復アイテム（見送り予定でしたが、一応データ操作の例として）
                    PlayerData.currentHp = Mathf.Min(PlayerData.currentHp + 1, PlayerData.maxHp);
                    break;
            }

            // 拾ったらマップ上のアイテムは消す
            Destroy(gameObject);
        }
    }
}