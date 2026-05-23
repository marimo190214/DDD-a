using UnityEngine;
using UnityEditor;
using System.IO;

public class TeamTemplateGenerator : Editor
{
    [MenuItem("Tools/Generate Team Template (チーム開発用フォルダ生成)")]
    public static void GenerateFolders()
    {
        // 💡 今回のチームのフォルダ構成に完全に書き換えました！
        string[] folders = new string[]
        {
            // 👥 マリモさん管理・全員共通エリア
            "Assets/_Project/Scenes",       // 完成した部屋（シーン）を集める場所
            "Assets/_Project/Prefabs",      // 共通パーツ（プレイヤー、敵、ワープゲートなど）
            "Assets/_Project/Scripts",      // プログラムコード
            "Assets/_Project/Audio",        // BGMやSE（音楽素材）

            // 🎨 Tさん（アート班）専用エリア
            "Assets/_Project/Sprites",      // Tさんが描いたドット絵を入れる場所

            // 🧱 kazuyaくん（Unity班）専用エリア
            "Assets/_Project/kazuya/Scenes",   // kazuyaくんが作る部屋の作業場
            "Assets/_Project/kazuya/Prefabs",  // kazuyaくん専用のカスタムパーツ置き場

            // 🧱 yaくん（Unity班）専用エリア
            "Assets/_Project/ya/Scenes",       // yaくんが作る部屋の作業場
            "Assets/_Project/ya/Prefabs"       // yaくん専用のカスタムパーツ置き場
        };

        bool created = false;

        foreach (string folder in folders)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                created = true;
            }
        }

        AssetDatabase.Refresh();

        if (created)
        {
            Debug.Log("✅ 『Project D』チーム開発用のフォルダ構成をカンペキに生成しました！");
        }
        else
        {
            Debug.Log("⚠️ 必要なフォルダはすでにすべて存在しています。");
        }
    }
}