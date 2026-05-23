using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必須

public class SceneTransition : MonoBehaviour
{
    [Header("移動先のシーン名を直接入力")]
    public string nextSceneName;

    // Is TriggerのついたColliderに何かが触れた時に呼ばれる
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 触れたのがプレイヤーだった場合
        if (other.CompareTag("Player"))
        {
            // 指定したシーンをロードする
            SceneManager.LoadScene(nextSceneName);
        }
    }
}