using UnityEngine;
using UnityEngine.UI; // ⚠️ UIを扱うためにこれを忘れないでください！

public class HeartDisplay : MonoBehaviour
{
    [Header("3つのハート画像を左から順番に登録")]
    public Image[] heartImages; 

    [Header("ハートの画像素材（Tさんが描いたもの）")]
    public Sprite fullHeart;    // 体力満タンのハート
    public Sprite emptyHeart;   // ダメージを受けた後の空っぽの器

    void Update()
    {
        // 3つのハート画像を、今のHP（PlayerData.currentHp）に合わせてループ処理
        for (int i = 0; i < heartImages.Length; i++)
        {
            // 例えば HPが2 のとき、
            // 1個目(i=0) と 2個目(i=1) は HP以内なので「満タン」
            if (i < PlayerData.currentHp)
            {
                heartImages[i].sprite = fullHeart;
            }
            // 3個目(i=2) は HPより大きいので「空っぽ」
            else
            {
                heartImages[i].sprite = emptyHeart;
                
                // 💡もしTさんが「空っぽの器の絵」を描く時間がなければ、
                // 代わりに非表示にするだけでもゲームとして成立します！
                // heartImages[i].enabled = false; 
            }
        }
    }
}